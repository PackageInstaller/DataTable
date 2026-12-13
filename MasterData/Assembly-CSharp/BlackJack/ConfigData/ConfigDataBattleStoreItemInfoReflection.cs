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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiNDb25maWdEYXRhQmF0dGxlU3RvcmVJdGVtSW5mby5wcm90bxIUQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\n            dGFEZWZpbmUucHJvdG8ixwIKHUNvbmZpZ0RhdGFCYXR0bGVTdG9yZUl0ZW1J\n            bmZvEgoKAklEGAIgASgFEhIKClNlbGxOdW1NYXgYAyABKAUSGwoTR2V0U2Nl\n            bmVBY3Rpb25Hcm91cBgEIAEoBRIRCglOZWVkQnVmSWQYBSABKAUSFAoMTmVl\n            ZEJ1ZkxldmVsGAYgASgFEgwKBEljb24YByABKAkSLAoGUmFyaXR5GAggASgO\n            MhwuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuUmFyaXR5EkMKClVubG9ja1R5cGUY\n            CSABKA4yLy5CbGFja0phY2suQ29uZmlnRGF0YS5CYXR0bGVTdG9yZUl0ZW1V\n            bmxvY2tUeXBlEhcKD1VubG9ja1BhcmFtTGlzdBgKIAMoBRISCgpEZXNjU3Ry\n            S2V5GAsgASgJEhIKCk5hbWVTdHJLZXkYDCABKAliBnByb3RvMw=="), new FileDescriptor[2]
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
