using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMajorBattleFieldCommanderEffectGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMajorBattleFieldCommanderEffectGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjhDb25maWdEYXRhTWFqb3JCYXR0bGVGaWVsZENvbW1hbmRlckVmZmVjdEdy\r\n            b3VwSW5mby5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5\r\n            cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iqgEKMkNvbmZp\r\n            Z0RhdGFNYWpvckJhdHRsZUZpZWxkQ29tbWFuZGVyRWZmZWN0R3JvdXBJbmZv\r\n            EgoKAklEGAIgASgFEg8KB0dyb3VwSWQYAyABKAUSMAoGQ2FyZWVyGAQgASgO\r\n            MiAuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ2FyZWVyVHlwZRIRCglFZmZlY3RJ\r\n            ZHMYBSADKAUSEgoKRGVzY1N0cktleRgGIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMajorBattleFieldCommanderEffectGroupInfo), ConfigDataMajorBattleFieldCommanderEffectGroupInfo.Parser, new string[5] { "ID", "GroupId", "Career", "EffectIds", "DescStrKey" }, null, null, null)
		}));
	}
}
