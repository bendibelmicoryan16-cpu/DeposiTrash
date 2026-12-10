using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
namespace Trash_to_Fundraising
{
    class BarangayOfficial : User
    {
        private class CitizenReportSummary
        {
            private string citizenName;
            private double plasticWeight;
            private int plasticCount;
            private double paperWeight;
            private int paperCount;
            private double metalWeight;
            private int metalCount;
            private double fundraisingValue;
            public string CitizenName
            {
                get { return citizenName; }
                set { citizenName = value; }
            }
            public double PlasticWeight
            {
                get { return plasticWeight; }
                set { plasticWeight = value; }
            }
            public int PlasticCount
            {
                get { return plasticCount; }
                set { plasticCount = value; }
            }
            public double PaperWeight
            {
                get { return paperWeight; }
                set { paperWeight = value; }
            }
            public int PaperCount
            {
                get { return paperCount; }
                set { paperCount = value; }
            }
            public double MetalWeight
            {
                get { return metalWeight; }
                set { metalWeight = value; }
            }
            public int MetalCount
            {
                get { return metalCount; }
                set { metalCount = value; }
            }
            public double FundraisingValue
            {
                get { return fundraisingValue; }
                set { fundraisingValue = value; }
            }
            public double TotalWeight
            {
                get { return plasticWeight + paperWeight + metalWeight; }
            }
            public int TotalCount
            {
                get { return plasticCount + paperCount + metalCount; }
            }
        }
        public BarangayOfficial(string name, string barangay)
        {
            Name = name;
            Barangay = barangay;
        }
        public override string RoleName
        {
            get { return "Barangay Official"; }
        }
        public override void Menu()
        {
            bool running = true;
            while (running)
            {
                AnsiConsole.Clear();
                AnsiConsole.MarkupLine($"[bold blue]DEPOSITRASH - BARANGAY OFFICIAL MENU ({Markup.Escape(Barangay)}) - {Markup.Escape(Name)}[/]\n");
                string choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("Choose an option:")
                        .AddChoices(new string[]
                        {
                            "1. Update Fundraising Material Rates",
                            "2. Approve Pending Deposits",
                            "3. View Barangay Collection & Fundraising Report",
                            "4. Post Barangay Announcement",
                            "5. Change Barangay",
                            "6. Change Barangay Password",
                            "7. Log Out"
                        }));
                switch (choice[0])
                {
                    case '1':
                        UpdatePrices();
                        break;
                    case '2':
                        ApproveDisposals();
                        break;
                    case '3':
                        ViewFinanceReport();
                        break;
                    case '4':
                        PostAnnouncement();
                        break;
                    case '5':
                        ChangeBarangay();
                        break;
                    case '6':
                        ChangePassword();
                        break;
                    case '7':
                        AnsiConsole.Clear();
                        AnsiConsole.MarkupLine("[yellow]Logging out...[/]");
                        running = false;
                        break;
                }
            }
        }
        private void UpdatePrices()
        {
            int b = Data.FindBarangayIndex(Barangay);
            AnsiConsole.Clear();
            string materialChoice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title($"Current Fundraising Rates in {Markup.Escape(Barangay)}:")
                    .AddChoices(new string[]
                    {
                        $"1. Plastic: Php {Data.PlasticRates[b]:f2}/kg",
                        $"2. Paper:   Php {Data.PaperRates[b]:f2}/kg",
                        $"3. Metal:   Php {Data.MetalRates[b]:f2}/kg",
                        "4. Back"
                    }));
            if (materialChoice[0] == '4')
            {
                return;
            }
            AnsiConsole.Clear();
            double newRate = AnsiConsole.Ask<double>("Enter new fundraising rate per kg [grey](or -1 to go back)[/]:");
            if (newRate == -1)
            {
                return;
            }
            AnsiConsole.Clear();
            if (newRate < 0)
            {
                AnsiConsole.MarkupLine("[bold red]Invalid rate.[/]");
                Ui.WaitForKey();
                return;
            }
            switch (materialChoice[0])
            {
                case '1':
                    Data.PlasticRates[b] = newRate;
                    break;
                case '2':
                    Data.PaperRates[b] = newRate;
                    break;
                case '3':
                    Data.MetalRates[b] = newRate;
                    break;
            }
            AnsiConsole.MarkupLine("[bold green]Barangay fundraising rate updated successfully![/]");
            Ui.WaitForKey();
        }
        private void ApproveDisposals()
        {
            AnsiConsole.Clear();
            Table table = new Table().Border(TableBorder.Square);
            table.AddColumn("[bold]Index[/]");
            table.AddColumn("[bold]Citizen Name[/]");
            table.AddColumn("[bold]Material[/]");
            table.AddColumn("[bold]Weight (kg)[/]");
            table.AddColumn("[bold]Purpose / Reward[/]");
            bool found = false;
            for (int i = 0; i < Data.Donations.Count; i++)
            {
                Donation_Record d = Data.Donations[i];
                if (Data.SameText(d.Barangay, Barangay) && d.Status == "Pending")
                {
                    found = true;
                    table.AddRow(
                        i.ToString(),
                        Markup.Escape(d.DonorName),
                        Markup.Escape(d.MaterialType),
                        d.Weight.ToString("f2"),
                        Markup.Escape(d.RewardChoice));
                }
            }
            if (!found)
            {
                AnsiConsole.MarkupLine("[grey]No pending deposit records found for your barangay.[/]");
                Ui.WaitForKey();
                return;
            }
            AnsiConsole.Write(table);
            int index = AnsiConsole.Ask<int>("Enter index number of record to approve (or -1 to cancel):");
            if (index == -1)
            {
                return;
            }
            AnsiConsole.Clear();
            bool validIndex = index >= 0 && index < Data.Donations.Count;
            if (validIndex
                && Data.SameText(Data.Donations[index].Barangay, Barangay)
                && Data.Donations[index].Status == "Pending")
            {
                Data.Donations[index].Status = "Approved";
                FileManager.SaveAllDonations();
                AnsiConsole.MarkupLine("[bold green][[Success]] Deposit record approved![/]");
            }
            else
            {
                AnsiConsole.MarkupLine("[bold red]Invalid record selection.[/]");
            }
            Ui.WaitForKey();
        }
        private void ViewFinanceReport()
        {
            AnsiConsole.Clear();
            Table table = new Table().Border(TableBorder.Square);
            table.Title($"[bold blue]DEPOSITRASH COLLECTION & FUNDRAISING REPORT: {Markup.Escape(Barangay.ToUpper())}[/]");
            table.AddColumn("[bold]Citizen Name[/]");
            table.AddColumn("[bold]Plastic (kg / #)[/]");
            table.AddColumn("[bold]Paper (kg / #)[/]");
            table.AddColumn("[bold]Metal (kg / #)[/]");
            table.AddColumn("[bold]Total (kg / #)[/]");
            table.AddColumn("[bold]Fundraising (Php)[/]");
            List<CitizenReportSummary> summaries = new List<CitizenReportSummary>();
            double totalWeight = 0;
            double fundraisingTotal = 0;
            for (int i = 0; i < Data.Donations.Count; i++)
            {
                Donation_Record d = Data.Donations[i];
                if (Data.SameText(d.Barangay, Barangay) && d.Status == "Approved")
                {
                    double fundraisingVal = d.RewardChoice == "Fundraising Program" ? d.Cash : 0;
                    totalWeight = totalWeight + d.Weight;
                    fundraisingTotal = fundraisingTotal + fundraisingVal;
                    CitizenReportSummary existing = null;
                    for (int s = 0; s < summaries.Count; s++)
                    {
                        if (Data.SameText(summaries[s].CitizenName, d.DonorName))
                        {
                            existing = summaries[s];
                            break;
                        }
                    }
                    if (existing == null)
                    {
                        existing = new CitizenReportSummary();
                        existing.CitizenName = d.DonorName;
                        summaries.Add(existing);
                    }
                    if (Data.SameText(d.MaterialType, "Plastic Bottles"))
                    {
                        existing.PlasticWeight = existing.PlasticWeight + d.Weight;
                        existing.PlasticCount = existing.PlasticCount + 1;
                    }
                    else if (Data.SameText(d.MaterialType, "Paper/Cardboard"))
                    {
                        existing.PaperWeight = existing.PaperWeight + d.Weight;
                        existing.PaperCount = existing.PaperCount + 1;
                    }
                    else if (Data.SameText(d.MaterialType, "Metal Objects"))
                    {
                        existing.MetalWeight = existing.MetalWeight + d.Weight;
                        existing.MetalCount = existing.MetalCount + 1;
                    }
                    existing.FundraisingValue = existing.FundraisingValue + fundraisingVal;
                }
            }
            for (int s = 0; s < summaries.Count; s++)
            {
                CitizenReportSummary row = summaries[s];
                table.AddRow(
                    Markup.Escape(row.CitizenName),
                    $"{row.PlasticWeight:f2} kg ({row.PlasticCount}x)",
                    $"{row.PaperWeight:f2} kg ({row.PaperCount}x)",
                    $"{row.MetalWeight:f2} kg ({row.MetalCount}x)",
                    $"{row.TotalWeight:f2} kg ({row.TotalCount}x)",
                    row.FundraisingValue.ToString("f2"));
            }
            AnsiConsole.Write(table);
            AnsiConsole.MarkupLine($"[bold]Total Approved Weight:[/] [cyan]{totalWeight:f2} kg[/] | [bold]Total Fundraising Funds:[/] [green]Php {fundraisingTotal:f2}[/]");
            Ui.WaitForKey();
        }
        private void PostAnnouncement()
        {
            AnsiConsole.Clear();
            string message = AnsiConsole.Ask<string>("Enter announcement message [grey](or 0 to go back)[/]:");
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
                Data.Announcements.Add($"[{Barangay}] {message}");
                AnsiConsole.MarkupLine("[bold green]Announcement posted successfully![/]");
            }
            Ui.WaitForKey();
        }
        private void ChangeBarangay()
        {
            string newBarangay = Ui.SelectBarangay();
            if (newBarangay == null)
            {
                return;
            }
            int newIndex = Data.FindBarangayIndex(newBarangay);
            if (Ui.PromptPassword(newBarangay, Data.BarangayPasswords[newIndex]))
            {
                Barangay = newBarangay;
            }
        }
        private void ChangePassword()
        {
            int b = Data.FindBarangayIndex(Barangay);
            AnsiConsole.Clear();
            string newPassword = AnsiConsole.Ask<string>($"Enter new password for {Markup.Escape(Barangay)} [grey](or 0 to go back)[/]:").Trim();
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
                Data.BarangayPasswords[b] = newPassword;
                FileManager.SavePasswords();
                AnsiConsole.MarkupLine($"[bold green]Password for {Markup.Escape(Barangay)} updated successfully![/]");
            }
            Ui.WaitForKey();
        }
    }
}