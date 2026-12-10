using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Trash_to_Fundraising
{
    class Donation_Record
    {
        private string donorName;
        private string barangay;
        private string materialType;
        private double weight;
        private double cash;
        private string rewardChoice;
        private string status;
        public string DonorName
        {
            get { return donorName; }
            set { donorName = value; }
        }
        public string Barangay
        {
            get { return barangay; }
            set { barangay = value; }
        }
        public string MaterialType
        {
            get { return materialType; }
            set { materialType = value; }
        }
        public double Weight
        {
            get { return weight; }
            set { weight = value; }
        }
        public double Cash
        {
            get { return cash; }
            set { cash = value; }
        }
        public string RewardChoice
        {
            get { return rewardChoice; }
            set { rewardChoice = value; }
        }
        public string Status
        {
            get { return status; }
            set { status = value; }
        }
    }
}