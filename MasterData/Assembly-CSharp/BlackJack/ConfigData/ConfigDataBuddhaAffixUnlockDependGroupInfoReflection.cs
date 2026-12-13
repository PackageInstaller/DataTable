using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBuddhaAffixUnlockDependGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBuddhaAffixUnlockDependGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjBDb25maWdEYXRhQnVkZGhhQWZmaXhVbmxvY2tEZXBlbmRHcm91cEluZm8u\r\n            cHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5l\r\n            LnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvImYKKkNvbmZpZ0RhdGFCdWRk\r\n            aGFBZmZpeFVubG9ja0RlcGVuZEdyb3VwSW5mbxIKCgJJRBgCIAEoBRIVCg1V\r\n            bmxvY2tBZmZpeElkGAMgASgFEhUKDU93bmVkQWZmaXhJZHMYBCADKAViBnBy\r\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBuddhaAffixUnlockDependGroupInfo), ConfigDataBuddhaAffixUnlockDependGroupInfo.Parser, new string[3] { "ID", "UnlockAffixId", "OwnedAffixIds" }, null, null, null)
		}));
	}
}
