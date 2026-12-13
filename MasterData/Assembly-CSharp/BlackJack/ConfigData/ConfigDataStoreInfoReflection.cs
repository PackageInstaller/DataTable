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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChlDb25maWdEYXRhU3RvcmVJbmZvLnByb3RvEhRCbGFja0phY2suQ29uZmln\r\n            RGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmluZS5w\r\n            cm90byKGBAoTQ29uZmlnRGF0YVN0b3JlSW5mbxIKCgJJRBgCIAEoBRIuCgdT\r\n            dG9yZUlEGAMgASgOMh0uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuU3RvcmVJZBIP\r\n            CgdEaXNhYmxlGAQgASgIEi0KBFR5cGUYBSABKA4yHy5CbGFja0phY2suQ29u\r\n            ZmlnRGF0YS5TdG9yZVR5cGUSEQoJU3RvcmVOYW1lGAYgASgJEhIKCkFjdGl2\r\n            aXR5SUQYByABKAUSPwoPSXRlbVJlY3ljbGVSdWxlGAggAygLMiYuQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEuRXhjaGFuZ2VJdGVtSW5mbxJHChdJdGVtUmVjeWNs\r\n            ZUV4Y2hhbmdlSW5mbxgJIAMoCzImLkJsYWNrSmFjay5Db25maWdEYXRhLkl0\r\n            ZW1FeGNoYW5nZUluZm8SFwoPSXRlbVJlY3ljbGVNYWlsGAogASgFEg8KB05w\r\n            Y1BhdGgYCyABKAkSEQoJTnBjQ2hhcklkGAwgASgFEhUKDUVudGVyRGlhbG9n\r\n            SWQYDSABKAUSQAoQSXRlbUN1cnJlbmN5U2hvdxgOIAMoCzImLkJsYWNrSmFj\r\n            ay5Db25maWdEYXRhLkV4Y2hhbmdlSXRlbUluZm8SDwoHU3dlZXBJZBgPIAEo\r\n            BRIbChNTaG93U3RvcmVOYW1lU3RyS2V5GBAgASgJYgZwcm90bzM="), new FileDescriptor[2]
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
