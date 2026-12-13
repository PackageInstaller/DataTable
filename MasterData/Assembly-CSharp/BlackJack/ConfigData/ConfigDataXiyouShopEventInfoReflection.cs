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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiJDb25maWdEYXRhWGl5b3VTaG9wRXZlbnRJbmZvLnByb3RvEhRCbGFja0ph\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\n            YURlZmluZS5wcm90byK/AgocQ29uZmlnRGF0YVhpeW91U2hvcEV2ZW50SW5m\n            bxIKCgJJRBgCIAEoBRIVCg1DYXJkUGFja0NvdW50GAMgASgFEkkKGkNhcmRQ\n            YWNrSXRlbVdlaWdodEluZm9MaXN0GAQgAygLMiUuQmxhY2tKYWNrLkNvbmZp\n            Z0RhdGEuWGl5b3VXZWlnaHRJdGVtEhIKClJlbGljQ291bnQYBSABKAUSSgob\n            UmVsaWNTaG9wSXRlbVdlaWdodEluZm9MaXN0GAYgAygLMiUuQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEuWGl5b3VXZWlnaHRJdGVtEh8KF0N1c3RvbWl6ZUNhcmRT\n            aG9wSXRlbUlkGAcgASgFEhwKFFJlbW92ZUNhcmRTaG9wSXRlbUlkGAggASgF\n            EhIKCkRlc2NTdHJLZXkYCSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouShopEventInfo), ConfigDataXiyouShopEventInfo.Parser, new string[8] { "ID", "CardPackCount", "CardPackItemWeightInfoList", "RelicCount", "RelicShopItemWeightInfoList", "CustomizeCardShopItemId", "RemoveCardShopItemId", "DescStrKey" }, null, null, null)
		}));
	}
}
