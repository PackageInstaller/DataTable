using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMoziSkillUnitReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMoziSkillUnitReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhTW96aVNraWxsVW5pdC5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8i0wEKF0NvbmZpZ0RhdGFNb3ppU2tpbGxVbml0EgoKAklEGAIg\r\n            ASgFEgwKBFR5cGUYAyABKAUSDwoHU2tpbGxJRBgEIAEoBRIQCghTa2lsbElE\r\n            MhgFIAEoBRIMCgRJY29uGAYgASgJEhIKCk5hbWVTdHJLZXkYByABKAkSGwoT\r\n            VW5sb2NrTWVzc2FnZVN0cktleRgIIAEoCRIbChNTa2lsbFRpcHNJbmZvU3Ry\r\n            S2V5GAkgASgJEh8KF1NraWxsSXRlbVRpcHNJbmZvU3RyS2V5GAogASgJYgZw\r\n            cm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMoziSkillUnit), ConfigDataMoziSkillUnit.Parser, new string[9] { "ID", "Type", "SkillID", "SkillID2", "Icon", "NameStrKey", "UnlockMessageStrKey", "SkillTipsInfoStrKey", "SkillItemTipsInfoStrKey" }, null, null, null)
		}));
	}
}
