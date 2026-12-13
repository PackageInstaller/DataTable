using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSelfBuildSectTuDiInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSelfBuildSectTuDiInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhU2VsZkJ1aWxkU2VjdFR1RGlJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byKUAQofQ29uZmlnRGF0YVNlbGZCdWlsZFNlY3RU\r\n            dURpSW5mbxIKCgJJRBgCIAEoBRI4CglTaGlGdVR5cGUYAyABKA4yJS5CbGFj\r\n            a0phY2suQ29uZmlnRGF0YS5TQlNlY3RTaGlUdVR5cGUSFwoPUmVwdXRhdGlv\r\n            bkxldmVsGAQgASgFEhIKCkRlc2NTdHJLZXkYBSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSelfBuildSectTuDiInfo), ConfigDataSelfBuildSectTuDiInfo.Parser, new string[4] { "ID", "ShiFuType", "ReputationLevel", "DescStrKey" }, null, null, null)
		}));
	}
}
