using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class UserRoleReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static UserRoleReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChZvYmplY3QvdXNlcl9yb2xlLnByb3RvEgxwcm90b19vYmplY3QiiQQKBFJv" + "bGUSDQoFY2ZnSWQYASABKAUSDQoFZ3JhZGUYAiABKAUSDwoHZ2V0VGltZRgD" + "IAEoAxIOCgZza2luSWQYBCABKAUSFAoMd2VhcG9uU2tpbklkGAUgASgFEhoK" + "EnBhc3NpdmVTa2lsbElkTGlzdBgGIAMoBRIOCgZCRFJlZHMYByADKAUSDQoF" + "aXNOZXcYCCABKAgSHQoVc2Vjb25kYXJ5V2VhcG9uU2tpbklkGAkgASgFEhIK" + "CmV4cGlyZVRpbWUYCiABKAMSEwoLbGFzdEFkZFRpbWUYCyABKAUSGAoQZXhw" + "ZXJpZW5jZUNhcmRJZBgMIAEoBRIYChBncmFkZVJld2FyZEZsYWdzGA8gAygF" + "EhAKCGdyYWRlRXhwGBAgASgDEhMKC2RhaWx5QWRkRXhwGBEgASgDEhgKEHRy" + "YWlsaW5nRWZmZWN0SWQYEiABKAUSUAoXYXZhdGFyRGVjb3JhdGlvbldlYXJN" + "YXAYEyADKAsyLy5wcm90b19vYmplY3QuUm9sZS5BdmF0YXJEZWNvcmF0aW9u" + "V2Vhck1hcEVudHJ5GmIKHEF2YXRhckRlY29yYXRpb25XZWFyTWFwRW50cnkS" + "CwoDa2V5GAEgASgFEjEKBXZhbHVlGAIgASgLMiIucHJvdG9fb2JqZWN0LlJv" + "bGVBdmF0YXJEZWNvcmF0aW9uOgI4ASIxChRSb2xlQXZhdGFyRGVjb3JhdGlv" + "bhIKCgJJZBgBIAEoBRINCgVJbmRleBgCIAEoBUIXWhVweC9wcm90by9wcm90" + "b19vYmplY3RiBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(Role), Role.Parser, new string[17]
			{
				"CfgId", "Grade", "GetTime", "SkinId", "WeaponSkinId", "PassiveSkillIdList", "BDReds", "IsNew", "SecondaryWeaponSkinId", "ExpireTime",
				"LastAddTime", "ExperienceCardId", "GradeRewardFlags", "GradeExp", "DailyAddExp", "TrailingEffectId", "AvatarDecorationWearMap"
			}, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(RoleAvatarDecoration), RoleAvatarDecoration.Parser, new string[2] { "Id", "Index" }, null, null, null)
		}));
	}
}
