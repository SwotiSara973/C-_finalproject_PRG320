using System.Text.RegularExpressions;

namespace Movie_Collection_App.Helpers
{
    public static class MovieUrlHelper
    {
        public static string GetEmbedUrl(string url)
        {
            if (string.IsNullOrEmpty(url)) return url;

            // This regex finds the 11-character YouTube Video ID
            var match = Regex.Match(url, @"(?:youtu\.be\/|youtube\.com(?:\/embed\/|\/v\/|\/watch\?v=|\/watch\?.+&v=))([\w-]{11})");

            if (match.Success)
            {
                return $"https://www.youtube.com/embed/{match.Groups[1].Value}";
            }
            return url;
        }
    }
}