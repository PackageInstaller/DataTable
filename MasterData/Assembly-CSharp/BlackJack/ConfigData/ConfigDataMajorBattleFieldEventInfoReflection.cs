using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMajorBattleFieldEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMajorBattleFieldEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhTWFqb3JCYXR0bGVGaWVsZEV2ZW50SW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8iugEKI0NvbmZpZ0RhdGFNYWpvckJhdHRs\r\n            ZUZpZWxkRXZlbnRJbmZvEgoKAklEGAIgASgFEg8KB0VudHJ5SWQYAyABKAUS\r\n            TAoKQ29uZGl0aW9ucxgEIAMoCzI4LkJsYWNrSmFjay5Db25maWdEYXRhLk1h\r\n            am9yQmF0dGxlRmllbGRFdmVudENvbmRpdGlvbkl0ZW0SEAoIRWZmZWN0SWQY\r\n            BSABKAUSFgoOUmVtaW5kZXJHcmlkSWQYBiABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMajorBattleFieldEventInfo), ConfigDataMajorBattleFieldEventInfo.Parser, new string[5] { "ID", "EntryId", "Conditions", "EffectId", "ReminderGridId" }, null, null, null)
		}));
	}
}
