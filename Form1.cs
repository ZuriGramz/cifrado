namespace CIFRADO
{
    public partial class Form1 : Form
    {
        public List<string> abecedario;
        public List<string> caracteres;
        public Form1()
        {
            InitializeComponent();

            abecedario = ["A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "Ñ", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z", "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m", "n", "ñ", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z"];
            caracteres = ["!", "0", "#", "$", "$", "%", "%", "&", "/", "(", ")", "=", "?", "¡", "|", "°", "´", "+", "{", "-", "*", "¨", "}", "]", "¿", "😀", "<", "🚀", ">", "@", ":", "💡", "é", "ä", "ƒ", "½", "©", "4", "🎉", "🍕", "~", "_", ";", "💻", "^", "¬", "«", "✨", "»", "Ø", "🔥 ", "­­9", "↓", "😂"];
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCifrar_Click(object sender, EventArgs e)
        {
            //txtValor.Text.Length; 
            lblCifrado.Text = "";
            int encontre = -1;
            string resultado="";

            for (int i = 0; i < txtValor.Text.Length; i++)
            {
                //lblCifrado.Text += "----" + txtValor.Text[i];


                for (int c =0; c<abecedario.Count; c++)
                {
                    // i tiene el caracter que ingresamos
                    //c tiene la posicion del arreglo 

                    string variable = "" + txtValor.Text[i];

                    if ( variable == abecedario[c])
                    {
                        encontre = c;
                        resultado += caracteres[encontre];
                    }

                }
            }

            lblCifrado.Text = resultado;          
        }


        
    }
}
