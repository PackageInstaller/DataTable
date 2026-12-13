using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeSceneCustsomizePosInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeSceneCustsomizePosInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CipDb25maWdEYXRhSG9tZVNjZW5lQ3VzdHNvbWl6ZVBvc0luZm8ucHJvdG8S\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIrMCCiRDb25maWdEYXRhSG9tZVNjZW5l\n            Q3VzdHNvbWl6ZVBvc0luZm8SCgoCSUQYAiABKAUSRwoKT2JqZWN0VHlwZRgD\n            IAEoDjIzLkJsYWNrSmFjay5Db25maWdEYXRhLkhvbWVTY2VuZUN1c3Rzb21p\n            emVPYmplY3RUeXBlEhcKD09iamVjdFNob3dJbmRleBgEIAEoBRIQCghFZmZl\n            Y3RJZBgFIAEoBRISCgpBY3Rpb25MaXN0GAYgAygJEhoKEkludGVyYWN0QWN0\n            aW9uTGlzdBgHIAMoCRJHCg9HaWZ0UmVmcmVzaFR5cGUYCCABKA4yLi5CbGFj\n            a0phY2suQ29uZmlnRGF0YS5Ib21lU2NlbmVHaWZ0UmVmcmVzaFR5cGUSEgoK\n            R2lmdFJld2FyZBgJIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeSceneCustsomizePosInfo), ConfigDataHomeSceneCustsomizePosInfo.Parser, new string[8] { "ID", "ObjectType", "ObjectShowIndex", "EffectId", "ActionList", "InteractActionList", "GiftRefreshType", "GiftReward" }, null, null, null)
		}));
	}
}
