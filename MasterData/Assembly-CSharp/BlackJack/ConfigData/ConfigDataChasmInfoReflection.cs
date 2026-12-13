using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataChasmInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataChasmInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChlDb25maWdEYXRhQ2hhc21JbmZvLnByb3RvEhRCbGFja0phY2suQ29uZmln\r\n            RGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmluZS5w\r\n            cm90byKcAgoTQ29uZmlnRGF0YUNoYXNtSW5mbxIKCgJJRBgCIAEoBRIQCghN\r\n            YXhQb2ludBgDIAEoBRIWCg5QbGF5ZXJNYXhQb2ludBgEIAEoBRIOCgZJdGVt\r\n            SWQYBSABKAUSFQoNRXhjaGFuZ2VQb2ludBgGIAEoBRIMCgREcm9wGAcgASgF\r\n            EhQKDFByb2dyZXNzSW5mbxgIIAMoBRIXCg9TaG93RG91YmxlUG9pbnQYCSAB\r\n            KAUSDQoFTm9kZXMYCiADKAUSFQoNU3VibWl0SXRlbU1heBgLIAEoBRIdChVP\r\n            bGRSZWdpb25Ccm9hZGNhc3RNaW4YDCABKAUSEgoKTmFtZVN0cktleRgNIAEo\r\n            CRISCgpEZXNjU3RyS2V5GA4gASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataChasmInfo), ConfigDataChasmInfo.Parser, new string[13]
			{
				"ID", "MaxPoint", "PlayerMaxPoint", "ItemId", "ExchangePoint", "Drop", "ProgressInfo", "ShowDoublePoint", "Nodes", "SubmitItemMax",
				"OldRegionBroadcastMin", "NameStrKey", "DescStrKey"
			}, null, null, null)
		}));
	}
}
