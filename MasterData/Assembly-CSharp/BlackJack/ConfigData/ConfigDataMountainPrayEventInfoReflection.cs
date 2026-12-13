using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMountainPrayEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMountainPrayEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhTW91bnRhaW5QcmF5RXZlbnRJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byKaAQofQ29uZmlnRGF0YU1vdW50YWluUHJheUV2\r\n            ZW50SW5mbxIKCgJJRBgCIAEoBRI7CgVCdWZmcxgDIAMoCzIsLkJsYWNrSmFj\r\n            ay5Db25maWdEYXRhLk1vdW50YWluQnVmZldpdGhXZWlnaHQSDgoGV2VpZ2h0\r\n            GAQgASgFEg0KBUdyb3VwGAUgASgFEg8KB01vZGVsSWQYBiABKAViBnByb3Rv\r\n            Mw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMountainPrayEventInfo), ConfigDataMountainPrayEventInfo.Parser, new string[5] { "ID", "Buffs", "Weight", "Group", "ModelId" }, null, null, null)
		}));
	}
}
