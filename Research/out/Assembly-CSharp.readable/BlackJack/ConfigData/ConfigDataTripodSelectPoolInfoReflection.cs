using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTripodSelectPoolInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTripodSelectPoolInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhVHJpcG9kU2VsZWN0UG9vbEluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIqEBCh5Db25maWdEYXRhVHJpcG9kU2VsZWN0UG9v\r\n            bEluZm8SCgoCSUQYAiABKAUSDAoETmFtZRgDIAEoCRISCgpDb3N0SXRlbUlk\r\n            GAQgASgFEhUKDUNvc3RJdGVtUHJpY2UYBSABKAUSOgoGR3JvdXBzGAYgAygL\r\n            MiouQmxhY2tKYWNrLkNvbmZpZ0RhdGEuVHJpcG9kR3JvdXBMZXZlbEluZm9i\r\n            BnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTripodSelectPoolInfo), ConfigDataTripodSelectPoolInfo.Parser, new string[5] { "ID", "Name", "CostItemId", "CostItemPrice", "Groups" }, null, null, null)
		}));
	}
}
