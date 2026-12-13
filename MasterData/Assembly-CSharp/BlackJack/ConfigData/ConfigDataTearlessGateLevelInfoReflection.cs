using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiVDb25maWdEYXRhVGVhcmxlc3NHYXRlTGV2ZWxJbmZvLnByb3RvEhRCbGFj\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\n            RGF0YURlZmluZS5wcm90byKpAQofQ29uZmlnRGF0YVRlYXJsZXNzR2F0ZUxl\n            dmVsSW5mbxIKCgJJRBgCIAEoBRIhChlQZXJmZWN0RXhwbG9yYXRpb25FdmVu\n            dElkGAMgASgFEgoKAkJnGAQgASgJEjcKDEdyaWRNYXRlcmlhbBgFIAMoCzIh\n            LkJsYWNrSmFjay5Db25maWdEYXRhLkdyaWRNYXRJbmZvEhIKCk5hbWVTdHJL\n            ZXkYBiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateLevelInfo), ConfigDataTearlessGateLevelInfo.Parser, new string[5] { "ID", "PerfectExplorationEventId", "Bg", "GridMaterial", "NameStrKey" }, null, null, null)
		}));
	}
}
