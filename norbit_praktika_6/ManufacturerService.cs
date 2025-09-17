using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Protocols;



namespace norbit_praktika_6
{
    class ManufacturerService
    {
        private readonly string _connectionString;

        public ManufacturerService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["AutoSalonConnection"].ConnectionString;

        }

        public async Task Create(Manufacturer manufacturer)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string sqlExpression = "INSERT INTO Manufacturer (ManufacturerID, Name, Country, Website) VALUES (@id, @name, @country, @website)";
                SqlCommand command = new SqlCommand(sqlExpression, connection);

                manufacturer.ManufacturerID = Guid.NewGuid();

                SqlParameter guidParam = new SqlParameter("@id", manufacturer.ManufacturerID);
                command.Parameters.Add(guidParam);

                SqlParameter nameParam = new SqlParameter("@name", manufacturer.Name);
                command.Parameters.Add(nameParam);

                SqlParameter countryParam = new SqlParameter("@country", manufacturer.Country);
                command.Parameters.Add(countryParam);

                SqlParameter websiteParam = new SqlParameter("@website", manufacturer.Website);
                command.Parameters.Add(websiteParam);

                await command.ExecuteNonQueryAsync();
                Console.WriteLine("Производитель создан");
            }
        }

        public async Task Read()
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string sqlExpression = "SELECT * FROM Manufacturer";
                SqlCommand command = new SqlCommand(sqlExpression, connection);

                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {

                    if (reader.HasRows)
                    {
                        string column1 = reader.GetName(0);
                        string column2 = reader.GetName(1);
                        string column3 = reader.GetName(2);
                        string column4 = reader.GetName(3);


                        Console.WriteLine($"{column1}\t\t\t\t{column2}\t{column3}\t{column4}");

                        while (await reader.ReadAsync())
                        {
                            Guid id = reader.GetGuid(0);
                            object name = reader["Name"];
                            object country = reader["Country"];
                            object website = reader["Website"];

                            Console.WriteLine($"{id} \t{name} \t{country} \t{website}");

                        }
                    }
                }
            }
        }

        public async Task Update(Manufacturer manufacturer, string oldname)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string sqlExpression = "UPDATE Manufacturer SET Name = @newname, Country = @country, Website = @website WHERE Name = @oldname ";
                SqlCommand command = new SqlCommand(sqlExpression, connection);


                SqlParameter nameParam = new SqlParameter("@newname", manufacturer.Name);
                command.Parameters.Add(nameParam);

                SqlParameter countryParam = new SqlParameter("@country", manufacturer.Country);
                command.Parameters.Add(countryParam);

                SqlParameter websiteParam = new SqlParameter("@website", manufacturer.Website);
                command.Parameters.Add(websiteParam);

                SqlParameter oldnameParam = new SqlParameter("@oldname", oldname);
                command.Parameters.Add(oldnameParam);

                int updated = await command.ExecuteNonQueryAsync();
                if (updated > 0)
                {
                    Console.WriteLine($"Обновлено объектов: {updated}");
                }
                else
                {
                    Console.WriteLine("Производитель не найден");
                }
            }
        }

        public async Task Delete(string name)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string sqlExpression = "DELETE FROM Manufacturer WHERE Name = @name";
                SqlCommand command = new SqlCommand(sqlExpression, connection);
                SqlParameter nameParam = new SqlParameter("@name", name);
                command.Parameters.Add(nameParam);

                int deleted = await command.ExecuteNonQueryAsync();

                if (deleted > 0)
                {
                    Console.WriteLine($"Удалено объектов: {deleted}");
                }
                else
                {
                    Console.WriteLine("Производитель не найден");
                }
                
            }

        }
    }
}
