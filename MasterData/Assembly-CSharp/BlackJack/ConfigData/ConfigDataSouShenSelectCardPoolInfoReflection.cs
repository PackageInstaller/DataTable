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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CilDb25maWdEYXRhU291U2hlblNlbGVjdENhcmRQb29sSW5mby5wcm90bxIU\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\n            E1N1YkRhdGFEZWZpbmUucHJvdG8ikQIKI0NvbmZpZ0RhdGFTb3VTaGVuU2Vs\n            ZWN0Q2FyZFBvb2xJbmZvEgoKAklEGAIgASgFEkEKCFBvb2xUeXBlGAMgASgO\n            Mi8uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuU291U2hlblNlbGVjdENhcmRQb29s\n            VHlwZRIYChBNaW5pbXVtR3VhcmFudGVlGAQgASgFEg4KBlRpY2tldBgFIAEo\n            BRIRCglUaWNrZXROdW0YBiABKAUSDgoGR3JvdXBzGAcgAygFEg4KBlNvcnRJ\n            ZBgIIAEoBRIUCgxDYXJkUG9vbERlc2MYCSABKAUSFAoMQ2FyZFBvb2xJY29u\n            GAogASgJEhIKCk5hbWVTdHJLZXkYCyABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenSelectCardPoolInfo), ConfigDataSouShenSelectCardPoolInfo.Parser, new string[10] { "ID", "PoolType", "MinimumGuarantee", "Ticket", "TicketNum", "Groups", "SortId", "CardPoolDesc", "CardPoolIcon", "NameStrKey" }, null, null, null)
		}));
	}
}
