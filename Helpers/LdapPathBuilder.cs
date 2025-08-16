using System;

namespace PropSheetHostWithAttributteEditor.Helpers
{
    internal class LdapPathBuilder
    {
        public static string Buid(string ldapPath)
        {
            var uri = new Uri(ldapPath);

            if (uri.Scheme != "ldap")
                throw new ArgumentException($"The input '{ldapPath}' is not an ldap path.", nameof(ldapPath));

            if (String.IsNullOrEmpty(uri.Host.Trim()))
                throw new ArgumentException($"Empty host name in the ldap path is not supported ({ldapPath}).", nameof(ldapPath));

            // Convert the "host name" to the domain controller name.
            var ret = CLdap.TryCLdap(uri.Host, Program.LdapTimeout);
            if ((ret is null) || (String.IsNullOrEmpty(ret.DnsHostName)))
                throw new Exception($"Cannot get the domain controller name from the host name ({ldapPath}).");

            uri = new Uri($"LDAP://{ret.DnsHostName}{uri.LocalPath}"); // LDAP must be entered in uppercase letters!!!

            return (uri.OriginalString);
        }
    }
}
