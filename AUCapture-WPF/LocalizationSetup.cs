using System.Globalization;
using System.Linq;
using Gu.Localization;
using AUCapture_WPF.Properties;

namespace AUCapture_WPF
{
    internal static class LocalizationSetup
    {
        // Gu.Localization finds satellite assemblies through a private runtime method whose signature
        // changed in .NET 10, so in a single-file app it finds no cultures. Probe the bundled
        // resources directly instead.
        public static void RegisterBundledCultures()
        {
            if (Translator.Cultures.Count > 0) return;

            foreach (var culture in CultureInfo.GetCultures(CultureTypes.NeutralCultures)
                         .Where(c => !c.Equals(CultureInfo.InvariantCulture)))
            {
                if (Resources.ResourceManager.GetResourceSet(culture, true, false) != null)
                {
                    Translator.Cultures.Add(culture);
                }
            }
        }
    }
}
