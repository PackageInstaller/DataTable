using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleStoreItemInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleStoreItemInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhQmF0dGxlU3RvcmVJdGVtSW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8ixwIKHUNvbmZpZ0RhdGFCYXR0bGVTdG9yZUl0ZW1J\r\n            bmZvEgoKAklEGAIgASgFEhIKClNlbGxOdW1NYXgYAyABKAUSGwoTR2V0U2Nl\r\n            bmVBY3Rpb25Hcm91cBgEIAEoBRIRCglOZWVkQnVmSWQYBSABKAUSFAoMTmVl\r\n            ZEJ1ZkxldmVsGAYgASgFEgwKBEljb24YByABKAkSLAoGUmFyaXR5GAggASgO\r\n            MhwuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuUmFyaXR5EkMKClVubG9ja1R5cGUY\r\n            CSABKA4yLy5CbGFja0phY2suQ29uZmlnRGF0YS5CYXR0bGVTdG9yZUl0ZW1V\r\n            bmxvY2tUeXBlEhcKD1VubG9ja1BhcmFtTGlzdBgKIAMoBRISCgpEZXNjU3Ry\r\n            S2V5GAsgASgJEhIKCk5hbWVTdHJLZXkYDCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleStoreItemInfo), ConfigDataBattleStoreItemInfo.Parser, new string[11]
			{
				"ID", "SellNumMax", "GetSceneActionGroup", "NeedBufId", "NeedBufLevel", "Icon", "Rarity", "UnlockType", "UnlockParamList", "DescStrKey",
				"NameStrKey"
			}, null, null, null)
		}));
	}
}
