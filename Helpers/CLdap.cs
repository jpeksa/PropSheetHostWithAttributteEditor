using System;
using System.DirectoryServices.Protocols;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace PropSheetHostWithAttributteEditor.Helpers
{
    static class CLdap
    {
        public static NETLOGON_SAM_LOGON_RESPONSE_EX TryCLdap(string server, TimeSpan ldapConnectionTimeout)
        {
            try
            {
                var ldi = new LdapDirectoryIdentifier(server, 389, false, true);

                using (var lc = new LdapConnection(ldi))
                {
                    lc.Timeout = ldapConnectionTimeout;

                    var nl = NetLogon.NETLOGON_NT_VERSION_5EX | NetLogon.NETLOGON_NT_VERSION_WITH_CLOSEST_SITE | NetLogon.NETLOGON_NT_VERSION_5EX_WITH_IP;

                    var ldpaFilter = new StringBuilder();
                    ldpaFilter.Append(@"(&(DnsDomain = _)(NtVer=");
                    foreach (byte byTemp in BitConverter.GetBytes((uint)nl))
                        ldpaFilter.Append(@"\" + byTemp.ToString("X2"));

                    ldpaFilter.Append("))");

                    var sr = new SearchRequest(null, ldpaFilter.ToString(), SearchScope.Base, new string[] { "Netlogon" });

                    SearchResponse sresp = (SearchResponse)lc.SendRequest(sr);
                    var rawNetlogonSamLogonResponseExData = (byte[])sresp.Entries[0].Attributes["Netlogon"][0];


                    NETLOGON_SAM_LOGON_RESPONSE_EX nr = new NETLOGON_SAM_LOGON_RESPONSE_EX();
                    nr.Parse(rawNetlogonSamLogonResponseExData);
                    return (nr);
                }
            }
            catch
            {
                // Suppress the exception.
                return (null);
            }
        }
    }

    [Flags]
    enum NetLogon : uint
    {
        //0x00001c
        NETLOGON_NT_VERSION_1 = 0x00000001,
        NETLOGON_NT_VERSION_5 = 0x00000002,
        NETLOGON_NT_VERSION_5EX = 0x00000004,
        NETLOGON_NT_VERSION_5EX_WITH_IP = 0x00000008,
        NETLOGON_NT_VERSION_WITH_CLOSEST_SITE = 0x00000010,
        NETLOGON_NT_VERSION_AVOID_NT4EMUL = 0x01000000,
        NETLOGON_NT_VERSION_PDC = 0x10000000,
        NETLOGON_NT_VERSION_IP = 0x20000000,
        NETLOGON_NT_VERSION_LOCAL = 0x40000000,
        NETLOGON_NT_VERSION_GC = 0x80000000
    }

    enum OperationCode : ushort
    {
        LOGON_PRIMARY_QUERY = 7,
        LOGON_PRIMARY_RESPONSE = 12,
        LOGON_SAM_LOGON_REQUEST = 18,
        LOGON_SAM_LOGON_RESPONSE = 19,
        LOGON_SAM_PAUSE_RESPONSE = 20,
        LOGON_SAM_USER_UNKNOWN = 21,
        LOGON_SAM_LOGON_RESPONSE_EX = 23,
        LOGON_SAM_PAUSE_RESPONSE_EX = 24,
        LOGON_SAM_USER_UNKNOWN_EX = 25
    }

    [Flags]
    enum DsFlag : uint
    {
        DS_PDC_FLAG = 0x00000001,
        DS_GC_FLAG = 0x00000004,
        DS_LDAP_FLAG = 0x00000008,
        DS_DS_FLAG = 0x00000010,
        DS_KDC_FLAG = 0x00000020,
        DS_TIMESERV_FLAG = 0x00000040,
        DS_CLOSEST_FLAG = 0x00000080,
        DS_WRITABLE_FLAG = 0x00000100,
        DS_GOOD_TIMESERV_FLAG = 0x00000200,
        DS_NDNC_FLAG = 0x00000400,
        DS_SELECT_SECRET_DOMAIN_6_FLAG = 0x00000800,
        DS_FULL_SECRET_DOMAIN_6_FLAG = 0x00001000,
        DS_WS_FLAG = 0x00002000,
        DS_DS_8_FLAG = 0x00004000,
        DS_DS_9_FLAG = 0x00008000,
        DS_DNS_CONTROLLER_FLAG = 0x20000000,
        DS_DNS_DOMAIN_FLAG = 0x40000000,
        DS_DNS_FOREST_FLAG = 0x80000000
    }

    class NETLOGON_SAM_LOGON_RESPONSE_EX
    {
        const int LOGON_SAM_LOGON_RESPONSE_EX = 23;

        public OperationCode Opcode;
        public ushort Sbz;
        public DsFlag Flags;
        public Guid DomainGuid;
        public string DnsForestName;
        public string DnsDomainName;
        public string DnsHostName;
        public string NetbiosDomainName;
        public string NetbiosComputerName;
        public string UserName;
        public string DcSiteName;
        public string ClientSiteName;
        public byte DcSockAddrSize;
        public SocketAddress DcSockAddr;
        public string NextClosestSiteName;
        public NetLogon NtVersion;
        public ushort LmNtToken;
        public ushort Lm20Token;

        int iOffset;

        public string Dump()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("OperationCode:" + Opcode.ToString());
            sb.AppendLine("Sbz:" + Sbz.ToString());
            sb.AppendLine("Flags:" + Flags.ToString());
            sb.AppendLine("DomainGuid:" + DomainGuid.ToString());
            sb.AppendLine("DnsForestName:" + DnsForestName);
            sb.AppendLine("DnsDomainName:" + DnsDomainName);
            sb.AppendLine("DnsHostName:" + DnsHostName);
            sb.AppendLine("NetbiosDomainName:" + NetbiosDomainName);
            sb.AppendLine("NetbiosComputerName:" + NetbiosComputerName);
            sb.AppendLine("UserName:" + UserName);
            sb.AppendLine("DcSiteName:" + DcSiteName);
            sb.AppendLine("ClientSiteName:" + ClientSiteName);
            sb.AppendLine("DcSockAddrSize:" + DcSockAddrSize.ToString());
            sb.AppendLine("DcSockAddr:" + DcSockAddr.ToString());
            sb.AppendLine("NextClosestSiteName:" + NextClosestSiteName);
            sb.AppendLine("NtVersion:" + NtVersion.ToString());
            sb.AppendLine("LmNtToken:0x" + LmNtToken.ToString("X4"));
            sb.AppendLine("Lm20Token:0x" + Lm20Token.ToString("X4"));
            return (sb.ToString());
        }


        public void Parse(byte[] data)
        {
            iOffset = 0;

            Opcode = (OperationCode)BitConverter.ToUInt16(data, iOffset);
            iOffset += sizeof(ushort);
            if (Opcode != OperationCode.LOGON_SAM_LOGON_RESPONSE_EX)
                throw new Exception("Operation code LOGON_SAM_LOGON_RESPONSE_EX expected! Code:" + Opcode);

            Sbz = BitConverter.ToUInt16(data, iOffset);
            iOffset += sizeof(ushort);
            if (Sbz != 0)
                throw new Exception("Sbz must be zero! Sbz:" + Sbz.ToString());

            Flags = (DsFlag)BitConverter.ToUInt32(data, iOffset);
            iOffset += sizeof(uint);

            byte[] abGuid = new byte[16];
            Array.Copy(data, iOffset, abGuid, 0, abGuid.Length);
            DomainGuid = new Guid(abGuid);
            iOffset += 16;


            DnsForestName = ParseCompressedName(data, iOffset);
            DnsDomainName = ParseCompressedName(data, iOffset);
            DnsHostName = ParseCompressedName(data, iOffset);
            NetbiosDomainName = ParseCompressedName(data, iOffset);
            NetbiosComputerName = ParseCompressedName(data, iOffset);
            UserName = ParseCompressedName(data, iOffset);
            DcSiteName = ParseCompressedName(data, iOffset);
            ClientSiteName = ParseCompressedName(data, iOffset);

            NtVersion = (NetLogon)BitConverter.ToUInt32(data, data.Length - 8);
            if ((NtVersion & NetLogon.NETLOGON_NT_VERSION_5EX_WITH_IP) != 0)
            {
                DcSockAddrSize = data[iOffset++];

                DcSockAddr = new SocketAddress(AddressFamily.Unknown, DcSockAddrSize);
                for (int i = 0; i < DcSockAddr.Size; i++)
                    DcSockAddr[i] = data[iOffset++];
            }

            if ((NtVersion & NetLogon.NETLOGON_NT_VERSION_WITH_CLOSEST_SITE) != 0)
                NextClosestSiteName = ParseCompressedName(data, iOffset);

            // NtVersion
            iOffset += sizeof(uint);

            LmNtToken = BitConverter.ToUInt16(data, iOffset);
            iOffset += sizeof(ushort);

            Lm20Token = BitConverter.ToUInt16(data, iOffset);
            iOffset += sizeof(ushort);

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <param name="offset"></param>
        /// <returns></returns>
        /// <remarks>RFC 1035</remarks>
        string ParseCompressedName(byte[] data, int offset)
        {
            const byte CompressedFlags = 0xc0;

            StringBuilder stringBuilder = new StringBuilder();

            byte byLen = data[offset++];
            while (byLen != 0)
            {
                if (((byLen & CompressedFlags) == CompressedFlags))
                {
                    int iOffsetTemp = ((byLen & (~CompressedFlags & 0xff)) << 8) + data[offset++];
                    stringBuilder.Append(ParseCompressedName(data, iOffsetTemp));
                    byLen = 0;
                }
                else
                {
                    stringBuilder.Append(Encoding.UTF8.GetString(data, offset, byLen) + ".");
                    offset += byLen;
                    byLen = data[offset++];
                }
            }

            iOffset = offset;
            if ((stringBuilder.Length > 0) && (stringBuilder[stringBuilder.Length - 1] == '.'))
                stringBuilder.Length--;

            return (stringBuilder.ToString());
        }
    }
}
