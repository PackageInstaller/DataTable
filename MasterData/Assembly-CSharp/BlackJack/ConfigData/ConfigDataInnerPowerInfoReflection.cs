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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch5Db25maWdEYXRhSW5uZXJQb3dlckluZm8ucHJvdG8SFEJsYWNrSmFjay5D\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\n            aW5lLnByb3RvIv4CChhDb25maWdEYXRhSW5uZXJQb3dlckluZm8SCgoCSUQY\n            AiABKAUSEgoKVmVyc2lvblRhZxgDIAEoBRIyCgRNYWluGAQgASgOMiQuQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEuSW5uZXJQb3dlclR5cGUSEQoJTWFpblVuaXRz\n            GAUgAygFEjYKCFN1cHBvcnQxGAYgASgOMiQuQmxhY2tKYWNrLkNvbmZpZ0Rh\n            dGEuSW5uZXJQb3dlclR5cGUSFQoNU3VwcG9ydDFVbml0cxgHIAMoBRI2CghT\n            dXBwb3J0MhgIIAEoDjIkLkJsYWNrSmFjay5Db25maWdEYXRhLklubmVyUG93\n            ZXJUeXBlEhUKDVN1cHBvcnQyVW5pdHMYCSADKAUSOQoGU2tpbGxzGAogAygL\n            MikuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSW5uZXJQb3dlclNraWxsSW5mbxIO\n            CgZBd2FrZW4YCyABKAUSEgoKTmFtZVN0cktleRgMIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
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
