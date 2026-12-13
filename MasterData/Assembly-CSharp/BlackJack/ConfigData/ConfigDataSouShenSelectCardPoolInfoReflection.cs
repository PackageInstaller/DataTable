using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenSelectCardPoolInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenSelectCardPoolInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhU291U2hlblNlbGVjdENhcmRQb29sSW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8ikQIKI0NvbmZpZ0RhdGFTb3VTaGVuU2Vs\r\n            ZWN0Q2FyZFBvb2xJbmZvEgoKAklEGAIgASgFEkEKCFBvb2xUeXBlGAMgASgO\r\n            Mi8uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuU291U2hlblNlbGVjdENhcmRQb29s\r\n            VHlwZRIYChBNaW5pbXVtR3VhcmFudGVlGAQgASgFEg4KBlRpY2tldBgFIAEo\r\n            BRIRCglUaWNrZXROdW0YBiABKAUSDgoGR3JvdXBzGAcgAygFEg4KBlNvcnRJ\r\n            ZBgIIAEoBRIUCgxDYXJkUG9vbERlc2MYCSABKAUSFAoMQ2FyZFBvb2xJY29u\r\n            GAogASgJEhIKCk5hbWVTdHJLZXkYCyABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenSelectCardPoolInfo), ConfigDataSouShenSelectCardPoolInfo.Parser, new string[10] { "ID", "PoolType", "MinimumGuarantee", "Ticket", "TicketNum", "Groups", "SortId", "CardPoolDesc", "CardPoolIcon", "NameStrKey" }, null, null, null)
		}));
	}
}
