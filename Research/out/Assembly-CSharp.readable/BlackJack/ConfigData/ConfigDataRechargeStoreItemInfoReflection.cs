using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRechargeStoreItemInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRechargeStoreItemInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhUmVjaGFyZ2VTdG9yZUl0ZW1JbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byLgAQofQ29uZmlnRGF0YVJlY2hhcmdlU3RvcmVJ\r\n            dGVtSW5mbxIKCgJJRBgCIAEoBRITCgtDb21tb2RpdHlJRBgDIAEoCRIXCg9H\r\n            b29kc1JlZ2lzdGVySWQYBCABKAkSDQoFUHJpY2UYBSABKAESFgoOR290Q3J5\r\n            c3RhbE51bXMYBiABKAUSGQoRRmlyc3RCb3VnaHRSZXdhcmQYByABKAUSHAoU\r\n            UmVwZWF0bHlCb3VnaHRSZXdhcmQYCCABKAUSDAoESWNvbhgJIAEoCRIVCg1S\r\n            ZWNoYXJnZVRocmVkGAogASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRechargeStoreItemInfo), ConfigDataRechargeStoreItemInfo.Parser, new string[9] { "ID", "CommodityID", "GoodsRegisterId", "Price", "GotCrystalNums", "FirstBoughtReward", "RepeatlyBoughtReward", "Icon", "RechargeThred" }, null, null, null)
		}));
	}
}
