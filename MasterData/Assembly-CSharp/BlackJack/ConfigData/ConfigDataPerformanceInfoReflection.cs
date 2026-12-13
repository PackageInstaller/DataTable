using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPerformanceInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPerformanceInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch9Db25maWdEYXRhUGVyZm9ybWFuY2VJbmZvLnByb3RvEhRCbGFja0phY2su\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\n            ZmluZS5wcm90byJJChlDb25maWdEYXRhUGVyZm9ybWFuY2VJbmZvEgoKAklE\n            GAIgASgFEiAKGENoYXJhY3RlclBlcmZvcm1hbmNlc19JRBgDIAMoBWIGcHJv\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPerformanceInfo), ConfigDataPerformanceInfo.Parser, new string[2] { "ID", "CharacterPerformances_ID" }, null, null, null)
		}));
	}
}
