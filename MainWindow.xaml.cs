using KTHP.Models;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KTHP
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        QlbenhNhanContext db = new QlbenhNhanContext();
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadDgv();
            cboKhoa.ItemsSource = db.KhoaKhams.ToList();
            cboKhoa.DisplayMemberPath = "Tenkhoa";
            cboKhoa.SelectedValuePath = "Makhoa";
            cboKhoa.SelectedIndex = 0;
        }

        private void LoadDgv()
        {
            dgvHienThi.ItemsSource = (from bn in db.BenhNhans
                                      where bn.SongayNv <= 20
                                      orderby bn.SongayNv descending
                                      select new
                                      {
                                          bn.Mabn,
                                          bn.Hoten,
                                          bn.Makhoa,
                                          bn.Diachi,
                                          bn.SongayNv,
                                          Vienphi = bn.SongayNv * 60000
                                      }).ToList();
        }

        private void btnThem_Click(object sender, RoutedEventArgs e)
        {
            if (isCheck())
            {
                BenhNhan benhNhan = new BenhNhan();
                benhNhan.Mabn = txtMaBN.Text.Trim();
                benhNhan.Hoten = txtHoTen.Text.Trim();
                benhNhan.Diachi = txtDiaChi.Text.Trim();
                benhNhan.SongayNv = int.Parse(txtSoNgay.Text.Trim());
                benhNhan.Makhoa = cboKhoa.SelectedValue.ToString();

                db.BenhNhans.Add(benhNhan);
                db.SaveChanges();

                LoadDgv();
            }
        }
        private bool isCheck()
        {
            if (!int.TryParse(txtSoNgay.Text.Trim(), out int soNgayNamVien) || soNgayNamVien <= 0)
            {
                MessageBox.Show("vui long nhap dung", "thong bao loi", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            return true;
        }

        private void btnSua_Click(object sender, RoutedEventArgs e)
        {
            if (isCheck())
            {
                dynamic benhNhan123 = dgvHienThi.SelectedItem;
                string maBN;
                if (benhNhan123 != null)
                {
                    maBN = benhNhan123.Mabn;
                }
                else
                    return;
                var benhNhan = db.BenhNhans.FirstOrDefault(db => db.Mabn == maBN);
                if(benhNhan != null)
                {
                    benhNhan.Hoten = txtHoTen.Text.Trim();
                    benhNhan.Diachi = txtDiaChi.Text.Trim();
                    benhNhan.SongayNv = int.Parse(txtSoNgay.Text.Trim());
                    benhNhan.Makhoa = cboKhoa.SelectedValue.ToString();

                    db.SaveChanges();
                    LoadDgv();
                }

            }
        }

        private void btnXoa_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("ban co chac muon xoa", "thong bao", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if(result == MessageBoxResult.Yes)
            {
                dynamic benhNhan123 = dgvHienThi.SelectedItem;
                string maBN;
                if (benhNhan123 != null)
                {
                    maBN = benhNhan123.Mabn;
                }
                else
                    return;
                var benhNhan = db.BenhNhans.FirstOrDefault(db => db.Mabn == maBN);
                db.BenhNhans.Remove(benhNhan);

                db.SaveChanges();
                LoadDgv();
            }
        }

        private void btnThongKe_Click(object sender, RoutedEventArgs e)
        {
            new MyWindow().Show();
        }
    }
}