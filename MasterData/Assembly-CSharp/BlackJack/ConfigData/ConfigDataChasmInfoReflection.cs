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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChlDb25maWdEYXRhQ2hhc21JbmZvLnByb3RvEhRCbGFja0phY2suQ29uZmln\n            RGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmluZS5w\n            cm90byKcAgoTQ29uZmlnRGF0YUNoYXNtSW5mbxIKCgJJRBgCIAEoBRIQCghN\n            YXhQb2ludBgDIAEoBRIWCg5QbGF5ZXJNYXhQb2ludBgEIAEoBRIOCgZJdGVt\n            SWQYBSABKAUSFQoNRXhjaGFuZ2VQb2ludBgGIAEoBRIMCgREcm9wGAcgASgF\n            EhQKDFByb2dyZXNzSW5mbxgIIAMoBRIXCg9TaG93RG91YmxlUG9pbnQYCSAB\n            KAUSDQoFTm9kZXMYCiADKAUSFQoNU3VibWl0SXRlbU1heBgLIAEoBRIdChVP\n            bGRSZWdpb25Ccm9hZGNhc3RNaW4YDCABKAUSEgoKTmFtZVN0cktleRgNIAEo\n            CRISCgpEZXNjU3RyS2V5GA4gASgJYgZwcm90bzM="), new FileDescriptor[2]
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
