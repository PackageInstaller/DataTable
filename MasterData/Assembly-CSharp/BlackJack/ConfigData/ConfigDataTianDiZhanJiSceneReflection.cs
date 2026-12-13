using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTianDiZhanJiSceneReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTianDiZhanJiSceneReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhVGlhbkRpWmhhbkppU2NlbmUucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvIo8BChtDb25maWdEYXRhVGlhbkRpWmhhbkppU2NlbmUS\r\n            CgoCSUQYAiABKAUSDgoGUHJlZmFiGAMgASgJEhQKDEVudHJ5UG9pbnRJRBgE\r\n            IAEoBRISCgpFbmRQb2ludElEGAUgASgFEhIKCk5hbWVTdHJLZXkYBiABKAkS\r\n            FgoOU2NlbmFyaW9TdHJLZXkYByABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTianDiZhanJiScene), ConfigDataTianDiZhanJiScene.Parser, new string[6] { "ID", "Prefab", "EntryPointID", "EndPointID", "NameStrKey", "ScenarioStrKey" }, null, null, null)
		}));
	}
}
