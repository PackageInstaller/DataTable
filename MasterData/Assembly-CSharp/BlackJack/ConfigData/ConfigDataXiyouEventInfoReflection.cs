using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXiyouEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXiyouEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch5Db25maWdEYXRhWGl5b3VFdmVudEluZm8ucHJvdG8SFEJsYWNrSmFjay5D\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\n            aW5lLnByb3RvIoEBChhDb25maWdEYXRhWGl5b3VFdmVudEluZm8SCgoCSUQY\n            AiABKAUSMgoEVHlwZRgDIAEoDjIkLkJsYWNrSmFjay5Db25maWdEYXRhLlhp\n            eW91RXZlbnRUeXBlEhEKCU5leHRFdmVudBgEIAEoBRISCgpEZXNjU3RyS2V5\n            GAUgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouEventInfo), ConfigDataXiyouEventInfo.Parser, new string[4] { "ID", "Type", "NextEvent", "DescStrKey" }, null, null, null)
		}));
	}
}
