using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGDTribulationDialogInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGDTribulationDialogInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CidDb25maWdEYXRhR0RUcmlidWxhdGlvbkRpYWxvZ0luZm8ucHJvdG8SFEJs\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\n            dWJEYXRhRGVmaW5lLnByb3RvIsgBCiFDb25maWdEYXRhR0RUcmlidWxhdGlv\n            bkRpYWxvZ0luZm8SCgoCSUQYAiABKAUSEAoIRGlhbG9nSWQYAyABKAUSFwoP\n            Rmlyc3RQYXNzRHJvcElkGAQgASgFEjUKCFNob3dDb25kGAUgAygLMiMuQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5mbxI1CghIaWRlQ29uZBgG\n            IAMoCzIjLkJsYWNrSmFjay5Db25maWdEYXRhLkNvbmRpdGlvbkluZm9iBnBy\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGDTribulationDialogInfo), ConfigDataGDTribulationDialogInfo.Parser, new string[5] { "ID", "DialogId", "FirstPassDropId", "ShowCond", "HideCond" }, null, null, null)
		}));
	}
}
