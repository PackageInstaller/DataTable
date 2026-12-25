using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleTreasureBoxInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleTreasureBoxInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhQmF0dGxlVHJlYXN1cmVCb3hJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byKSAQofQ29uZmlnRGF0YUJhdHRsZVRyZWFzdXJl\r\n            Qm94SW5mbxIKCgJJRBgCIAEoBRIMCgREZXNjGAMgASgJEhEKCVBvc2l0aW9u\r\n            WBgEIAEoBRIRCglQb3NpdGlvblkYBSABKAUSDgoGRHJvcElkGAYgASgFEg0K\r\n            BU1vZGVsGAcgASgJEhAKCE9wZW5UaW1lGAggASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleTreasureBoxInfo), ConfigDataBattleTreasureBoxInfo.Parser, new string[7] { "ID", "Desc", "PositionX", "PositionY", "DropId", "Model", "OpenTime" }, null, null, null)
		}));
	}
}
