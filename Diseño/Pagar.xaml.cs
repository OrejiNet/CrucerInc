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
using System.Windows.Navigation;
using System.Windows.Shapes;
using MahApps.Metro.Controls;
using MahApps.Metro.Controls.Dialogs;
using System.Net;
using System.Net.Mail;
using Negocio;
using System.Text.RegularExpressions;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;



namespace Diseño
{
    /// <summary>
    /// Lógica de interacción para Pagar.xaml
    /// </summary>
    

    public partial class Pagar : MetroWindow
    {

        //char[] delimitador_cc = { ',' };
        //char[] delimitador_adjunto = { '|'};

        

        public Pagar()
        {
            InitializeComponent();
            cargarcombos();
        }

      

    private void cargarcombos()
        {


            CMBONACIONALIDAD.ItemsSource = Enum.GetValues(typeof(Pasaje.ComboNacionalidad));
        }


        private Boolean ValidarEmail(String email)
        {
            String expresion;
            expresion = "\\w+([-+.']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*";
            if (Regex.IsMatch(email, expresion))
            {
                if (Regex.Replace(email, expresion, String.Empty).Length == 0)
                {
                    return true;


                }
                else
                {
                    return false;
                    
                }
            }
            else
            {
                return false;
            }
        }

        private  async void TXTCORREOCLIENTE_LostFocus(object sender, RoutedEventArgs e)  
        {
            
            if (ValidarEmail(TXTCORREOCLIENTE.Text)== false )
            {
                

           
                
                    await this.ShowMessageAsync("Informacion", "Ingrese un Correo valido", MessageDialogStyle.Affirmative);


                    TXTCORREOCLIENTE.SelectAll();
                    TXTCORREOCLIENTE.Clear();
                
                
                
            }
        }


     



        #region Enviar correo
        public void  Enviarcorreo()
        {
            MailMessage mail = new MailMessage();

            /// </summary>
            
      

            mail.From = new MailAddress("silverhaloo@gmail.com", "Cristopher Angulo", System.Text.Encoding.UTF8);// coloca el correo origen
            mail.To.Add(TXTCORREOCLIENTE.Text);//coloca el o los correos destino
            mail.Subject = "Envio de boleta" ;
            mail.SubjectEncoding = System.Text.Encoding.UTF8;
            mail.Body = "Usted a confirmado el pago de los pasajes, debe cancelar el pago en servipag" +
                "";
            mail.BodyEncoding = System.Text.Encoding.UTF8;
            mail.IsBodyHtml = false;
            mail.DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure;

            Document doc = new Document(iTextSharp.text.PageSize.A1, 10, 10, 42, 35);
            PdfWriter WRI = PdfWriter.GetInstance(doc, new FileStream("Test.pdf", FileMode.Create));
            doc.Open();

            var titleFont = FontFactory.GetFont("Arial", 38, Font.BOLD);
            var subTitleFont = FontFactory.GetFont("Arial", 34, Font.BOLD);
            var boldTableFont = FontFactory.GetFont("Arial", 32, Font.BOLD);
            var endingMessageFont = FontFactory.GetFont("Arial", 30, Font.ITALIC);
            var bodyFont = FontFactory.GetFont("Arial", 32, Font.NORMAL);

            //iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance("C: /Users/cetecom/Desktop/descarga.jpg");
            //imagen.BorderWidth = 0;
            //imagen.Alignment = Element.ALIGN_RIGHT;
            //float percentage = 0.0f;
            //percentage = 150 / imagen.Width;
            //imagen.ScalePercent(percentage * 100)
           

            //var logo = iTextSharp.text.Image.GetInstance(Server.MapPath("C:\Users\cetecom\Desktop\Nueva carpeta\descarga.jpg"));
            //logo.SetAbsolutePosition(440, 800);
            //doc.Add(logo);

            iTextSharp.text.Paragraph paragraph = new iTextSharp.text.Paragraph("Bienvenido a CrucerINC",titleFont);
           

            var orderInfoTable = new PdfPTable(2);
            orderInfoTable.HorizontalAlignment = 0;
            orderInfoTable.SpacingBefore = 10;
            orderInfoTable.SpacingAfter = 10;
            orderInfoTable.DefaultCell.Border = 0;
            orderInfoTable.SetWidths(new int[] { 1, 4 });

            orderInfoTable.AddCell(new Phrase("Rut Cliente:", boldTableFont));
            orderInfoTable.AddCell(TXTRUTCLIENTE.Text);

            orderInfoTable.AddCell(new Phrase("Nombre Cliente:", boldTableFont));
            orderInfoTable.AddCell(TXTNOMBRECLIENTE.Text + " " + TXTAPELLIDOCLIENTE.Text);

            orderInfoTable.AddCell(new Phrase("Rut Pasajero:", boldTableFont));
            orderInfoTable.AddCell(TXTRUTDESTINATARIO.Text);


            orderInfoTable.AddCell(new Phrase("Nombre Pasajero:", boldTableFont));
            orderInfoTable.AddCell(TXTNOMBREDESTINATARIO.Text + " " + TXTAPELLIDODESTINATARIO.Text);






            doc.Add(orderInfoTable);


            doc.Add(paragraph);
            doc.Close();

            string archivo = "Test.pdf";// El archivo adjunto donde tiene la boleta
            if (System.IO.File.Exists(@archivo))
                mail.Attachments.Add(new Attachment(@archivo));

            SmtpClient smtp = new SmtpClient()
            {
                Host = "smtp.gmail.com",
                Port = 587,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential("silverhaloo@gmail.com", "pokemon84"),
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network

            };
            
            try
            {
                smtp.Send(mail);
                MessageBox.Show("Email enviado...");
            }
            catch (SmtpException error)
            {
                MessageBox.Show(error.Message);

            }
        }




     

        #endregion

        #region Botones
        private async void Tile_Salir(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            if (await this.ShowMessageAsync("Advertencia!", "¿Esta seguro de salir?", MessageDialogStyle.AffirmativeAndNegative) == MessageDialogResult.Affirmative)
            {
                
                this.Close();
                
            }

            else
            {
            

            }


        }

        private async void Tile_Pagar(object sender, RoutedEventArgs e)


        {
            if (await this.ShowMessageAsync("Advertencia!", "¿Esta seguro de Pagar Pasaje?", MessageDialogStyle.AffirmativeAndNegative) == MessageDialogResult.Affirmative)
            {




                await this.ShowMessageAsync("Información!", "Pasaje Pagado Satisfactoriamente");
                Enviarcorreo();
                this.Close();
            }

            else
            {
                await this.ShowMessageAsync("Información!", "Ha cancelado el pago");
            }
            

        }

#endregion 


        private void CMBONACIONALIDAD_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }


     
        

      
    }

}
