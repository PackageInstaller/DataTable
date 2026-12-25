using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPresentFormInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPresentFormInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhUHJlc2VudEZvcm1JbmZvLnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byJ2ChlDb25maWdEYXRhUHJlc2VudEZvcm1JbmZvEgoKAklE\r\n            GAIgASgFEk0KGFNlbGVjdFRpbWVzMlJld2FyZERyb3BJZBgDIAMoCzIrLkJs\r\n            YWNrSmFjay5Db25maWdEYXRhLlByZXNlbnRGb3JtUmV3YXJkSW5mb2IGcHJv\r\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPresentFormInfo), ConfigDataPresentFormInfo.Parser, new string[2] { "ID", "SelectTimes2RewardDropId" }, null, null, null)
		}));
	}
}
