using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
namespace Trash_to_Fundraising
{
    class Program
    {
        static User Login(char role, string name)
        {
            switch (role)
            {
                case '1':
                    string citizenBarangay = Ui.SelectBarangay();
                    if (citizenBarangay == null)
                    {
                        return null;
                    }
                    return new Citizen(name, citizenBarangay);
                case '2':
                    string officialBarangay = Ui.SelectBarangay();
                    if (officialBarangay == null)
                    {
                        return null;
                    }
                    int b = Data.FindBarangayIndex(officialBarangay);
                    if (Ui.PromptPassword(officialBarangay, Data.BarangayPasswords[b]))
                    {
                        return new BarangayOfficial(name, officialBarangay);
                    }
                    return null;
                case '3':
                    if (Ui.PromptPassword("Mayor", Data.MayorPassword))
                    {
                        return new Mayor(name);
                    }
                    return null;
            }
            return null;
        }
        static void Main(string[] args)
        {
            Data.SetupDefaults();
            FileManager.CreateFolderIfMissing();
            FileManager.LoadPasswords();
            FileManager.LoadDonations();
            FileManager.LoadClaims();
            bool running = true;
            while (running)
            {
                AnsiConsole.Clear();
                string roleChoice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("SELECT USER ROLE:")
                        .AddChoices(new string[]
                        {
                            "1. Citizen",
                            "2. Barangay Official",
                            "3. Mayor",
                            "4. Exit"
                        }));
                if (roleChoice[0] == '4')
                {
                    AnsiConsole.Clear();
                    AnsiConsole.MarkupLine("[yellow]Goodbye![/]");
                    running = false;
                    continue;
                }
                AnsiConsole.Clear();
                string nameInput = AnsiConsole.Ask<string>("Enter Account Holder Name [grey](or 0 to go back)[/]:").Trim();
                if (nameInput == "0")
                {
                    continue;   
                }
                User currentUser = Login(roleChoice[0], nameInput);
                if (currentUser != null)
                {
                    AnsiConsole.Clear();
                    AnsiConsole.MarkupLine($"[bold green]Welcome, {Markup.Escape(currentUser.Name)} ({currentUser.RoleName})![/]");
                    currentUser.Menu();
                }
            }
        }
    }
}