using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSBSectAutoFormationInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSBSectAutoFormationInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhU0JTZWN0QXV0b0Zvcm1hdGlvbkluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIooBCiFDb25maWdEYXRhU0JTZWN0QXV0b0Zv\r\n            cm1hdGlvbkluZm8SCgoCSUQYAiABKAUSFQoNQmF0dGxlU2NlbmVJZBgDIAEo\r\n            BRJCChFBdXRvRm9ybWF0aW9uTGlzdBgEIAMoCzInLkJsYWNrSmFjay5Db25m\r\n            aWdEYXRhLkF1dG9Gb3JtYXRpb25JbmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSBSectAutoFormationInfo), ConfigDataSBSectAutoFormationInfo.Parser, new string[3] { "ID", "BattleSceneId", "AutoFormationList" }, null, null, null)
		}));
	}
}
