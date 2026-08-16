using System;
using System.Collections.Generic;
using System.Text;

namespace thang_s_game
{
    public class MyGame
    {
        //writemethod
        public static void StartGameHub()
        {

            //create a variable
            bool gameIsrunning = true;

            while (gameIsrunning)
            {

                Console.Clear();
                Console.ForegroundColor = ConsoleColor.DarkBlue;

                Console.WriteLine("=== ⚔️ CYBER REALM RPG ⚔️ ===");
                Console.WriteLine("1. 🛡️ Check Player Stats");
                Console.WriteLine("2. 🎲 Roll for Loot");
                Console.WriteLine("3. 🐉 Fight a Monster");
                Console.WriteLine("4. 🚪 Quit Game");
                Console.WriteLine("=============================");
                Console.ResetColor();
                Console.Write("What do you want to do? (1-4): ");

                if (int.TryParse(Console.ReadLine(), out int userChoice))
                {
                    switch (userChoice)
                    {
                        case 1:
                            Console.WriteLine("STATS: HP: 100 | Mana: 50 | Level: 5");
                            WaitForPlayer();
                            break;

                        case 4:
                            Console.WriteLine("Game Over. Saving your progress... Goodbye, Hero!");
                            gameIsrunning = false;
                            break;

                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("ERROR! Please type 1. and try again!");
                            Console.ResetColor();
                            WaitForPlayer();
                            break;
                    }


                }

            }



        }

        static void WaitForPlayer()
        {
            Console.WriteLine("\nPress Enter to return to Game Menu"); // \n start a new line
            Console.ReadKey();
        }
      

    }
}
