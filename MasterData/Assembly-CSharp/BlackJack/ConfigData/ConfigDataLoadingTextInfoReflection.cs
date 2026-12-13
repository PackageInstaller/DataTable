using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataLoadingTextInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataLoadingTextInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch9Db25maWdEYXRhTG9hZGluZ1RleHRJbmZvLnByb3RvEhRCbGFja0phY2su\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\n            ZmluZS5wcm90byJmChlDb25maWdEYXRhTG9hZGluZ1RleHRJbmZvEgoKAklE\n            GAIgASgFEh4KFkxvYWRpbmdUaXRsZVRleHRTdHJLZXkYAyABKAkSHQoVTG9h\n            ZGluZ0Rlc2NUZXh0U3RyS2V5GAQgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataLoadingTextInfo), ConfigDataLoadingTextInfo.Parser, new string[3] { "ID", "LoadingTitleTextStrKey", "LoadingDescTextStrKey" }, null, null, null)
		}));
	}
}
