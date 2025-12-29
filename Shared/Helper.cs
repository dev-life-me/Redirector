using NanoidDotNet;

namespace Shared
{
    public class Helper
    {
        public static string RandomCode(int length)
        {
            return Nanoid.Generate(size : length);
        }
    }
}
