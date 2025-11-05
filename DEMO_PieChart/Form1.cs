using LiveCharts;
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
        CarDataDataContext db = new CarDataDataContext();
        public Form1()
        {
            InitializeComponent();
            LoadPieChart();
        }
        private void LoadPieChart()
        {
            // Lấy dữ liệu tổng số lượng bán theo hãng xe bằng LINQ
            var query = from b in db.BUYs
                        join c in db.CARs on b.CAR_ID equals c.CAR_ID
                        group b by c.CAR_BRAND into g
                        select new
                        {
                            Brand = g.Key,
                            TotalSold = (double)g.Sum(x => x.BUY_QUANTITY)
                        };
            // Gắn dữ liệu vào LiveCharts
            SeriesCollection series = new SeriesCollection();
            foreach (var item in query)
            {
                series.Add(new PieSeries
                {
                    Title = item.Brand,
                    Values = new ChartValues<double> { item.TotalSold },
                    DataLabels = true,
                    LabelPoint = chartPoint => $"{chartPoint.Y} xe"
                });
            }
            pieChart1.Series = series;
            pieChart1.LegendLocation = LegendLocation.Right;
        }
    }
}
