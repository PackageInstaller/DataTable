using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSBSectHuanShouResourcePointInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSBSectHuanShouResourcePointInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci9Db25maWdEYXRhU0JTZWN0SHVhblNob3VSZXNvdXJjZVBvaW50SW5mby5w\r\n            cm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUu\r\n            cHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8itQEKKUNvbmZpZ0RhdGFTQlNl\r\n            Y3RIdWFuU2hvdVJlc291cmNlUG9pbnRJbmZvEgoKAklEGAIgASgFEhAKCFNl\r\n            YXNvbklkGAMgASgFEg0KBUltYWdlGAQgASgJEhYKDlJld2FyZEluZm9MaXN0\r\n            GAUgAygFEhYKDk1heFN0b3JlQW1vdW50GAYgASgFEhcKD1VubG9ja1NlY3RM\r\n            ZXZlbBgHIAEoBRISCgpOYW1lU3RyS2V5GAggASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSBSectHuanShouResourcePointInfo), ConfigDataSBSectHuanShouResourcePointInfo.Parser, new string[7] { "ID", "SeasonId", "Image", "RewardInfoList", "MaxStoreAmount", "UnlockSectLevel", "NameStrKey" }, null, null, null)
		}));
	}
}
