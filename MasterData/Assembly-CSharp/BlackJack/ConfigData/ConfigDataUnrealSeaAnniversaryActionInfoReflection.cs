using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUnrealSeaAnniversaryActionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUnrealSeaAnniversaryActionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci5Db25maWdEYXRhVW5yZWFsU2VhQW5uaXZlcnNhcnlBY3Rpb25JbmZvLnBy\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byJNCihDb25maWdEYXRhVW5yZWFs\n            U2VhQW5uaXZlcnNhcnlBY3Rpb25JbmZvEgoKAklEGAIgASgFEhUKDVVubG9j\n            a0xldmVsSWQYAyABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnrealSeaAnniversaryActionInfo), ConfigDataUnrealSeaAnniversaryActionInfo.Parser, new string[2] { "ID", "UnlockLevelId" }, null, null, null)
		}));
	}
}
