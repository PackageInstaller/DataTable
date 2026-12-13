using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBufActiveCondTypeAttenationInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBufActiveCondTypeAttenationInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci9Db25maWdEYXRhQnVmQWN0aXZlQ29uZFR5cGVBdHRlbmF0aW9uSW5mby5w\n            cm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUu\n            cHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iwQEKKUNvbmZpZ0RhdGFCdWZB\n            Y3RpdmVDb25kVHlwZUF0dGVuYXRpb25JbmZvEgoKAklEGAIgASgFEjYKC0J1\n            ZkZ1bmNUeXBlGAMgASgOMiEuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQnVmRnVu\n            Y1R5cGUSUAoaQXR0ZW50aW9uQWN0aXZlQ29uZFR5cGVTZXQYBCADKA4yLC5C\n            bGFja0phY2suQ29uZmlnRGF0YS5BY3RvckJ1ZkFjdGl2ZUNvbmRUeXBlYgZw\n            cm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBufActiveCondTypeAttenationInfo), ConfigDataBufActiveCondTypeAttenationInfo.Parser, new string[3] { "ID", "BufFuncType", "AttentionActiveCondTypeSet" }, null, null, null)
		}));
	}
}
