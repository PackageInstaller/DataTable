using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSBSReputationUnlockFuncInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSBSReputationUnlockFuncInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhU0JTUmVwdXRhdGlvblVubG9ja0Z1bmNJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byJNCiVDb25maWdEYXRhU0JTUmVwdXRh\r\n            dGlvblVubG9ja0Z1bmNJbmZvEgoKAklEGAIgASgFEhgKEFVubG9ja0Rlc2NT\r\n            dHJLZXkYAyABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSBSReputationUnlockFuncInfo), ConfigDataSBSReputationUnlockFuncInfo.Parser, new string[2] { "ID", "UnlockDescStrKey" }, null, null, null)
		}));
	}
}
