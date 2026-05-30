using System.Data;
using LumenWorks.Framework.IO.Csv;

namespace DuplicateClientsCleanup
{
    public class Helper
    {
        public static void ParseCsv(Dictionary<string, List<ClientModel>> clientDict)
        {
            ParseCsv(clientDict, @"C:\rawnew.csv");
        }

        public static void ParseCsv(Dictionary<string, List<ClientModel>> clientDict, string csvPath)
        {
            var csvTable = new DataTable();
            const char delimiter = ',';

            using (var csvReader = new CsvReader(new StreamReader(File.OpenRead(csvPath)), true, delimiter: delimiter))
            {
                csvTable.Load(csvReader);
            }

            try
            {
                for (var i = 0; i < csvTable.Rows.Count; i++)
                {
                    var reader = new ClientModel
                    {
                        ClientId = Convert.ToInt32(csvTable.Rows[i][1]),
                        FirstName = csvTable.Rows[i][2].ToString() ?? "",
                        MiddleName = csvTable.Rows[i][3].ToString() ?? "",
                        LastCorpName = csvTable.Rows[i][4].ToString() ?? "",
                        AccountNumber = csvTable.Rows[i][5].ToString() ?? "",
                        IsLinked = csvTable.Rows[i][6].ToString() ?? "",
                        LinkedAccountNumber = csvTable.Rows[i][7].ToString() ?? "",
                        TaskId = string.IsNullOrWhiteSpace(csvTable.Rows[i][8].ToString()) ? 0 : Convert.ToInt32(csvTable.Rows[i][8])
                    };

                    if (!clientDict.ContainsKey(reader.AccountNumber))
                    {
                        clientDict.Add(reader.AccountNumber, new List<ClientModel> { reader });
                    }
                    else
                    {
                        clientDict[reader.AccountNumber].Add(reader);
                    }
                }

                clientDict.Remove("");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Parsing CSV: " + ex.Message);
            }
        }

        public static bool checkSimilarNames(List<ClientModel> clientModel)
        {
            return CheckSimilarNames(clientModel);
        }

        public static bool CheckSimilarNames(List<ClientModel> clientModel)
        {
            try
            {
                foreach (var client in clientModel)
                {
                    var name = client.FirstName + client.MiddleName + client.LastCorpName;
                    name = name.TrimEnd();
                    if (name.EndsWith(','))
                    {
                        name = name.Remove(name.Length - 1);
                    }

                    client.FullName = name.ToLowerInvariant();
                }

                return clientModel.All(x => x.FullName == clientModel.First().FullName);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Cleaning Names " + ex.Message);
                return false;
            }
        }
    }
}
