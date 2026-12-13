using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUserGuideGroupReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUserGuideGroupReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch5Db25maWdEYXRhVXNlckd1aWRlR3JvdXAucHJvdG8SFEJsYWNrSmFjay5D\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\n            aW5lLnByb3RvIvABChhDb25maWdEYXRhVXNlckd1aWRlR3JvdXASCgoCSUQY\n            AiABKAUSEwoLU3RhcnRTdGVwSWQYAyABKAUSEQoJRW5kU3RlcElkGAQgASgF\n            EhUKDUJhdHRsZVNjZW5lSWQYBSABKAUSDwoHRW5hYmxlZBgGIAEoCBIPCgdD\n            YW5Ta2lwGAcgASgIEhMKC1NvcnRDaGFySWRzGAggAygFEj4KCEZ1bmNUeXBl\n            GAkgASgOMiwuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuVXNlckd1aWRlR3JvdXBG\n            dW5jVHlwZRISCgpEZXNjU3RyS2V5GAogASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUserGuideGroup), ConfigDataUserGuideGroup.Parser, new string[9] { "ID", "StartStepId", "EndStepId", "BattleSceneId", "Enabled", "CanSkip", "SortCharIds", "FuncType", "DescStrKey" }, null, null, null)
		}));
	}
}
