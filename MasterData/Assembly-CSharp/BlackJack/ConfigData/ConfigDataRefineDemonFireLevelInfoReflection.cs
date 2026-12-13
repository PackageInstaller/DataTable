using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRefineDemonFireLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRefineDemonFireLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CihDb25maWdEYXRhUmVmaW5lRGVtb25GaXJlTGV2ZWxJbmZvLnByb3RvEhRC\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\n            U3ViRGF0YURlZmluZS5wcm90byJ6CiJDb25maWdEYXRhUmVmaW5lRGVtb25G\n            aXJlTGV2ZWxJbmZvEgoKAklEGAIgASgFEkgKFFJlZmluZURlbW9uRmlyZUxl\n            dmVsGAMgASgOMiouQmxhY2tKYWNrLkNvbmZpZ0RhdGEuUmVmaW5lRGVtb25G\n            aXJlTGV2ZWxiBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRefineDemonFireLevelInfo), ConfigDataRefineDemonFireLevelInfo.Parser, new string[2] { "ID", "RefineDemonFireLevel" }, null, null, null)
		}));
	}
}
