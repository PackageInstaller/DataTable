using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataActivityCharacterInCampReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataActivityCharacterInCampReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhQWN0aXZpdHlDaGFyYWN0ZXJJbkNhbXAucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvItcDCiFDb25maWdEYXRhQWN0aXZpdHlDaGFy\r\n            YWN0ZXJJbkNhbXASCgoCSUQYAiABKAUSEwoLQ2hhcmFjdGVySUQYAyABKAUS\r\n            DgoGQ2FtcElkGAQgASgFEhAKCFByaW9yaXR5GAUgASgFEjwKD0FwcGVhckNv\r\n            bmRpdGlvbhgGIAMoCzIjLkJsYWNrSmFjay5Db25maWdEYXRhLkNvbmRpdGlv\r\n            bkluZm8SPwoSRGlzYXBwZWFyQ29uZGl0aW9uGAcgAygLMiMuQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5mbxJFChFWYWxpZENhbXBTbG90VHlw\r\n            ZRgIIAEoDjIqLkJsYWNrSmFjay5Db25maWdEYXRhLkFjdGl2aXR5Q2FtcFNs\r\n            b3RUeXBlEhgKEFRyaWdnZXJPcGVyYXRpb24YCSABKAUSFAoMT3BlcmF0aW9u\r\n            SURzGAogAygFEhsKE0RlZlJhbmRvbURpYWxvZ3VlSUQYCyADKAUSFgoOSW50\r\n            ZXJhY3RBY3Rpb24YDCADKAUSFQoNU3RheUFuaW1hdGlvbhgNIAEoBRIZChFE\r\n            aWFsb2d1ZVF1aXRUaXRsZRgOIAEoCRISCgpBY3Rpdml0eUlkGA8gASgFYgZw\r\n            cm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataActivityCharacterInCamp), ConfigDataActivityCharacterInCamp.Parser, new string[14]
			{
				"ID", "CharacterID", "CampId", "Priority", "AppearCondition", "DisappearCondition", "ValidCampSlotType", "TriggerOperation", "OperationIDs", "DefRandomDialogueID",
				"InteractAction", "StayAnimation", "DialogueQuitTitle", "ActivityId"
			}, null, null, null)
		}));
	}
}
