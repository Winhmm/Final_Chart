using LiveCharts;
using LiveCharts.WinForms;
using LiveCharts.Wpf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace DEMO_PieChart
{
    public partial class Form1 : Form
    {
        // Tạo đối tượng DataContext để truy cập database
        private DataBaseDataContext db = new DataBaseDataContext();
        public Form1()
        {
            InitializeComponent();
            LoadPieChart();
            LoadColumnChart();
            LoadBrandStats();
            LoadTotal();
        }
        private void LoadPieChart()
        {
            var query = from b in db.BUYs
                        join c in db.CARs on b.CAR_ID equals c.CAR_ID
                        group new { b, c } by c.CAR_BRAND into g
                        select new
                        {
                            Brand = g.Key,
                            Revenue = g.Sum(x => x.b.BUY_QUANTITY * x.c.CAR_PRICE)
                        };


            SeriesCollection series = new SeriesCollection();

            foreach(var item in query)
    {
                series.Add(new PieSeries
                {
                    Title = item.Brand,
                    Values = new ChartValues<double> { (double)item.Revenue },
                    DataLabels = true,
                    FontSize = 9,
                    LabelPoint = chartPoint => $"{chartPoint.SeriesView.Title}: {chartPoint.Y:N0} VNĐ"
                });
            }
            pieChart1.Series = series;
            pieChart1.LegendLocation = LegendLocation.Right;
        }

        private void LoadColumnChart()
        {
            // Lấy dữ liệu bằng LINQ
            var query = from b in db.BUYs
                        join c in db.CARs on b.CAR_ID equals c.CAR_ID
                        group b by c.CAR_BRAND into g
                        select new
                        {
                            Brand = g.Key,
                            TotalSold = g.Sum(x => x.BUY_QUANTITY)
                        };

            cartesianChart1.Series = new SeriesCollection
    {
        new ColumnSeries
        {
            Title = "Number Of Cars Sold",
            Values = new ChartValues<double>(query.Select(x => (double)x.TotalSold)),
            DataLabels = true,
            LabelPoint = chartPoint => $"{chartPoint.Y} car"
        }
    };

            cartesianChart1.AxisX.Clear();
            cartesianChart1.AxisX.Add(new Axis
            {
                Title = "Brand",
                Labels = query.Select(x => x.Brand).ToArray()
            });

            cartesianChart1.AxisY.Clear();
            cartesianChart1.AxisY.Add(new Axis
            {
                Title = "Sales Volume",
                LabelFormatter = value => value.ToString("N0")
            });
        }
        // Hàm tính trung vị
        private double GetMedian(List<double> numbers)
        {
            if (numbers.Count == 0) return 0;

            var sorted = numbers.OrderBy(n => n).ToList();
            int count = sorted.Count;
            if (count % 2 == 1)
                return sorted[count / 2];
            else
                return (sorted[count / 2 - 1] + sorted[count / 2]) / 2.0;
        }
        private void LoadBrandStats()
        {
            // Lấy danh sách hãng xe
            var brandStats = (from b in db.BUYs
                              join c in db.CARs on b.CAR_ID equals c.CAR_ID
                              group new { b, c } by c.CAR_BRAND into g
                              select new
                              {
                                  Brand = g.Key,
                                  TotalSold = g.Sum(x => x.b.BUY_QUANTITY),
                                  AveragePrice = g.Average(x => x.c.CAR_PRICE),
                                  MedianPrice = GetMedian(g.Select(x => (double)x.c.CAR_PRICE).ToList())
                              })
                      .OrderByDescending(x => x.TotalSold)
                      .ToList();

            dgvBrandStats.DataSource = brandStats;

            if (dgvBrandStats.Rows.Count > 0)
            {
                dgvBrandStats.Rows[0].DefaultCellStyle.BackColor = Color.LightGreen;
                dgvBrandStats.Rows[0].DefaultCellStyle.Font = new Font(dgvBrandStats.Font, FontStyle.Bold);
            }
        }

        private void LoadTotal()
        {
            var totalCars = (from b in db.BUYs
                             join c in db.CARs on b.CAR_ID equals c.CAR_ID
                             select b.BUY_QUANTITY).Sum();


            var totalList = new List<dynamic>
            {
                new
                {
                    Label = "Tổng số xe bán được",
                    TotalSold = totalCars
                }
            };

            dgvTotal.DataSource = totalList;
            dgvTotal.Columns["Label"].HeaderText = "Mô tả";
            dgvTotal.Columns["TotalSold"].HeaderText = "Số xe bán được";
            dgvTotal.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTotal.Rows[0].DefaultCellStyle.BackColor = Color.LightGray;
            dgvTotal.Rows[0].DefaultCellStyle.Font = new Font(dgvTotal.Font, FontStyle.Bold);
        }

        private void pieChart1_ChildChanged(object sender, System.Windows.Forms.Integration.ChildChangedEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cbMonth.Items.Add("Tất cả");
            for (int i = 1; i <= 12; i++)
            {
                cbMonth.Items.Add("Tháng " + i);
            }
            cbMonth.SelectedIndex = 0;
        }

    }
}
