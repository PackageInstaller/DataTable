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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci9Db25maWdEYXRhVGFpV3VMaW5rYWdlTWFwRWZmZWN0Q2xpZW50SW5mby5w\n            cm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUu\n            cHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8ivQEKKUNvbmZpZ0RhdGFUYWlX\n            dUxpbmthZ2VNYXBFZmZlY3RDbGllbnRJbmZvEgoKAklEGAIgASgFEhYKDkVm\n            ZmVjdE5vZGVQYXRoGAMgASgJEjUKCFNob3dDb25kGAQgAygLMiMuQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5mbxI1CghIaWRlQ29uZBgFIAMo\n            CzIjLkJsYWNrSmFjay5Db25maWdEYXRhLkNvbmRpdGlvbkluZm9iBnByb3Rv\n            Mw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTaiWuLinkageMapEffectClientInfo), ConfigDataTaiWuLinkageMapEffectClientInfo.Parser, new string[4] { "ID", "EffectNodePath", "ShowCond", "HideCond" }, null, null, null)
		}));
	}
}
