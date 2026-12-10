using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Trash_to_Fundraising
{
    abstract class User
    {
        private string name;
        private string barangay;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public string Barangay
        {
            get { return barangay; }
            set { barangay = value; }
        }
        public abstract string RoleName { get; }
        public abstract void Menu();
    }
}