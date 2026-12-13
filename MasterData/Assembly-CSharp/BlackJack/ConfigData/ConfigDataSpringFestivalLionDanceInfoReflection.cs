using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSpringFestivalLionDanceInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSpringFestivalLionDanceInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhU3ByaW5nRmVzdGl2YWxMaW9uRGFuY2VJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byJtCiVDb25maWdEYXRhU3ByaW5nRmVz\r\n            dGl2YWxMaW9uRGFuY2VJbmZvEgoKAklEGAIgASgFEhIKClVubG9ja1RpbWUY\r\n            AyABKAMSFAoMSGlnaGVzdFNjb3JlGAQgASgFEg4KBlJld2FyZBgFIAEoBWIG\r\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSpringFestivalLionDanceInfo), ConfigDataSpringFestivalLionDanceInfo.Parser, new string[4] { "ID", "UnlockTime", "HighestScore", "Reward" }, null, null, null)
		}));
	}
}
