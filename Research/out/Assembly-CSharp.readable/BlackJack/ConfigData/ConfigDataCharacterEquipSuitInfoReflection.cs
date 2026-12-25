using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterEquipSuitInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterEquipSuitInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhQ2hhcmFjdGVyRXF1aXBTdWl0SW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8izwEKIENvbmZpZ0RhdGFDaGFyYWN0ZXJFcXVp\r\n            cFN1aXRJbmZvEgoKAklEGAIgASgFEg8KB1NlY3Rpb24YAyABKAUSPAoKUHJv\r\n            cGVydGllcxgEIAMoCzIoLkJsYWNrSmFjay5Db25maWdEYXRhLkNvbW1vblBy\r\n            b3BlcnR5SW5mbxITCgtBY3RvckJ1ZmZJZBgFIAEoBRITCgtCYXR0bGVQb3dl\r\n            chgGIAEoBRISCgpOYW1lU3RyS2V5GAcgASgJEhIKCkRlc2NTdHJLZXkYCCAB\r\n            KAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterEquipSuitInfo), ConfigDataCharacterEquipSuitInfo.Parser, new string[7] { "ID", "Section", "Properties", "ActorBuffId", "BattlePower", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
