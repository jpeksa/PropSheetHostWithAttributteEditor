using System;
using System.DirectoryServices.Protocols;

namespace PropSheetHostWithAttributteEditor.Helpers
{
    internal static class GetObjectProperties
    {
        public static (string objectClass, string name) Get(string ldapPath)
        {
            var uri = new Uri(ldapPath);
            LdapDirectoryIdentifier ldi = new LdapDirectoryIdentifier(uri.DnsSafeHost, uri.Port, true, false);
            using (LdapConnection ldpc = new LdapConnection(ldi))
            {
                ldpc.AuthType = AuthType.Negotiate;
                ldpc.Bind();

                var sr = new SearchRequest(uri.LocalPath.Substring(1), "(objectClass=*)", SearchScope.Base, new string[] { "objectClass", "name" });
                var resp = (SearchResponse)ldpc.SendRequest(sr, Program.LdapTimeout);
                if (resp.ResultCode != ResultCode.Success)
                    throw new Exception($"The SearchRequest exception: ResultCode: {resp.ResultCode} ErrorMessage: {resp.ErrorMessage}");
                
                if (resp.Entries.Count != 1)
                    throw new Exception($"Unexpected result in the SearchRequest.");

                var oc = resp.Entries[0].Attributes["objectClass"];
                var on = resp.Entries[0].Attributes.Contains("name") ? (string)resp.Entries[0].Attributes["name"][0] : String.Empty;


                return ((string)oc[oc.Count - 1], on);
            }
        }

        public static string GetConfigurationNamingContextLdapPath(string ldapPath)
        {
            var uri = new Uri(ldapPath);
            LdapDirectoryIdentifier ldi = new LdapDirectoryIdentifier(uri.DnsSafeHost, uri.Port, false, false);

            using (LdapConnection lc = new LdapConnection(ldi, null, AuthType.Anonymous))
            {
                var searchRequest = new SearchRequest("", "(objectClass=*)", SearchScope.Base);
                var sr = lc.SendRequest(searchRequest) as SearchResponse;

                return $"LDAP://{sr.Entries[0].Attributes["dnsHostName"].GetValues(typeof(string))[0]}/{sr.Entries[0].Attributes["configurationNamingContext"].GetValues(typeof(string))[0]}";
            }
        }
    }
}
