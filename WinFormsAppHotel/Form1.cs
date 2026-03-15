using HotelData.Data;
using Microsoft.EntityFrameworkCore;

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
    }
}