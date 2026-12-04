using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class SkinReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static SkinReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChFvYmplY3Qvc2tpbi5wcm90bxIMcHJvdG9fb2JqZWN0InwKCFJvbGVTa2lu" + "EgoKAmlkGAEgASgFEg0KBWlzTmV3GAIgASgIEhIKCmV4cGlyZVRpbWUYAyAB" + "KAMSEwoLbGFzdEFkZFRpbWUYBCABKAUSGAoQZXhwZXJpZW5jZUNhcmRJZBgF" + "IAEoBRISCgppc0JyZWFraW5nGAYgASgIIi8KDFJvbGVTa2luU2hvdxIKCgJp" + "ZBgBIAEoBRITCgtpc19icmVha2luZxgCIAEoCCK5AQoRV2VhcG9uU2tpblZh" + "cmlhbnQSDAoEZ3VpZBgBIAEoBBIKCgJpZBgCIAEoBRITCgt2YXJpYW50VHlw" + "ZRgDIAEoBRIQCgh3ZWFwb25JZBgEIAEoBRIOCgZpdGVtSWQYBSABKAUSEAoI" + "Y29kZUxpc3QYBiADKAUSEgoKZXhwaXJlVGltZRgHIAEoAxITCgtsYXN0QWRk" + "VGltZRgIIAEoBRIYChBleHBlcmllbmNlQ2FyZElkGAkgASgFInoKFVdlYXBv" + "blNraW5WYXJpYW50U2hvdxIMCgRndWlkGAEgASgEEgoKAmlkGAIgASgFEhMK" + "C3ZhcmlhbnRUeXBlGAMgASgFEhAKCHdlYXBvbklkGAQgASgFEg4KBml0ZW1J" + "ZBgFIAEoBRIQCghjb2RlTGlzdBgGIAMoBSKIAgoKV2VhcG9uU2tpbhIKCgJp" + "ZBgBIAEoBRINCgVpc05ldxgCIAEoCBITCgt2YXJpYW50VHlwZRgDIAEoBRIS" + "Cgp2YXJpYW50SWR4GAQgASgFEjcKDmZpeFZhcmlhbnRMaXN0GAUgAygLMh8u" + "cHJvdG9fb2JqZWN0LldlYXBvblNraW5WYXJpYW50EjoKEXJhbmRvbVZhcmlh" + "bnRMaXN0GAYgAygLMh8ucHJvdG9fb2JqZWN0LldlYXBvblNraW5WYXJpYW50" + "EhIKCmV4cGlyZVRpbWUYByABKAMSEwoLbGFzdEFkZFRpbWUYCCABKAUSGAoQ" + "ZXhwZXJpZW5jZUNhcmRJZBgJIAEoBSLCAQoOV2VhcG9uU2tpblNob3cSCgoC" + "aWQYASABKAUSEwoLdmFyaWFudFR5cGUYAiABKAUSEgoKdmFyaWFudElkeBgD" + "IAEoBRI7Cg5maXhWYXJpYW50TGlzdBgEIAMoCzIjLnByb3RvX29iamVjdC5X" + "ZWFwb25Ta2luVmFyaWFudFNob3cSPgoRcmFuZG9tVmFyaWFudExpc3QYBSAD" + "KAsyIy5wcm90b19vYmplY3QuV2VhcG9uU2tpblZhcmlhbnRTaG93Im4KDlRy" + "YWlsaW5nRWZmZWN0EgoKAmlkGAEgASgFEhIKCmV4cGlyZVRpbWUYAiABKAMS" + "EwoLbGFzdEFkZFRpbWUYAyABKAUSGAoQZXhwZXJpZW5jZUNhcmRJZBgEIAEo" + "BRINCgVpc05ldxgFIAEoCCoxChhXRUFQT05fU0tJTl9WQVJJQU5UX1RZUEUS" + "CQoFRklYRUQQABIKCgZSQU5ET00QAUIXWhVweC9wcm90by9wcm90b19vYmpl" + "Y3RiBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(new Type[1] { typeof(WEAPON_SKIN_VARIANT_TYPE) }, new GeneratedClrTypeInfo[7]
		{
			new GeneratedClrTypeInfo(typeof(RoleSkin), RoleSkin.Parser, new string[6] { "Id", "IsNew", "ExpireTime", "LastAddTime", "ExperienceCardId", "IsBreaking" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RoleSkinShow), RoleSkinShow.Parser, new string[2] { "Id", "IsBreaking" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(WeaponSkinVariant), WeaponSkinVariant.Parser, new string[9] { "Guid", "Id", "VariantType", "WeaponId", "ItemId", "CodeList", "ExpireTime", "LastAddTime", "ExperienceCardId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(WeaponSkinVariantShow), WeaponSkinVariantShow.Parser, new string[6] { "Guid", "Id", "VariantType", "WeaponId", "ItemId", "CodeList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(WeaponSkin), WeaponSkin.Parser, new string[9] { "Id", "IsNew", "VariantType", "VariantIdx", "FixVariantList", "RandomVariantList", "ExpireTime", "LastAddTime", "ExperienceCardId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(WeaponSkinShow), WeaponSkinShow.Parser, new string[5] { "Id", "VariantType", "VariantIdx", "FixVariantList", "RandomVariantList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TrailingEffect), TrailingEffect.Parser, new string[5] { "Id", "ExpireTime", "LastAddTime", "ExperienceCardId", "IsNew" }, null, null, null)
		}));
	}
}
