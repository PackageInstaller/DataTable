using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMoziContentBossFeatureInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMoziContentBossFeatureInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhTW96aUNvbnRlbnRCb3NzRmVhdHVyZUluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIt0BCiRDb25maWdEYXRhTW96aUNvbnRl\r\n            bnRCb3NzRmVhdHVyZUluZm8SCgoCSUQYAiABKAUSMgoJQWN0b3JTaWduGAMg\r\n            ASgOMh8uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQWN0b3JTaWduEhEKCUNvbnRl\r\n            bnRJZBgEIAEoBRISCgpOYW1lU3RyS2V5GAUgASgJEhgKEERhbWFnZVR5cGVT\r\n            dHJLZXkYBiABKAkSGQoRRmVhdHVyZU5hbWVTdHJLZXkYByABKAkSGQoRRmVh\r\n            dHVyZURlc2NTdHJLZXkYCCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMoziContentBossFeatureInfo), ConfigDataMoziContentBossFeatureInfo.Parser, new string[7] { "ID", "ActorSign", "ContentId", "NameStrKey", "DamageTypeStrKey", "FeatureNameStrKey", "FeatureDescStrKey" }, null, null, null)
		}));
	}
}
