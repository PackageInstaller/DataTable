using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateRandomStoreGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateRandomStoreGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjBDb25maWdEYXRhVGVhcmxlc3NHYXRlUmFuZG9tU3RvcmVHcm91cEluZm8u\r\n            cHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5l\r\n            LnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIowBCipDb25maWdEYXRhVGVh\r\n            cmxlc3NHYXRlUmFuZG9tU3RvcmVHcm91cEluZm8SCgoCSUQYAiABKAUSDgoG\r\n            TWluTnVtGAMgASgFEg4KBk1heE51bRgEIAEoBRIyCgpTdG9yZUl0ZW1zGAUg\r\n            AygLMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuUnVsZUluZm9iBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateRandomStoreGroupInfo), ConfigDataTearlessGateRandomStoreGroupInfo.Parser, new string[4] { "ID", "MinNum", "MaxNum", "StoreItems" }, null, null, null)
		}));
	}
}
