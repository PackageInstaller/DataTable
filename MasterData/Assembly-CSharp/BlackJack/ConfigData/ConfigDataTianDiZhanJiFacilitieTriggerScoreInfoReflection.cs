using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTianDiZhanJiFacilitieTriggerScoreInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTianDiZhanJiFacilitieTriggerScoreInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjVDb25maWdEYXRhVGlhbkRpWmhhbkppRmFjaWxpdGllVHJpZ2dlclNjb3Jl\r\n            SW5mby5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVE\r\n            ZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iTAovQ29uZmlnRGF0\r\n            YVRpYW5EaVpoYW5KaUZhY2lsaXRpZVRyaWdnZXJTY29yZUluZm8SCgoCSUQY\r\n            AiABKAUSDQoFU2NvcmUYAyABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTianDiZhanJiFacilitieTriggerScoreInfo), ConfigDataTianDiZhanJiFacilitieTriggerScoreInfo.Parser, new string[2] { "ID", "Score" }, null, null, null)
		}));
	}
}
