using HelpdeskPatchDemo;

var dataDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Week6HelpdeskDemo");
var ticketPath = Path.Combine(dataDirectory, "tickets.csv");
Directory.CreateDirectory(dataDirectory);
Console.WriteLine("Week 6 Helpdesk CSV patch demo (sample console harness)");
Console.WriteLine("1) Add sample ticket  2) List tickets  3) Exit");
while (true)
{
    Console.Write("> ");
    var choice = Console.ReadLine();
    try
    {
        if (choice == "1")
        {
            Console.Write("User: "); var user = Console.ReadLine() ?? "";
            Console.Write("Title: "); var title = Console.ReadLine() ?? "";
            CsvTicketStore.Append(ticketPath, new Ticket(user, title, "OPEN"));
            Console.WriteLine("Saved.");
        }
        else if (choice == "2")
        {
            foreach (var ticket in CsvTicketStore.ReadAll(ticketPath))
                Console.WriteLine($"{ticket.Title} [{ticket.Status}] by {ticket.User}");
        }
        else if (choice == "3") break;
        else Console.WriteLine("Choose 1, 2, or 3.");
    }
    catch (IOException) { Console.WriteLine("The ticket file could not be read or saved."); }
    catch (UnauthorizedAccessException) { Console.WriteLine("Access to the ticket folder was denied."); }
    catch (FormatException) { Console.WriteLine("A ticket record is malformed; it was not displayed."); }
}
