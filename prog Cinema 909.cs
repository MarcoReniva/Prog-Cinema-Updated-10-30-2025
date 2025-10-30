using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] seat = { "A1", "A2", "A3", "A4", "A5", "A6", "A7", "A8", "A9", "A10" };
            string[] seat2 = { "B1", "B2", "B3", "B4", "B5", "B6", "B7", "B8", "B9", "B10" };
            string[] seat3 = { "C1", "C2", "C3", "C4", "C5", "C6", "C7", "C8", "C9", "C10" };

            string[] gorge = { "A1", "A2", "A3", "A4", "A5", "A6", "A7", "A8", "A9", "A10" };
            string[] gorge2 = { "B1", "B2", "B3", "B4", "B5", "B6", "B7", "B8", "B9", "B10" };
            string[] gorge3 = { "C1", "C2", "C3", "C4", "C5", "C6", "C7", "C8", "C9", "C10" };

            string[] violet = { "A1", "A2", "A3", "A4", "A5", "A6", "A7", "A8", "A9", "A10" };
            string[] violet2 = { "B1", "B2", "B3", "B4", "B5", "B6", "B7", "B8", "B9", "B10" };
            string[] violet3 = { "C1", "C2", "C3", "C4", "C5", "C6", "C7", "C8", "C9", "C10" };

            string[] silent = { "A1", "A2", "A3", "A4", "A5", "A6", "A7", "A8", "A9", "A10" };
            string[] silent2 = { "B1", "B2", "B3", "B4", "B5", "B6", "B7", "B8", "B9", "B10" };
            string[] silent3 = { "C1", "C2", "C3", "C4", "C5", "C6", "C7", "C8", "C9", "C10" };

            string[] tunnel = { "A1", "A2", "A3", "A4", "A5", "A6", "A7", "A8", "A9", "A10" };
            string[] tunnel2 = { "B1", "B2", "B3", "B4", "B5", "B6", "B7", "B8", "B9", "B10" };
            string[] tunnel3 = { "C1", "C2", "C3", "C4", "C5", "C6", "C7", "C8", "C9", "C10" };

            int menu = 0;
            string seats = "";
            int ticketprice = 12;
            int seatCount = 0;
            string moviename = "";
            int timeselect = 0;
            bool validseat = false;
            bool bookmovie = false;
            bool pickseat = false;
            int movieselected = 0;
            string chosenseat = "";
            Console.WriteLine("============================");
            Console.WriteLine("       Vermillio CINEMA       ");
            Console.WriteLine("============================");

            Console.WriteLine("[1] Customer:");
            Console.WriteLine("[2] Exit: ");


            while (!bookmovie)
            {

                Console.Write("\nEnter Choice: ");
                menu = Convert.ToInt32(Console.ReadLine());

                Console.Clear();
                switch (menu)
                {

                    case 1:
                        Console.WriteLine("==========================================================");
                        Console.WriteLine("[1] The Gorge");
                        Console.WriteLine("[2] Violet Evergarden The Movie");
                        Console.WriteLine("[3] A Silent Voice");
                        Console.WriteLine("[4] The Tunnel to Summer, the Exit of Goodbyes (2022)");
                        Console.WriteLine("==========================================================");
                        
                        Console.Write("Choose a Movie: ");
                        movieselected = Convert.ToInt32(Console.ReadLine());
                        Console.Clear();
                        if (movieselected == 1)
                        {
                            Console.WriteLine("Showing Time for: [The Gorge] ");
                            Console.WriteLine("1. 8:00am - $100");
                            Console.WriteLine("2. 12:00pm - $9");
                            Console.WriteLine("3. 4:00pm - $7");

                        }
                        else if (movieselected == 2)
                        {
                            Console.WriteLine("Showing Time: Violet Evergarden The Movie");
                            Console.WriteLine("1. 9:00am - $15");
                            Console.WriteLine("2. 11:00am - $12");
                        }
                        else if (movieselected == 3)
                        {
                            Console.WriteLine("Showing Time: A Silent Voice");
                            Console.WriteLine("1. 4:00am - $10");
                            Console.WriteLine("2. 6:00am - $9");
                            Console.WriteLine("3. 10:00am - $11");
                        }
                        else if (movieselected == 4)
                        {
                            Console.WriteLine("Showing Time: The Tunnel to Summer, the Exit of Goodbyes (2022)");
                            Console.WriteLine("1. 7:30am - $11");
                            Console.WriteLine("2. 9:00am - $12");
                            Console.WriteLine("3. 12:00pm - $15");
                        }
                        else 
                        {
                            Console.WriteLine("Enter valid Number (1 - 4) only: ");
                            continue; //asks the user again
                        }

                        seat = null;
                        seat2 = null;
                        seat3 = null;

                        if (movieselected == 1)
                        {
                            moviename = "The Gorge";
                            seat = gorge;
                            seat2 = gorge2;
                            seat3 = gorge3;
                        }
                        if (movieselected == 2)
                        {
                            moviename = "Violet Evergarden The Movie";
                            seat = violet;
                            seat2 = violet2;
                            seat3 = violet3;
                        }
                        if (movieselected == 3)
                        {
                            moviename = "Silent Voice ";
                            seat = silent;
                            seat2 = silent2;
                            seat3 = silent3;
                        }
                        else if (movieselected == 4)
                        {
                            moviename = "The Tunnel to Summer, the Exit of Goodbyes (2022)";
                            seat = tunnel;
                            seat2 = tunnel2;
                            seat3 = tunnel3;
                        }
                        bookmovie = true;// an exit for when the user enters a valid movie 
                        pickseat = true;
                        break;
                    case 2:
                        Console.WriteLine("You have exited!");
                        return;
                    default:
                        Console.Write("Invalid Number Pls enter either 1 for customer or 2 to exit: ");
                        continue;


                }
                Console.WriteLine();
                Console.Write("Enter Selected Time e.g (1 or 2 or 3):");
                timeselect = Convert.ToInt32(Console.ReadLine());
             
                if (movieselected == 1 && timeselect == 1)
                {
                    moviename = "The Gorge";
                    ticketprice = 100;

                }
                else if (movieselected == 1 && timeselect == 2)
                {
                    moviename = "The Gorge";
                    ticketprice = 9;
                }
                else if (movieselected == 1 && timeselect == 3)
                {
                    moviename = "The Gorge";
                    ticketprice = 7;
                }
                if (movieselected == 2 && timeselect == 1)
                {
                    moviename = "Violet Evergarden The Movie";
                    ticketprice = 15;

                }
                else if (movieselected == 2 && timeselect == 2)
                {
                    moviename = "Violet Evergarden The Movie";
                    ticketprice = 12;
                }
                if (movieselected == 3 && timeselect == 1)
                {
                    moviename = "A Silent Voice";
                    ticketprice = 10;

                }
                else if (movieselected == 2 && timeselect == 2)
                {
                    moviename = "A Silent Voice";
                    ticketprice = 9;
                }
                else if (movieselected == 3 && timeselect == 3)
                {
                    moviename = "A Silent Voice";
                    ticketprice = 11;
                }
                if (movieselected == 4 &&  timeselect == 1)
                {
                    moviename = "The Tunnel to Summer, the Exit of Goodbyes (2022)";
                    ticketprice = 11;
                }
                else if (movieselected == 4 && timeselect == 2)
                {
                    moviename = "The Tunnel to Summer, the Exit of Goodbyes (2022)";
                    ticketprice = 12;
                }
                else if (movieselected == 4 && timeselect == 3)
                {
                    moviename = " The Tunnel to Summer, the Exit of Goodbyes (2022)";
                    ticketprice = 15;
                }

                    while (pickseat)
                    {
                        validseat = false; // reset before each new seat choice

                        Console.WriteLine("=======================Screen=====================");
                        Console.WriteLine();
                        for (int i = 0; i < 10; i++)
                            Console.Write("[" + seat[i] + "] ");
                        Console.WriteLine("\n");
                        for (int i = 0; i < 10; i++)
                            Console.Write("[" + seat2[i] + "] ");
                        Console.WriteLine("\n");
                        for (int i = 0; i < 10; i++)
                            Console.Write("[" + seat3[i] + "] ");
                        Console.WriteLine();
                        Console.WriteLine("====================================================");
                        Console.Write("Choose a seat: ");
                        chosenseat = Console.ReadLine();

                        // Check and replace seat
                        for (int i = 0; i < 10; i++)
                        {
                            if (chosenseat == seat[i])
                            {
                                seat[i] = "X";
                                validseat = true;
                                seatCount++;
                                break;
                            }
                            else if (chosenseat == seat2[i])
                            {
                                seat2[i] = "X";
                                validseat = true;
                                seatCount++;
                                break;
                            }
                            else if (chosenseat == seat3[i])
                            {
                                seat3[i] = "X";
                                validseat = true;
                                seatCount++;
                                break;
                            }
                            else if (chosenseat == "X")
                            {
                                Console.WriteLine("Enter a Available seat number:"); // if user 
                                break;
                            }
                        }

                        if (!validseat)
                        {
                            Console.WriteLine("Enter a valid seat number.");
                            continue; // skip asking again if invalid
                        }
                        else
                        {
                            Console.WriteLine($"Chosen Seat: {chosenseat}");
                        }
                        if (seats == "")
                        {
                            seats = chosenseat; // if seats <2 it prints just that seat
                        }
                        else
                        {
                            seats += ", " + chosenseat; // Combines or group the seats that was chosen by the user if its 2 or more
                        }


                        Console.Write("Will you choose another seat? (y/n): ");
                        string decide = Console.ReadLine().ToLower();

                        if (decide == "n")
                        {
                            Console.WriteLine("\nFinal Seat Plan:");
                            Console.WriteLine("=======================Screen=====================");
                            for (int i = 0; i < 10; i++)
                                Console.Write("[" + seat[i] + "] ");
                            Console.WriteLine("\n");
                            for (int i = 0; i < 10; i++)
                                Console.Write("[" + seat2[i] + "] ");
                            Console.WriteLine("\n");
                            for (int i = 0; i < 10; i++)
                                Console.Write("[" + seat3[i] + "] ");
                            Console.WriteLine();
                            Console.WriteLine("====================================================");

                            pickseat = false; // exit loop
                        }



                    }
                double total = ticketprice * seatCount;
                Console.WriteLine("=============Receipt================");
                Console.WriteLine($"Movie Selected: {moviename}");
                Console.WriteLine($"Price: ${ticketprice} ");
                Console.WriteLine($"Seats Booked: {seats} ");
                Console.WriteLine($"Total Price: ${total} ");
                Console.WriteLine("====================================");





            }

        }
    }
}
