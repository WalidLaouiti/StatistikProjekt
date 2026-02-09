using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;



namespace StatistikProjekt
{
    public partial class Form1 : Form
    {
        SQLiteConnection m_dbConnection;
        public int current_sura;
        String sql, sql_search, sql_search_p1, sql_search_p2;
        SQLiteCommand command_search, command_chpt, command_changed, command_search_p1, command_search_p2;
        SQLiteDataReader reader_search, reader_search_p1, reader_search_p2, reader_chpt, reader_changed;
        int aya;
        string rasm = "quran_rasm_imlai_all";
        //string aya_line = "";
        string aya_line = "\r\n";

        string aya_txt = "";
        //string Selection = "";

        public Form1()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(new System.Globalization.CultureInfo("ar-TN"));
            //DataGridViewCellStyle styleColumn = dataGridView1.ColumnHeadersDefaultCellStyle;
            //DataGridViewCellStyle styleRow = dataGridView1.RowHeadersDefaultCellStyle;
            //styleColumn.Font = new Font("Tahoma", 12F, FontStyle.Bold);
            //styleRow.Font = new Font("Tahoma", 12F, FontStyle.Regular);

            string path = Application.StartupPath;
            

            //string htmlfile = Properties.Resources.googlemap + "?a=2";
            //webBrowser1.DocumentText = htmlfile;


            //splitContainer2.SplitterDistance = 670;
            splitContainer2.Panel2Collapsed = true;
            //richTextBox1.SelectionColor = Color.Coral;

            string screenWidth = Screen.PrimaryScreen.Bounds.Width.ToString();
            if (screenWidth == "1024")
            {
                splitContainer1.Width = 800;
            }
            //else
            //{
            //    splitContainer1.Width = 600;
            //}

            //m_dbConnection = new SQLiteConnection("Data Source=C:\\db\\quran_db.sqlite;Version=3;");
            m_dbConnection = new SQLiteConnection("Data Source=quran_db.sqlite;Version=3;");
            m_dbConnection.Open();

            //sql = "select * from quran_text where sura = 2";
            string sql_chpt = "select * from quran_chapters_ar ";

            //command = new SQLiteCommand(sql, m_dbConnection);
            command_chpt = new SQLiteCommand(sql_chpt, m_dbConnection);

            //reader = command.ExecuteReader();
            reader_chpt = command_chpt.ExecuteReader();

            while (reader_chpt.Read())
            {
                comboBox1.Items.Add(" " + reader_chpt["number"] + "" + reader_chpt["title"]);
            }
            
            comboBox1.SelectedIndex = 0;
            current_sura = comboBox1.SelectedIndex + 1;
            int NbrWords, NbrLettres, SummeWordsLettres, DiffWordsLettres;

            //string textbrut = richTextBox1.Text;
            //var listSpacePos = new List<int>() { };

            //foreach (Match m in Regex.Matches(textbrut, " "))
            //{
            //    listSpacePos.Add(m.Index);
            //}
                 
            string lettres_sura = richTextBox1.Text.Replace(" ", "");

            lettres_sura = Regex.Replace(lettres_sura, "[\r\n0-9\uFD3F\uFD3E()ًٌٍَُِّْٰ]+", "", RegexOptions.Compiled);
            NbrWords = lettres_sura.Count();
            NbrLettres = (richTextBox1.Text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Count());
            label11.Text = NbrWords.ToString();
            label4.Text = NbrLettres.ToString();
            SummeWordsLettres = NbrWords + NbrLettres;
            //DiffWordsLettres = NbrWords - NbrLettres;
            label18.Text = SummeWordsLettres.ToString();
            //label22.Text = DiffWordsLettres.ToString();
            
            //splitContainer1.SplitterDistance = 1070;
            splitContainer1.SplitterDistance = (int)(splitContainer1.ClientSize.Width * 0.80);
            richTextBox1.AllowDrop = true;
           
        }




