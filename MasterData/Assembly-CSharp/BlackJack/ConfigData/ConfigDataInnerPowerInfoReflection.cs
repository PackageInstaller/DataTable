using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataInnerPowerInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataInnerPowerInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhSW5uZXJQb3dlckluZm8ucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvIv4CChhDb25maWdEYXRhSW5uZXJQb3dlckluZm8SCgoCSUQY\r\n            AiABKAUSEgoKVmVyc2lvblRhZxgDIAEoBRIyCgRNYWluGAQgASgOMiQuQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEuSW5uZXJQb3dlclR5cGUSEQoJTWFpblVuaXRz\r\n            GAUgAygFEjYKCFN1cHBvcnQxGAYgASgOMiQuQmxhY2tKYWNrLkNvbmZpZ0Rh\r\n            dGEuSW5uZXJQb3dlclR5cGUSFQoNU3VwcG9ydDFVbml0cxgHIAMoBRI2CghT\r\n            dXBwb3J0MhgIIAEoDjIkLkJsYWNrSmFjay5Db25maWdEYXRhLklubmVyUG93\r\n            ZXJUeXBlEhUKDVN1cHBvcnQyVW5pdHMYCSADKAUSOQoGU2tpbGxzGAogAygL\r\n            MikuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSW5uZXJQb3dlclNraWxsSW5mbxIO\r\n            CgZBd2FrZW4YCyABKAUSEgoKTmFtZVN0cktleRgMIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataInnerPowerInfo), ConfigDataInnerPowerInfo.Parser, new string[11]
			{
				"ID", "VersionTag", "Main", "MainUnits", "Support1", "Support1Units", "Support2", "Support2Units", "Skills", "Awaken",
				"NameStrKey"
			}, null, null, null)
		}));
	}
}
