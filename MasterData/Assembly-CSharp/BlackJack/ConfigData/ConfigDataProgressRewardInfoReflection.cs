using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataProgressRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataProgressRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhUHJvZ3Jlc3NSZXdhcmRJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byL5AQocQ29uZmlnRGF0YVByb2dyZXNzUmV3YXJkSW5m\r\n            bxIKCgJJRBgCIAEoBRJEChJQcm9ncmVzc1Jld2FyZFR5cGUYAyABKA4yKC5C\r\n            bGFja0phY2suQ29uZmlnRGF0YS5Qcm9ncmVzc1Jld2FyZFR5cGUSQAoQR2Ft\r\n            ZUZ1bmN0aW9uVHlwZRgEIAEoDjImLkJsYWNrSmFjay5Db25maWdEYXRhLkdh\r\n            bWVGdW5jdGlvblR5cGUSEAoIUHJvZ3Jlc3MYBSADKAUSDwoHUmV3YXJkcxgG\r\n            IAMoBRISCgpBY3Rpdml0eUlEGAcgASgFEg4KBk1haWxJZBgIIAEoBWIGcHJv\r\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataProgressRewardInfo), ConfigDataProgressRewardInfo.Parser, new string[7] { "ID", "ProgressRewardType", "GameFunctionType", "Progress", "Rewards", "ActivityID", "MailId" }, null, null, null)
		}));
	}
}
