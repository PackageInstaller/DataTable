using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSoulSuhunConstInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSoulSuhunConstInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhU291bFN1aHVuQ29uc3RJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byLvAgocQ29uZmlnRGF0YVNvdWxTdWh1bkNvbnN0SW5m\r\n            bxIKCgJJRBgCIAEoBRIXCg9NaW5Db25zdW1lQ291bnQYAyABKAUSFwoPTWF4\r\n            Q29uc3VtZUNvdW50GAQgASgFEhwKFENhbkxvY2tQcm9wZXJ0eUNvdW50GAUg\r\n            ASgFEhQKDE1heExvY2tDb3VudBgGIAEoBRIfChdBdXRvUHV0UHJvcGVydHlN\r\n            YXhDb3VudBgHIAEoBRImCh5DYW5Mb2NrUHJvcGVydHlDb3VudEluU2xpbU1v\r\n            ZGUYCCABKAUSHgoWTWluTG9ja0NvdW50SW5TbGltTW9kZRgJIAEoBRIeChZN\r\n            YXhMb2NrQ291bnRJblNsaW1Nb2RlGAogASgFEikKIUF1dG9QdXRQcm9wZXJ0\r\n            eU1pbkNvdW50SW5TbGltTW9kZRgLIAEoBRIpCiFBdXRvUHV0UHJvcGVydHlN\r\n            YXhDb3VudEluU2xpbU1vZGUYDCABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSoulSuhunConstInfo), ConfigDataSoulSuhunConstInfo.Parser, new string[11]
			{
				"ID", "MinConsumeCount", "MaxConsumeCount", "CanLockPropertyCount", "MaxLockCount", "AutoPutPropertyMaxCount", "CanLockPropertyCountInSlimMode", "MinLockCountInSlimMode", "MaxLockCountInSlimMode", "AutoPutPropertyMinCountInSlimMode",
				"AutoPutPropertyMaxCountInSlimMode"
			}, null, null, null)
		}));
	}
}
