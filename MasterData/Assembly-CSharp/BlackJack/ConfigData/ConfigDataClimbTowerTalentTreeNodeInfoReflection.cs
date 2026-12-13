using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataClimbTowerTalentTreeNodeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataClimbTowerTalentTreeNodeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhQ2xpbWJUb3dlclRhbGVudFRyZWVOb2RlSW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iywEKJkNvbmZpZ0RhdGFDbGltYlRv\r\n            d2VyVGFsZW50VHJlZU5vZGVJbmZvEgoKAklEGAIgASgFEhgKEFVzZWRUYWxl\r\n            bnRQb2ludHMYAyABKAUSPgoKRWZmZWN0VHlwZRgEIAEoDjIqLkJsYWNrSmFj\r\n            ay5Db25maWdEYXRhLkNsaW1iVG93ZXJUYWxlbnRUeXBlEhQKDFRhbGVudElE\r\n            TGlzdBgFIAMoBRIRCglJbWFnZVBhdGgYBiABKAkSEgoKTmFtZVN0cktleRgH\r\n            IAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataClimbTowerTalentTreeNodeInfo), ConfigDataClimbTowerTalentTreeNodeInfo.Parser, new string[6] { "ID", "UsedTalentPoints", "EffectType", "TalentIDList", "ImagePath", "NameStrKey" }, null, null, null)
		}));
	}
}
