using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataWorldGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataWorldGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch5Db25maWdEYXRhV29ybGRHcm91cEluZm8ucHJvdG8SFEJsYWNrSmFjay5D\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\n            aW5lLnByb3RvIrIBChhDb25maWdEYXRhV29ybGRHcm91cEluZm8SCgoCSUQY\n            AiABKAUSDAoETmFtZRgDIAEoCRIMCgREZXNjGAQgASgJEi8KCFByb2dyZXNz\n            GAUgAygLMh0uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSW50UGFpchIbChNCYXR0\n            bGVFdmVudFByb2dyZXNzGAYgAygFEiAKGFRyZWFzdXJlQm94RXZlbnRQcm9n\n            cmVzcxgHIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWorldGroupInfo), ConfigDataWorldGroupInfo.Parser, new string[6] { "ID", "Name", "Desc", "Progress", "BattleEventProgress", "TreasureBoxEventProgress" }, null, null, null)
		}));
	}
}
