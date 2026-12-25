using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSixXuanXuDamageRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSixXuanXuDamageRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhU2l4WHVhblh1RGFtYWdlUmV3YXJkSW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8ikgEKI0NvbmZpZ0RhdGFTaXhYdWFuWHVE\r\n            YW1hZ2VSZXdhcmRJbmZvEgoKAklEGAIgASgFEg8KB0dyb3VwSWQYAyABKAUS\r\n            EgoKU3RhZ2VJbmRleBgEIAEoBRISCgpOZWVkRGFtYWdlGAUgASgFEg4KBlJl\r\n            d2FyZBgGIAEoBRIWCg5EYW1hZ2VFdmFsdWF0ZRgHIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSixXuanXuDamageRewardInfo), ConfigDataSixXuanXuDamageRewardInfo.Parser, new string[6] { "ID", "GroupId", "StageIndex", "NeedDamage", "Reward", "DamageEvaluate" }, null, null, null)
		}));
	}
}
