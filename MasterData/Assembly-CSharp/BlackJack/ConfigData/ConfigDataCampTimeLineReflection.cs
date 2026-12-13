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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChxDb25maWdEYXRhQ2FtcFRpbWVMaW5lLnByb3RvEhRCbGFja0phY2suQ29u\r\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\r\n            ZS5wcm90byKjAQoWQ29uZmlnRGF0YUNhbXBUaW1lTGluZRIKCgJJRBgCIAEo\r\n            BRIUCgxUcmlnZ2VyVGltZXMYAyABKAUSDgoGUHJlZmFiGAQgASgJEhUKDUhp\r\n            ZGVDaGFyYWN0ZXIYBSABKAgSGAoQQmluZENoYXJhY3RlclBvcxgGIAEoCBIR\r\n            CglFZmZlY3RUaXAYByABKAUSEwoLQ2FtZXJhQmxlbmQYCCABKAhiBnByb3Rv\r\n            Mw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCampTimeLine), ConfigDataCampTimeLine.Parser, new string[7] { "ID", "TriggerTimes", "Prefab", "HideCharacter", "BindCharacterPos", "EffectTip", "CameraBlend" }, null, null, null)
		}));
	}
}
