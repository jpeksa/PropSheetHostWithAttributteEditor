using System;
using System.Collections.Generic;
using System.Text;

namespace PropSheetHostWithAttributteEditor.Helpers
{
    internal static class DNParser
    {
        public static string GetDomainDNSFromObjectDN(string distinguishedName)
        {
            var acomp = GetDNComponents(distinguishedName);
            int iDomainComponentFounds = 0;
            for (var i = acomp.Length - 1; i >= 0; i--)
            {
                if (String.Compare(acomp[i].Name, "DC", StringComparison.InvariantCultureIgnoreCase) != 0)
                    break;
                iDomainComponentFounds++;
            }

            var sb = new StringBuilder();
            for (int i = acomp.Length - iDomainComponentFounds; i < acomp.Length; i++)
                sb.Append(acomp[i].Value + ".");

            if (sb.Length > 0)
                sb.Length--;

            return (sb.ToString());
        }

        class Component
        {
            public string Name { get; private set; }
            public string Value { get; private set; }

            public Component(string name, string value)
            {
                Name = name;
                Value = value;
            }
        }

        static Component[] GetDNComponents(string distinguishedName)
        {
            var asComponentArray = SplitComponents(distinguishedName, ',');
            var retValue = new List<Component>(asComponentArray.GetLength(0));

            foreach(var cmp in asComponentArray)
            {
                var nameValueArray = SplitComponents(cmp, '=');
                if (nameValueArray.Length != 2)
                    throw new ArgumentException("InvalidDNFormat", "distinguishedName");

                nameValueArray[0] = nameValueArray[0].Trim();
                nameValueArray[1] = nameValueArray[1].Trim();
                if ((nameValueArray[0].Length == 0) || (nameValueArray[1].Length == 0))
                    throw new ArgumentException("InvalidDNFormat", "distinguishedName");

                retValue.Add(new Component(nameValueArray[0], nameValueArray[1]));
            }
            return (retValue.ToArray());
        }

        static string[] SplitComponents(string distinguishedName, char delim)
        {
            const char quote = '"';
            const char backSlash = '\\';
            var startIndex = 0;
            var isInQuote = false;
            var components = new List<string>();

            for (int i = 0; i < distinguishedName.Length; i++)
            {
                var ch = distinguishedName[i];
                if (ch == quote)
                    isInQuote = !isInQuote;
                else
                {
                    if (ch == backSlash)
                    {
                        if (i < (distinguishedName.Length - 1))
                            i++;
                    }
                    else
                    {
                        if (!isInQuote && (ch == delim))
                        {
                            components.Add(distinguishedName.Substring(startIndex, i - startIndex));
                            startIndex = i + 1;
                        }
                    }
                }

                if (i == (distinguishedName.Length - 1))
                {
                    if (isInQuote)
                        throw new ArgumentException($"InvalidDNFormat ({distinguishedName})", nameof(distinguishedName));

                    components.Add(distinguishedName.Substring(startIndex, (i - startIndex) + 1));
                }
            }
            return (components.ToArray());
        }



























    }
}
