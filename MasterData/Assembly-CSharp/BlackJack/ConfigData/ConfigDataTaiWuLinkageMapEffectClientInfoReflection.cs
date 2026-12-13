using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTaiWuLinkageMapEffectClientInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTaiWuLinkageMapEffectClientInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci9Db25maWdEYXRhVGFpV3VMaW5rYWdlTWFwRWZmZWN0Q2xpZW50SW5mby5w\r\n            cm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUu\r\n            cHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8ivQEKKUNvbmZpZ0RhdGFUYWlX\r\n            dUxpbmthZ2VNYXBFZmZlY3RDbGllbnRJbmZvEgoKAklEGAIgASgFEhYKDkVm\r\n            ZmVjdE5vZGVQYXRoGAMgASgJEjUKCFNob3dDb25kGAQgAygLMiMuQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5mbxI1CghIaWRlQ29uZBgFIAMo\r\n            CzIjLkJsYWNrSmFjay5Db25maWdEYXRhLkNvbmRpdGlvbkluZm9iBnByb3Rv\r\n            Mw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTaiWuLinkageMapEffectClientInfo), ConfigDataTaiWuLinkageMapEffectClientInfo.Parser, new string[4] { "ID", "EffectNodePath", "ShowCond", "HideCond" }, null, null, null)
		}));
	}
}
