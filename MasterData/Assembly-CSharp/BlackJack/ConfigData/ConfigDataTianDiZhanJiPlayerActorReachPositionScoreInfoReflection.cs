using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTianDiZhanJiPlayerActorReachPositionScoreInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTianDiZhanJiPlayerActorReachPositionScoreInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Cj1Db25maWdEYXRhVGlhbkRpWmhhbkppUGxheWVyQWN0b3JSZWFjaFBvc2l0\r\n            aW9uU2NvcmVJbmZvLnByb3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29u\r\n            ZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmluZS5wcm90byJUCjdD\r\n            b25maWdEYXRhVGlhbkRpWmhhbkppUGxheWVyQWN0b3JSZWFjaFBvc2l0aW9u\r\n            U2NvcmVJbmZvEgoKAklEGAIgASgFEg0KBVNjb3JlGAMgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTianDiZhanJiPlayerActorReachPositionScoreInfo), ConfigDataTianDiZhanJiPlayerActorReachPositionScoreInfo.Parser, new string[2] { "ID", "Score" }, null, null, null)
		}));
	}
}
