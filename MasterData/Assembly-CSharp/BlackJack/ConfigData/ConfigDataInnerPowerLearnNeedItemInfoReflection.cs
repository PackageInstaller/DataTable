using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataInnerPowerLearnNeedItemInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataInnerPowerLearnNeedItemInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CitDb25maWdEYXRhSW5uZXJQb3dlckxlYXJuTmVlZEl0ZW1JbmZvLnByb3Rv\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\n            bxoTU3ViRGF0YURlZmluZS5wcm90byKHAgolQ29uZmlnRGF0YUlubmVyUG93\n            ZXJMZWFybk5lZWRJdGVtSW5mbxIKCgJJRBgCIAEoBRIOCgZDaGFySWQYAyAB\n            KAUSFQoNTmVlZENoYXJMZXZlbBgEIAEoBRI1Cg1NYWluTmVlZEl0ZW1zGAUg\n            AygLMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUluZm8SOQoRU3VwcG9y\n            dDFOZWVkSXRlbXMYBiADKAsyHi5CbGFja0phY2suQ29uZmlnRGF0YS5JdGVt\n            SW5mbxI5ChFTdXBwb3J0Mk5lZWRJdGVtcxgHIAMoCzIeLkJsYWNrSmFjay5D\n            b25maWdEYXRhLkl0ZW1JbmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataInnerPowerLearnNeedItemInfo), ConfigDataInnerPowerLearnNeedItemInfo.Parser, new string[6] { "ID", "CharId", "NeedCharLevel", "MainNeedItems", "Support1NeedItems", "Support2NeedItems" }, null, null, null)
		}));
	}
}
