using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataVIPLevelReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataVIPLevelReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChhDb25maWdEYXRhVklQTGV2ZWwucHJvdG8SFEJsYWNrSmFjay5Db25maWdE\r\n            YXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnBy\r\n            b3RvIjgKEkNvbmZpZ0RhdGFWSVBMZXZlbBIKCgJJRBgCIAEoBRIWCg5SZWNo\r\n            YXJnZUFtb3VudBgDIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataVIPLevel), ConfigDataVIPLevel.Parser, new string[2] { "ID", "RechargeAmount" }, null, null, null)
		}));
	}
}
