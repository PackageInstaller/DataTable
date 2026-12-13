using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTianDiZhanJiActorKillScoreInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTianDiZhanJiActorKillScoreInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci5Db25maWdEYXRhVGlhbkRpWmhhbkppQWN0b3JLaWxsU2NvcmVJbmZvLnBy\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byJFCihDb25maWdEYXRhVGlhbkRp\n            WmhhbkppQWN0b3JLaWxsU2NvcmVJbmZvEgoKAklEGAIgASgFEg0KBVNjb3Jl\n            GAMgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTianDiZhanJiActorKillScoreInfo), ConfigDataTianDiZhanJiActorKillScoreInfo.Parser, new string[2] { "ID", "Score" }, null, null, null)
		}));
	}
}
