using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPVPLobbyRoomTagInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPVPLobbyRoomTagInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiNDb25maWdEYXRhUFZQTG9iYnlSb29tVGFnSW5mby5wcm90bxIUQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\n            dGFEZWZpbmUucHJvdG8i/wEKHUNvbmZpZ0RhdGFQVlBMb2JieVJvb21UYWdJ\n            bmZvEgoKAklEGAIgASgFEjwKEFJvb21UYWdDb25kaXRpb24YAyADKAsyIi5C\n            bGFja0phY2suQ29uZmlnRGF0YS5UYWdDb25kaXRpb24SQQoLQmF0dGxlTW9k\n            ZXMYBCADKA4yLC5CbGFja0phY2suQ29uZmlnRGF0YS5QVlBMb2JieUJhdHRs\n            ZU1vZGVUeXBlEhIKClRhZ0NvbG9ySWQYBSABKAUSDwoHR3JvdXBJZBgGIAEo\n            BRIVCg1UYWdOYW1lU3RyS2V5GAcgASgJEhUKDVRhZ0Rlc2NTdHJLZXkYCCAB\n            KAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPVPLobbyRoomTagInfo), ConfigDataPVPLobbyRoomTagInfo.Parser, new string[7] { "ID", "RoomTagCondition", "BattleModes", "TagColorId", "GroupId", "TagNameStrKey", "TagDescStrKey" }, null, null, null)
		}));
	}
}
