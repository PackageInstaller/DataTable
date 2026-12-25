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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhV29ybGRHcm91cEluZm8ucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvIrIBChhDb25maWdEYXRhV29ybGRHcm91cEluZm8SCgoCSUQY\r\n            AiABKAUSDAoETmFtZRgDIAEoCRIMCgREZXNjGAQgASgJEi8KCFByb2dyZXNz\r\n            GAUgAygLMh0uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSW50UGFpchIbChNCYXR0\r\n            bGVFdmVudFByb2dyZXNzGAYgAygFEiAKGFRyZWFzdXJlQm94RXZlbnRQcm9n\r\n            cmVzcxgHIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWorldGroupInfo), ConfigDataWorldGroupInfo.Parser, new string[6] { "ID", "Name", "Desc", "Progress", "BattleEventProgress", "TreasureBoxEventProgress" }, null, null, null)
		}));
	}
}
