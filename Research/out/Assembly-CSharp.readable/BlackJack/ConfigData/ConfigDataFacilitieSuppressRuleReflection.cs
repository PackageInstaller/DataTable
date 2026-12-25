using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFacilitieSuppressRuleReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFacilitieSuppressRuleReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhRmFjaWxpdGllU3VwcHJlc3NSdWxlLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byJICh9Db25maWdEYXRhRmFjaWxpdGllU3VwcHJl\r\n            c3NSdWxlEgoKAklEGAIgASgFEhkKEVN1cHByZXNzQ2F0ZWdvcnlzGAMgAygF\r\n            YgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFacilitieSuppressRule), ConfigDataFacilitieSuppressRule.Parser, new string[2] { "ID", "SuppressCategorys" }, null, null, null)
		}));
	}
}
