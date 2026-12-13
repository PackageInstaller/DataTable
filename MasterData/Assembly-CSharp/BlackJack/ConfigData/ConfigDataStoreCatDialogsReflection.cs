using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataStoreCatDialogsReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataStoreCatDialogsReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhU3RvcmVDYXREaWFsb2dzLnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byKNAQoZQ29uZmlnRGF0YVN0b3JlQ2F0RGlhbG9ncxIKCgJJ\r\n            RBgCIAEoBRIuCgdTdG9yZUlEGAMgASgOMh0uQmxhY2tKYWNrLkNvbmZpZ0Rh\r\n            dGEuU3RvcmVJZBIMCgRSZWNtGAQgASgFEhUKDVBlcmZvcm1hbmNlSUQYBSAB\r\n            KAUSDwoHR29vZHNJRBgGIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataStoreCatDialogs), ConfigDataStoreCatDialogs.Parser, new string[5] { "ID", "StoreID", "Recm", "PerformanceID", "GoodsID" }, null, null, null)
		}));
	}
}
