namespace Security_project.Helpers
{
    public class JWTsetting
    {
        public string Audience { get; set; }
        public string Key { get; set; }
        public string Issuer { get; set; }
        public int ExpireInMinute { get; set; }
    }
}
