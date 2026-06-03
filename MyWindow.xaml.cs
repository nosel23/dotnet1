using KTHP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace KTHP
{
    /// <summary>
    /// Interaction logic for MyWindow.xaml
    /// </summary>
    public partial class MyWindow : Window
    {
        public MyWindow()
        {
            InitializeComponent();
        }

        QlbenhNhanContext db = new QlbenhNhanContext();

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            dgvHienThi.ItemsSource = (from bn in db.BenhNhans
                                      join kk in db.KhoaKhams
                                      on bn.Makhoa equals kk.Makhoa
                                      group bn by new { kk.Makhoa, kk.Tenkhoa } into g
                                      select new
                                      {
                                          Makhoa = g.Key.Makhoa,
                                          Tenkhoa = g.Key.Tenkhoa,
                                          TongVienphi = g.Sum(bn => bn.SongayNv * 60000)
                                      }).ToList();
        }
    }
}
