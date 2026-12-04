using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class DsaBattleReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static DsaBattleReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChdvYmplY3QvZHNhX2JhdHRsZS5wcm90bxIMcHJvdG9fb2JqZWN0GhFvYmpl" + "Y3Qvc2tpbi5wcm90byLfAgoQcGxheWVyX2pvaW5fcm9vbRIQCghwbGF5ZXJJ" + "ZBgBIAEoDRISCgpwbGF5ZXJOYW1lGAIgASgJEg4KBnRlYW1JZBgDIAEoDRIR" + "Cgl0ZWFtSW5kZXgYBCABKA0SJwoEdGVhbRgGIAEoCzIZLnByb3RvX29iamVj" + "dC5wbGF5ZXJfdGVhbRIMCgRpc0FpGAcgASgIEhEKCWRzVmVyc2lvbhgIIAEo" + "BRJBCgp1c2VyX3BhcmFtGAkgAygLMi0ucHJvdG9fb2JqZWN0LnBsYXllcl9q" + "b2luX3Jvb20uVXNlclBhcmFtRW50cnkSFAoMbmFtZXBsYXRlX2lkGAsgASgF" + "EhQKDGlzX3NwZWN0YXRvchgMIAEoCBIXCg9hZmtfY2hlY2tfbGV2ZWwYDSAB" + "KAUaMAoOVXNlclBhcmFtRW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIg" + "ASgDOgI4ASL/BAoLcGxheWVyX3JvbGUSDgoGcm9sZUlkGAEgASgNEg0KBWxl" + "dmVsGAIgASgFEjEKBGF0dHIYAyADKAsyIy5wcm90b19vYmplY3QucGxheWVy" + "X3JvbGUuQXR0ckVudHJ5EjMKBXNraWxsGAQgAygLMiQucHJvdG9fb2JqZWN0" + "LnBsYXllcl9yb2xlLlNraWxsRW50cnkSKAoIcm9sZVNraW4YBiABKAsyFi5w" + "cm90b19vYmplY3QuUm9sZVNraW4SLAoKd2VhcG9uU2tpbhgHIAEoCzIYLnBy" + "b3RvX29iamVjdC5XZWFwb25Ta2luEjUKE3NlY29uZGFyeVdlYXBvblNraW4Y" + "CCABKAsyGC5wcm90b19vYmplY3QuV2VhcG9uU2tpbhIQCghiZElkTGlzdBgJ" + "IAMoBRJRChRhdmF0YXJEZWNvcmF0aW9uV2VhchgKIAMoCzIzLnByb3RvX29i" + "amVjdC5wbGF5ZXJfcm9sZS5BdmF0YXJEZWNvcmF0aW9uV2VhckVudHJ5EgwK" + "BGFpSWQYCyABKAUSDwoHYW5pbV9pZBgMIAMoBRIaChJ0cmFpbGluZ19lZmZl" + "Y3RfaWQYDSABKAUSDQoFYWlfYmQYDiADKAUSEwoLYmRfZ3JvdXBfaWQYDyAD" + "KAUaKwoJQXR0ckVudHJ5EgsKA2tleRgBIAEoBRINCgV2YWx1ZRgCIAEoAzoC" + "OAEaLAoKU2tpbGxFbnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiABKAU6" + "AjgBGjsKGUF2YXRhckRlY29yYXRpb25XZWFyRW50cnkSCwoDa2V5GAEgASgF" + "Eg0KBXZhbHVlGAIgASgFOgI4ASJQCgtwbGF5ZXJfdGVhbRIoCgVyb2xlcxgB" + "IAMoCzIZLnByb3RvX29iamVjdC5wbGF5ZXJfcm9sZRIXCg9tYWluX3JvbGVf" + "aW5kZXgYAiABKAVCF1oVcHgvcHJvdG8vcHJvdG9fb2JqZWN0YgZwcm90bzM="), new FileDescriptor[1] { SkinReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[3]
		{
			new GeneratedClrTypeInfo(typeof(player_join_room), player_join_room.Parser, new string[11]
			{
				"PlayerId", "PlayerName", "TeamId", "TeamIndex", "Team", "IsAi", "DsVersion", "UserParam", "NameplateId", "IsSpectator",
				"AfkCheckLevel"
			}, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(player_role), player_role.Parser, new string[14]
			{
				"RoleId", "Level", "Attr", "Skill", "RoleSkin", "WeaponSkin", "SecondaryWeaponSkin", "BdIdList", "AvatarDecorationWear", "AiId",
				"AnimId", "TrailingEffectId", "AiBd", "BdGroupId"
			}, null, null, new GeneratedClrTypeInfo[3]),
			new GeneratedClrTypeInfo(typeof(player_team), player_team.Parser, new string[2] { "Roles", "MainRoleIndex" }, null, null, null)
		}));
	}
}
