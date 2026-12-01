using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace PrinterPDF
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Imprimante.SelectedIndex = 0;
            Imprimante.RightToLeft = RightToLeft.Yes;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folder = new FolderBrowserDialog())
            {

                if (Imprimante.Text != "")
                {
                    string sumatraPdfPath = @System.Windows.Forms.Application.StartupPath + "\\sumatra\\SumatraPDF-3.4.6-32.exe"; // <-- Chemin vers SumatraPDF.exe
                    if (folder.ShowDialog() == DialogResult.OK)

                    {

                        string[] PDF = Directory.GetFiles(folder.SelectedPath, "*.pdf"); // trouve tous les fichiers PDF de folder
                                                                                         // Ton tableau de chaînes
 
                        // Compter le nombre d'éléments
                        int nombreDElements = PDF.Length;

                        // Afficher dans un Label
                        enattente.Text = "Nombre de PDF à imprimer : " + nombreDElements.ToString();
                        int nombre = 1;
                        foreach (string f in PDF)
                        {
                            string arguments = $"-print-to \"{Imprimante.Text}\" -print-settings \"1\" \"{f}\"";
                            enattente.Text = "Nombre de PDF lancés en impression : " + nombre + " sur " + nombreDElements.ToString();


                            ProcessStartInfo startInfo = new ProcessStartInfo
                            {
                                FileName = sumatraPdfPath,
                                Arguments = arguments,
                                UseShellExecute = false,
                                CreateNoWindow = true,
                                WindowStyle = ProcessWindowStyle.Hidden
                            };

                            using (Process process = new Process())
                            {
                                process.StartInfo = startInfo;
                                process.Start();
                                process.WaitForExit();
                            }
                            nombre = nombre + 1;

                        }
                    }
                    
                }

                if (Imprimante.Text == "")
                {
                    string message = "Remplis la case imprimante avant.";
                    string title = "Erreur / Oubli";
                    MessageBox.Show(message, title);

                }

            }


        }
    }
}
