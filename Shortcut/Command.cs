using System.Globalization;

namespace MMLib.SHotkey
{
    public class VSCommand
    {
        public string Name { get; set; }

        public string Shortcut { get; set; }

        public string Scope { get; set; }

        public override string ToString()
        {
            return string.Format(CultureInfo.CurrentCulture, "{0} - {1}; {2}", this.Name, this.Shortcut, this.Scope);
        }
    }
}
