using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBigExpressionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBigExpressionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhQmlnRXhwcmVzc2lvbkluZm8ucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvIpYBChtDb25maWdEYXRhQmlnRXhwcmVzc2lvbkluZm8S\n            CgoCSUQYAiABKAUSDQoFR3JvdXAYAyABKAUSSgoVRXhwcmVzc2lvblB1cnBv\n            c2VUeXBlGAQgASgOMisuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuRXhwcmVzc2lv\n            blB1cnBvc2VUeXBlEhAKCEljb25QYXRoGAUgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBigExpressionInfo), ConfigDataBigExpressionInfo.Parser, new string[4] { "ID", "Group", "ExpressionPurposeType", "IconPath" }, null, null, null)
		}));
	}
}
