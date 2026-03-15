using CitizenAPI.Models;

namespace CitizenAPI.Services
{
    public class CitizenService
    {
        private readonly string _csvPath;
        private readonly HttpClient _httpClient;
        private readonly ILogger<CitizenService> _logger;
        private readonly IConfiguration _configuration;

        private readonly string[] _bloodGroups = { "A+", "A-", "B+", "B-", "O+", "O-", "AB+", "AB-" };

        public CitizenService(IConfiguration configuration, ILogger<CitizenService> logger)
        {
            _configuration = configuration;
            _csvPath = configuration["CsvFilePath"] ?? "citizens.csv";
            _httpClient = new HttpClient();
            _logger = logger;
        }

        //Leer todos los ciudadanos dentro del CSV
        public List<Citizen> GetAll()
        {
            var citizens = new List<Citizen>();

            if (!File.Exists(_csvPath))
                return citizens;

            try
            {
                var lines = File.ReadAllLines(_csvPath);
                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    var parts = line.Split(",");
                    if (parts.Length < 5) continue;

                    citizens.Add(new Citizen
                    {
                        FirstName = parts[0],
                        LastName = parts[1],
                        CI = parts[2],
                        BloodGroup = parts[3],
                        PersonalAsset = parts[4]
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error reading citizens file : {msg}", ex.Message);
            }

            return citizens;
        }

        //Guardar todos los ciudadados en el CSV
        private void SaveAll(List<Citizen> citizens)
        {
            try
            {
                var lines = citizens.Select(c => string.Join(",", c.FirstName, c.LastName, c.CI, c.BloodGroup, c.PersonalAsset));
                File.WriteAllLines(_csvPath, lines);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error writing citizens file: {msg}", ex.Message);
            }
        }

        //Obtener un ciudadado por CI
        public Citizen? GetByCI(string ci)
        {
            return GetAll().FirstOrDefault(c => c.CI == ci);
        }

        //Crear un ciudadano
        public async Task<Citizen> Create (string firstName, string lastName, string ci)
        {
            var random = new Random();
            var bloodGroup = _bloodGroups[random.Next(_bloodGroups.Length)];
            var asset = await GetRandomAsset();

            var citizen = new Citizen
            {
                FirstName = firstName,
                LastName = lastName,
                CI = ci,
                BloodGroup = bloodGroup,
                PersonalAsset = asset
            };

            var citizens = GetAll();
            citizens.Add(citizen);
            SaveAll(citizens);

            _logger.LogInformation("Citizen created: {ci}", ci);
            return citizen;
        }

        //Actualizar nombre y apellido
        public bool Update(string ci, string firstName, string lastName)
        {
            var citizens = GetAll();
            var citizen = citizens.FirstOrDefault(c => c.CI == ci);

            if (citizen == null) return false;

            citizen.FirstName = firstName;
            citizen.LastName = lastName;
            SaveAll(citizens);

            _logger.LogInformation("Citizen updated: {ci}", ci);
            return true;
        }

        //Eliminar un ciudadano
        public bool Delete(string ci)
        {
            var citizens = GetAll();
            var citizen = citizens.FirstOrDefault(c => c.CI == ci);

            if (citizen == null) return false;

            citizens.Remove(citizen);
            SaveAll(citizens);

            _logger.LogInformation("Citizen deleted: {ci}", ci);
            return true;
        }

        //Llamar a la API externa y obtener un asset random
        private async Task<string> GetRandomAsset()
        {
            try
            {
                _logger.LogInformation("External API request executed");
                var url = _configuration["ExternalApi:ObjectsUrl"] ?? "https://api.restful-api.dev/objects";
                var response = await _httpClient.GetFromJsonAsync<List<ExternalObject>>(url);

                if (response == null || response.Count == 0)
                    return "Unknown Asset";

                var random = new Random();
                return response[random.Next(response.Count)].Name ?? "Unknown Asset";
            }
            catch (Exception ex)
            {
                _logger.LogError("Error calling external API: {msg}", ex.Message);
                return "Unknown Asset";
            }
        }
    }

    //Clase auxiliar para deserializar la API externa
    public class ExternalObject
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
    }

}