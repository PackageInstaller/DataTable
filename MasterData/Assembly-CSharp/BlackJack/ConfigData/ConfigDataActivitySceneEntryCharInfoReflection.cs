using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataActivitySceneEntryCharInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataActivitySceneEntryCharInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CipDb25maWdEYXRhQWN0aXZpdHlTY2VuZUVudHJ5Q2hhckluZm8ucHJvdG8S\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIuwBCiRDb25maWdEYXRhQWN0aXZpdHlT\n            Y2VuZUVudHJ5Q2hhckluZm8SCgoCSUQYAiABKAUSEgoKQWN0aW9uTGlzdBgD\n            IAMoCRIaChJJbnRlcmFjdEFjdGlvbkxpc3QYBCADKAkSDwoHUG9zVHlwZRgF\n            IAEoBRI2CglDb25kaXRpb24YBiADKAsyIy5CbGFja0phY2suQ29uZmlnRGF0\n            YS5Db25kaXRpb25JbmZvEj8KEkRpc2FwcGVhckNvbmRpdGlvbhgHIAMoCzIj\n            LkJsYWNrSmFjay5Db25maWdEYXRhLkNvbmRpdGlvbkluZm9iBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataActivitySceneEntryCharInfo), ConfigDataActivitySceneEntryCharInfo.Parser, new string[6] { "ID", "ActionList", "InteractActionList", "PosType", "Condition", "DisappearCondition" }, null, null, null)
		}));
	}
}
