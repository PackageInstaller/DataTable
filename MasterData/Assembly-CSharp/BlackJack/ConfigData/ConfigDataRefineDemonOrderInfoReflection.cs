using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRefineDemonOrderInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRefineDemonOrderInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiRDb25maWdEYXRhUmVmaW5lRGVtb25PcmRlckluZm8ucHJvdG8SFEJsYWNr\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\n            YXRhRGVmaW5lLnByb3RvIvIBCh5Db25maWdEYXRhUmVmaW5lRGVtb25PcmRl\n            ckluZm8SCgoCSUQYAiABKAUSEwoLSXNDb25kT3JkZXIYAyABKAgSGQoRRXhp\n            c3RNaWxsaVNlY29uZHMYBCABKAUSQQoPTGVmdFRpbWVSZXdhcmRzGAUgAygL\n            MiguQmxhY2tKYWNrLkNvbmZpZ0RhdGEuTGVmdFRpbWUyU2NvcmVSYXRlEhMK\n            C0ZpbmlzaFNjb3JlGAYgASgFEhUKDVJhbmRvbVJlY2lwZXMYByABKAUSEQoJ\n            Rml4UmVjaXBlGAggAygFEhIKClVubG9ja0NvbmQYCSADKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRefineDemonOrderInfo), ConfigDataRefineDemonOrderInfo.Parser, new string[8] { "ID", "IsCondOrder", "ExistMilliSeconds", "LeftTimeRewards", "FinishScore", "RandomRecipes", "FixRecipe", "UnlockCond" }, null, null, null)
		}));
	}
}
