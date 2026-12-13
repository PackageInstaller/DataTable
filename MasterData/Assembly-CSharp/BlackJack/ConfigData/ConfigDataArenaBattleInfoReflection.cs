using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataArenaBattleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataArenaBattleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhQXJlbmFCYXR0bGVJbmZvLnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byLxAQoZQ29uZmlnRGF0YUFyZW5hQmF0dGxlSW5mbxIKCgJJ\r\n            RBgCIAEoBRIVCg1CYXR0bGVTY2VuZUlkGAMgASgFEhEKCVdpblJld2FyZBgE\r\n            IAEoBRIVCg1EZWZlbmRDYW1lcmFYGAUgASgFEhUKDURlZmVuZENhbWVyYVkY\r\n            BiABKAUSDQoFSW1hZ2UYByABKAkSEgoKTmFtZVN0cktleRgIIAEoCRISCgpE\r\n            ZXNjU3RyS2V5GAkgASgJEhsKE0RlZmVuZFdpbkNvbmRTdHJLZXkYCiABKAkS\r\n            HAoURGVmZW5kTG9zZUNvbmRTdHJLZXkYCyABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataArenaBattleInfo), ConfigDataArenaBattleInfo.Parser, new string[10] { "ID", "BattleSceneId", "WinReward", "DefendCameraX", "DefendCameraY", "Image", "NameStrKey", "DescStrKey", "DefendWinCondStrKey", "DefendLoseCondStrKey" }, null, null, null)
		}));
	}
}
