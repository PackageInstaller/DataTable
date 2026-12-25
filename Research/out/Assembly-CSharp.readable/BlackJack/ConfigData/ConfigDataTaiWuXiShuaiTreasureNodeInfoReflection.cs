using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTaiWuXiShuaiTreasureNodeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTaiWuXiShuaiTreasureNodeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhVGFpV3VYaVNodWFpVHJlYXN1cmVOb2RlSW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iXAomQ29uZmlnRGF0YVRhaVd1WGlT\r\n            aHVhaVRyZWFzdXJlTm9kZUluZm8SCgoCSUQYAiABKAUSFAoMUmV3YXJkRHJv\r\n            cElkGAMgASgFEhAKCERpYWxvZ0lkGAQgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTaiWuXiShuaiTreasureNodeInfo), ConfigDataTaiWuXiShuaiTreasureNodeInfo.Parser, new string[3] { "ID", "RewardDropId", "DialogId" }, null, null, null)
		}));
	}
}
