using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTaiWuXiShuaiBattleSkillInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTaiWuXiShuaiBattleSkillInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CitDb25maWdEYXRhVGFpV3VYaVNodWFpQmF0dGxlU2tpbGxJbmZvLnByb3Rv\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\n            bxoTU3ViRGF0YURlZmluZS5wcm90byKXAQolQ29uZmlnRGF0YVRhaVd1WGlT\n            aHVhaUJhdHRsZVNraWxsSW5mbxIKCgJJRBgCIAEoBRIRCglTa2lsbE5hbWUY\n            AyABKAkSDwoHRW5hYmxlZBgEIAEoCBIOCgZQYXJhbTEYBSABKAUSDgoGUGFy\n            YW0yGAYgASgFEg4KBlBhcmFtMxgHIAEoBRIOCgZQYXJhbTQYCCABKAViBnBy\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTaiWuXiShuaiBattleSkillInfo), ConfigDataTaiWuXiShuaiBattleSkillInfo.Parser, new string[7] { "ID", "SkillName", "Enabled", "Param1", "Param2", "Param3", "Param4" }, null, null, null)
		}));
	}
}
