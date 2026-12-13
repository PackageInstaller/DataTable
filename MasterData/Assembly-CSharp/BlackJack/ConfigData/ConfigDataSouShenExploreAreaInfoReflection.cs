using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenExploreAreaInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenExploreAreaInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhU291U2hlbkV4cGxvcmVBcmVhSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8ijwIKIENvbmZpZ0RhdGFTb3VTaGVuRXhwbG9y\r\n            ZUFyZWFJbmZvEgoKAklEGAIgASgFEhUKDVVubG9ja0V2ZW50SWQYAyABKAUS\r\n            EQoJU2NlbmVQYXRoGAQgASgJEhMKC01pbmlNYXBQYXRoGAUgASgJEhQKDEN1\r\n            dEluVmlkZW9JRBgGIAEoBRIUCgxGaXJzdEV2ZW50SWQYByABKAUSGAoQUGxh\r\n            eWVyUHJlZmFiUGF0aBgIIAEoCRIXCg9IaWRlTHVhbktvbmdCdG4YCSABKAgS\r\n            FgoOSGlkZVRpbWVDaGFuZ2UYCiABKAgSEgoKTmFtZVN0cktleRgLIAEoCRIV\r\n            Cg1UaW1lVGlwU3RyS2V5GAwgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenExploreAreaInfo), ConfigDataSouShenExploreAreaInfo.Parser, new string[11]
			{
				"ID", "UnlockEventId", "ScenePath", "MiniMapPath", "CutInVideoID", "FirstEventId", "PlayerPrefabPath", "HideLuanKongBtn", "HideTimeChange", "NameStrKey",
				"TimeTipStrKey"
			}, null, null, null)
		}));
	}
}
