//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace StatistikProjekt
//{
//    class VerticalLine
//    {
//    }
//}



using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MyControls
{
    public class VerticalLine : UserControl
    {
        public VerticalLine()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.FixedHeight |
              ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint, true);
            
            lineType = VLineType.Single;
            
            this.Width = 1;
        }

        public override System.Drawing.Size GetPreferredSize(Size proposedSize)
        {
            if (proposedSize == Size.Empty)
                return new Size(10, 150);

            return proposedSize;
        }

        private VLineType lineType;
        [DefaultValue(VLineType.Single)]
        public VLineType LineType
        {
            get
            {
                return lineType;
            }
            set
            {
                if (lineType != value)
                {
                    lineType = value;
                    Invalidate();
                }
            }
        }

        public override Color ForeColor
        {
            get
            {
                return base.ForeColor;
            }
            set
            {
                base.ForeColor = value;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            switch (lineType)
            {
                case VLineType.Etched:
                    ControlPaint.DrawBorder3D(e.Graphics, ClientRectangle,
                      Border3DStyle.Etched, Border3DSide.Left);
                    break;
                case VLineType.Single:
                    CreatePen();
                    e.Graphics.DrawLine(pen, 0, 0, 0, Height - 1);
                    
                    break;
            }
        }

        private Pen pen;

        void CreatePen()
        {
            if (pen != null)
            {
                pen.Dispose();
                pen = null;
            }

            if (lineType == VLineType.Single)
                pen = new Pen(ForeColor);
        }
    }

    public enum VLineType
    {
        Etched,
        Single
    }
}
