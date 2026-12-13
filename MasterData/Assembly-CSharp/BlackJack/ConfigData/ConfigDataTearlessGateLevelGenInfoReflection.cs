using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateLevelGenInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateLevelGenInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhVGVhcmxlc3NHYXRlTGV2ZWxHZW5JbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byJ7CiJDb25maWdEYXRhVGVhcmxlc3NHYXRl\r\n            TGV2ZWxHZW5JbmZvEgoKAklEGAIgASgFEhAKCEdyb3VuZElkGAMgASgFEjcK\r\n            DEdyaWRNYXRlcmlhbBgEIAMoCzIhLkJsYWNrSmFjay5Db25maWdEYXRhLkdy\r\n            aWRNYXRJbmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateLevelGenInfo), ConfigDataTearlessGateLevelGenInfo.Parser, new string[3] { "ID", "GroundId", "GridMaterial" }, null, null, null)
		}));
	}
}
