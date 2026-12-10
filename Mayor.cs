using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
namespace Trash_to_Fundraising
{
    class Mayor : User
    {
        public Mayor(string name)
        {
            Name = name;
            Barangay = "";
        }
        public override string RoleName
        {
            get { return "Mayor"; }
        }
        public override void Menu()
        {
            bool running = true;
            while (running)
            {
                AnsiConsole.Clear();
                AnsiConsole.MarkupLine($"[bold magenta]DEPOSITRASH - MAYOR MUNICIPALITY MENU (TABUELAN) - {Markup.Escape(Name)}[/]\n");
                string choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("Choose an option:")
                        .AddChoices(new string[]
                        {
                            "1. Monitor Data Across All Barangays",
                            "2. View Collection & Fundraising Graphs",
                            "3. Broadcast Municipality-Wide Announcement",
                            "4. Change Mayor Password",
                            "5. Log Out"
                        }));
                switch (choice[0])
                {
                    case '1':
                        MonitorAllBarangays();
                        break;
                    case '2':
                        ViewGraph();
                        break;
                    case '3':
                        BroadcastAnnouncement();
                        break;
                    case '4':
                        ChangePassword();
                        break;
                    case '5':
                        AnsiConsole.Clear();
                        AnsiConsole.MarkupLine("[yellow]Logging out...[/]");
                        running = false;
                        break;
                }
            }
        }
        private void MonitorAllBarangays()
        {
            AnsiConsole.Clear();
            Table table = new Table().Border(TableBorder.Square);
            table.Title("[bold magenta]DEPOSITRASH - TABUELAN OVERALL MONITORING[/]");
            table.AddColumn("[bold]Barangay Name[/]");
            table.AddColumn("[bold]Plastic (kg)[/]");
            table.AddColumn("[bold]Paper (kg)[/]");
            table.AddColumn("[bold]Metal (kg)[/]");
            table.AddColumn("[bold]Total Weight (kg)[/]");
            table.AddColumn("[bold]Fundraising Funds (Php)[/]");
            double grandPlastic = 0;
            double grandPaper = 0;
            double grandMetal = 0;
            double grandTotalWeight = 0;
            double grandFundraising = 0;
            for (int b = 0; b < Data.Barangays.Length; b++)
            {
                string bName = Data.Barangays[b];
                double pKg = GetBarangayMaterialWeight(bName, "Plastic Bottles");
                double paKg = GetBarangayMaterialWeight(bName, "Paper/Cardboard");
                double mKg = GetBarangayMaterialWeight(bName, "Metal Objects");
                double bTotalKg = pKg + paKg + mKg;
                double fFunds = GetBarangayFundraisingFunds(bName);
                grandPlastic = grandPlastic + pKg;
                grandPaper = grandPaper + paKg;
                grandMetal = grandMetal + mKg;
                grandTotalWeight = grandTotalWeight + bTotalKg;
                grandFundraising = grandFundraising + fFunds;
                table.AddRow(
                    Markup.Escape(bName),
                    pKg.ToString("f2"),
                    paKg.ToString("f2"),
                    mKg.ToString("f2"),
                    bTotalKg.ToString("f2"),
                    fFunds.ToString("f2"));
            }
            AnsiConsole.Write(table);
            AnsiConsole.MarkupLine(
                $"[bold yellow]TOTALS:[/] " +
                $"Plastic [cyan]{grandPlastic:f2} kg[/] | " +
                $"Paper [cyan]{grandPaper:f2} kg[/] | " +
                $"Metal [cyan]{grandMetal:f2} kg[/] | " +
                $"All Materials [cyan]{grandTotalWeight:f2} kg[/] | " +
                $"Fundraising [green]Php {grandFundraising:f2}[/]");
            Ui.WaitForKey();
        }
        private double GetBarangayMaterialWeight(string barangayName, string materialName)
        {
            double total = 0;
            for (int i = 0; i < Data.Donations.Count; i++)
            {
                Donation_Record d = Data.Donations[i];
                if (Data.SameText(d.Barangay, barangayName)
                    && d.Status == "Approved"
                    && Data.SameText(d.MaterialType, materialName))
                {
                    total = total + d.Weight;
                }
            }
            return total;
        }
        private double GetBarangayAllMaterialsWeight(string barangayName)
        {
            double total = 0;
            for (int i = 0; i < Data.Donations.Count; i++)
            {
                Donation_Record d = Data.Donations[i];
                if (Data.SameText(d.Barangay, barangayName) && d.Status == "Approved")
                {
                    total = total + d.Weight;
                }
            }
            return total;
        }
        private double GetBarangayFundraisingFunds(string barangayName)
        {
            double total = 0;
            for (int i = 0; i < Data.Donations.Count; i++)
            {
                Donation_Record d = Data.Donations[i];
                if (Data.SameText(d.Barangay, barangayName)
                    && d.Status == "Approved"
                    && d.RewardChoice == "Fundraising Program")
                {
                    total = total + d.Cash;
                }
            }
            return total;
        }
        private void ViewGraph()
        {
            AnsiConsole.Clear();
            string graphChoice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Which graph do you want to see?")
                    .AddChoices(new string[]
                    {
                        "1. Total Weight (All Materials) per Barangay (kg)",
                        "2. Plastic Bottles Weight per Barangay (kg)",
                        "3. Paper/Cardboard Weight per Barangay (kg)",
                        "4. Metal Objects Weight per Barangay (kg)",
                        "5. Fundraising Funds per Barangay (Php)",
                        "6. Back"
                    }));
            switch (graphChoice[0])
            {
                case '1':
                    ShowAllMaterialsWeightChart("TOTAL WEIGHT (ALL MATERIALS) PER BARANGAY (kg)");
                    break;
                case '2':
                    ShowMaterialWeightChart("PLASTIC BOTTLES WEIGHT PER BARANGAY (kg)", "Plastic Bottles", Color.Aqua);
                    break;
                case '3':
                    ShowMaterialWeightChart("PAPER/CARDBOARD WEIGHT PER BARANGAY (kg)", "Paper/Cardboard", Color.Yellow);
                    break;
                case '4':
                    ShowMaterialWeightChart("METAL OBJECTS WEIGHT PER BARANGAY (kg)", "Metal Objects", Color.Silver);
                    break;
                case '5':
                    ShowFundraisingChart("FUNDRAISING FUNDS PER BARANGAY (Php)");
                    break;
                case '6':
                    return;
            }
        }
        private void ShowAllMaterialsWeightChart(string title)
        {
            AnsiConsole.Clear();
            BarChart chart = new BarChart()
                .Width(70)
                .Label($"[bold magenta]{title}[/]")
                .CenterLabel();
            double grandTotal = 0;
            for (int b = 0; b < Data.Barangays.Length; b++)
            {
                string barangayName = Data.Barangays[b];
                double value = GetBarangayAllMaterialsWeight(barangayName);
                grandTotal = grandTotal + value;
                chart.AddItem(Markup.Escape(barangayName), Math.Round(value, 2), Color.Cyan1);
            }
            if (grandTotal == 0)
            {
                AnsiConsole.MarkupLine("[grey]No approved deposits yet, so there is nothing to graph.[/]");
            }
            else
            {
                AnsiConsole.Write(chart);
            }
            Ui.WaitForKey();
        }
        private void ShowMaterialWeightChart(string title, string materialName, Color barColor)
        {
            AnsiConsole.Clear();
            BarChart chart = new BarChart()
                .Width(70)
                .Label($"[bold magenta]{title}[/]")
                .CenterLabel();
            double grandTotal = 0;
            for (int b = 0; b < Data.Barangays.Length; b++)
            {
                string barangayName = Data.Barangays[b];
                double value = GetBarangayMaterialWeight(barangayName, materialName);
                grandTotal = grandTotal + value;
                chart.AddItem(Markup.Escape(barangayName), Math.Round(value, 2), barColor);
            }
            if (grandTotal == 0)
            {
                AnsiConsole.MarkupLine($"[grey]No approved {Markup.Escape(materialName)} deposits yet, so there is nothing to graph.[/]");
            }
            else
            {
                AnsiConsole.Write(chart);
            }
            Ui.WaitForKey();
        }
        private void ShowFundraisingChart(string title)
        {
            AnsiConsole.Clear();
            BarChart chart = new BarChart()
                .Width(70)
                .Label($"[bold magenta]{title}[/]")
                .CenterLabel();
            double grandTotal = 0;
            for (int b = 0; b < Data.Barangays.Length; b++)
            {
                string barangayName = Data.Barangays[b];
                double value = GetBarangayFundraisingFunds(barangayName);
                grandTotal = grandTotal + value;
                chart.AddItem(Markup.Escape(barangayName), Math.Round(value, 2), Color.Green);
            }
            if (grandTotal == 0)
            {
                AnsiConsole.MarkupLine("[grey]No approved fundraising deposits yet, so there is nothing to graph.[/]");
            }
            else
            {
                AnsiConsole.Write(chart);
            }
            Ui.WaitForKey();
        }
        private void BroadcastAnnouncement()
        {
            AnsiConsole.Clear();
            string message = AnsiConsole.Ask<string>("Enter municipal announcement message [grey](or 0 to go back)[/]:");
            if (message.Trim() == "0")
            {
                return;
            }
            AnsiConsole.Clear();
            if (string.IsNullOrWhiteSpace(message))
            {
                AnsiConsole.MarkupLine("[bold red]Announcement cannot be empty.[/]");
            }
            else
            {
                Data.Announcements.Add($"[MAYOR BROADCAST] {message}");
                AnsiConsole.MarkupLine("[bold green]Announcement broadcasted successfully to all barangays![/]");
            }
            Ui.WaitForKey();
        }
        private void ChangePassword()
        {
            AnsiConsole.Clear();
            string newPassword = AnsiConsole.Ask<string>("Enter new Mayor password [grey](or 0 to go back)[/]:").Trim();
            if (newPassword == "0")
            {
                return;
            }
            AnsiConsole.Clear();
            if (string.IsNullOrWhiteSpace(newPassword))
            {
                AnsiConsole.MarkupLine("[bold red]Password cannot be empty.[/]");
            }
            else
            {
                Data.MayorPassword = newPassword;
                FileManager.SavePasswords();
                AnsiConsole.MarkupLine("[bold green]Mayor password updated successfully![/]");
            }
            Ui.WaitForKey();
        }
    }
}