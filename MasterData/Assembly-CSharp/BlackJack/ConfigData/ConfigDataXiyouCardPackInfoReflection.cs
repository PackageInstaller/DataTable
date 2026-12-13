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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhWGl5b3VDYXJkUGFja0luZm8ucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvIpADChtDb25maWdEYXRhWGl5b3VDYXJkUGFja0luZm8S\n            CgoCSUQYAiABKAUSQQoSQ2FyZFdlaWdodEl0ZW1MaXN0GAMgAygLMiUuQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEuWGl5b3VXZWlnaHRJdGVtEhIKClRvdGFsQ291\n            bnQYBCABKAUSEwoLU2VsZWN0Q291bnQYBSABKAUSFwoPTHVja3lUb3RhbENv\n            dW50GAYgASgFEhgKEEx1Y2t5U2VsZWN0Q291bnQYByABKAUSGAoQTHVja3lQ\n            cm9iYWJpbGl0eRgIIAEoBRJGChdMdWNreUNhcmRXZWlnaHRJdGVtTGlzdBgJ\n            IAMoCzIlLkJsYWNrSmFjay5Db25maWdEYXRhLlhpeW91V2VpZ2h0SXRlbRIZ\n            ChFQYWNrU2hvcENvaW5Db3VudBgKIAEoBRIPCgdJY29uUmVzGAsgASgJEhAK\n            CFNwaW5lUmVzGAwgASgJEhIKCkRlc2NTdHJLZXkYDSABKAkSEgoKTmFtZVN0\n            cktleRgOIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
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
