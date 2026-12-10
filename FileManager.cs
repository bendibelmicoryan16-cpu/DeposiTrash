using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
namespace Trash_to_Fundraising
{
    static class FileManager
    {
        public static string DataFolder = @"C:\Users\bendi\source\repos\Trash-to-Fundraising\Trash-to-Fundraising\List";
        public static string DonationsPath = Path.Combine(DataFolder, "donations_data.txt");
        public static string ClaimsPath = Path.Combine(DataFolder, "claims_data.txt");
        public static string PasswordsPath = Path.Combine(DataFolder, "passwords_data.txt");
        //checks if naa bay folder or wala, if wala -- mohimo.
        public static void CreateFolderIfMissing()
        {                                              
            try
            {
                Directory.CreateDirectory(DataFolder); 
            }
            catch (Exception)
            {
                AnsiConsole.MarkupLine("[bold red]Failed to create the data folder.[/]");
            }
        }
        //basically mo himo siya ug single donation_record in to a 7-element array, written in 7 consecutive lines sa text file.
        //It places DonorName, Barangay, MaterialType, Weight, Cash, RewardChoice, and Status in a fixed order.
        //basically what Culture does is that it converts Weight and Cash to text using a standard dot (.) for decimals regardless of the computer's regional settings.
            private static string[] RecordToLines(Donation_Record record)
            {
                return new string[]
                {
                    record.DonorName,
                    record.Barangay,
                    record.MaterialType,
                    record.Weight.ToString(CultureInfo.InvariantCulture),
                    record.Cash.ToString(CultureInfo.InvariantCulture),
                    record.RewardChoice,
                    record.Status
                };
            }
            //This public static method takes a single Donation_Record, converts it into 7 lines of text using RecordToLines(record),
            //and adds those lines to the end of the file at DonationsPath via File.AppendAllLines.
            //It keeps all existing records in the file intact rather than overwriting them.
            public static void AppendDonation(Donation_Record record)
            {
                File.AppendAllLines(DonationsPath, RecordToLines(record));
            }
        //mo loop thru every data in Data.Donations, converts each one into 7 lines using RecordToLines, and collects them into a single List<string>.
        //It then overwrites the entire file at DonationsPath with those lines using File.WriteAllLines so updated statuses are saved.
        public static void SaveAllDonations()
        {
            try
            {
                List<string> lines = new List<string>();
                for (int i = 0; i < Data.Donations.Count; i++)
                {
                    lines.AddRange(RecordToLines(Data.Donations[i]));
                }
                File.WriteAllLines(DonationsPath, lines);
            }
            catch (Exception)
            {
                AnsiConsole.MarkupLine("[bold red]Failed to save changes to file.[/]");
            }
        }
        //This public static method checks if the file at DonationsPath exists and creates a blank file if it does not, printing "Failed to create the file." in bold red text on error before returning.
        //When the file exists, it reads all lines into an array and loops 7 lines at a time (i += 7) while i + 6 < lines.Length to safely rebuild each Donation_Record.
        //It parses Weight and Cash using double.Parse with CultureInfo.InvariantCulture, adds each record to Data.Donations, and prints "Failed to read the file." in bold red text if reading or parsing fails.
        public static void LoadDonations()
        {
            if (!File.Exists(DonationsPath))
            {
                try
                {
                    File.WriteAllText(DonationsPath, "");
                }
                catch (Exception)
                {
                    AnsiConsole.MarkupLine("[bold red]Failed to create the file.[/]");
                }
                return;
            }
            try
            {
                string[] lines = File.ReadAllLines(DonationsPath);
                for (int i = 0; i + 6 < lines.Length; i += 7)
                {
                    Donation_Record record = new Donation_Record();
                    record.DonorName = lines[i];
                    record.Barangay = lines[i + 1];
                    record.MaterialType = lines[i + 2];
                    record.Weight = double.Parse(lines[i + 3], CultureInfo.InvariantCulture);
                    record.Cash = double.Parse(lines[i + 4], CultureInfo.InvariantCulture);
                    record.RewardChoice = lines[i + 5];
                    record.Status = lines[i + 6];
                    Data.Donations.Add(record);
                }
            }
            catch (Exception)
            {
                AnsiConsole.MarkupLine("[bold red]Failed to read the file.[/]");
            }
        }
        //This public static method clears Data.Claims and exits immediately if the file at ClaimsPath does not exist.
        //If the file exists, it reads every line, locates the last '=' character using LastIndexOf('='), splits the text before it as key and after it as countText, and saves valid integers into Data.Claims via int.TryParse.
        //If an error occurs while reading the file, the catch block prints "Failed to read the claims file." in bold red text.
        public static void LoadClaims()
        {
            Data.Claims.Clear();
            if (!File.Exists(ClaimsPath))
            {
                return;
            }
            try
            {
                string[] lines = File.ReadAllLines(ClaimsPath);
                for (int i = 0; i < lines.Length; i++)
                {
                    int equalsPosition = lines[i].LastIndexOf('=');
                    if (equalsPosition > 0)
                    {
                        string key = lines[i].Substring(0, equalsPosition);
                        string countText = lines[i].Substring(equalsPosition + 1);
                        int count;
                        if (int.TryParse(countText, out count))
                        {
                            Data.Claims[key] = count;
                        }
                    }
                }
            }
            catch (Exception)
            {
                AnsiConsole.MarkupLine("[bold red]Failed to read the claims file.[/]");
            }
        }
        //This public static method loops through each entry in Data.Claims, formats each key-value pair as key=value inside a List<string>, and writes all lines to the file at ClaimsPath using File.WriteAllLines.
        //If an error occurs, the catch block stops the program from crashing and prints "Failed to save the claim." in bold red text.
        public static void SaveClaims()
        {
            try
            {
                List<string> lines = new List<string>();
                foreach (KeyValuePair<string, int> pair in Data.Claims)
                {
                    lines.Add(pair.Key + "=" + pair.Value);
                }
                File.WriteAllLines(ClaimsPath, lines);
            }
            catch (Exception)
            {
                AnsiConsole.MarkupLine("[bold red]Failed to save the claim.[/]");
            }
        }
        //This public static method calls SavePasswords() to create the file and exits if PasswordsPath does not exist.
        //When the file exists, it reads every line, splits each line at the last '=' into a trimmed key and a pass value, and updates Data.MayorPassword if the key is "mayor".
        //If the key starts with "barangay|", it extracts the barangay name, finds the matching entry in Data.Barangays, updates Data.BarangayPasswords[b], and stops searching that line.
        //If an error happens during reading, the catch block prints "Failed to read the passwords file." in bold red text.
        public static void LoadPasswords()
        {
            if (!File.Exists(PasswordsPath))
            {
                SavePasswords();
                return;
            }
            try
            {
                string[] lines = File.ReadAllLines(PasswordsPath);
                for (int i = 0; i < lines.Length; i++)
                {
                    int equalsPosition = lines[i].LastIndexOf('=');
                    if (equalsPosition > 0)
                    {
                        string key = lines[i].Substring(0, equalsPosition).Trim();
                        string pass = lines[i].Substring(equalsPosition + 1);
                        if (key == "mayor")
                        {
                            Data.MayorPassword = pass;
                        }
                        else if (key.StartsWith("barangay|"))
                        {
                            string bName = key.Substring("barangay|".Length);
                            for (int b = 0; b < Data.Barangays.Length; b++)
                            {
                                if (Data.SameText(Data.Barangays[b], bName))
                                {
                                    Data.BarangayPasswords[b] = pass;
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                AnsiConsole.MarkupLine("[bold red]Failed to read the passwords file.[/]");
            }
        }
        //This public static method creates a List<string>, adds "mayor=" followed by Data.MayorPassword, and loops through Data.Barangays to add each barangay's password formatted as "barangay|" + barangayName + "=" + password.
        //It writes all lines to the file at PasswordsPath using File.WriteAllLines.
        //If an error occurs, the catch block stops the program from crashing and prints "Failed to save passwords." in bold red text.
        public static void SavePasswords()
        {
            try
            {
                List<string> lines = new List<string>();
                lines.Add("mayor=" + Data.MayorPassword);
                for (int b = 0; b < Data.Barangays.Length; b++)
                {
                    lines.Add("barangay|" + Data.Barangays[b] + "=" + Data.BarangayPasswords[b]);
                }
                File.WriteAllLines(PasswordsPath, lines);
            }
            catch (Exception)
            {
                AnsiConsole.MarkupLine("[bold red]Failed to save passwords.[/]");
            }
        }
    }
}