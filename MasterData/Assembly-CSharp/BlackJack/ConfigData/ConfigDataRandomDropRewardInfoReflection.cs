using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRandomDropRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRandomDropRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhUmFuZG9tRHJvcFJld2FyZEluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIpEBCh5Db25maWdEYXRhUmFuZG9tRHJvcFJld2Fy\r\n            ZEluZm8SCgoCSUQYAiABKAUSMAoIRHJvcFR5cGUYAyABKA4yHi5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5Ecm9wVHlwZRIxCglTaG93SXRlbXMYBCADKAsyHi5C\r\n            bGFja0phY2suQ29uZmlnRGF0YS5JdGVtSW5mb2IGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRandomDropRewardInfo), ConfigDataRandomDropRewardInfo.Parser, new string[3] { "ID", "DropType", "ShowItems" }, null, null, null)
		}));
	}
}
