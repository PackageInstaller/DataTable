using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPeakArenaBattleTypeToBanpickGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPeakArenaBattleTypeToBanpickGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjVDb25maWdEYXRhUGVha0FyZW5hQmF0dGxlVHlwZVRvQmFucGlja0dyb3Vw\n            SW5mby5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVE\n            ZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iTAovQ29uZmlnRGF0\n            YVBlYWtBcmVuYUJhdHRsZVR5cGVUb0JhbnBpY2tHcm91cEluZm8SCgoCSUQY\n            AiABKAUSDQoFR3JvdXAYAyABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPeakArenaBattleTypeToBanpickGroupInfo), ConfigDataPeakArenaBattleTypeToBanpickGroupInfo.Parser, new string[2] { "ID", "Group" }, null, null, null)
		}));
	}
}
