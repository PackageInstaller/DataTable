using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataStoreInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataStoreInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChlDb25maWdEYXRhU3RvcmVJbmZvLnByb3RvEhRCbGFja0phY2suQ29uZmln\n            RGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmluZS5w\n            cm90byKGBAoTQ29uZmlnRGF0YVN0b3JlSW5mbxIKCgJJRBgCIAEoBRIuCgdT\n            dG9yZUlEGAMgASgOMh0uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuU3RvcmVJZBIP\n            CgdEaXNhYmxlGAQgASgIEi0KBFR5cGUYBSABKA4yHy5CbGFja0phY2suQ29u\n            ZmlnRGF0YS5TdG9yZVR5cGUSEQoJU3RvcmVOYW1lGAYgASgJEhIKCkFjdGl2\n            aXR5SUQYByABKAUSPwoPSXRlbVJlY3ljbGVSdWxlGAggAygLMiYuQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEuRXhjaGFuZ2VJdGVtSW5mbxJHChdJdGVtUmVjeWNs\n            ZUV4Y2hhbmdlSW5mbxgJIAMoCzImLkJsYWNrSmFjay5Db25maWdEYXRhLkl0\n            ZW1FeGNoYW5nZUluZm8SFwoPSXRlbVJlY3ljbGVNYWlsGAogASgFEg8KB05w\n            Y1BhdGgYCyABKAkSEQoJTnBjQ2hhcklkGAwgASgFEhUKDUVudGVyRGlhbG9n\n            SWQYDSABKAUSQAoQSXRlbUN1cnJlbmN5U2hvdxgOIAMoCzImLkJsYWNrSmFj\n            ay5Db25maWdEYXRhLkV4Y2hhbmdlSXRlbUluZm8SDwoHU3dlZXBJZBgPIAEo\n            BRIbChNTaG93U3RvcmVOYW1lU3RyS2V5GBAgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataStoreInfo), ConfigDataStoreInfo.Parser, new string[15]
			{
				"ID", "StoreID", "Disable", "Type", "StoreName", "ActivityID", "ItemRecycleRule", "ItemRecycleExchangeInfo", "ItemRecycleMail", "NpcPath",
				"NpcCharId", "EnterDialogId", "ItemCurrencyShow", "SweepId", "ShowStoreNameStrKey"
			}, null, null, null)
		}));
	}
}
