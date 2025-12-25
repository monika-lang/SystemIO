using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace SystemIO
{
	internal class FileManager
	{
		public string path { get; set; }
		public DirectoryInfo dir { get; set; }

		public FileManager(string _path)
		{
			path = _path;
			dir = new(path);
		}

		public int DirectoryAmmount()
		{
			return dir.GetDirectories().Length;
		}

		public int FileAmmount()
		{
			return dir.GetFiles().Length;
		}

		public string DirectoryNames()
		{
			string result = string.Empty;
			DirectoryInfo[] dirs = dir.GetDirectories();
			for (int i = 0; i < dirs.Length; i++) {
				result += $"{i + 1}.{dirs[i].Name}\n";
			}
			return result;
		}

		

		public string FileNames()
		{
			string result = string.Empty;
			FileInfo[] files = dir.GetFiles();
			for (int i = 0; i < files.Length; i++)
			{
				result += $"{i+1}.\nFile Name: {files[i].Name}";
				
				
				result += $"\nFile Type: {files[i].Extension}";
				
				result += $"\nDate of Creation: {files[i].CreationTime}\n\n";

			}
			return result;
		}

		public void CreateFile(string? name)
		{
			try
			{
				using (FileStream fs = new(path + "\\" + name + ".txt", FileMode.CreateNew, FileAccess.Write))
				{
					using (StreamWriter sw = new StreamWriter(fs, Encoding.UTF8))
					{
						Console.WriteLine("Enter text you wish to write in the file: ");
						sw.WriteLine(Console.ReadLine());
						Console.Clear();
						Console.WriteLine("File Created and contents have been put in.");
					}
				}
			}
			catch (DirectoryNotFoundException)
			{
				Console.WriteLine("Path empty!");
			}

			
		}

		public void RemoveFile(string? name)
		{
			try
			{
				FileInfo file = new FileInfo(path + "\\" + name);
				if (!file.Exists)
				{
					throw new IOException("File doesn't exist.");
				}
				file.Delete();
			}
			catch (IOException ex) {
                Console.WriteLine(ex.Message);
			}
		}
		public void CreateDirectory(string? name) {
			try
			{
				DirectoryInfo temp_dir = new(dir.FullName + $"\\{name}");
				if (temp_dir.Exists)
				{
					throw new IOException("Folder already exists!");
				}
				temp_dir.Create();
			}
			catch (IOException ex)
			{
				Console.WriteLine(ex.Message);
			}
		}

		public void DeleteDirectory(string? name) {
            DirectoryInfo temp_dir = new(dir.FullName + $"\\{name}");
            if (!temp_dir.Exists)
            {
                throw new DirectoryNotFoundException("Folder doesn't exist!");
            }
            temp_dir.Delete();
        }

		public void MoveBack()
		{
			string temp = string.Empty;
			int index = -1;
			int slashes = 0;
			for (int i = path.Length; i != 0; i--)
			{
				if (path[i-1] == '\\' && slashes == 0)
				{
					index = i - 1;
					slashes++;
				}
			}
			if (index != -1 || slashes == 1) {
                bool slash = false;
                for (int i = 0; i < index; i++)
                {
					if (path[i] == '\\')
					{
						slash = true;
					}
                    temp += path[i];
                }
				if (!slash) {
					temp += "\\";
				}
                ChangePath(temp);
				
                Console.WriteLine("Path moved back 1 folder.");
				return;
            }
            Console.WriteLine("You cannot go further back!");
		}
		public void ChangePath(string? new_path)
		{
			try
			{
				if (!Directory.Exists(new_path))
				{
					throw new DirectoryNotFoundException("This path does not exist!");
				}
				path = new_path;
				dir = new DirectoryInfo(path);
			}
			catch (DirectoryNotFoundException ex) {
                Console.WriteLine(ex.Message);
			}
		}
	}
}
