using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenCardDecomposeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenCardDecomposeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhU291U2hlbkNhcmREZWNvbXBvc2VJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byJyCiJDb25maWdEYXRhU291U2hlbkNhcmRE\r\n            ZWNvbXBvc2VJbmZvEgoKAklEGAIgASgFEiwKBlJhcml0eRgDIAEoDjIcLkJs\r\n            YWNrSmFjay5Db25maWdEYXRhLlJhcml0eRISCgpZYW9DaGVuTnVtGAQgASgF\r\n            YgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenCardDecomposeInfo), ConfigDataSouShenCardDecomposeInfo.Parser, new string[3] { "ID", "Rarity", "YaoChenNum" }, null, null, null)
		}));
	}
}
