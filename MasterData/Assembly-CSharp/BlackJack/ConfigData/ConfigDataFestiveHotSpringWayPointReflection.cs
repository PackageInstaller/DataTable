using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFestiveHotSpringWayPointReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFestiveHotSpringWayPointReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CihDb25maWdEYXRhRmVzdGl2ZUhvdFNwcmluZ1dheVBvaW50LnByb3RvEhRC\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\n            U3ViRGF0YURlZmluZS5wcm90byLLAQoiQ29uZmlnRGF0YUZlc3RpdmVIb3RT\n            cHJpbmdXYXlQb2ludBIKCgJJRBgCIAEoBRIUCgxXYXlQb2ludE5hbWUYAyAB\n            KAkSDgoGSXNTd2ltGAQgASgIEhgKEERlZmF1bHRBbmltYXRpb24YBSABKAkS\n            FAoMTmV4dFdheVBvaW50GAYgASgFEg8KB0lzU3RhcnQYByABKAgSDQoFSXNF\n            bmQYCCABKAgSEQoJSXNTcGVjaWFsGAkgASgIEhAKCFN0YXlUaW1lGAogASgF\n            YgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFestiveHotSpringWayPoint), ConfigDataFestiveHotSpringWayPoint.Parser, new string[9] { "ID", "WayPointName", "IsSwim", "DefaultAnimation", "NextWayPoint", "IsStart", "IsEnd", "IsSpecial", "StayTime" }, null, null, null)
		}));
	}
}
