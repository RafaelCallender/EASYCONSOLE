using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILES.FILE_HELPER;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SECURITY_SERVICES;
using EASYPROJECT01.EASYCONSOLE.VIEW.MOVIES_VIEW.MOVIES_MAIN_VIEW;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILES.FILE_SERVICES;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILES.FILE_MANAGER;
namespace EASYPROJECT01.EASYCONSOLE.VIEW.MOVIES_VIEW.MOVIES_SELECTION_VIEW
{
    internal class Movies_Selection_View01
    {
        private static string[] data01 = new string[100];
        private static Security_Services01 Security_Serv01 = new Security_Services01();
        private static File_Helper01 File_H01 = new File_Helper01();
        private static string menu_string = "list all movies\n" +
                                            "find_movies\n" +
                                            "transfere movie files\n" +
                                            "admin movie files\n" +
                                            "select_movies\n"
                                          ;
        private static File_Servicesr01 File_S01 = new File_Servicesr01();
        private static string[] menu_array01 = menu_string.Split("\n");
        private static Dictionary<string, Action> _commands = new Dictionary<string, Action>(StringComparer.OrdinalIgnoreCase);
        private static string[] files = Directory.GetFiles(File_Helper01.movieDirectory);
        private static string fileName = string.Empty;

        public Movies_Selection_View01()
        {
            load_Selection01();
        }
        private void load_Selection_data01()
        {

            string procedure = menu_array01[int.Parse(data01[1])].Trim();
            switch (procedure)
            {
                case "list all movies":
                    _commands.Add(procedure, list_all_movies);
                    break;
                case "find_movies":
                    _commands.Add(procedure, find_movies);
                    break;
                case "transfere movie files":
                    _commands.Add(procedure, transfere_files_from_directory);
                    break;
                case "admin movie files":
                    _commands.Add(procedure, admin_files_from_directory);
                    break;
                case "select_movies":
                    _commands.Add(procedure, select_movies);
                    break;

            }
        }
        private void list_all_movies()
        {
            Console.WriteLine($"{ShowMenu01()}");
        }
        private void transfere_files_from_directory()
        {
            Console.WriteLine($"{File_S01.transfere_files_from_directory(File_Helper01.movieDirectory_projectRoot, File_Helper01.movieDirectory_projectRoot)}");
        }
        private void admin_files_from_directory()
        {
            //Console.WriteLine($"{File_S01.transfere_files_from_directory(File_Helper01.movieDirectory, File_Helper01.movieDirectory01)}";
            Console.WriteLine($"{File_Manger01.Admin_text04}");
        }
        private void select_movies()
        {

            Console.WriteLine($"Pick Movie\n"+
                              $"{ShowMenu01()}");
            data01[2] = Console.ReadLine() ?? "";
            if (Security_Serv01.empty_string(data01[2], out data01[23]) == true)
            {
                if (Security_Serv01.string_only_digit(data01[2], out data01[24]) == true)
                {
                    string fileName = files[int.Parse(data01[2].Trim())];
                    string SelectedVideoTitle = Path.GetFileNameWithoutExtension(fileName);
                    string label01 = SelectedVideoTitle;
                    Console.WriteLine($"Video ready: {fileName}");
                }
                else
                {
                    Console.WriteLine($"{data01[24]}");
                }
            }
            else
            {
                Console.WriteLine($"{data01[23]}");

            }


        }

        private void find_movies()
        {
            Console.WriteLine($"search movie");
            data01[2] = Console.ReadLine() ?? "";
            if (Security_Serv01.empty_string(data01[2], out data01[23]) == true)
            {

                string fileName = files[int.Parse(data01[2].Trim())];
                string SelectedVideoTitle = Path.GetFileNameWithoutExtension(fileName);
                string label01 = SelectedVideoTitle;
                Console.WriteLine($"Video ready: {fileName}");
            }
            else
            {
                Console.WriteLine($"{data01[23]}");

            }
        }

        private void go_back()
        {
            new Movies_Main_View01();

        }
        private string ShowMenu()
        {
            for (int i = 0; i < menu_array01.Length; i++)
            {
                data01[20] += $"{i}.){menu_array01[i]}\n";
            }
            return data01[20];
        }
        private string ShowMenu01()
        {
            for (int i = 0; i < files.Length; i++)
            {
                data01[20] += $"{i}.){files[i]}\n";
            }
            return data01[20];
        }

        private void load_Selection01()
        {
            Console.WriteLine($"{ShowMenu}");
            data01[1] = Console.ReadLine() ?? "";
            if (Security_Serv01.empty_string(data01[1], out data01[23]) == true)
            {
                if (Security_Serv01.string_only_digit(data01[1], out data01[24]) == true)
                {
                    int selection = int.Parse(data01[1].Trim());
                    int stringlength = menu_array01.Length;
                    if (selection >= 0 &&
                        selection < stringlength)
                    {
                        string key = menu_array01[selection].Trim();
                        load_Selection_data01();
                        if (_commands.TryGetValue(key, out Action action))
                        {
                            action();
                            _commands.Clear();

                        }
                        else
                        {
                            Console.WriteLine($"{key} command not found");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid selection.");
                    }

                }
                else
                {
                    Console.WriteLine(data01[24]);

                }
            }
        }
    }
}
