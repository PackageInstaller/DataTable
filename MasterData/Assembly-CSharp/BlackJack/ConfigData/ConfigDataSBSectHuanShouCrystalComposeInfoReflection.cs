using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSBSectHuanShouCrystalComposeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSBSectHuanShouCrystalComposeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjBDb25maWdEYXRhU0JTZWN0SHVhblNob3VDcnlzdGFsQ29tcG9zZUluZm8u\n            cHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5l\n            LnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIpoBCipDb25maWdEYXRhU0JT\n            ZWN0SHVhblNob3VDcnlzdGFsQ29tcG9zZUluZm8SCgoCSUQYAiABKAUSFAoM\n            UmV3YXJkRHJvcElkGAMgASgFEjMKC1Jld2FyZEl0ZW1zGAQgAygLMh4uQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUluZm8SFQoNRnJhZ21lbnRDb3VudBgF\n            IAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSBSectHuanShouCrystalComposeInfo), ConfigDataSBSectHuanShouCrystalComposeInfo.Parser, new string[4] { "ID", "RewardDropId", "RewardItems", "FragmentCount" }, null, null, null)
		}));
	}
}
