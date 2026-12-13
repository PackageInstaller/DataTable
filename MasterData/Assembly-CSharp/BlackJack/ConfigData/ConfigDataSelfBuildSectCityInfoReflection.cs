using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSelfBuildSectCityInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSelfBuildSectCityInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiVDb25maWdEYXRhU2VsZkJ1aWxkU2VjdENpdHlJbmZvLnByb3RvEhRCbGFj\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\n            RGF0YURlZmluZS5wcm90byK5AQofQ29uZmlnRGF0YVNlbGZCdWlsZFNlY3RD\n            aXR5SW5mbxIKCgJJRBgCIAEoBRISCgpJbml0VW5sb2NrGAMgASgIEg4KBk1v\n            cmFsZRgEIAEoBRIVCg1CYXR0bGVTY2VuZUlkGAUgASgFEhMKC1dpblJld2Fy\n            ZElkGAYgASgFEhQKDEZhaWxSZXdhcmRJZBgHIAEoBRIQCghNYXhMZXZlbBgI\n            IAEoBRISCgpOYW1lU3RyS2V5GAkgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSelfBuildSectCityInfo), ConfigDataSelfBuildSectCityInfo.Parser, new string[8] { "ID", "InitUnlock", "Morale", "BattleSceneId", "WinRewardId", "FailRewardId", "MaxLevel", "NameStrKey" }, null, null, null)
		}));
	}
}
