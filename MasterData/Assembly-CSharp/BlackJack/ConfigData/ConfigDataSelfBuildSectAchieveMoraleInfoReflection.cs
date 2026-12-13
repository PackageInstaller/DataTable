using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSelfBuildSectAchieveMoraleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSelfBuildSectAchieveMoraleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci5Db25maWdEYXRhU2VsZkJ1aWxkU2VjdEFjaGlldmVNb3JhbGVJbmZvLnBy\r\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\r\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byJGCihDb25maWdEYXRhU2VsZkJ1\r\n            aWxkU2VjdEFjaGlldmVNb3JhbGVJbmZvEgoKAklEGAIgASgFEg4KBk1vcmFs\r\n            ZRgDIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSelfBuildSectAchieveMoraleInfo), ConfigDataSelfBuildSectAchieveMoraleInfo.Parser, new string[2] { "ID", "Morale" }, null, null, null)
		}));
	}
}
