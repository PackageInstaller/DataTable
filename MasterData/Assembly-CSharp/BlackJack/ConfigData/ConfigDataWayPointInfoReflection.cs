using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataWayPointInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataWayPointInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChxDb25maWdEYXRhV2F5UG9pbnRJbmZvLnByb3RvEhRCbGFja0phY2suQ29u\r\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\r\n            ZS5wcm90byLCAgoWQ29uZmlnRGF0YVdheVBvaW50SW5mbxIKCgJJRBgCIAEo\r\n            BRITCgtXYXlQb2ludFJlcxgDIAEoCRIUCgxMaW5rZWRQb2ludHMYBCADKAUS\r\n            DwoHQ2hhcHRlchgFIAEoBRILCgNGb2cYBiABKAkSEQoJU3RvcFBvaW50GAcg\r\n            ASgFEjgKDFdheVBvaW50VHlwZRgIIAEoDjIiLkJsYWNrSmFjay5Db25maWdE\r\n            YXRhLldheVBvaW50VHlwZRI8Cg9BcHBlYXJDb25kaXRpb24YCSADKAsyIy5C\r\n            bGFja0phY2suQ29uZmlnRGF0YS5Db25kaXRpb25JbmZvEg4KBkNhbXBJZBgK\r\n            IAEoBRIPCgdTdGFnZUlkGAsgASgFEhcKD0hpZGVTaG93U3RhdGVJZBgMIAEo\r\n            BRIOCgZJc1RlbGUYDSABKAhiBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWayPointInfo), ConfigDataWayPointInfo.Parser, new string[12]
			{
				"ID", "WayPointRes", "LinkedPoints", "Chapter", "Fog", "StopPoint", "WayPointType", "AppearCondition", "CampId", "StageId",
				"HideShowStateId", "IsTele"
			}, null, null, null)
		}));
	}
}
