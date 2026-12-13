using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFengShenMapEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFengShenMapEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiRDb25maWdEYXRhRmVuZ1NoZW5NYXBFdmVudEluZm8ucHJvdG8SFEJsYWNr\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\n            YXRhRGVmaW5lLnByb3RvIpgBCh5Db25maWdEYXRhRmVuZ1NoZW5NYXBFdmVu\n            dEluZm8SCgoCSUQYAiABKAUSEAoIRGlhbG9nSWQYAyABKAUSHQoVRGlhbG9n\n            U2VsZWN0ZWRFZmZlY3RzGAQgAygFEiUKHURpYWxvZ1NlbGVjdGVkRWZmZWN0\n            TGlmZVRpbWVzGAUgAygFEhIKCk11c3RIYW5kbGUYBiABKAhiBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFengShenMapEventInfo), ConfigDataFengShenMapEventInfo.Parser, new string[5] { "ID", "DialogId", "DialogSelectedEffects", "DialogSelectedEffectLifeTimes", "MustHandle" }, null, null, null)
		}));
	}
}
