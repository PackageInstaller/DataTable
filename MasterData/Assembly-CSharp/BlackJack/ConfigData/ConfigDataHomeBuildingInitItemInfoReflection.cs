using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeBuildingInitItemInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeBuildingInitItemInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhSG9tZUJ1aWxkaW5nSW5pdEl0ZW1JbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byJjCiJDb25maWdEYXRhSG9tZUJ1aWxkaW5n\r\n            SW5pdEl0ZW1JbmZvEgoKAklEGAIgASgFEjEKCU1hdGVyaWFscxgDIAMoCzIe\r\n            LkJsYWNrSmFjay5Db25maWdEYXRhLkl0ZW1JbmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeBuildingInitItemInfo), ConfigDataHomeBuildingInitItemInfo.Parser, new string[2] { "ID", "Materials" }, null, null, null)
		}));
	}
}