        private void richTextBox1_TextChanged(object sender, MouseEventArgs e)
        {
            selection_count();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex >= 1)
                comboBox1.SelectedIndex--;
            else comboBox1.SelectedIndex = 112;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex < 112)
                comboBox1.SelectedIndex++;
            else comboBox1.SelectedIndex = 0;
        }

        public void hightlighten()
        {
            int index = 0;
            string temp = richTextBox1.Text;
            int word1_count = 0;
            int word2_count = 0;
            Random rnd = new Random();
            int lastindex = richTextBox1.Text.LastIndexOf(textBox2.Text);
            Color randomColor = Color.FromArgb(rnd.Next(256), rnd.Next(256), rnd.Next(256));
            Color SelectionColorNew = Color.FromArgb(204,255,51);
            //richTextBox1.Text = "";
            //richTextBox1.Text = temp;

            if (textBox2.Text.Length > 0)
            {
                while (index < lastindex)
                {
                    richTextBox1.Find(textBox2.Text, index, richTextBox1.TextLength, RichTextBoxFinds.None);
                    if ((richTextBox1.Find(textBox2.Text, index, richTextBox1.TextLength, RichTextBoxFinds.None)) > 0)
                    {
                        word1_count++;
                    }

                    richTextBox1.SelectionBackColor = SelectionColorNew;
                    index = richTextBox1.Text.IndexOf(textBox2.Text, index) + 1;                  
                }
                label14.Text = word1_count.ToString();
            }


            if (textBox3.Text.Length > 0)
            {
                //int occurrence2 = 0;
                index = 0;
                while (index < richTextBox1.Text.LastIndexOf(textBox3.Text))
                {
                    richTextBox1.Find(textBox3.Text, index, richTextBox1.TextLength, RichTextBoxFinds.None);
                    if ((richTextBox1.Find(textBox3.Text, index, richTextBox1.TextLength, RichTextBoxFinds.None)) > 0)
                    {
                        word2_count++;
                    }
                    richTextBox1.SelectionBackColor = Color.Khaki;
                    index = richTextBox1.Text.IndexOf(textBox3.Text, index) + 1;
                }
                label15.Text = word2_count.ToString();
            }
            richTextBox1.SelectionLength = 0;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked == false)

            {
                radioButton1.Checked = true;
            }

            if (radioButton5.Checked == true)
            {
                SearchKoran();
            }

            if (radioButton6.Checked == true)
            {
                hightlighten();
            }
        }

        public void SearchKoran()
        {
            string word1 = textBox2.Text.ToString();
            string word2 = textBox3.Text.ToString();
            //splitContainer2.Panel2Collapsed = false;
            //dataGridView1.Rows.Clear();
            dataGridView3.Rows.Clear();


            if ((word1 == "") && (word2 == ""))
            {

                MessageBox.Show("Bitte schreiben Sie das Wort zu suchen");
                //word1 = Selection;
                return;
            }

            if ((word1 != "") && (word2 == ""))
            {
                sql_search = "select * from quran_rasm_imlai_all where text LIKE '%" + word1 + "%'";
            }

            if ((word2 != "") && (word1 == ""))
            {
                sql_search = "select * from quran_rasm_imlai_all where text LIKE '%" + word2 + "%'";
            }
            if ((word2 != "") && (word1 != ""))
            {
                //sql_search = "select * from quran_rasm_imlai_all where aya = 1";
                sql_search = "select * from quran_rasm_imlai_all where text LIKE '%" + word1 + "%' or text LIKE '%" + word2 + "%'";
            }
            //command = new SQLiteCommand(sql, m_dbConnection);

            command_search = new SQLiteCommand(sql_search, m_dbConnection);

            //reader = command.ExecuteReader();
            reader_search = command_search.ExecuteReader();
            int i = 0;
            while (reader_search.Read())
            {
                ////comboBox1.Items.Add(reader_chpt["number"] + " " + reader_chpt["title"]);
                //dataGridView1.Rows.Add(reader_search["text"].ToString(), reader_search["sura"].ToString(), reader_search["aya"].ToString());
                dataGridView3.Rows.Add(reader_search["text"].ToString(), reader_search["sura"].ToString(), reader_search["aya"].ToString());

                ////comboBox1.Items[int.Parse(reader_search["sura"].ToString())-1].ToString()
                //DataGridViewRowHeaderCell cell = dataGridView1.Rows[i].HeaderCell;
                DataGridViewRowHeaderCell cell3 = dataGridView3.Rows[i].HeaderCell;

                //cell.Value = (i + 1).ToString();
                cell3.Value = (i + 1).ToString();

                //dataGridView1.Rows[i].HeaderCell = cell;
                dataGridView3.Rows[i].HeaderCell = cell3;
                i++;
            }


        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            current_sura = Convert.ToInt16(dataGridView1.SelectedCells[1].Value);
            comboBox1.SelectedIndex = current_sura - 1;
            richTextBox1.Focus();
            hightlighten();
        }

        private void splitContainer2_Panel1_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void comboBox1_SelectedValueChanged(object sender, EventArgs e)
        {
            int NbrWords, NbrLettres, SummeWordsLettres, DiffWordsLettres;
            string tmp = "";
            string tmp2 = "";
            current_sura = comboBox1.SelectedIndex + 1;
            comboBox1.SelectionLength = 0;

            //textBox1.Clear();
            richTextBox1.Clear();

            if (current_sura == 114)
            {
                sql = "select * from " + "quran_rasm_imlai_all" + " where sura >0" ;
                //progressBar1.Maximum = 6236;
            }
            else
            {
                sql = "select * from " + rasm + " where sura =" + this.current_sura.ToString();
            }
            command_changed = new SQLiteCommand(sql, m_dbConnection);
            reader_changed = command_changed.ExecuteReader();
            aya = 1;

            //progressBar1.Value = 0;
            //progressBar1.Refresh();
            


            while (reader_changed.Read())
            {
                aya_txt = reader_changed["text"] + "\uFD3F" + aya + "\uFD3E " + aya_line;
                string ayaReal = reader_changed["aya"].ToString();
                //if (ayaReal == "1")
                //   {
                //    tmp += "ـ<hr>" + aya_txt;
                //}
                //else
                tmp += aya_txt;

                aya++;

                //progressBar1.Value++;
                //progressBar1.Refresh();

            }

            if (aya_line == "\r\n")
            {
                tmp = tmp.Substring(0, tmp.Length - 2);
            }
            

            richTextBox1.Text = tmp;
            //Form1.ActiveForm.Text = comboBox1.Text;



            label2.Text = (aya - 1).ToString(); // number of ayat of the sura
                                                //comboBox1.Select(0, 0);
            string lettres_sura = richTextBox1.Text.Replace(" ", "");
            lettres_sura = Regex.Replace(lettres_sura, "[\r\n0-9\uFD3F\uFD3E()ًٌٍَُِّْٰ]+", "", RegexOptions.Compiled);

            NbrLettres = lettres_sura.Count();
            NbrWords = (richTextBox1.Text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Count());
            label11.Text = NbrLettres.ToString();
            label4.Text = NbrWords.ToString();
            SummeWordsLettres = NbrWords + NbrLettres;
            DiffWordsLettres = NbrLettres - NbrWords;
            label18.Text = SummeWordsLettres.ToString();
            //label22.Text = DiffWordsLettres.ToString();
            groupBox5.Text = comboBox1.Text;
            label30.Text = comboBox1.Text;

            //textBox2.Focus();
            if (NbrWords % 2 != 0)
            {
                label29.Text = ((NbrWords / 2) + 1).ToString();
                //textBox1.Text = ((NbrWords / 2) + 1).ToString();
            }
            else
            {
                label29.Text = 0.ToString();
            }

            // Madania or Makia
            var list = new List<int>() { 2,3,4,5,8,9,13,22,24,33,47,48,49,55,57,58,59,60,61,62,63,64,65,66,76,98,99,110 };

            int suraNum = comboBox1.SelectedIndex;
            bool result = list.Contains(suraNum+1);
            if (result)
                label23.Text = "مدنية";
            else
                label23.Text = "مكية";
            if (richTextBox1.Text.Substring(0, 1) == " ")
            {
                //MessageBox.Show("1");
                richTextBox1.Text = richTextBox1.Text.Remove(0, 1);
            }
            //label28.Text = sum(label2.Text).ToString();
            //label29.Text = sum(label4.Text).ToString();
            //label30.Text = sum(label11.Text).ToString();
            //label31.Text = sum(label18.Text).ToString();
            //label32.Text = sum(label22.Text).ToString();
        }

        private void selection_count()
        {
            
            int nbr_ayat, nbr_lettres, nbr_words, summe_words_lettres, sub_words_lettres, count_aya;
            long nbr_words_long;
            string lettres = richTextBox1.SelectedText.Replace(" ", "");
            string lettres_with_accolade= lettres;
             
            //nbr_ayat = lettres.TakeWhile(c => Char.IsDigit(c)).Count();
            lettres = Regex.Replace(lettres, "[\r\n0-9\uFD3F\uFD3E()ًٌٍَُِّْٰ]+", "", RegexOptions.Compiled);
            lettres_with_accolade = Regex.Replace(lettres_with_accolade, "[\r\n0-9\uFD3F]+", "", RegexOptions.Compiled);

            nbr_lettres = lettres.Count();
            nbr_words = richTextBox1.SelectedText.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Count();
            count_aya = lettres_with_accolade.Count();

            count_aya = (count_aya - nbr_lettres)+1;
            label6.Text = nbr_lettres.ToString();
            label8.Text = nbr_words.ToString();
            label58.Text = nbr_words.ToString();
            //label21.Text = nbr_ayat.ToString();
            summe_words_lettres = nbr_words + nbr_lettres;
            sub_words_lettres = nbr_lettres - nbr_words;

            //label16.Text = summe_words_lettres.ToString();
            label16.Text = count_aya.ToString();

            //label21.Text = sub_words_lettres.ToString();
            //label21.Text = ((int)Math.Floor(nbr_words * 13.7111111111)).ToString();
            label21.Text = String.Format("{0:0.0}", (nbr_words * 13.7111111111));
            //label24.Text = String.Format("{0:0.00}", (nbr_lettres * 13.7111111111));
            //label26.Text = String.Format("{0:0.00}", (summe_words_lettres * 13.7111111111));
            nbr_words_long = nbr_words;
            long factor = nbr_words_long * 354367;
            //label33.Text = factor.ToString();



            label24.Text = String.Format("{0:0}", (nbr_words / 1.03) + 621.3);
            //label26.Text = (nbr_words + 13).ToString();
            //label27.Text = label24.Text = String.Format("{0:0.0}", (nbr_words / 1.03) + 621.3 + 13);
            //label24.Text = sum(nbr_words.ToString()).ToString();
            //label25.Text = sum(nbr_lettres.ToString()).ToString();
            //label26.Text = sum(summe_words_lettres.ToString()).ToString();
            //label27.Text = sum(sub_words_lettres.ToString()).ToString();
            Double moonDays = 354.3;
            label25.Text = string.Format("{0:0}", (nbr_lettres / moonDays));
        }
        private int sum(string tmp)
        {
            Int32 summe = 0;
            try
            {
                summe = tmp.Select(n => Int32.Parse(n.ToString())).Sum();
            }
            catch (FormatException)
            {
                //Console.WriteLine("{0}: Bad Format", value);
            }
            //if (summe > 9)
            //{
            //    string tmp2 = summe.ToString(); 
            //    try
            //    {
            //        summe = tmp2.Select(n => Int32.Parse(n.ToString())).Sum();
            //    }
            //    catch (FormatException)
            //    {
            //        //Console.WriteLine("{0}: Bad Format", value);
            //    }
            //    summe = tmp2.Select(n => Int32.Parse(n.ToString())).Sum();
            //} 
            return (summe);
        }

        private void Radio_RasmChanged(object sender, EventArgs e)
        {
            if (radioButton10.Checked)
            {
                rasm = "quran_rasm_imlai_all";
            }
            else
            {
                rasm = "quran_rasm_uthmani";
            }

            comboBox1_SelectedValueChanged(sender, e);

        }

        private void richTextBox1_TextChanged(object sender, KeyEventArgs e)
        {
            selection_count();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Radio_TextAlignement(object sender, EventArgs e)
        {

        }

        private void OnKeyDownHandler(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                e.Handled = true;
                button3_Click(sender, e);
            }

        }

        private void closing_search_esc (object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                splitContainer2.Panel2Collapsed = true;
            }
        }



        private void comboBox1_MouseLeave(object sender, EventArgs e)
        {
            comboBox1.SelectionLength = 0;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox1.SelectionLength = 0;
        }

        private void comboBox1_MouseLeave_1(object sender, EventArgs e)
        {
            comboBox1.SelectionLength = 0;

        }

        private void comboBox1_DragLeave(object sender, EventArgs e)
        {
            comboBox1.SelectionLength = 0;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string StringWords = richTextBox1.Text;
            StringWords = Regex.Replace(StringWords, "[\r\n0-9\uFD3F\uFD3E()ًٌٍَُِّْٰ]+", "", RegexOptions.Compiled);
            string[] sent = StringWords.Split(' ');
            var x =
                from k in sent
                    //orderby k
                where k != ""
                select k;

            dataGridView2.Rows.Clear();
            int i = 0;

            foreach (string s in x.Distinct()) 
            {                            
                    int count = new Regex(Regex.Escape(s)).Matches(StringWords).Count;
                    //dataGridView2.Rows.Add(s, count);
                    dataGridView2.Rows.Add(s, count, sum(count.ToString()));
                    DataGridViewRowHeaderCell cell = dataGridView2.Rows[i].HeaderCell;
                    cell.Value = (i + 1).ToString();
                    dataGridView2.Rows[i].HeaderCell = cell;
                i++;               
            }

            //Dictionary<int, string> dict = new Dictionary<int, string>()
            //                                {
            //                                    {1,"One"},
            //                                    {2, "Two"},
            //                                    {3,"Three"}
            //                                };
            //if (dict.ContainsKey(key)) { ... }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "") return; // si le champ de recherche est vide

            //ListSpaces contien tout les index des espaces
            var ListSpaces = new List<int>() { };
            foreach (Match m in Regex.Matches(richTextBox1.Text, " "))
            {
                ListSpaces.Add(m.Index);
            }
           
            int NbrWordsToSelect = int.Parse(textBox1.Text); ;

            richTextBox1.Focus();

           

            int SlctionStartPosition = richTextBox1.SelectionStart;
            int IndxInList_SlctionStartPosition = ListSpaces.IndexOf(SlctionStartPosition);
            if (IndxInList_SlctionStartPosition == -1)
            {
                SlctionStartPosition--;
                IndxInList_SlctionStartPosition = ListSpaces.IndexOf(SlctionStartPosition);
            }
            int indx_spc_cursr;
            int zeiger = 0;
            if (IndxInList_SlctionStartPosition == (-1))
            {
                indx_spc_cursr = ListSpaces.IndexOf(0);
                zeiger = 0;
            }
            else
            {
                indx_spc_cursr = ListSpaces.IndexOf(ListSpaces[IndxInList_SlctionStartPosition]);
                zeiger = ListSpaces[IndxInList_SlctionStartPosition];
            }
            
            int indx_spc_to = indx_spc_cursr + NbrWordsToSelect;
            int indx_slct_to = ListSpaces[indx_spc_to];
            int selcLength;

            //MessageBox.Show(
            //    index_cursor.ToString() + "\n" + 
            //    listSpacePos[i] + "\n" + 
            //    //listSpacePos.IndexOf(listSpacePos[i]) + "\n" +
            //    indx_spc_to + "\n" +
            //    indx_slct_to + "\n"
            //    );

            selcLength = indx_slct_to - zeiger;
            richTextBox1.SelectionStart = zeiger; 
            richTextBox1.SelectionLength = (selcLength);


            selection_count();
            richTextBox1.Focus();

        }

        private void button7_Click(object sender, EventArgs e)
        {
            splitContainer2.Panel2Collapsed = true;
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Copy();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void searchHeareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox2.Text = richTextBox1.SelectedText;
            tabControl1.SelectedIndex = 2;
            hightlighten();
        }

        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Text = richTextBox1.Text;
        }

        private void searchAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox3.Clear();
            textBox2.Text = richTextBox1.SelectedText;
            tabControl1.SelectedIndex = 2;
            SearchKoran();
        }

        //private void button8_Click(object sender, EventArgs e)
        //{
        //    webBrowser1.Refresh();
        //}

        private void textBox2_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(new System.Globalization.CultureInfo("ar-TN"));
        }

        private void textBox3_MouseClick(object sender, MouseEventArgs e)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(new System.Globalization.CultureInfo("ar-TN"));
        }

        private void ScreenShotOneLine(object sender, EventArgs e) // one line screenshot
        {
            Bitmap memoryImage;
            memoryImage = new Bitmap(1512, 132); // longueur et largeur image Aya a prendre
            Size s = new Size(memoryImage.Width, memoryImage.Height);

            // Create graphics 
            Graphics memoryGraphics = Graphics.FromImage(memoryImage);

            // Copy data from screen 
            memoryGraphics.CopyFromScreen(1, 905, 0, 0, s); // Ou commencer dans l axe Y et descendre

            //That's it! Save the image in the directory and this will work like charm. 
            string str = "";

            try
            {

                string filename = DateTime.Now.ToString("MMddyyyy_HHmmss"); // the name of file is a concatenation of date and time

                str = string.Format(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) +
                      @"\CoranStudies\" + filename + ".png");               
            }

            catch (Exception er)
            {
                Console.WriteLine("Sorry, there was an error: " + er.Message);
                Console.WriteLine();
            }

            // Save it! 
            memoryImage.Save(str);
            ConcatImages(str,1512,257);
        }

        private void ScreenShotTwoLines(object sender, EventArgs e) // screnshot two lines
        {
            Bitmap memoryImage;
            
            // longueur et largeur image a prendre
            memoryImage = new Bitmap(1512,
                                     166); 

            Size s = new Size(memoryImage.Width, memoryImage.Height);

            // Create graphics 
            Graphics memoryGraphics = Graphics.FromImage(memoryImage);

            // Copy data from screen // Ou commencer dans l axe Y et descendre

            memoryGraphics.CopyFromScreen(1,
                                          870,
                                          0,
                                          0,
                                          s); 

            //That's it! Save the image in the directory and this will work like charm. 
            string str = "";
            try
            {
                string filename = DateTime.Now.ToString("MMddyyyyHHmmss"); // the name of file is a concatenation of date and time
                str = string.Format(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) +
                      @"\CoranStudies\" + filename + ".png");
            }
            catch (Exception er)
            {
                Console.WriteLine("Sorry, there was an error: " + er.Message);
                Console.WriteLine();
            }

            // Save it! // file name , largeur , longeur du nouveau image
            memoryImage.Save(str);
            ConcatImages(str, 
                        1512, 
                        319);               
        }

        private void ConcatImages (string filepath, int w, int l)
        {
            // Create a new image
            Image img = new Bitmap(w, l);

            // Convert the Image to a graphic
            Graphics g = Graphics.FromImage(img);

            // Place basmala on the image
            g.DrawImage(Image.FromFile(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) +
                      @"\CoranStudies\" + "basmala" + ".png"), new Point(0, 0));
            // Place b.jpg
            g.DrawImage(Image.FromFile(filepath), new Point(0, 120));

            string newfilename = DateTime.Now.ToString("MMddyyyy_HHmmss"); // the name of file is a concatenation of date and time

            string newstr = string.Format(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) +
                  @"\CoranStudies\" + newfilename + "_.png");

            // Save changes as output.jpg
            img.Save(newstr, ImageFormat.Png);
            System.Diagnostics.Process.Start(newstr);
        }

        private void button13_Click(object sender, EventArgs e) // Bouton 3 :  Basmala
        {
            // basmala
            
            string filename = "basmala2";

            //label26.Text = "السورة: " + comboBox1.Text;

            

            Bitmap memoryImage;
            memoryImage = new Bitmap(1512, 125); // longueur et largeur image a prendre
            Size s = new Size(memoryImage.Width, memoryImage.Height);

            // Create graphics 
            Graphics memoryGraphics = Graphics.FromImage(memoryImage);

            // Copy data from screen 
            memoryGraphics.CopyFromScreen(1, 25, 0, 0, s); // Ou commencer dans l axe Y et descendre

            //That's it! Save the image in the directory and this will work like charm. 
            string str = "";

            try
            {

                /*string filename = DateTime.Now.ToString("MMddyyyyHHmmss");*/ // the name of file is a concatenation of date and time

                str = string.Format(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) +
                      @"\CoranStudies\" + filename + ".png");
            }

            catch (Exception er)
            {
                Console.WriteLine("Sorry, there was an error: " + er.Message);
                Console.WriteLine();
            }

            // Save it! 
            memoryImage.Save(str);

        }
        

        private void label8_Click(object sender, EventArgs e)
        {
            if (label8.BackColor == Color.Yellow)
            {
                label8.BackColor = Color.Snow;
                label8.BorderStyle = BorderStyle.None;
            }
            else
            {
                label8.BackColor = Color.Yellow;
                label8.BorderStyle = BorderStyle.FixedSingle;
            }
        }

        private void label58_Click(object sender, EventArgs e)
        {
            if (label58.BackColor == Color.Yellow)
            {
                label58.BackColor = Color.Snow;
                label58.BorderStyle = BorderStyle.None;
            }
            else
            {
                label58.BackColor = Color.Yellow;
                label58.BorderStyle = BorderStyle.FixedSingle;
            }
        }

        private void label21_Click(object sender, EventArgs e)
        {
            if (label21.BackColor == Color.Yellow)
            {
                label21.BackColor = Color.Snow;
                label21.BorderStyle = BorderStyle.None;
            }
            else
            {
                label21.BackColor = Color.Yellow;
                label21.BorderStyle = BorderStyle.FixedSingle;
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {
            if (label6.BackColor == Color.Yellow)
            {
                label6.BackColor = Color.Snow;
                label6.BorderStyle = BorderStyle.None;
            }
            else
            {
                label6.BackColor = Color.Yellow;
                label6.BorderStyle = BorderStyle.FixedSingle;
            }
        }

        private void label16_Click(object sender, EventArgs e)
        {
            if (label16.BackColor == Color.Yellow)
            {
                label16.BackColor = Color.Snow;
                label16.BorderStyle = BorderStyle.None;
            }
            else
            {
                label16.BackColor = Color.Yellow;
                label16.BorderStyle = BorderStyle.FixedSingle;
            }
        }

        private void label24_Click(object sender, EventArgs e)
        {
            if (label24.BackColor == Color.Yellow)
            {
                label24.BackColor = Color.Snow;
                label24.BorderStyle = BorderStyle.None;
            }
            else
            {
                label24.BackColor = Color.Yellow;
                label24.BorderStyle = BorderStyle.FixedSingle;
            }
        }

        private void label35_Click(object sender, EventArgs e)
        {

        }

        private void label37_Click(object sender, EventArgs e)
        {

        }

        private void label39_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyValue == 37) // to left
                button2_Click(sender,e);

            if (e.Control && e.KeyValue == 39) // to right
                button1_Click(sender, e);

            //if (e.Control && e.KeyValue == 38) // up
        
            //if (e.Control && e.KeyValue == 40) // down
            //    richTextBox1.ScrollToCaret();

        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
                button3_Click(sender, e);
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
                verticalLine3.Visible = true;
            else
                verticalLine3.Visible = false;
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
                verticalLine5.Visible = true;
            else
                verticalLine5.Visible = false;
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked == true)
                verticalLine2.Visible = true;
            else
                verticalLine2.Visible = false;
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox4.Checked == true)
                verticalLine1.Visible = true;
            else
                verticalLine1.Visible = false;
        }

        private void لونالكلمةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Bitmap bmp = new Bitmap(1800, 1400);
            //Color pixelColor = bmp.GetPixel(1200, 100);

            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                int index = 0;
                while (index < richTextBox1.SelectionLength)
                {
                    richTextBox1.Find(textBox3.Text, index, richTextBox1.TextLength, RichTextBoxFinds.None);
                    richTextBox1.SelectionBackColor = colorDialog1.Color;
                    //richTextBox1.SelectionBackColor = pixelColor;

                    index++;
                }
                richTextBox1.SelectionLength = 0;
            }



        }

        private void button11_Click(object sender, EventArgs e)
        {
            aya_line = "\r\n";
            comboBox1_SelectedValueChanged(sender, e);
        }

        private void button12_Click(object sender, EventArgs e)
        {   
           aya_line = "";   
           comboBox1_SelectedValueChanged(sender, e);
           checkBox5.Checked = false;
            checkBox5_CheckedChanged(sender, e);
        }



        private void tabPage4_Click(object sender, EventArgs e)
        {

        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox5.Checked == true)
            {
                checkBox1.Checked = true;
                checkBox2.Checked = true;
                checkBox3.Checked = true;
                checkBox4.Checked = true;
                checkBox6.Checked = true;
            }
            else
            {
                checkBox1.Checked = false;
                checkBox2.Checked = false;
                checkBox3.Checked = false;
                checkBox4.Checked = false;
                checkBox6.Checked = false;
            }

        }

        private void richTextBox1_MouseHover(object sender, EventArgs e)
        {
            richTextBox1.Focus();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label23_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView3.RowHeadersWidth = 15;
            current_sura = Convert.ToInt16(dataGridView3.SelectedCells[1].Value);
            comboBox1.SelectedIndex = current_sura - 1;
            richTextBox1.Focus();
            hightlighten();
        }

        private void label25_Click(object sender, EventArgs e)
        {

        }

        private void button15_Click(object sender, EventArgs e)
        {

        }

        private void splitContainer2_Panel1_Click(object sender, EventArgs e)
        {
            Color GetPixel(Point position)
            {
                using (var bitmap = new Bitmap(1, 1))
                {
                    using (var graphics = Graphics.FromImage(bitmap))
                    {
                        graphics.CopyFromScreen(position, new Point(0, 0), new Size(1, 1));
                    }
                    return bitmap.GetPixel(0, 0);
                }
            }
            // Colorier le texte
            if (richTextBox1.SelectedText.Length > 0)
            {
                int index = 0;
                while (index < richTextBox1.SelectionLength)
                {
                    richTextBox1.Find(textBox3.Text, index, richTextBox1.TextLength, RichTextBoxFinds.None);
                    richTextBox1.SelectionBackColor = GetPixel(Cursor.Position);
                    //richTextBox1.SelectionBackColor = pixelColor;

                    index++;
                }
                richTextBox1.SelectionLength = 0;
            }
            
        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox6.Checked == true)
                verticalLine6.Visible = true;
            else
                verticalLine6.Visible = false;

            if (checkBox6.Checked == true)
                verticalLine8.Visible = true;
            else
                verticalLine8.Visible = false;
        }

        private void buttonScreenShot_Click(object sender, EventArgs e)
        {
            
            Bitmap memoryImage  = new Bitmap(1512, 132); // longueur et largeur image Aya a prendre 
            Size s = new Size(memoryImage.Width, memoryImage.Height);

            Bitmap memoryImage2 = new Bitmap(1512, 166); // longueur et largeur image a prendre;           
            Size s2 = new Size(memoryImage2.Width, memoryImage2.Height);

            Bitmap memoryImage3 = new Bitmap(1512, 196); // longueur et largeur image a prendre;           
            Size s3 = new Size(memoryImage2.Width, memoryImage2.Height);

            switch (numericUpDown1.Value)
            {

                case 1:
                    ScreenShotOneLine(sender, e); // one line screenshot
                    break;

                case 2:
                    ScreenShotTwoLines(sender, e);
                    break;

                case 3:
                    // Create graphics 
                    Graphics memoryGraphics3 = Graphics.FromImage(memoryImage2);
                    // Copy data from screen 
                    memoryGraphics3.CopyFromScreen(1, 900, 0, 0, s); // Ou commencer dans l axe Y et descendre
                    //That's it! Save the image in the directory and this will work like charm. 
                    string str3 = "";
                    try
                    {
                        string filename = DateTime.Now.ToString("MMddyyyy_HHmmss"); // the name of file is a concatenation of date and time
                        str3 = string.Format(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) +
                              @"\CoranStudies\" + filename + "_three.png");
                    }
                    catch (Exception er)
                    {
                        Console.WriteLine("Sorry, there was an error: " + er.Message);
                        Console.WriteLine();
                    }
                    // Save it! 
                    memoryImage2.Save(str3);
                    ConcatImages(str3, 1512, 319); // file name , largeur , longeur du nouveau image
                    break;

            }
        }

        private void label31_Click(object sender, EventArgs e)
        {

        }

        private void checkBox10_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox10.Checked == true)
            {
                checkBox1.Checked = true;
                checkBox4.Checked = true;
                tabControl2.SelectedIndex = 0;

            }
            else
            {
                checkBox1.Checked = false;
                checkBox4.Checked = false;
            }
        }

        private void checkBox8_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox8.Checked == true)
            {
                checkBox2.Checked = true;
                checkBox3.Checked = true;
                tabControl2.SelectedIndex = 1;
            }
            else
            {
                checkBox2.Checked = false;
                checkBox3.Checked = false;
            }
        }

        private void label36_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label37_Paint(object sender, PaintEventArgs e)
        {
            //Font grd_f_nm = new Font("Arial", 9);
            //Brush grd_b_nm = new System.Drawing.SolidBrush(System.Drawing.Color.Black);
            //e.Graphics.TranslateTransform(30, 20);
            //e.Graphics.RotateTransform(90);
            //e.Graphics.DrawString("600", grd_f_nm, grd_b_nm, 0, 0);
        }

        private void tabPage9_Click(object sender, EventArgs e)
        {

        }

        private void splitContainer1_SplitterMoved(object sender, SplitterEventArgs e)
        {

        }

        private void label65_Click(object sender, EventArgs e)
        {
                    }

        private void label65_Click_1(object sender, EventArgs e)
        {
                    }

        private void button4_Click_1(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 113;
        }

        private void label58_Click_1(object sender, EventArgs e)
        {
            if (label58.BackColor == Color.Yellow)
            {
                label58.BackColor = Color.Snow;
                label58.BorderStyle = BorderStyle.None;
            }
            else
            {
                label58.BackColor = Color.Yellow;
                label58.BorderStyle = BorderStyle.FixedSingle;
            }
        }

        private void label25_Click_1(object sender, EventArgs e)
        {
            if (label25.BackColor == Color.Yellow)
            {
                label25.BackColor = Color.Snow;
                label25.BorderStyle = BorderStyle.None;
            }
            else
            {
                label25.BackColor = Color.Yellow;
                label25.BorderStyle = BorderStyle.FixedSingle;
            }
        }

        private void label24_Click_1(object sender, EventArgs e)
        {
            if (label24.BackColor == Color.Yellow)
            {
                label24.BackColor = Color.Snow;
                label24.BorderStyle = BorderStyle.None;
            }
            else
            {
                label24.BackColor = Color.Yellow;
                label24.BorderStyle = BorderStyle.FixedSingle;
            }
        }

        private void label21_Click_1(object sender, EventArgs e)
        {
            if (label21.BackColor == Color.Yellow)
            {
                label21.BackColor = Color.Snow;
                label21.BorderStyle = BorderStyle.None;
            }
            else
            {
                label21.BackColor = Color.Yellow;
                label21.BorderStyle = BorderStyle.FixedSingle;
            }
        }

        private void trackBar2_Scroll(object sender, EventArgs e)
        {

        }

        private void checkBox7_CheckedChanged(object sender, EventArgs e)
        {
            tabControl2.SelectedIndex = 2;

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void trackBar2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            //if(textBox2.Visible==false)
                textBox2.Visible = true;
            //else
            //    textBox2.Visible = false;

        }

        private void button10_Click(object sender, EventArgs e)
        {
                //ListSpaces contien tout les index des espaces
                var ListSpaces = new List<int>() { };
                foreach (Match m in Regex.Matches(richTextBox1.Text, " "))
                {
                    ListSpaces.Add(m.Index);
                }

                int NbrWordsToSelect;

                if (textBox1.Text == "") return; // si le champ de recherche est vide
                NbrWordsToSelect = int.Parse(textBox1.Text);

                richTextBox1.Focus();
                int SlctionStartPosition = richTextBox1.SelectionStart;
                int IndxInList_SlctionStartPosition = ListSpaces.IndexOf(SlctionStartPosition);
                int indx_spc_cursr;
                int zeiger = 0;
                if (IndxInList_SlctionStartPosition == (-1))
                {
                    indx_spc_cursr = ListSpaces.IndexOf(0);
                    zeiger = 0;
                }
                else
                {
                    indx_spc_cursr = ListSpaces.IndexOf(ListSpaces[IndxInList_SlctionStartPosition]);
                    zeiger = ListSpaces[IndxInList_SlctionStartPosition];
                }

                int indx_spc_to = indx_spc_cursr - NbrWordsToSelect;
                int indx_slct_to = ListSpaces[indx_spc_to];
                int selcLength;

                //MessageBox.Show(
                //    index_cursor.ToString() + "\n" + 
                //    listSpacePos[i] + "\n" + 
                //    //listSpacePos.IndexOf(listSpacePos[i]) + "\n" +
                //    indx_spc_to + "\n" +
                //    indx_slct_to + "\n"
                //    );

                selcLength = indx_slct_to - zeiger;
                richTextBox1.SelectionStart = zeiger;
                richTextBox1.SelectionLength = (selcLength);


                selection_count();
                richTextBox1.Focus();

            
            //var listSpacePos = new List<int>() { };
            // foreach (Match m in Regex.Matches(richTextBox1.Text, " "))
            // {
            //     listSpacePos.Add(m.Index);
            // }

            // int slct;
            // //richTextBox1.SelectionStart = 0;
            // if (textBox1.Text == "")
            //     return;
            // slct = int.Parse(textBox1.Text);
            // //richTextBox1.SelectionLength = (slct * 4 + slct);

            // richTextBox1.Focus();
            // int index_cursor = richTextBox1.SelectionStart;
            // int i = listSpacePos.IndexOf(index_cursor);
            // int indx_spc_cursr;
            // int zeiger = 0;
            // if (i == (-1))
            // {
            //     indx_spc_cursr = listSpacePos.IndexOf(0);
            //     zeiger = 0;
            // }
            // else
            // {
            //     indx_spc_cursr = listSpacePos.IndexOf(listSpacePos[i]);
            //     zeiger = listSpacePos[i];
            // }

            // int indx_spc_to = indx_spc_cursr - slct;
            // int indx_slct_to = listSpacePos[indx_spc_to];
            // int selcLength;

            // //MessageBox.Show(
            // //    index_cursor.ToString() + "\n" + 
            // //    listSpacePos[i] + "\n" + 
            // //    //listSpacePos.IndexOf(listSpacePos[i]) + "\n" +
            // //    indx_spc_to + "\n" +
            // //    indx_slct_to + "\n"
            // //    );

            // selcLength = indx_slct_to - zeiger;
            // richTextBox1.SelectionStart = zeiger;
            // richTextBox1.SelectionLength = selcLength;


            // selection_count();
            // richTextBox1.Focus();


        }

        private void button16_Click(object sender, EventArgs e)
        {
            dataGridView4.Rows.Clear();
            int nbr_ayat_sura = aya;
            int ayat_p1_von = 0;
            int ayat_p1_bis = nbr_ayat_sura / 2;
            int ayat_p2_von = ayat_p1_bis + 1;
            int ayat_p2_bis = nbr_ayat_sura;
            int curent_sura =
            current_sura = comboBox1.SelectedIndex + 1;




            //Fill Grid4 Part_1
            //sql_search = "select * from quran_rasm_imlai_all where sura = " + curent_sura + " AND aya <= " +ayat_p1_bis;
            sql_search_p1 = "select * from quran_rasm_imlai_all where sura = " + curent_sura + " AND aya <= " + ayat_p1_bis;
            sql_search_p2 = "select * from quran_rasm_imlai_all where sura = " + curent_sura + " AND aya > " + ayat_p1_bis + " ORDER BY aya DESC";

            //command_search = new SQLiteCommand(sql_search, m_dbConnection);
            command_search_p1 = new SQLiteCommand(sql_search_p1, m_dbConnection);
            command_search_p2 = new SQLiteCommand(sql_search_p2, m_dbConnection);


            //reader_search = command_search.ExecuteReader();
            reader_search_p1 = command_search_p1.ExecuteReader();
            reader_search_p2 = command_search_p2.ExecuteReader();

            int i = 0;

            while (reader_search_p1.Read())
            {
                //dataGridView4.Rows.Add(reader_search["text"].ToString(), reader_search["sura"].ToString(), reader_search["aya"].ToString());
                reader_search_p2.Read();
                    dataGridView4.Rows.Add(reader_search_p1["text"].ToString(), reader_search_p2["text"].ToString());
                
                DataGridViewRowHeaderCell cell3 = dataGridView4.Rows[i].HeaderCell;
                cell3.Value = (i + 1).ToString();


                //dataGridView4.Rows[i].HeaderCell = cell3;
                i++;
                
            }
        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }


        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void richTextBox1_DoubleClick(object sender, EventArgs e)
        {
            //Selection = richTextBox1.SelectedText;
            richTextBox1.Copy();
        }

        private void richTextBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            selection_count();
        }

        private void richTextBox1_KeyUp(object sender, KeyEventArgs e)
        {
            selection_count();
        }
        //private void CreateDocument()
        //{
        //    try
        //    {
        //        //Create an instance for word app
        //        Microsoft.Office.Interop.Word.Application winword = new Microsoft.Office.Interop.Word.Application();

        //        //Set animation status for word application
        //        //winword.ShowAnimation = false;

        //        //Set status for word application is to be visible or not.
        //        winword.Visible = false;

        //        //Create a missing variable for missing value
        //        object missing = System.Reflection.Missing.Value;

        //        //Create a new document
        //        Microsoft.Office.Interop.Word.Document document = winword.Documents.Add(ref missing, ref missing, ref missing, ref missing);

        //        //Add header into the document
        //        foreach (Microsoft.Office.Interop.Word.Section section in document.Sections)
        //        {
        //            //Get the header range and add the header details.
        //            Microsoft.Office.Interop.Word.Range headerRange = section.Headers[Microsoft.Office.Interop.Word.WdHeaderFooterIndex.wdHeaderFooterPrimary].Range;
        //            headerRange.Fields.Add(headerRange, Microsoft.Office.Interop.Word.WdFieldType.wdFieldPage);
        //            headerRange.ParagraphFormat.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphCenter;
        //            headerRange.Font.ColorIndex = Microsoft.Office.Interop.Word.WdColorIndex.wdBlue;
        //            headerRange.Font.Size = 10;
        //            headerRange.Text = comboBox1.Text; // Sura Name im Header
        //        }

        //        //Add the footers into the document
        //        foreach (Microsoft.Office.Interop.Word.Section wordSection in document.Sections)
        //        {
        //            //Get the footer range and add the footer details.
        //            Microsoft.Office.Interop.Word.Range footerRange = wordSection.Footers[Microsoft.Office.Interop.Word.WdHeaderFooterIndex.wdHeaderFooterPrimary].Range;
        //            footerRange.Font.ColorIndex = Microsoft.Office.Interop.Word.WdColorIndex.wdDarkRed;
        //            footerRange.Font.Size = 10;
        //            footerRange.ParagraphFormat.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphCenter;
        //            footerRange.Text = comboBox1.Text; // Sura Name im Footer
        //        }

        //        //adding text to document

        //        //document.Content.SetRange(0, 0);
        //        //document.Content.Text = "This is test document " + Environment.NewLine;

        //        //Add paragraph with Heading 1 style
        //        Microsoft.Office.Interop.Word.Paragraph para1 = document.Content.Paragraphs.Add(ref missing);
        //        para1.Range.set_Style("Heading 1");
        //        para1.Range.Text = richTextBox1.SelectedText;
        //        para1.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphRight;
        //        para1.Range.InsertParagraphAfter();

        //        // Add words and lettres numbres
        //        Microsoft.Office.Interop.Word.Paragraph para2 = document.Content.Paragraphs.Add(ref missing);
        //        para2.Range.set_Style("Heading 3");
        //        para2.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphRight;
        //        para2.Range.Text = "عدد الكلمات: " + label8.Text.ToString() + "\r\n" + "عدد الحروف: " + label6.Text.ToString();
        //        para2.Range.InsertParagraphAfter();


        //        //Save the document
        //        object filename = @"c:\temp1.docx";
        //        document.Close(ref missing, ref missing, ref missing);
        //        document = null;
        //        winword.Quit(ref missing, ref missing, ref missing);
        //        winword = null;
        //        MessageBox.Show("Document created successfully !");
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //    }
        //}

    }
}
