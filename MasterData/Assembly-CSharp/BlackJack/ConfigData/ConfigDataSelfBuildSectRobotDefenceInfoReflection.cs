using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSelfBuildSectRobotDefenceInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSelfBuildSectRobotDefenceInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci1Db25maWdEYXRhU2VsZkJ1aWxkU2VjdFJvYm90RGVmZW5jZUluZm8ucHJv\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIuUBCidDb25maWdEYXRhU2VsZkJ1\n            aWxkU2VjdFJvYm90RGVmZW5jZUluZm8SCgoCSUQYAiABKAUSDQoFRm9yY2UY\n            AyABKAUSEQoJQ2hpZWZJbmZvGAQgASgFEhMKC0hvbWVTdHlsZUlkGAUgASgF\n            EhUKDVBsYXF1ZVN0eWxlSWQYBiABKAUSEAoIQ2l0eUxpc3QYByADKAUSEAoI\n            SGVhZEluZm8YCCABKAUSFQoNSGVhZEZyYW1lSW5mbxgJIAEoBRIRCglOYW1l\n            cGxhdGUYCiABKAUSEgoKTmFtZVN0cktleRgLIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSelfBuildSectRobotDefenceInfo), ConfigDataSelfBuildSectRobotDefenceInfo.Parser, new string[10] { "ID", "Force", "ChiefInfo", "HomeStyleId", "PlaqueStyleId", "CityList", "HeadInfo", "HeadFrameInfo", "Nameplate", "NameStrKey" }, null, null, null)
		}));
	}
}
