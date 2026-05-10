/*
 * Created by SharpDevelop.
 * User: Elev
 * Date: 29.04.2026
 * Time: 11:46
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.IO;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace GetWebPages
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void Button2Click(object sender, EventArgs e)
		{
			using(var fbd = new FolderBrowserDialog())
			{
				DialogResult result = fbd.ShowDialog();

				if (result == DialogResult.OK && !string.IsNullOrEmpty(fbd.SelectedPath))
				{
					textBox1.Text = fbd.SelectedPath;}
			}
		}
		
		string DirectoryName;
		void TextBox1DragDrop(object sender, DragEventArgs e)
		{
			try
			{
				Array a = (Array) e.Data.GetData(DataFormats.FileDrop);
				if (a != null)
				{
					string s = a.GetValue(0).ToString();
					if (Directory.Exists(s))
					{
						this.Activate();
						textBox1.Text = s;
						int lastslash = s.LastIndexOf("\\");
						if (lastslash!=-1) DirectoryName = s.Remove(lastslash,s.Length-lastslash);
						if (DirectoryName.Length==2) DirectoryName=DirectoryName+"\\";
					}
				}
			}
			catch
			{

			}
		}
		
		void TextBox1DragEnter(object sender, DragEventArgs e)
		{
			if (e.Data.GetDataPresent(DataFormats.FileDrop))
				e.Effect = DragDropEffects.Copy;
			else
				e.Effect = DragDropEffects.None;
		}
		
		void Button1Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(textBox1.Text))
			{
				
				label1.ForeColor=Color.Red;
				label1.Text="Input Directory is null or empty!";
				return;
			}
			
			if (!Directory.Exists(textBox1.Text))
			{
				label1.ForeColor=Color.Red;
				label1.Text="Input Directory doesn't exist!";
				return;
			}
			
	// https://www.c-sharpcorner.com/UploadFile/mahesh/savefiledialog-in-C-Sharp/
	SaveFileDialog saveFileDialog1 = new SaveFileDialog();
    //saveFileDialog1.InitialDirectory = @ "C:\";
    saveFileDialog1.Title = "Save text Files";
    saveFileDialog1.CheckFileExists = false;
    saveFileDialog1.CheckPathExists = true;
    saveFileDialog1.DefaultExt = "txt";
    saveFileDialog1.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
    saveFileDialog1.FilterIndex = 2;
    saveFileDialog1.RestoreDirectory = true;
    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
    {
        string savefilename = saveFileDialog1.FileName;
        string webpage = "";
        int count = 0;
        using (StreamWriter sw = File.AppendText(savefilename))
        {
        	foreach (string dir in Directory.GetDirectories(textBox1.Text))
			{
				string lastdirname = new DirectoryInfo(dir).Name;
				lastdirname = lastdirname.ToLower();
				webpage = "https://www.lauyan.com/download/toweb-templates/";
				webpage += lastdirname;
				webpage += "/html/index.html";
				sw.WriteLine(webpage);
				count++;
			}
        }
        
        label1.ForeColor=Color.Blue;
		label1.Text=string.Format("{0} web pages saved!", count);
        
    }
			

			
			
		}
	}
}
