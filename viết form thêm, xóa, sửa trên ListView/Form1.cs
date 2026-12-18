using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace viết_form_thêm__xóa__sửa_trên_ListView
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void ClearInputs()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtLop.Clear();
            txtMaSV.Focus();
        }

        private bool IsInputEmpty()
        {
            return string.IsNullOrWhiteSpace(txtMaSV.Text) ||
                   string.IsNullOrWhiteSpace(txtHoTen.Text) ||
                   string.IsNullOrWhiteSpace(txtLop.Text);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (IsInputEmpty())
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ListViewItem item = new ListViewItem(txtMaSV.Text.Trim());
            item.SubItems.Add(txtHoTen.Text.Trim());
            item.SubItems.Add(txtLop.Text.Trim());

            lsvSinhVien.Items.Add(item);
            ClearInputs();
        }

        private void lsvSinhVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvSinhVien.SelectedItems.Count == 0) return;

            ListViewItem selectedItem = lsvSinhVien.SelectedItems[0];
            txtMaSV.Text = selectedItem.SubItems[0].Text;
            txtHoTen.Text = selectedItem.SubItems[1].Text;
            txtLop.Text = selectedItem.SubItems[2].Text;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (lsvSinhVien.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một dòng để sửa!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (IsInputEmpty())
            {
                MessageBox.Show("Vui lòng không để trống thông tin khi sửa!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ListViewItem selectedItem = lsvSinhVien.SelectedItems[0];
            selectedItem.SubItems[0].Text = txtMaSV.Text.Trim();
            selectedItem.SubItems[1].Text = txtHoTen.Text.Trim();
            selectedItem.SubItems[2].Text = txtLop.Text.Trim();

            MessageBox.Show("Cập nhật thành công!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

            lsvSinhVien.SelectedItems.Clear();
            ClearInputs();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (lsvSinhVien.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa dòng này?",
                                                  "Xác nhận xóa",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                lsvSinhVien.Items.Remove(lsvSinhVien.SelectedItems[0]);
                ClearInputs();
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            lsvSinhVien.SelectedItems.Clear();
            ClearInputs();
        }
    }
}