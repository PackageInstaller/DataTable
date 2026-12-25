using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSoulSuhunSlimModeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSoulSuhunSlimModeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhU291bFN1aHVuU2xpbU1vZGVJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byKPAQofQ29uZmlnRGF0YVNvdWxTdWh1blNsaW1N\r\n            b2RlSW5mbxIKCgJJRBgCIAEoBRIwCghNYXRlcmlhbBgDIAMoCzIeLkJsYWNr\r\n            SmFjay5Db25maWdEYXRhLkl0ZW1JbmZvEhIKCkRyb3BJdGVtSWQYBCABKAUS\r\n            GgoSRHJvcEl0ZW1Db3VudFJhdGlvGAUgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSoulSuhunSlimModeInfo), ConfigDataSoulSuhunSlimModeInfo.Parser, new string[4] { "ID", "Material", "DropItemId", "DropItemCountRatio" }, null, null, null)
		}));
	}
}
