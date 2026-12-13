using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataJiuRuProRefreshRuleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataJiuRuProRefreshRuleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhSml1UnVQcm9SZWZyZXNoUnVsZUluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIuYBCiFDb25maWdEYXRhSml1UnVQcm9SZWZy\r\n            ZXNoUnVsZUluZm8SCgoCSUQYAiABKAUSDAoEV2F2ZRgDIAEoBRIRCglBcmVh\r\n            Q291bnQYBCABKAUSQAoVQ2hhcmFjdGVyUmVmcmVzaEluZm9zGAUgAygLMiEu\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuUmVmcmVzaEluZm8SUgoYTmV3Q2hhcmFj\r\n            dGVyUmVmcmVzaEluZm9zGAYgAygOMjAuQmxhY2tKYWNrLkNvbmZpZ0RhdGEu\r\n            Sml1UnVQcm9DaGFyYWN0ZXJHcm91cFR5cGViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataJiuRuProRefreshRuleInfo), ConfigDataJiuRuProRefreshRuleInfo.Parser, new string[5] { "ID", "Wave", "AreaCount", "CharacterRefreshInfos", "NewCharacterRefreshInfos" }, null, null, null)
		}));
	}
}
