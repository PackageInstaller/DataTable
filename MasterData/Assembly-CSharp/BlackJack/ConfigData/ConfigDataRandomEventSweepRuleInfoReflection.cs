using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRandomEventSweepRuleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRandomEventSweepRuleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhUmFuZG9tRXZlbnRTd2VlcFJ1bGVJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byJECiJDb25maWdEYXRhUmFuZG9tRXZlbnRT\r\n            d2VlcFJ1bGVJbmZvEgoKAklEGAIgASgFEhIKClN3ZWVwTGV2ZWwYAyABKAVi\r\n            BnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRandomEventSweepRuleInfo), ConfigDataRandomEventSweepRuleInfo.Parser, new string[2] { "ID", "SweepLevel" }, null, null, null)
		}));
	}
}
