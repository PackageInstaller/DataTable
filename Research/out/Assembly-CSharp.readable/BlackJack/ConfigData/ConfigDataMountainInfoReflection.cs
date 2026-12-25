using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMountainInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMountainInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChxDb25maWdEYXRhTW91bnRhaW5JbmZvLnByb3RvEhRCbGFja0phY2suQ29u\r\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\r\n            ZS5wcm90byKxAQoWQ29uZmlnRGF0YU1vdW50YWluSW5mbxIKCgJJRBgCIAEo\r\n            BRIMCgROYW1lGAMgASgJEgwKBERlc2MYBCABKAkSDQoFTGV2ZWwYBSABKAUS\r\n            EAoITWF4TGV2ZWwYBiABKAUSEwoLRGFuZ2VyTGV2ZWwYByABKAUSFgoOU3Rh\r\n            cnRDaGFwdGVySWQYCCABKAUSEAoIRXhjaGFuZ2UYCSABKAUSDwoHUHJldmll\r\n            dxgKIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMountainInfo), ConfigDataMountainInfo.Parser, new string[9] { "ID", "Name", "Desc", "Level", "MaxLevel", "DangerLevel", "StartChapterId", "Exchange", "Preview" }, null, null, null)
		}));
	}
}
