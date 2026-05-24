using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Text;
using System.Xml.Linq;

namespace den_gyldne_maage
{
    public enum FriesSize { medium=24, large=34,xlarge=50 };
    public class Fries
    {
        private bool _salt;
        private FriesSize _size;
        public Fries(bool salt, FriesSize size)
        {
            Size = size;
            Salt = salt;
        }
        public double Price
        {
            get { return (double)_size; }
        }
        public FriesSize Size
        {
            get { return _size; }
            private set { _size = value; }
        }
        public bool Salt
        {
            get { return _salt; }
            private set { _salt = value; }
        }
        public override string ToString()
        {
            return $"{Size,-25} With salt: {Salt,-20} Price: {Price,-20:F2}";
        }
    }
}
