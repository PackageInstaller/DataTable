using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class SkinReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static SkinReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Cg1kYi9za2luLnByb3RvEghwcm90b19kYiLLAQoIVXNlclNraW4SJQoJcm9s" + "ZVNraW5zGAEgAygLMhIucHJvdG9fZGIuUm9sZVNraW4SKQoLd2VhcG9uU2tp" + "bnMYAiADKAsyFC5wcm90b19kYi5XZWFwb25Ta2luEjoKFXdlYXBvblZhcmlh" + "bnRUZW1wTGlzdBgDIAMoCzIbLnByb3RvX2RiLldlYXBvblNraW5WYXJpYW50" + "EjEKD3RyYWlsaW5nRWZmZWN0cxgEIAMoCzIYLnByb3RvX2RiLlRyYWlsaW5n" + "RWZmZWN0IooBCghSb2xlU2tpbhIMCgRndWlkGAEgASgEEgoKAmlkGAIgASgF" + "Eg0KBWlzTmV3GAMgASgIEhIKCmV4cGlyZVRpbWUYBCABKAMSEwoLbGFzdEFk" + "ZFRpbWUYBSABKAUSGAoQZXhwZXJpZW5jZUNhcmRJZBgGIAEoBRISCgppc0Jy" + "ZWFraW5nGAcgASgIIpACCgpXZWFwb25Ta2luEgwKBGd1aWQYASABKAQSCgoC" + "aWQYAiABKAUSDQoFaXNOZXcYAyABKAgSEwoLdmFyaWFudFR5cGUYBCABKAUS" + "EgoKdmFyaWFudElkeBgFIAEoBRI1ChBmaXhWYXJpYW50SWRMaXN0GAYgAygL" + "MhsucHJvdG9fZGIuV2VhcG9uU2tpblZhcmlhbnQSNgoRcmFuZG9tVmFyaWFu" + "dExpc3QYByADKAsyGy5wcm90b19kYi5XZWFwb25Ta2luVmFyaWFudBISCgpl" + "eHBpcmVUaW1lGAggASgDEhMKC2xhc3RBZGRUaW1lGAkgASgFEhgKEGV4cGVy" + "aWVuY2VDYXJkSWQYCiABKAUiuQEKEVdlYXBvblNraW5WYXJpYW50EgwKBGd1" + "aWQYASABKAQSCgoCaWQYAiABKAUSEwoLVmFyaWFudFR5cGUYAyABKAUSEAoI" + "V2VhcG9uSWQYBCABKAUSDgoGaXRlbUlkGAUgASgFEhAKCGNvZGVMaXN0GAYg" + "AygFEhIKCmV4cGlyZVRpbWUYByABKAMSEwoLbGFzdEFkZFRpbWUYCCABKAUS" + "GAoQZXhwZXJpZW5jZUNhcmRJZBgJIAEoBSJ8Cg5UcmFpbGluZ0VmZmVjdBIM" + "CgRndWlkGAEgASgEEgoKAmlkGAIgASgFEhIKCmV4cGlyZVRpbWUYAyABKAMS" + "EwoLbGFzdEFkZFRpbWUYBCABKAUSGAoQZXhwZXJpZW5jZUNhcmRJZBgFIAEo" + "BRINCgVpc05ldxgGIAEoCEITWhFweC9wcm90by9wcm90b19kYmIGcHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[5]
		{
			new GeneratedClrTypeInfo(typeof(UserSkin), UserSkin.Parser, new string[4] { "RoleSkins", "WeaponSkins", "WeaponVariantTempList", "TrailingEffects" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RoleSkin), RoleSkin.Parser, new string[7] { "Guid", "Id", "IsNew", "ExpireTime", "LastAddTime", "ExperienceCardId", "IsBreaking" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(WeaponSkin), WeaponSkin.Parser, new string[10] { "Guid", "Id", "IsNew", "VariantType", "VariantIdx", "FixVariantIdList", "RandomVariantList", "ExpireTime", "LastAddTime", "ExperienceCardId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(WeaponSkinVariant), WeaponSkinVariant.Parser, new string[9] { "Guid", "Id", "VariantType", "WeaponId", "ItemId", "CodeList", "ExpireTime", "LastAddTime", "ExperienceCardId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TrailingEffect), TrailingEffect.Parser, new string[6] { "Guid", "Id", "ExpireTime", "LastAddTime", "ExperienceCardId", "IsNew" }, null, null, null)
		}));
	}
}
