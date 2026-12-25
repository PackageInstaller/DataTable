using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSoulExtraCapacityInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSoulExtraCapacityInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhU291bEV4dHJhQ2FwYWNpdHlJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byJlCh9Db25maWdEYXRhU291bEV4dHJhQ2FwYWNp\r\n            dHlJbmZvEgoKAklEGAIgASgFEhUKDUV4dHJhQ2FwYWNpdHkYAyABKAUSHwoX\r\n            U291bENhcGFjaXR5V2FybmluZ0xpbmUYBCABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSoulExtraCapacityInfo), ConfigDataSoulExtraCapacityInfo.Parser, new string[3] { "ID", "ExtraCapacity", "SoulCapacityWarningLine" }, null, null, null)
		}));
	}
}
