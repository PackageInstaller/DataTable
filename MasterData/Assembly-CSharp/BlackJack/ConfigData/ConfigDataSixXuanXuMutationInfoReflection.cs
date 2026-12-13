using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSixXuanXuMutationInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSixXuanXuMutationInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhU2l4WHVhblh1TXV0YXRpb25JbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byKXAQofQ29uZmlnRGF0YVNpeFh1YW5YdU11dGF0\r\n            aW9uSW5mbxIKCgJJRBgCIAEoBRIbChNBdHRhY2tCYXR0ZUFzc2lzdElkGAMg\r\n            ASgFEhsKE0RlZmVuZEJhdHRlQXNzaXN0SWQYBCABKAUSGgoSQmF0dGxlRWZm\r\n            ZWN0SWRMaXN0GAUgAygFEhIKCkRlc2NTdHJLZXkYBiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSixXuanXuMutationInfo), ConfigDataSixXuanXuMutationInfo.Parser, new string[5] { "ID", "AttackBatteAssistId", "DefendBatteAssistId", "BattleEffectIdList", "DescStrKey" }, null, null, null)
		}));
	}
}
