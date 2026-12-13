using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataReportItemInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataReportItemInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhUmVwb3J0SXRlbUluZm8ucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvIk4KGENvbmZpZ0RhdGFSZXBvcnRJdGVtSW5mbxIKCgJJRBgC\r\n            IAEoBRISCgpTb3J0V2VpZ2h0GAMgASgFEhIKCkRlc2NTdHJLZXkYBCABKAli\r\n            BnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataReportItemInfo), ConfigDataReportItemInfo.Parser, new string[3] { "ID", "SortWeight", "DescStrKey" }, null, null, null)
		}));
	}
}
