using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateLevelGroundInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateLevelGroundInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhVGVhcmxlc3NHYXRlTGV2ZWxHcm91bmRJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byKVAQolQ29uZmlnRGF0YVRlYXJsZXNz\r\n            R2F0ZUxldmVsR3JvdW5kSW5mbxIKCgJJRBgCIAEoBRIQCghSb3dDb3VudBgD\r\n            IAEoBRITCgtDb2x1bW5Db3VudBgEIAEoBRI5CgtMb2NrZWRHcmlkcxgFIAMo\r\n            CzIkLkJsYWNrSmFjay5Db25maWdEYXRhLkxvY2tlZEdyaWRJbmZvYgZwcm90\r\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateLevelGroundInfo), ConfigDataTearlessGateLevelGroundInfo.Parser, new string[4] { "ID", "RowCount", "ColumnCount", "LockedGrids" }, null, null, null)
		}));
	}
}
