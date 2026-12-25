using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSBSectActorAiTacticInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSBSectActorAiTacticInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhU0JTZWN0QWN0b3JBaVRhY3RpY0luZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvItIBCiFDb25maWdEYXRhU0JTZWN0QWN0b3JB\r\n            aVRhY3RpY0luZm8SCgoCSUQYAiABKAUSLAoGQnROYW1lGAMgASgOMhwuQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEuQnROYW1lEjYKBkFpVHlwZRgEIAEoDjImLkJs\r\n            YWNrSmFjay5Db25maWdEYXRhLlRlYW1NZW1iZXJBSVR5cGUSEwoLQWlUeXBl\r\n            UGFyYW0YBSADKAUSEgoKTmFtZVN0cktleRgGIAEoCRISCgpEZXNjU3RyS2V5\r\n            GAcgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSBSectActorAiTacticInfo), ConfigDataSBSectActorAiTacticInfo.Parser, new string[6] { "ID", "BtName", "AiType", "AiTypeParam", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
