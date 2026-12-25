using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataActivityCampTimeLineReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataActivityCampTimeLineReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhQWN0aXZpdHlDYW1wVGltZUxpbmUucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIqsBCh5Db25maWdEYXRhQWN0aXZpdHlDYW1wVGlt\r\n            ZUxpbmUSCgoCSUQYAiABKAUSFAoMVHJpZ2dlclRpbWVzGAMgASgFEg4KBlBy\r\n            ZWZhYhgEIAEoCRIVCg1IaWRlQ2hhcmFjdGVyGAUgASgIEhgKEEJpbmRDaGFy\r\n            YWN0ZXJQb3MYBiABKAgSEQoJRWZmZWN0VGlwGAcgASgFEhMKC0NhbWVyYUJs\r\n            ZW5kGAggASgIYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataActivityCampTimeLine), ConfigDataActivityCampTimeLine.Parser, new string[7] { "ID", "TriggerTimes", "Prefab", "HideCharacter", "BindCharacterPos", "EffectTip", "CameraBlend" }, null, null, null)
		}));
	}
}
