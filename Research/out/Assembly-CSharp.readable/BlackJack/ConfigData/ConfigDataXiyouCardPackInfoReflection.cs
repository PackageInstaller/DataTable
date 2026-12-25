using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXiyouCardPackInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXiyouCardPackInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhWGl5b3VDYXJkUGFja0luZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvIpADChtDb25maWdEYXRhWGl5b3VDYXJkUGFja0luZm8S\r\n            CgoCSUQYAiABKAUSQQoSQ2FyZFdlaWdodEl0ZW1MaXN0GAMgAygLMiUuQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEuWGl5b3VXZWlnaHRJdGVtEhIKClRvdGFsQ291\r\n            bnQYBCABKAUSEwoLU2VsZWN0Q291bnQYBSABKAUSFwoPTHVja3lUb3RhbENv\r\n            dW50GAYgASgFEhgKEEx1Y2t5U2VsZWN0Q291bnQYByABKAUSGAoQTHVja3lQ\r\n            cm9iYWJpbGl0eRgIIAEoBRJGChdMdWNreUNhcmRXZWlnaHRJdGVtTGlzdBgJ\r\n            IAMoCzIlLkJsYWNrSmFjay5Db25maWdEYXRhLlhpeW91V2VpZ2h0SXRlbRIZ\r\n            ChFQYWNrU2hvcENvaW5Db3VudBgKIAEoBRIPCgdJY29uUmVzGAsgASgJEhAK\r\n            CFNwaW5lUmVzGAwgASgJEhIKCkRlc2NTdHJLZXkYDSABKAkSEgoKTmFtZVN0\r\n            cktleRgOIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouCardPackInfo), ConfigDataXiyouCardPackInfo.Parser, new string[13]
			{
				"ID", "CardWeightItemList", "TotalCount", "SelectCount", "LuckyTotalCount", "LuckySelectCount", "LuckyProbability", "LuckyCardWeightItemList", "PackShopCoinCount", "IconRes",
				"SpineRes", "DescStrKey", "NameStrKey"
			}, null, null, null)
		}));
	}
}
