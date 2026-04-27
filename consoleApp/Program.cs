// librerie 
using Microsoft.Data.SqlClient;
using MQTTnet;
using MQTTnet.Client;
using System.Text;
using System.Text.Json;


class Program
{
    // Stringa di connessione al database
    static string cS = "Data Source=10.50.32.116;Initial Catalog=2iot-DHA;Persist Security Info=True;User ID=dha;Password=dha;Encrypt=False";

    static async Task Main()
    {
        // Setup MQTT
        string broker = "broker.hivemq.com";
        int porta = 1883;

        var factory = new MqttFactory();
        var client = factory.CreateMqttClient();
        var options = new MqttClientOptionsBuilder().WithTcpServer(broker, porta)
           .Build();

        // Gestore evento ricezione messaggi
        client.ApplicationMessageReceivedAsync += async e =>
        {
            try
            {
                // 1. Decodifica e Deserializzazione
                var payload = Encoding.UTF8.GetString(e.ApplicationMessage.Payload);
                var d = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(payload);

                // Funzione locale per estrarre i valori in sicurezza
                double Val(string k) => (d != null && d.ContainsKey(k) && d[k].ValueKind != JsonValueKind.Null)
                                        ? d[k].GetDouble() : 0;

                // 2. Preparazione Database
                using var conn = new SqlConnection(cS);
                await conn.OpenAsync();

                var sql = @"INSERT INTO Letture 
                            (Temperatura, Umidita, QualitaAria, Rumore, Luminosita, Latitudine, Longitudine, CO2, Pressione, DataOra) 
                            VALUES (@p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9, GETDATE())";

                using var cmd = new SqlCommand(sql, conn);

                // 3. Inizializzazione Parametri (Corretto: @p1, @p2...)
                for (int i = 1; i <= 9; i++)
                {
                    cmd.Parameters.Add($"@p{i}", System.Data.SqlDbType.Float);
                }

                // 4. Assegnazione Valori (Essenziale: associa i dati JSON ai parametri SQL)
                cmd.Parameters["@p1"].Value = Val("temp");
                cmd.Parameters["@p2"].Value = Val("umid");
                cmd.Parameters["@p3"].Value = Val("aria");
                cmd.Parameters["@p4"].Value = Val("rumore");
                cmd.Parameters["@p5"].Value = Val("lux");
                cmd.Parameters["@p6"].Value = Val("lat");
                cmd.Parameters["@p7"].Value = Val("lon");
                cmd.Parameters["@p8"].Value = Val("co2");
                cmd.Parameters["@p9"].Value = Val("pres");

                // 5. Esecuzione
                await cmd.ExecuteNonQueryAsync();

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] [DB] Inserimento Dati: OK");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] [ERRORE] {ex.Message}");
                Console.ResetColor();
            }
        };

        // Connessione al Broker
        try
        {
            await client.ConnectAsync(options);
            await client.SubscribeAsync("2iot/Nasone");

            Console.WriteLine("| Console App Nasone - Monitoraggio IoT  ");
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("| > Stato: In ascolto sul topic '2iot/Nasone'");
            Console.WriteLine("| > Premi ESC per uscire dal programma.  ");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Errore connessione Broker: {ex.Message}");
        }

        // Loop di attesa
        while (!(Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Escape))
        {
            await Task.Delay(100);
        }

        await client.DisconnectAsync();
    }
}