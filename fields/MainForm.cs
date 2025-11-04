/*
 * Created by SharpDevelop.
 * User: razvan
 * Date: 11/2/2025
 * Time: 1:12 PM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace fields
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
		public Graphics g;
		public Pen p = new Pen(Color.Red,2);
		public Font f;
		public Brush b = new SolidBrush(Color.Black);
		
		public double GetDistance(double x1, double y1, double x2, double y2)
		{
		   return Math.Sqrt(Math.Pow((x2 - x1), 2) + Math.Pow((y2 - y1), 2));
		}
		
		public class pair
		{
			public int x=10;
			public int y=10;
			public int h=100;
			public int w=10;
			
			public pair(int px, int py)
			{
				x = px;
				y = py;
			}
		}
		public class listpair
		{
			public List<pair> pairlista = new List<pair>();
			public listpair()
			{
				
			}
			public void addPairs()
			{
				int c=  0;
				
				for(int j = 0 ; j< 10 ; j++)
				{
				for(int i = 0 ; i< 10 ; i++)
				{
					c++;
					pairlista.Add(new pair((c+i+1)*50,(c+1+j)*50));
				}
				}
			}
		}
		public class arraypairs
		{
			public List<listpair> thearrayofpairs = new List<listpair>();
			public void addListapair()
			{
				for(int i = 0 ; i< 10 ; i++)
				{
					thearrayofpairs.Add(new listpair());
				}
			}
			public void drawAll(ref arraypairs rap, ref Pen pp, ref Graphics pg, ref Font pf, ref Brush pb)
			{
				int c=  0;
				for(int j = 0 ; j< 10 ; j++)
				{
				for(int i = 0 ; i< 10 ; i++)
				{
					c++;
					pg.DrawLine(pp,rap.thearrayofpairs[j].pairlista[i].x+c,rap.thearrayofpairs[j].pairlista[i].y+c,rap.thearrayofpairs[j].pairlista[i].x+c,rap.thearrayofpairs[j].pairlista[i].y+c/30+rap.thearrayofpairs[j].pairlista[i].h);//
				//	pg.DrawString(i.ToString() + " : " + j.ToString() + ":"+ c.ToString(), pf , pb  ,rap.thearrayofpairs[j].pairlista[i].x+c,rap.thearrayofpairs[j].pairlista[i].y+c);
				//	pg.DrawLine(pp,rap.thearrayofpairs[j].pairlista[i].x,rap.thearrayofpairs[j].pairlista[i].y,1,1);
				}
				}
			}
			public void initAll(ref arraypairs rap)
		{
			rap.addListapair();
				for(int i = 0 ; i< 10 ; i++)
				{
					rap.thearrayofpairs[i].addPairs();
				}
		}
		}
		
		public arraypairs ap = new arraypairs();
		
		
		
		
		void Button1Click(object sender, EventArgs e)
		{
			ap.initAll(ref ap);
			this.Text = ap.thearrayofpairs[0].pairlista[0].x.ToString();
			ap.drawAll(ref ap,ref p, ref g, ref f, ref b);
		}
		void MainFormLoad(object sender, EventArgs e)
		{
			g = this.CreateGraphics();
			f = this.Font;
		}
		void MainFormMouseMove(object sender, MouseEventArgs e)
		{
			g.Clear(this.BackColor);
			try{
			for(int j = 0 ; j< 10 ; j++)
				{
				for(int i = 0 ; i< 10 ; i++)
				{
					
					ap.thearrayofpairs[j].pairlista[i].h = (int)GetDistance( ap.thearrayofpairs[j].pairlista[i].x,ap.thearrayofpairs[j].pairlista[i].y,e.X,e.Y)/5;
				}
				}
			ap.drawAll(ref ap, ref p, ref g, ref f, ref b);
			}catch{};
		}
	}
}
