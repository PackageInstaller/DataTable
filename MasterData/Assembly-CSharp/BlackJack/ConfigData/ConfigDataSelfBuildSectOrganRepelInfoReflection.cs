using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSelfBuildSectOrganRepelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSelfBuildSectOrganRepelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CitDb25maWdEYXRhU2VsZkJ1aWxkU2VjdE9yZ2FuUmVwZWxJbmZvLnByb3Rv\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\n            bxoTU3ViRGF0YURlZmluZS5wcm90byKHAQolQ29uZmlnRGF0YVNlbGZCdWls\n            ZFNlY3RPcmdhblJlcGVsSW5mbxIKCgJJRBgCIAEoBRI+CgpSZXBlbEluZm9z\n            GAMgAygLMiouQmxhY2tKYWNrLkNvbmZpZ0RhdGEuU0JTZWN0T3JnYW5SZXBl\n            bEluZm8SEgoKTmFtZVN0cktleRgEIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSelfBuildSectOrganRepelInfo), ConfigDataSelfBuildSectOrganRepelInfo.Parser, new string[3] { "ID", "RepelInfos", "NameStrKey" }, null, null, null)
		}));
	}
}
