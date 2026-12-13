using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGuildDefendBattleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGuildDefendBattleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiVDb25maWdEYXRhR3VpbGREZWZlbmRCYXR0bGVJbmZvLnByb3RvEhRCbGFj\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\n            RGF0YURlZmluZS5wcm90byK+AQofQ29uZmlnRGF0YUd1aWxkRGVmZW5kQmF0\n            dGxlSW5mbxIKCgJJRBgCIAEoBRIVCg1EZWZlbmRDYW1lcmFYGAMgASgFEhUK\n            DURlZmVuZENhbWVyYVkYBCABKAUSEgoKTmFtZVN0cktleRgFIAEoCRISCgpE\n            ZXNjU3RyS2V5GAYgASgJEhsKE0RlZmVuZFdpbkNvbmRTdHJLZXkYByABKAkS\n            HAoURGVmZW5kTG9zZUNvbmRTdHJLZXkYCCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildDefendBattleInfo), ConfigDataGuildDefendBattleInfo.Parser, new string[7] { "ID", "DefendCameraX", "DefendCameraY", "NameStrKey", "DescStrKey", "DefendWinCondStrKey", "DefendLoseCondStrKey" }, null, null, null)
		}));
	}
}
