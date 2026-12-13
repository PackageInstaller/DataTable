using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateRandomStoreInitRuleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateRandomStoreInitRuleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjNDb25maWdEYXRhVGVhcmxlc3NHYXRlUmFuZG9tU3RvcmVJbml0UnVsZUlu\n            Zm8ucHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVm\n            aW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIqoBCi1Db25maWdEYXRh\n            VGVhcmxlc3NHYXRlUmFuZG9tU3RvcmVJbml0UnVsZUluZm8SCgoCSUQYAiAB\n            KAUSDgoGR3JvdXBzGAMgAygFEhoKEkZhY3VsdHlFeHRlbmRHcm91cBgEIAEo\n            BRIWCg5DYW5SZWZyZXNoU2hvcBgFIAEoCBIVCg1SZWZyZXNoUHJpY2VzGAYg\n            AygFEhIKCk5hbWVTdHJLZXkYByABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateRandomStoreInitRuleInfo), ConfigDataTearlessGateRandomStoreInitRuleInfo.Parser, new string[6] { "ID", "Groups", "FacultyExtendGroup", "CanRefreshShop", "RefreshPrices", "NameStrKey" }, null, null, null)
		}));
	}
}
