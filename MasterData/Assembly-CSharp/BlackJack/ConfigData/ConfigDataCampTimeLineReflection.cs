using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCampTimeLineReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCampTimeLineReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChxDb25maWdEYXRhQ2FtcFRpbWVMaW5lLnByb3RvEhRCbGFja0phY2suQ29u\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\n            ZS5wcm90byKjAQoWQ29uZmlnRGF0YUNhbXBUaW1lTGluZRIKCgJJRBgCIAEo\n            BRIUCgxUcmlnZ2VyVGltZXMYAyABKAUSDgoGUHJlZmFiGAQgASgJEhUKDUhp\n            ZGVDaGFyYWN0ZXIYBSABKAgSGAoQQmluZENoYXJhY3RlclBvcxgGIAEoCBIR\n            CglFZmZlY3RUaXAYByABKAUSEwoLQ2FtZXJhQmxlbmQYCCABKAhiBnByb3Rv\n            Mw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCampTimeLine), ConfigDataCampTimeLine.Parser, new string[7] { "ID", "TriggerTimes", "Prefab", "HideCharacter", "BindCharacterPos", "EffectTip", "CameraBlend" }, null, null, null)
		}));
	}
}
