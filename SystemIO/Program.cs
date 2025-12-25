using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemIO
{
	class Program
	{
		static void SystemPause()
		{
			Console.WriteLine("Please press any key to continue. . .");
			Console.ReadKey();
		}
		static void Main(string[] args)
		{
			bool path_creation = true;
			string? path = null;

			while (path_creation) {
				try
				{
					Console.WriteLine("Enter the directory path: ");
					path = Console.ReadLine();

					if (!Directory.Exists(path))
					{
						throw new IOException("The directory doesn't exist.");
					}
					path_creation = false;
				}
				catch (IOException ex)
				{
					Console.WriteLine(ex.Message);
				}
			}

			FileManager files = new FileManager(path);

			bool running = true;

			while (running)
			{
				Console.Clear();
				Console.WriteLine($@"Current path: {files.path}
File ammount: {files.FileAmmount()}
Directory ammount: {files.DirectoryAmmount()}

1. Show files
2. Show Directories
3. Create file
4. Remove file
5. Create Directory
6. Delete Directory
7. Move back a directory
8. Move into a directory
9. Change path
10. Exit

");
				int selection = Convert.ToInt32(Console.ReadLine());
				Console.Clear();
				if (selection == 1)
				{
					Console.WriteLine("Files:\n{0}", files.FileNames());
					Console.WriteLine();
				}
				else if (selection == 2)
				{
					Console.WriteLine("Directories:\n{0}", files.DirectoryNames());
					Console.WriteLine();
				}
				else if (selection == 3)
				{
					Console.WriteLine("Enter the name of the new text file: ");
					string? name = Console.ReadLine();
					while (name == null)
					{
						Console.Clear();
						Console.WriteLine("Empty string, try again.");
						name = Console.ReadLine();
					}
					files.CreateFile(name);
				}
				else if (selection == 4)
				{
					Console.WriteLine("Enter the full name (name and file type) of the file you want to delete: ");
					string? name = Console.ReadLine();
					files.RemoveFile(name);
				}
				else if (selection == 5)
				{
					Console.WriteLine("Enter the name of the directory you wish to create: ");
					string? name = Console.ReadLine();
					files.CreateDirectory(name);
				}
				else if (selection == 6)
				{
					Console.WriteLine("Enter the name of the folder you wish to delete: ");
					string? name = Console.ReadLine();
					files.DeleteDirectory(name);
				}
				else if (selection == 7)
				{
					files.MoveBack();
				}
				else if (selection == 8)
				{
					if (files.DirectoryAmmount() != 0)
					{
						Console.WriteLine("Select a directory you want to go into: {0}", files.DirectoryNames());
						int index = Convert.ToInt32(Console.ReadLine());
						files.ChangePath(files.path + "\\" + files.dir.GetDirectories()[index-1].Name);
					}
					else
					{
						Console.WriteLine("There are no directories in this directory, maybe try using the 9th option or going back a directory?");
					}
				}
				else if (selection == 9)
				{
					Console.WriteLine("Previous path: {0}\nEnter a new path: ", files.path);
					string? new_path = Console.ReadLine();
					files.ChangePath(new_path);
				}
				else if (selection == 10) {
                    Console.WriteLine("Thank you for using this program!");
					running = false;
				}
				else
				{
					Console.WriteLine("Incorrect option!!!");
				}
				SystemPause();
            }
		}
	}
}
