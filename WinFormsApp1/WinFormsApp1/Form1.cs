using static WinFormsApp1.Form1;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public struct Persona
        {
            public string Nombre;
            public int Edad;

        }
        Persona[] personas = new Persona[5];
        int indice = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (txtEdad.Text != "" || txtNombre.Text != "")
            {
                MessageBox.Show(indice.ToString());
                if (indice <= personas.Length - 1)
                {
                    personas[indice].Nombre = txtNombre.Text;
                    personas[indice].Edad = int.Parse(txtEdad.Text);
                    lstPersonas.Items.Add($"{indice + 1}.||Nombre:{personas[indice].Nombre}||Edad:{personas[indice].Edad}");
                    indice++;
                }
                else MessageBox.Show("Arreglo lleno");

            }
            else
            {
                MessageBox.Show("Completar campos");
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            int indiceLstBox = lstPersonas.SelectedIndex;
            personas[indiceLstBox].Nombre = txtNombre.Text;
            personas[indiceLstBox].Edad = int.Parse(txtEdad.Text);
            lstPersonas.Items[indiceLstBox] = $"{indiceLstBox + 1}.||Nombre:{personas[indiceLstBox].Nombre}||Edad:{personas[indiceLstBox].Edad}";
        }
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int indiceLstBox = lstPersonas.SelectedIndex;
            for (int i = indiceLstBox; i < indice - 1; i++)
            {
                MessageBox.Show(i.ToString());
                personas[i] = personas[i + 1];
                lstPersonas.Items[i] = $"{i + 1}.||Nombre:{personas[i + 1].Nombre}||Edad:{personas[i + 1].Edad}";
            }
            lstPersonas.Items.RemoveAt(indice - 1);
            indice--;

        }
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            bool encontrado = false;
            for (int i = 0; i < lstPersonas.Items.Count; i++)
            {
                if (txtNombre.Text == personas[i].Nombre)
                {
                    lstPersonas.SelectedIndex = i;
                    encontrado = true;
                    break;
                }
            }
            if (encontrado == false) MessageBox.Show("Persona no encontrada");
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            File.WriteAllText("Lista.txt", "");
            StreamWriter sw = new StreamWriter("Lista.txt", true);
            for (int i = 0; i < lstPersonas.Items.Count; i++)
            {
                sw.WriteLine(lstPersonas.Items[i].ToString());
            }
            sw.Close();
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            lstPersonas.Items.Clear();
            int i = 0;
            string texto;
            StreamReader sr = new StreamReader("Lista.txt", true);
            while ((texto = sr.ReadLine()) != null)
            {
                lstPersonas.Items.Add(texto);
            }
            sr.Close();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }


        private void lstPersonas_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtEdad.Clear();
            txtNombre.Clear();
            lstPersonas.Items.Clear();
        }

    }
}
