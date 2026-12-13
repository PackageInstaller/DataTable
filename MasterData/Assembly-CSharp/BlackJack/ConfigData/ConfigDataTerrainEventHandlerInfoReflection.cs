using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTerrainEventHandlerInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTerrainEventHandlerInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CidDb25maWdEYXRhVGVycmFpbkV2ZW50SGFuZGxlckluZm8ucHJvdG8SFEJs\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\n            dWJEYXRhRGVmaW5lLnByb3RvIqMBCiFDb25maWdEYXRhVGVycmFpbkV2ZW50\n            SGFuZGxlckluZm8SCgoCSUQYAiABKAUSOQoJRXZlbnRUeXBlGAMgASgOMiYu\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuVGVycmFpbkV2ZW50VHlwZRI3CgpBY3Rp\n            b25MaXN0GAQgAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuVGVycmFpbkFj\n            dGlvbmIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTerrainEventHandlerInfo), ConfigDataTerrainEventHandlerInfo.Parser, new string[3] { "ID", "EventType", "ActionList" }, null, null, null)
		}));
	}
}
