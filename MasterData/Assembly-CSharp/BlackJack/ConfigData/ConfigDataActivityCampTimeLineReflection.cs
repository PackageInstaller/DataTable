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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiRDb25maWdEYXRhQWN0aXZpdHlDYW1wVGltZUxpbmUucHJvdG8SFEJsYWNr\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\n            YXRhRGVmaW5lLnByb3RvIqsBCh5Db25maWdEYXRhQWN0aXZpdHlDYW1wVGlt\n            ZUxpbmUSCgoCSUQYAiABKAUSFAoMVHJpZ2dlclRpbWVzGAMgASgFEg4KBlBy\n            ZWZhYhgEIAEoCRIVCg1IaWRlQ2hhcmFjdGVyGAUgASgIEhgKEEJpbmRDaGFy\n            YWN0ZXJQb3MYBiABKAgSEQoJRWZmZWN0VGlwGAcgASgFEhMKC0NhbWVyYUJs\n            ZW5kGAggASgIYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataActivityCampTimeLine), ConfigDataActivityCampTimeLine.Parser, new string[7] { "ID", "TriggerTimes", "Prefab", "HideCharacter", "BindCharacterPos", "EffectTip", "CameraBlend" }, null, null, null)
		}));
	}
}
