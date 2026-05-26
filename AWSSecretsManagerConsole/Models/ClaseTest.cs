namespace AWSSecretsManagerConsole.Models
{
    public class ClaseTest
    {
        private KeyModel keys;

        public ClaseTest(KeyModel keys)
        {
            this.keys = keys;
        }

        public string GetApiKey()
        {
            return this.keys.Api;
        }
    }
}
