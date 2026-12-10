using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
namespace Trash_to_Fundraising
{
    class Citizen : User
    {
        private const double KgPerReward = 10.0;
        private const double CashPerReward = 200.0;
        public Citizen(string name, string barangay)
        {
            Name = name;
            Barangay = barangay;
        }
        public override string RoleName
        {
            get { return "Citizen"; }
        }
        public override void Menu()
        {
            bool running = true;
            while (running)
            {
                AnsiConsole.Clear();
                AnsiConsole.MarkupLine($"[bold green]DEPOSITRASH - CITIZEN MENU ({Markup.Escape(Barangay)}) - {Markup.Escape(Name)}[/]\n");
                string choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("Choose an option:")
                        .AddChoices(new string[]
                        {
                            "1. Deposit Trash",
                            "2. Check Reward Progress & Claim",
                            "3. View Barangay Announcements",
                            "4. Change Barangay",
                            "5. Log Out"
                        }));
                switch (choice[0])
                {
                    case '1':
                        SubmitDonation();
                        break;
                    case '2':
                        CheckRewards();
                        break;
                    case '3':
                        ViewAnnouncements();
                        break;
                    case '4':
                        string newBarangay = Ui.SelectBarangay();
                        if (newBarangay != null)
                        {
                            Barangay = newBarangay;
                        }
                        break;
                    case '5':
                        AnsiConsole.Clear();
                        AnsiConsole.MarkupLine("[yellow]Logging out...[/]");
                        running = false;
                        break;
                }
            }
        }
        private void SubmitDonation()
        {
            AnsiConsole.Clear();
            int b = Data.FindBarangayIndex(Barangay);
            string materialChoice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select Material Type:")
                    .AddChoices(new string[]
                    {
                        "1. Plastic Bottles",
                        "2. Paper/Cardboard",
                        "3. Metal Objects",
                        "4. Back"
                    }));
            double selectedRate = 0;
            Recyclable_Material material = null;
            switch (materialChoice[0])
            {
                case '1':
                    selectedRate = Data.PlasticRates[b];
                    material = new Plastic(selectedRate);
                    break;
                case '2':
                    selectedRate = Data.PaperRates[b];
                    material = new Paper(selectedRate);
                    break;
                case '3':
                    selectedRate = Data.MetalRates[b];
                    material = new Metal(selectedRate);
                    break;
                case '4':
                    return;
            }
            AnsiConsole.Clear();
            double weight = AnsiConsole.Ask<double>("Enter Weight in Kilograms (kg) [grey](or 0 to go back)[/]:");
            if (weight == 0)
            {
                return;
            }
            if (weight < 0)
            {
                AnsiConsole.Clear();
                AnsiConsole.MarkupLine("[bold red]Please enter a valid positive number for weight.[/]");
                Ui.WaitForKey();
                return;
            }
            AnsiConsole.Clear();
            string purposeChoice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Choose Purpose:")
                    .AddChoices(new string[]
                    {
                        "1. Deposit for Reward (Php 200 Cash or 5kg Rice per 10kg)",
                        $"2. Community Fundraising Program (Plastic: Php {Data.PlasticRates[b]:f2}/kg, Paper: Php {Data.PaperRates[b]:f2}/kg, Metal: Php {Data.MetalRates[b]:f2}/kg)",
                        "3. Back"
                    }));
            if (purposeChoice[0] == '3')
            {
                return;
            }
            string rewardChoice = "Fundraising Program";
            double computedValue = weight * selectedRate;
            if (purposeChoice[0] == '1')
            {
                AnsiConsole.Clear();
                string rewardMenuChoice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("Select Reward Preference (10 kg = 1 Reward):")
                        .AddChoices(new string[]
                        {
                            "1. Cash Value (Php 200 per 10 kg)",
                            "2. 5kg Rice Voucher (1 per 10 kg)",
                            "3. Back"
                        }));
                switch (rewardMenuChoice[0])
                {
                    case '1':
                        rewardChoice = "Cash";
                        computedValue = (weight / KgPerReward) * CashPerReward;
                        break;
                    case '2':
                        rewardChoice = "5kg Rice";
                        computedValue = 0;
                        break;
                    case '3':
                        return;
                }
            }
            Donation_Record newRecord = new Donation_Record();
            newRecord.DonorName = Name;
            newRecord.Barangay = Barangay;
            newRecord.MaterialType = material.MaterialName;
            newRecord.Weight = weight;
            newRecord.Cash = computedValue;
            newRecord.RewardChoice = rewardChoice;
            newRecord.Status = "Pending";
            Data.Donations.Add(newRecord);
            AnsiConsole.Clear();
            try
            {
                FileManager.AppendDonation(newRecord);
                AnsiConsole.MarkupLine($"[bold green][[Success]][/] Deposited [cyan]{weight:f2} kg[/] of [yellow]{Markup.Escape(material.MaterialName)}[/] for [cyan]{Markup.Escape(rewardChoice)}[/]. Awaiting Barangay Official approval.");
            }
            catch (Exception)
            {
                AnsiConsole.MarkupLine("[bold red]Failed to write to file.[/]");
            }
            Ui.WaitForKey();
        }
        private void CheckRewards()
        {
            AnsiConsole.Clear();
            // Cash and rice rewards are tracked as two separate pools,
            // so 8kg (cash) + 2kg (rice) does NOT add up to one reward.
            double cashApproved = 0;
            double cashPending = 0;
            double riceApproved = 0;
            double ricePending = 0;
            for (int i = 0; i < Data.Donations.Count; i++)
            {
                Donation_Record d = Data.Donations[i];
                bool samePerson = Data.SameText(d.DonorName, Name);
                bool sameBarangay = Data.SameText(d.Barangay, Barangay);
                if (!samePerson || !sameBarangay)
                {
                    continue;
                }
                if (d.RewardChoice == "Cash")
                {
                    if (d.Status == "Approved")
                    {
                        cashApproved = cashApproved + d.Weight;
                    }
                    else if (d.Status == "Pending")
                    {
                        cashPending = cashPending + d.Weight;
                    }
                }
                else if (d.RewardChoice == "5kg Rice")
                {
                    if (d.Status == "Approved")
                    {
                        riceApproved = riceApproved + d.Weight;
                    }
                    else if (d.Status == "Pending")
                    {
                        ricePending = ricePending + d.Weight;
                    }
                }
            }
            string baseKey = Data.MakeClaimKey(Name, Barangay);
            string cashKey = baseKey + "|cash";
            string riceKey = baseKey + "|rice";
            int cashAvailable = Math.Max(0, (int)(cashApproved / KgPerReward) - Data.GetClaims(cashKey));
            int riceAvailable = Math.Max(0, (int)(riceApproved / KgPerReward) - Data.GetClaims(riceKey));
            double cashProgress = cashApproved % KgPerReward;
            double riceProgress = riceApproved % KgPerReward;
            Panel panel = new Panel(
                $"[bold]CASH REWARD[/] (Php {CashPerReward:f0} per {KgPerReward:f0} kg)\n" +
                $"Approved: [cyan]{cashApproved:f2} kg[/] | Progress: [yellow]{cashProgress:f2} / {KgPerReward:f2} kg[/]\n" +
                $"Claimable: [green]{cashAvailable}[/] [grey](Php {cashAvailable * CashPerReward:f2})[/] | Awaiting approval: [grey]{cashPending:f2} kg[/]\n\n" +
                $"[bold]5KG RICE REWARD[/] (1 voucher per {KgPerReward:f0} kg)\n" +
                $"Approved: [cyan]{riceApproved:f2} kg[/] | Progress: [yellow]{riceProgress:f2} / {KgPerReward:f2} kg[/]\n" +
                $"Claimable: [green]{riceAvailable}[/] | Awaiting approval: [grey]{ricePending:f2} kg[/]")
            {
                Header = new PanelHeader($"DEPOSITRASH REWARDS FOR {Markup.Escape(Name.ToUpper())}"),
                Border = BoxBorder.Square
            };
            AnsiConsole.Write(panel);
            if (cashAvailable == 0 && riceAvailable == 0)
            {
                Ui.WaitForKey();
                return;
            }
            List<string> claimChoices = new List<string>();
            if (cashAvailable > 0)
            {
                claimChoices.Add("1. Claim 1 Cash Reward (Php 200)");
            }
            if (riceAvailable > 0)
            {
                claimChoices.Add("2. Claim 1 Rice Voucher (5kg)");
            }
            claimChoices.Add("3. Back");
            string claimChoice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("\nWhat would you like to claim?")
                    .AddChoices(claimChoices));
            if (claimChoice[0] == '1')
            {
                Data.AddClaim(cashKey);
            }
            else if (claimChoice[0] == '2')
            {
                Data.AddClaim(riceKey);
            }
            else
            {
                return;
            }
            FileManager.SaveClaims();
            AnsiConsole.MarkupLine("\n[bold green][[Success]] Reward claimed successfully! Visit your barangay hall.[/]");
            Ui.WaitForKey();
        }
        private void ViewAnnouncements()
        {
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine($"[bold blue]--- ANNOUNCEMENTS FOR {Markup.Escape(Barangay.ToUpper())} ---[/]\n");
            string barangayTag = $"[{Barangay}]";
            bool anyFound = false;
            for (int i = 0; i < Data.Announcements.Count; i++)
            {
                string text = Data.Announcements[i];
                if (text.StartsWith(barangayTag) || text.StartsWith("[MAYOR BROADCAST]"))
                {
                    AnsiConsole.MarkupLine($"[bold yellow]•[/] {Markup.Escape(text)}");
                    anyFound = true;
                }
            }
            if (!anyFound)
            {
                AnsiConsole.MarkupLine("[grey]No announcements posted yet.[/]");
            }
            Ui.WaitForKey();
        }
    }
}