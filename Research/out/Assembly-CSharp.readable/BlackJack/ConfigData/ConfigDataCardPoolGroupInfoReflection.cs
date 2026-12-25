using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCardPoolGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCardPoolGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhQ2FyZFBvb2xHcm91cEluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvIrMBChtDb25maWdEYXRhQ2FyZFBvb2xHcm91cEluZm8S\r\n            CgoCSUQYAiABKAUSEQoJQ2FyZEl0ZW1zGAMgAygFEg4KBklzUmFyZRgEIAEo\r\n            CBIVCg1VcENhcmRJdGVtSWRzGAUgAygFEhkKEUNob2ljZW5lc3NJdGVtSWRz\r\n            GAYgAygFEhcKD0ZpdmVUaW1lc1NlbGVjdBgHIAMoBRIaChJHdWFyYW50ZWVT\r\n            UEl0ZW1JZHMYCCADKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCardPoolGroupInfo), ConfigDataCardPoolGroupInfo.Parser, new string[7] { "ID", "CardItems", "IsRare", "UpCardItemIds", "ChoicenessItemIds", "FiveTimesSelect", "GuaranteeSPItemIds" }, null, null, null)
		}));
	}
}
