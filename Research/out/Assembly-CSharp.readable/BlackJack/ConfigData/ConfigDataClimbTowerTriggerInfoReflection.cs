using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataClimbTowerTriggerInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataClimbTowerTriggerInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhQ2xpbWJUb3dlclRyaWdnZXJJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byJXCh9Db25maWdEYXRhQ2xpbWJUb3dlclRyaWdn\r\n            ZXJJbmZvEgoKAklEGAIgASgFEhYKDkJhdHRsZUxldmVsSWRzGAMgAygFEhAK\r\n            CFRyaWdnZXJzGAQgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataClimbTowerTriggerInfo), ConfigDataClimbTowerTriggerInfo.Parser, new string[3] { "ID", "BattleLevelIds", "Triggers" }, null, null, null)
		}));
	}
}
