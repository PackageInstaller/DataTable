using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSBSectRobotCityInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSBSectRobotCityInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhU0JTZWN0Um9ib3RDaXR5SW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8ipwIKHUNvbmZpZ0RhdGFTQlNlY3RSb2JvdENpdHlJ\r\n            bmZvEgoKAklEGAIgASgFEg4KBkNpdHlJRBgDIAEoBRINCgVMZXZlbBgEIAEo\r\n            BRIQCghTdHJhdGVneRgFIAEoBRIWCg5CYXR0bGVBc3Npc3RJZBgGIAEoBRI6\r\n            ChBSb2JvdEJhdHRsZVBvd2VyGAcgAygLMiAuQmxhY2tKYWNrLkNvbmZpZ0Rh\r\n            dGEuTGV2ZWxQb3dlchI5CglDaGFySW5mb3MYCCADKAsyJi5CbGFja0phY2su\r\n            Q29uZmlnRGF0YS5EZWZlbmNlQWN0b3JJbmZvEjoKCk9yZ2FuSW5mb3MYCSAD\r\n            KAsyJi5CbGFja0phY2suQ29uZmlnRGF0YS5EZWZlbmNlT3JnYW5JbmZvYgZw\r\n            cm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSBSectRobotCityInfo), ConfigDataSBSectRobotCityInfo.Parser, new string[8] { "ID", "CityID", "Level", "Strategy", "BattleAssistId", "RobotBattlePower", "CharInfos", "OrganInfos" }, null, null, null)
		}));
	}
}
