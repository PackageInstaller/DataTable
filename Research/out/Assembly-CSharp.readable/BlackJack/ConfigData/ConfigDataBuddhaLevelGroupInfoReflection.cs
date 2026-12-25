using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBuddhaLevelGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBuddhaLevelGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhQnVkZGhhTGV2ZWxHcm91cEluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIq0CCh5Db25maWdEYXRhQnVkZGhhTGV2ZWxHcm91\r\n            cEluZm8SCgoCSUQYAiABKAUSEAoIQnVkZGhhSWQYAyABKAUSMwoEVHlwZRgE\r\n            IAEoDjIlLkJsYWNrSmFjay5Db25maWdEYXRhLkJ1ZGRoYUxldmVsVHlwZRIR\r\n            CglUeXBlUGFyYW0YBSABKAUSGgoSRGVsYXlEYXlzRnJvbVN0YXJ0GAYgASgF\r\n            EhAKCER1cmF0aW9uGAcgASgFEjoKDUNoYXJBY3Rvckxpc3QYCCADKAsyIy5C\r\n            bGFja0phY2suQ29uZmlnRGF0YS5DaGFyQWN0b3JMaXN0Eg8KB01pbmlNYXAY\r\n            CSABKAkSEgoKTmFtZVN0cktleRgKIAEoCRIWCg5TdHJhdGVneVN0cktleRgL\r\n            IAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBuddhaLevelGroupInfo), ConfigDataBuddhaLevelGroupInfo.Parser, new string[10] { "ID", "BuddhaId", "Type", "TypeParam", "DelayDaysFromStart", "Duration", "CharActorList", "MiniMap", "NameStrKey", "StrategyStrKey" }, null, null, null)
		}));
	}
}
