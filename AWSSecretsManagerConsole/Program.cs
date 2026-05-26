using AWSSecretsManagerConsole.Helpers;
using AWSSecretsManagerConsole.Models;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;

Console.WriteLine("Ejemplo secretos AWS");
string miSecret = await HelperSecretManager.GetSecretAsync();
Console.WriteLine(miSecret);
//MAPEAMOS EL STRING CON NUESTRO MODEL
KeyModel model = JsonConvert.DeserializeObject<KeyModel>(miSecret);
Console.WriteLine("Mysql: " + model.Mysql);
Console.WriteLine("Bucket: " + model.Bucket);
Console.WriteLine("Api: " + model.Api);

var provider = new ServiceCollection().AddTransient<ClaseTest>().AddSingleton<KeyModel>(x => model).BuildServiceProvider();
//LA INYECCION ESTA RESUELTA Y VAMOS A COMPROBAR LA FUNCIONALIDAD DE LA CLASE TEST
var test = provider.GetService<ClaseTest>();
Console.WriteLine("Api Key: " + test.GetApiKey());

Console.WriteLine("Todo correcto");
