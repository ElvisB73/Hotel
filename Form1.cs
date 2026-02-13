using System;
using System.Windows.Forms;
using System.Drawing;
using CapaNegocio;
using CapaDatos;

namespace CapaPresentacion
{
    public partial class FormPrincipal : Form
    {
        private ReservaBL reservaBL;

        public FormPrincipal()
        {
            InitializeComponent();
            reservaBL = new ReservaBL();
            ConfigurarEstilos();
        }

        private void ConfigurarEstilos()
        {
            // Configuración general del formulario
            this.BackColor = Color.FromArgb(240, 248, 255);

            // Estilo del DataGridView
            dgvReservas.BackgroundColor = Color.White;
            dgvReservas.BorderStyle = BorderStyle.None;
            dgvReservas.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvReservas.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            dgvReservas.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvReservas.RowHeadersVisible = false;
            dgvReservas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservas.EnableHeadersVisualStyles = false;
            dgvReservas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 128, 185);
            dgvReservas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvReservas.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvReservas.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgvReservas.RowTemplate.Height = 35;
            dgvReservas.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 250, 255);
        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            CargarReservas();
            LimpiarCampos();
        }

        private void CargarReservas()
        {
            try
            {
                dgvReservas.DataSource = null;
                dgvReservas.DataSource = reservaBL.ObtenerTodasReservas();

                // Configurar columnas
                if (dgvReservas.Columns.Count > 0)
                {
                    dgvReservas.Columns["ID"].Width = 50;
                    dgvReservas.Columns["NumHabitacion"].HeaderText = "Habitación";
                    dgvReservas.Columns["NumHabitacion"].Width = 100;
                    dgvReservas.Columns["Cliente"].Width = 200;
                    dgvReservas.Columns["Telefono"].HeaderText = "Teléfono";
                    dgvReservas.Columns["Telefono"].Width = 120;
                    dgvReservas.Columns["CheckIn"].HeaderText = "Check-In";
                    dgvReservas.Columns["CheckIn"].Width = 120;
                    dgvReservas.Columns["CheckOut"].HeaderText = "Check-Out";
                    dgvReservas.Columns["CheckOut"].Width = 120;
                    dgvReservas.Columns["Estado"].Width = 80;
                }

                lblTotal.Text = "Total de reservas: " + dgvReservas.Rows.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar reservas: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarCampos()) return;

                int numHabitacion = Convert.ToInt32(txtHabitacion.Text);
                string cliente = txtCliente.Text;
                int telefono = Convert.ToInt32(txtTelefono.Text);
                DateTime checkIn = dtpCheckIn.Value.Date;
                DateTime checkOut = dtpCheckOut.Value.Date;

                string mensaje;
                bool resultado = reservaBL.CrearReserva(numHabitacion, cliente, telefono,
                    checkIn, checkOut, out mensaje);

                if (resultado)
                {
                    MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarReservas();
                    LimpiarCampos();
                }
                else
                {
                    MessageBox.Show(mensaje, "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvReservas.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione una reserva para modificar", "Advertencia",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int idReserva = Convert.ToInt32(dgvReservas.SelectedRows[0].Cells["ID"].Value);
                DateTime nuevoCheckIn = dtpCheckIn.Value.Date;
                DateTime nuevoCheckOut = dtpCheckOut.Value.Date;

                string mensaje;
                bool resultado = reservaBL.ModificarFechasReserva(idReserva, nuevoCheckIn,
                    nuevoCheckOut, out mensaje);

                if (resultado)
                {
                    MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarReservas();
                    LimpiarCampos();
                }
                else
                {
                    MessageBox.Show(mensaje, "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvReservas.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione una reserva para cancelar", "Advertencia",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int idReserva = Convert.ToInt32(dgvReservas.SelectedRows[0].Cells["ID"].Value);

                DialogResult confirmacion = MessageBox.Show(
                    "¿Está seguro de cancelar esta reserva?",
                    "Confirmar Cancelación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmacion == DialogResult.Yes)
                {
                    string mensaje;
                    bool resultado = reservaBL.CancelarReserva(idReserva, out mensaje);

                    if (resultado)
                    {
                        MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarReservas();
                        LimpiarCampos();
                    }
                    else
                    {
                        MessageBox.Show(mensaje, "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtBuscar.Text))
                {
                    CargarReservas();
                    return;
                }

                dgvReservas.DataSource = null;
                dgvReservas.DataSource = reservaBL.BuscarReservasPorCliente(txtBuscar.Text);
                lblTotal.Text = "Resultados encontrados: " + dgvReservas.Rows.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActivas_Click(object sender, EventArgs e)
        {
            try
            {
                dgvReservas.DataSource = null;
                dgvReservas.DataSource = reservaBL.ListarReservasActivas();
                lblTotal.Text = "Reservas activas: " + dgvReservas.Rows.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTodas_Click(object sender, EventArgs e)
        {
            CargarReservas();
        }

        private void btnDisponibilidad_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime checkIn = dtpCheckIn.Value.Date;
                DateTime checkOut = dtpCheckOut.Value.Date;

                var habitaciones = reservaBL.ObtenerHabitacionesDisponibles(checkIn, checkOut);

                MessageBox.Show(
                    "Habitaciones disponibles: " + habitaciones.Count + "\n\n" +
                    string.Join(", ", habitaciones),
                    "Disponibilidad",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void dgvReservas_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvReservas.SelectedRows.Count > 0)
            {
                try
                {
                    DataGridViewRow row = dgvReservas.SelectedRows[0];
                    txtHabitacion.Text = row.Cells["NumHabitacion"].Value.ToString();
                    txtCliente.Text = row.Cells["Cliente"].Value.ToString();
                    txtTelefono.Text = row.Cells["Telefono"].Value.ToString();
                    dtpCheckIn.Value = Convert.ToDateTime(row.Cells["CheckIn"].Value);
                    dtpCheckOut.Value = Convert.ToDateTime(row.Cells["CheckOut"].Value);
                }
                catch { }
            }
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtHabitacion.Text))
            {
                MessageBox.Show("Ingrese el número de habitación", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHabitacion.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCliente.Text))
            {
                MessageBox.Show("Ingrese el nombre del cliente", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCliente.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Ingrese el teléfono", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus();
                return false;
            }

            return true;
        }

        private void LimpiarCampos()
        {
            txtHabitacion.Clear();
            txtCliente.Clear();
            txtTelefono.Clear();
            txtBuscar.Clear();
            dtpCheckIn.Value = DateTime.Now;
            dtpCheckOut.Value = DateTime.Now.AddDays(1);
            txtHabitacion.Focus();
        }
    }
}
