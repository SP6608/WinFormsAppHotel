using HotelData.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

namespace WinFormsAppHotel
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
            dataGridViewRooms.SelectionChanged += dataGridViewRooms_SelectionChanged;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadRooms();
        }

        private void LoadRooms()
        {
            using (var context = new ApplicationDbContext())
            {
                var rooms = context.Rooms
                    .Include(r => r.RoomType)
                    .Select(r => new
                    {
                        r.Id,
                        r.Number,
                        r.Beds,
                        Type = r.RoomType.Name,
                        r.Price
                    })
                    .ToList();

                dataGridViewRooms.DataSource = rooms;
            }

            dataGridViewRooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewReservations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void dataGridViewRooms_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewRooms.CurrentRow == null)
                return;

            if (dataGridViewRooms.CurrentRow.Cells["Id"].Value == null)
                return;

            int roomId = int.Parse(dataGridViewRooms.CurrentRow.Cells["Id"].Value.ToString());

            using (var context = new ApplicationDbContext())
            {
                var reservations = context.Reservations
            .Include(r => r.Client)
            .Where(r => r.RoomId == roomId)
            .Select(r => new
            {
                r.Id,
                Client = r.Client.Name,
                r.Date,
                r.StayDuration
            })
            .ToList();

                dataGridViewReservations.DataSource = reservations;
            }
        }

        private void btnAddReservation_Click(object sender, EventArgs e)
        {
            if (dataGridViewRooms.CurrentRow == null)
            {
                MessageBox.Show("Моля изберете стая.");
                return;
            }
            int roomId = int.Parse(dataGridViewRooms.CurrentRow.Cells["Id"].Value.ToString());
            string name = Microsoft.VisualBasic.Interaction.InputBox("Име на клиента:");
            string idCard = Microsoft.VisualBasic.Interaction.InputBox("Номер на лична карта:");
            string address = Microsoft.VisualBasic.Interaction.InputBox("Адрес:");
            string phone = Microsoft.VisualBasic.Interaction.InputBox("Телефон:");
            string nationality = Microsoft.VisualBasic.Interaction.InputBox("Националност:");
            if (string.IsNullOrWhiteSpace(name))
                return;

            using (var context = new ApplicationDbContext())
            {
                Client client = new Client()
                {
                    Name = name,
                    IDCard = idCard,
                    Address = address,
                    Phone = phone,
                    Nationality = nationality
                };

                context.Clients.Add(client);
                context.SaveChanges();

                Reservation reservation = new Reservation()
                {
                    ClientId = client.Id,
                    RoomId = roomId,
                    Date = DateTime.Today,
                    StayDuration = 3
                };

                context.Reservations.Add(reservation);
                context.SaveChanges();
            }
            MessageBox.Show("Резервацията е добавена успешно.");

            dataGridViewRooms_SelectionChanged(null, null);
        }
    }
}