using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataListStarIgnoreWhiteListInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataListStarIgnoreWhiteListInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhTGlzdFN0YXJJZ25vcmVXaGl0ZUxpc3RJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byIzCiVDb25maWdEYXRhTGlzdFN0YXJJ\r\n            Z25vcmVXaGl0ZUxpc3RJbmZvEgoKAklEGAIgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataListStarIgnoreWhiteListInfo), ConfigDataListStarIgnoreWhiteListInfo.Parser, new string[1] { "ID" }, null, null, null)
		}));
	}
}
