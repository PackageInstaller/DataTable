using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataEquipSeparatorKongFuModuleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataEquipSeparatorKongFuModuleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci5Db25maWdEYXRhRXF1aXBTZXBhcmF0b3JLb25nRnVNb2R1bGVJbmZvLnBy\r\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\r\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byJ3CihDb25maWdEYXRhRXF1aXBT\r\n            ZXBhcmF0b3JLb25nRnVNb2R1bGVJbmZvEgoKAklEGAIgASgFEhUKDUtvbmdG\r\n            dUdyb3VwSWQYAyABKAUSFAoMQ2hhcmFjdGVySWRzGAQgAygFEhIKCk5hbWVT\r\n            dHJLZXkYBSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataEquipSeparatorKongFuModuleInfo), ConfigDataEquipSeparatorKongFuModuleInfo.Parser, new string[4] { "ID", "KongFuGroupId", "CharacterIds", "NameStrKey" }, null, null, null)
		}));
	}
}
