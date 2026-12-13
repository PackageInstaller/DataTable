using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXiyouShopEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXiyouShopEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhWGl5b3VTaG9wRXZlbnRJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byK/AgocQ29uZmlnRGF0YVhpeW91U2hvcEV2ZW50SW5m\r\n            bxIKCgJJRBgCIAEoBRIVCg1DYXJkUGFja0NvdW50GAMgASgFEkkKGkNhcmRQ\r\n            YWNrSXRlbVdlaWdodEluZm9MaXN0GAQgAygLMiUuQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEuWGl5b3VXZWlnaHRJdGVtEhIKClJlbGljQ291bnQYBSABKAUSSgob\r\n            UmVsaWNTaG9wSXRlbVdlaWdodEluZm9MaXN0GAYgAygLMiUuQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEuWGl5b3VXZWlnaHRJdGVtEh8KF0N1c3RvbWl6ZUNhcmRT\r\n            aG9wSXRlbUlkGAcgASgFEhwKFFJlbW92ZUNhcmRTaG9wSXRlbUlkGAggASgF\r\n            EhIKCkRlc2NTdHJLZXkYCSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouShopEventInfo), ConfigDataXiyouShopEventInfo.Parser, new string[8] { "ID", "CardPackCount", "CardPackItemWeightInfoList", "RelicCount", "RelicShopItemWeightInfoList", "CustomizeCardShopItemId", "RemoveCardShopItemId", "DescStrKey" }, null, null, null)
		}));
	}
}
