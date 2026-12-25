using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRiftSectionExtInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRiftSectionExtInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhUmlmdFNlY3Rpb25FeHRJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byLqAQocQ29uZmlnRGF0YVJpZnRTZWN0aW9uRXh0SW5m\r\n            bxIKCgJJRBgCIAEoBRI3CgpVbmxvY2tDb25kGAMgAygLMiMuQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5mbxISCgpQcmVTZWN0aW9uGAQgASgF\r\n            EhkKEURheXNTaW5jZUFjdGl2aXR5GAUgASgFEhEKCUNoYXB0ZXJJZBgGIAEo\r\n            BRJDCghTaG93VHlwZRgHIAEoDjIxLkJsYWNrSmFjay5Db25maWdEYXRhLlVu\r\n            cmVhbFNlYUxldmVsSW5mb3RTaG93VHlwZWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRiftSectionExtInfo), ConfigDataRiftSectionExtInfo.Parser, new string[6] { "ID", "UnlockCond", "PreSection", "DaysSinceActivity", "ChapterId", "ShowType" }, null, null, null)
		}));
	}
}
