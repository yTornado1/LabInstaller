using System.IO.Compression;

namespace  LabInstaller
{
	class MainClass
	{
		private static string tempPath = Path.Combine(Path.GetTempPath(), "labinstallertmp");
		private static string modsDirectory;
		
		private static string modDirectory;

		public static void Main(string[] args)
		{
			if (Directory.Exists(tempPath))
			{
				Directory.Delete(tempPath, true);
			}
			
			LoadData();

			if (modsDirectory == string.Empty)
			{
				Console.Clear();
				
				Console.WriteLine("Please provide the path to your mods folder.");
				modsDirectory = Console.ReadLine().Replace("\"", "");
				
				SaveData();
			}
			while (true)
			{
				Console.Clear();
					
				Console.WriteLine("Provide the path for the mod ZIP file.");
				modDirectory = Console.ReadLine().Replace("\"", "");
				InstallMod(modDirectory);
				Console.ReadKey();
			}
		}

		private static void SaveData()
		{
			File.WriteAllText("labinstaller.dat", modsDirectory);
		}

		private static void LoadData()
		{
			if (File.Exists("labinstaller.dat"))
			{
				modDirectory = File.ReadAllText("labinstaller.dat");
			}
			else
			{
				modsDirectory = string.Empty;
			}
		}

		private static void InstallMod(string modPath)
		{
			if (!Path.Exists(modPath))
			{
				Console.WriteLine("Invalid path.");
				return;
			}
			
			try
			{
				ZipFile.ExtractToDirectory(modPath, tempPath);
			}
			catch (Exception e)
			{
				Console.WriteLine("Failed to extract ZIP, are you sure you provided a ZIP?");
				return;
			}
			string dllFile = Directory.GetFiles(tempPath, "*.dll", SearchOption.AllDirectories).FirstOrDefault();

			if (dllFile != null)
			{
				string dllName = Path.GetFileName(dllFile);
				string finalPath = Path.Combine(modsDirectory, dllName);

				File.Move(dllFile, finalPath, true);
				
				Console.WriteLine($"Successfully installed {dllName}.");
			}
			else
			{
				Console.WriteLine("The mod file (.dll) could be not found.");
				return;
			}
			Directory.Delete(tempPath, true);
		}
	}
}