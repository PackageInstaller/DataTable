using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUnrealSeaAnniversaryExtInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUnrealSeaAnniversaryExtInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhVW5yZWFsU2VhQW5uaXZlcnNhcnlFeHRJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byKjAQolQ29uZmlnRGF0YVVucmVhbFNl\r\n            YUFubml2ZXJzYXJ5RXh0SW5mbxIKCgJJRBgCIAEoBRIQCghWb2ljZUlkcxgD\r\n            IAMoBRIPCgdOZXdzSWRzGAQgAygFEhEKCUFjdGlvbklkcxgFIAMoBRIaChJV\r\n            bmxvY2tBY3Rpb25OZXdzSWQYBiABKAUSHAoUVW5sb2NrQWN0aW9uRGlhbG9n\r\n            SWQYByABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnrealSeaAnniversaryExtInfo), ConfigDataUnrealSeaAnniversaryExtInfo.Parser, new string[6] { "ID", "VoiceIds", "NewsIds", "ActionIds", "UnlockActionNewsId", "UnlockActionDialogId" }, null, null, null)
		}));
	}
}
