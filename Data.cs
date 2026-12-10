using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
namespace Trash_to_Fundraising
{
    static class Data
    {
        public static string[] Barangays = new string[]
        {
            "Bongon", "Dalid", "Kanlim-ao", "Kanluhangon", "Kantubaon", "Mabunao", "Maravilla", "Olivo", "Poblacion", "Tabunok", "Tigbawan", "Villahermosa"
        };
        public static string[] BarangayPasswords;
        public static double[] PlasticRates;
        public static double[] PaperRates;
        public static double[] MetalRates;
        public static string MayorPassword = "0000";
        public static List<string> Announcements = new List<string>();
        public static List<Donation_Record> Donations = new List<Donation_Record>();
        public static Dictionary<string, int> Claims = new Dictionary<string, int>();
        public static void SetupDefaults()
        {
            BarangayPasswords = new string[Barangays.Length];
            PlasticRates = new double[Barangays.Length];
            PaperRates = new double[Barangays.Length];
            MetalRates = new double[Barangays.Length];
            for (int i = 0; i < Barangays.Length; i++)
            {
                BarangayPasswords[i] = "0000";
                PlasticRates[i] = 12.0;
                PaperRates[i] = 4.0;
                MetalRates[i] = 30.0;
            }
        }
        public static bool SameText(string a, string b)
        {
            return a.Trim().ToLower() == b.Trim().ToLower();
        }
        public static int FindBarangayIndex(string barangayName)
        {
            for (int i = 0; i < Barangays.Length; i++)
            {
                if (SameText(Barangays[i], barangayName))
                {
                    return i;
                }
            }
            return 0;
        }
        public static string MakeClaimKey(string name, string barangay)
        {
            return name.Trim().ToLower() + "|" + barangay.Trim().ToLower();
        }
        public static int GetClaims(string key)
        {
            if (Claims.ContainsKey(key))
            {
                return Claims[key];
            }
            return 0;
        }
        public static void AddClaim(string key)
        {
            Claims[key] = GetClaims(key) + 1;
        }
    }
}