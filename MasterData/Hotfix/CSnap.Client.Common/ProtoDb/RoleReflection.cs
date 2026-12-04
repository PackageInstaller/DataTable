using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class RoleReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static RoleReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Cg1kYi9yb2xlLnByb3RvEghwcm90b19kYiIpCghVc2VyUm9sZRIdCgVyb2xl" + "cxgBIAMoCzIOLnByb3RvX2RiLlJvbGUijwQKBFJvbGUSDAoEZ3VpZBgBIAEo" + "BBINCgVjZmdJZBgCIAEoBRINCgVncmFkZRgDIAEoBRIPCgdnZXRUaW1lGAQg" + "ASgDEg4KBnNraW5JZBgFIAEoBRIUCgx3ZWFwb25Ta2luSWQYBiABKAUSGgoS" + "cGFzc2l2ZVNraWxsSWRMaXN0GAcgAygFEg4KBkJEUmVkcxgIIAMoBRINCgVp" + "c05ldxgJIAEoCBIdChVzZWNvbmRhcnlXZWFwb25Ta2luSWQYCiABKAUSEgoK" + "ZXhwaXJlVGltZRgLIAEoAxITCgtsYXN0QWRkVGltZRgMIAEoBRIYChBleHBl" + "cmllbmNlQ2FyZElkGA0gASgFEhgKEGdyYWRlUmV3YXJkRmxhZ3MYDyADKAUS" + "EAoIZ3JhZGVFeHAYECABKAMSEwoLZGFpbHlBZGRFeHAYESABKAMSGAoQdHJh" + "aWxpbmdFZmZlY3RJZBgSIAEoBRJMChdhdmF0YXJEZWNvcmF0aW9uV2Vhck1h" + "cBgTIAMoCzIrLnByb3RvX2RiLlJvbGUuQXZhdGFyRGVjb3JhdGlvbldlYXJN" + "YXBFbnRyeRpeChxBdmF0YXJEZWNvcmF0aW9uV2Vhck1hcEVudHJ5EgsKA2tl" + "eRgBIAEoBRItCgV2YWx1ZRgCIAEoCzIeLnByb3RvX2RiLlJvbGVBdmF0YXJE" + "ZWNvcmF0aW9uOgI4ASIxChRSb2xlQXZhdGFyRGVjb3JhdGlvbhIKCgJJZBgB" + "IAEoBRINCgVJbmRleBgCIAEoBUITWhFweC9wcm90by9wcm90b19kYmIGcHJv" + "dG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[3]
		{
			new GeneratedClrTypeInfo(typeof(UserRole), UserRole.Parser, new string[1] { "Roles" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(Role), Role.Parser, new string[18]
			{
				"Guid", "CfgId", "Grade", "GetTime", "SkinId", "WeaponSkinId", "PassiveSkillIdList", "BDReds", "IsNew", "SecondaryWeaponSkinId",
				"ExpireTime", "LastAddTime", "ExperienceCardId", "GradeRewardFlags", "GradeExp", "DailyAddExp", "TrailingEffectId", "AvatarDecorationWearMap"
			}, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(RoleAvatarDecoration), RoleAvatarDecoration.Parser, new string[2] { "Id", "Index" }, null, null, null)
		}));
	}
}
