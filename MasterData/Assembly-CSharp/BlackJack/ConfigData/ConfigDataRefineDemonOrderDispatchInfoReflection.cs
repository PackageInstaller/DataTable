using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRefineDemonOrderDispatchInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRefineDemonOrderDispatchInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhUmVmaW5lRGVtb25PcmRlckRpc3BhdGNoSW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iygIKJkNvbmZpZ0RhdGFSZWZpbmVE\r\n            ZW1vbk9yZGVyRGlzcGF0Y2hJbmZvEgoKAklEGAIgASgFEhMKC1VubG9ja1Nj\r\n            b3JlGAMgASgFEhYKDkluaXRPcmRlckNvdW50GAQgASgFEhMKC1JlZnJlc2hU\r\n            aW1lGAUgASgFEjYKDFJhbmRvbldlaWdodBgGIAMoCzIgLkJsYWNrSmFjay5D\r\n            b25maWdEYXRhLldlaWdodEl0ZW0SEAoITWF4T3JkZXIYByABKAUSFwoPQm9u\r\n            dXNPcmRlckNvdW50GAggASgFEhYKDkJvbnVzT3JkZXJSYXRlGAkgASgFEjsK\r\n            EUJvbnVzUmFuZG9uV2VpZ2h0GAogAygLMiAuQmxhY2tKYWNrLkNvbmZpZ0Rh\r\n            dGEuV2VpZ2h0SXRlbRIaChJCb251c09yZGVyTWF4Q291bnQYCyABKAViBnBy\r\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRefineDemonOrderDispatchInfo), ConfigDataRefineDemonOrderDispatchInfo.Parser, new string[10] { "ID", "UnlockScore", "InitOrderCount", "RefreshTime", "RandonWeight", "MaxOrder", "BonusOrderCount", "BonusOrderRate", "BonusRandonWeight", "BonusOrderMaxCount" }, null, null, null)
		}));
	}
}
