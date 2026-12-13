using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataWorldMapInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataWorldMapInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChxDb25maWdEYXRhV29ybGRNYXBJbmZvLnByb3RvEhRCbGFja0phY2suQ29u\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\n            ZS5wcm90byKnAwoWQ29uZmlnRGF0YVdvcmxkTWFwSW5mbxIKCgJJRBgCIAEo\n            BRIwCgRUeXBlGAMgASgOMiIuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuV29ybGRN\n            YXBUeXBlEg8KB0dyb3VwSWQYBCABKAUSFQoNU3RhcnRXYXlQb2ludBgFIAEo\n            BRIYChBSZXR1cm5Xb3JsZE1hcElkGAYgASgFEjcKClVubG9ja0NvbmQYByAD\n            KAsyIy5CbGFja0phY2suQ29uZmlnRGF0YS5Db25kaXRpb25JbmZvEhAKCFdv\n            cmxkTWFwGAggASgJEhcKD0JhY2tncm91bmRXaWR0aBgJIAEoBRIYChBCYWNr\n            Z3JvdW5kSGVpZ2h0GAogASgFEhkKEUJhY2tncm91bmRPZmZzZXRYGAsgASgF\n            EhkKEUJhY2tncm91bmRPZmZzZXRZGAwgASgFEhcKD0JhY2tncm91bmRNdXNp\n            YxgNIAEoCRIYChBTaG93U3RhZ2VFdmVudElkGA4gAygFEhIKCk5hbWVTdHJL\n            ZXkYDyABKAkSEgoKRGVzY1N0cktleRgQIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWorldMapInfo), ConfigDataWorldMapInfo.Parser, new string[15]
			{
				"ID", "Type", "GroupId", "StartWayPoint", "ReturnWorldMapId", "UnlockCond", "WorldMap", "BackgroundWidth", "BackgroundHeight", "BackgroundOffsetX",
				"BackgroundOffsetY", "BackgroundMusic", "ShowStageEventId", "NameStrKey", "DescStrKey"
			}, null, null, null)
		}));
	}
}
