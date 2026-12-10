using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
namespace Trash_to_Fundraising
{
    static class Ui
    {
        public static void WaitForKey()
        {
            AnsiConsole.MarkupLine("\n[grey]Press any key to go back...[/]");
            Console.ReadKey(true);
        }
        public static string SelectBarangay()
        {
            AnsiConsole.Clear();
            List<string> choices = new List<string>();
            for (int i = 0; i < Data.Barangays.Length; i++)
            {
                choices.Add(Data.Barangays[i]);
            }
            choices.Add("Back");
            string selected = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("SELECT BARANGAY:")
                    .AddChoices(choices));
            if (selected == "Back")
            {
                return null;
            }
            return selected;
        }
        public static bool PromptPassword(string whoFor, string expectedPassword)
        {
            AnsiConsole.Clear();
            string typed = AnsiConsole.Ask<string>($"Enter Password for {Markup.Escape(whoFor)} [grey](or 0 to go back)[/]:").Trim();
            if (typed == "0")
            {
                return false;
            }
            if (typed == expectedPassword)
            {
                return true;
            }
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine("[bold red]Incorrect password. Access denied.[/]");
            WaitForKey();
            return false;
        }
    }
}