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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhU2VsZkJ1aWxkU2VjdENpdHlJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byK5AQofQ29uZmlnRGF0YVNlbGZCdWlsZFNlY3RD\r\n            aXR5SW5mbxIKCgJJRBgCIAEoBRISCgpJbml0VW5sb2NrGAMgASgIEg4KBk1v\r\n            cmFsZRgEIAEoBRIVCg1CYXR0bGVTY2VuZUlkGAUgASgFEhMKC1dpblJld2Fy\r\n            ZElkGAYgASgFEhQKDEZhaWxSZXdhcmRJZBgHIAEoBRIQCghNYXhMZXZlbBgI\r\n            IAEoBRISCgpOYW1lU3RyS2V5GAkgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSelfBuildSectCityInfo), ConfigDataSelfBuildSectCityInfo.Parser, new string[8] { "ID", "InitUnlock", "Morale", "BattleSceneId", "WinRewardId", "FailRewardId", "MaxLevel", "NameStrKey" }, null, null, null)
		}));
	}
}
