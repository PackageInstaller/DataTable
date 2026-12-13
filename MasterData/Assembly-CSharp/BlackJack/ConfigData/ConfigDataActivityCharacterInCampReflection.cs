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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CidDb25maWdEYXRhQWN0aXZpdHlDaGFyYWN0ZXJJbkNhbXAucHJvdG8SFEJs\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\n            dWJEYXRhRGVmaW5lLnByb3RvItcDCiFDb25maWdEYXRhQWN0aXZpdHlDaGFy\n            YWN0ZXJJbkNhbXASCgoCSUQYAiABKAUSEwoLQ2hhcmFjdGVySUQYAyABKAUS\n            DgoGQ2FtcElkGAQgASgFEhAKCFByaW9yaXR5GAUgASgFEjwKD0FwcGVhckNv\n            bmRpdGlvbhgGIAMoCzIjLkJsYWNrSmFjay5Db25maWdEYXRhLkNvbmRpdGlv\n            bkluZm8SPwoSRGlzYXBwZWFyQ29uZGl0aW9uGAcgAygLMiMuQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5mbxJFChFWYWxpZENhbXBTbG90VHlw\n            ZRgIIAEoDjIqLkJsYWNrSmFjay5Db25maWdEYXRhLkFjdGl2aXR5Q2FtcFNs\n            b3RUeXBlEhgKEFRyaWdnZXJPcGVyYXRpb24YCSABKAUSFAoMT3BlcmF0aW9u\n            SURzGAogAygFEhsKE0RlZlJhbmRvbURpYWxvZ3VlSUQYCyADKAUSFgoOSW50\n            ZXJhY3RBY3Rpb24YDCADKAUSFQoNU3RheUFuaW1hdGlvbhgNIAEoBRIZChFE\n            aWFsb2d1ZVF1aXRUaXRsZRgOIAEoCRISCgpBY3Rpdml0eUlkGA8gASgFYgZw\n            cm90bzM="), new FileDescriptor[2]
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
