using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMissionWayPointListInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMissionWayPointListInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhTWlzc2lvbldheVBvaW50TGlzdEluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIkUKIUNvbmZpZ0RhdGFNaXNzaW9uV2F5UG9p\r\n            bnRMaXN0SW5mbxIKCgJJRBgCIAEoBRIUCgxXYXlQb2ludExpc3QYAyADKAVi\r\n            BnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMissionWayPointListInfo), ConfigDataMissionWayPointListInfo.Parser, new string[2] { "ID", "WayPointList" }, null, null, null)
		}));
	}
}
