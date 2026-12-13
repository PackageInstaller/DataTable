using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateFacultyLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateFacultyLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhVGVhcmxlc3NHYXRlRmFjdWx0eUxldmVsSW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8inAIKJkNvbmZpZ0RhdGFUZWFybGVz\r\n            c0dhdGVGYWN1bHR5TGV2ZWxJbmZvEgoKAklEGAIgASgFEhEKCUZhY3VsdHlJ\r\n            ZBgDIAEoBRINCgVMZXZlbBgEIAEoBRIaChJVbmxvY2tGYWN1bHR5TGV2ZWwY\r\n            BSABKAUSNwoLVW5sb2NrQ29uZHMYBiADKAsyIi5CbGFja0phY2suQ29uZmln\r\n            RGF0YS5LZXlWYWx1ZUluZm8SMQoJTmVlZEl0ZW1zGAcgAygLMh4uQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEuSXRlbUluZm8SEQoJRWZmZWN0SWRzGAggAygFEhUK\r\n            DUl0ZW1TdGF0ZU5hbWUYCSABKAkSEgoKRGVzY1N0cktleRgKIAEoCWIGcHJv\r\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateFacultyLevelInfo), ConfigDataTearlessGateFacultyLevelInfo.Parser, new string[9] { "ID", "FacultyId", "Level", "UnlockFacultyLevel", "UnlockConds", "NeedItems", "EffectIds", "ItemStateName", "DescStrKey" }, null, null, null)
		}));
	}
}
