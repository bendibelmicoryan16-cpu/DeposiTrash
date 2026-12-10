using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Trash_to_Fundraising
{
    abstract class Recyclable_Material
    {
        private string materialName;
        private double rate;
        public string MaterialName
        {
            get { return materialName; }
            set { materialName = value; }
        }
        public double Rate
        {
            get { return rate; }
            set { rate = value; }
        }
    }
    class Plastic : Recyclable_Material
    {
        public Plastic(double rate)
        {
            MaterialName = "Plastic Bottles";
            Rate = rate;
        }
    }
    class Metal : Recyclable_Material
    {
        public Metal(double rate)
        {
            MaterialName = "Metal Objects";
            Rate = rate;
        }
    }
    class Paper : Recyclable_Material
    {
        public Paper(double rate)
        {
            MaterialName = "Paper/Cardboard";
            Rate = rate;
        }
    }
}