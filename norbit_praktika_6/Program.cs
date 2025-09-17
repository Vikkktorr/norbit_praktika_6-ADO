using System.Configuration;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Protocols;
using System.Threading.Tasks;


namespace norbit_praktika_6

{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
                Console.WriteLine("-------Создание производителя-------");
                ManufacturerService manufacturerService = new ManufacturerService();

                Manufacturer manufacturer = new Manufacturer
                {
                    Name = "Audi",
                    Country = "Германия",
                    Website = "https://www.audi.com"
                };

                await manufacturerService.Create(manufacturer);

                Console.WriteLine("-------Просмотр Производителей-------");

                await manufacturerService.Read();

                Console.WriteLine("-------Обновления производителя-------");
                Manufacturer manufacturerupd = new Manufacturer
                {
                    Name = "Lixiang",
                    Country = "Китай",
                    Website = "https://www.lixiang.com"
                };

                string nameToUpdate = "Audi";

                await manufacturerService.Update(manufacturerupd, nameToUpdate);
                await manufacturerService.Read();

                Console.WriteLine("-------Удаление производителя-------");

                string nameToDelete = "Lixiang";
                await manufacturerService.Delete(nameToDelete);
                await manufacturerService.Read();
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"Ошибка БД: {ex.Message}");
            }
        }
    }
}
        

   

