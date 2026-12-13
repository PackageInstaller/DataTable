using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSelfBuildSectRecycleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSelfBuildSectRecycleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CihDb25maWdEYXRhU2VsZkJ1aWxkU2VjdFJlY3ljbGVJbmZvLnByb3RvEhRC\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\n            U3ViRGF0YURlZmluZS5wcm90byJmCiJDb25maWdEYXRhU2VsZkJ1aWxkU2Vj\n            dFJlY3ljbGVJbmZvEgoKAklEGAIgASgFEjQKDFJlY3ljbGVJdGVtcxgDIAMo\n            CzIeLkJsYWNrSmFjay5Db25maWdEYXRhLkl0ZW1JbmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSelfBuildSectRecycleInfo), ConfigDataSelfBuildSectRecycleInfo.Parser, new string[2] { "ID", "RecycleItems" }, null, null, null)
		}));
	}
}
