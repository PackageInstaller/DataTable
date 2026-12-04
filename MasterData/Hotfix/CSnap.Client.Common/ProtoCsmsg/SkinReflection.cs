using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class SkinReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static SkinReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChJtZXNzYWdlL3NraW4ucHJvdG8SC3Byb3RvX2NzbXNnGhFvYmplY3Qvc2tp" + "bi5wcm90byIQCg5DU19HZXRVc2VyU2tpbiLhAQoOU0NfR2V0VXNlclNraW4S" + "KQoJcm9sZVNraW5zGAEgAygLMhYucHJvdG9fb2JqZWN0LlJvbGVTa2luEi0K" + "C3dlYXBvblNraW5zGAIgAygLMhgucHJvdG9fb2JqZWN0LldlYXBvblNraW4S" + "PgoVd2VhcG9uVmFyaWFudFRlbXBMaXN0GAMgAygLMh8ucHJvdG9fb2JqZWN0" + "LldlYXBvblNraW5WYXJpYW50EjUKD3RyYWlsaW5nRWZmZWN0cxgEIAMoCzIc" + "LnByb3RvX29iamVjdC5UcmFpbGluZ0VmZmVjdCI9ChFTQ19Ob3RpZnlSb2xl" + "U2tpbhIoCghyb2xlU2tpbhgBIAEoCzIWLnByb3RvX29iamVjdC5Sb2xlU2tp" + "biJDChNTQ19Ob3RpZnlXZWFwb25Ta2luEiwKCndlYXBvblNraW4YASABKAsy" + "GC5wcm90b19vYmplY3QuV2VhcG9uU2tpbiJPChdTQ19Ob3RpZnlUcmFpbGlu" + "Z0VmZmVjdBI0Cg50cmFpbGluZ0VmZmVjdBgBIAEoCzIcLnByb3RvX29iamVj" + "dC5UcmFpbGluZ0VmZmVjdCIhCg9DU19Mb29rUm9sZVNraW4SDgoGc2tpbklk" + "GAEgASgFIiMKEUNTX0xvb2tXZWFwb25Ta2luEg4KBnNraW5JZBgBIAEoBSIz" + "ChFDU19Td2l0Y2hSb2xlU2tpbhIOCgZyb2xlSWQYASABKAUSDgoGc2tpbklk" + "GAIgASgFIkYKEVNDX1N3aXRjaFJvbGVTa2luEhEKCWVycm9yQ29kZRgBIAEo" + "BRIOCgZyb2xlSWQYAiABKAUSDgoGc2tpbklkGAMgASgFIjUKE0NTX1N3aXRj" + "aFdlYXBvblNraW4SDgoGcm9sZUlkGAEgASgFEg4KBnNraW5JZBgCIAEoBSJI" + "ChNTQ19Td2l0Y2hXZWFwb25Ta2luEhEKCWVycm9yQ29kZRgBIAEoBRIOCgZy" + "b2xlSWQYAiABKAUSDgoGc2tpbklkGAMgASgFInEKGlNDX05vdGlmeVZhcmlh" + "bnRXZWFwb25Ta2luEg4KBnNraW5JZBgBIAEoBRIRCglpc1JlcGxhY2UYAiAB" + "KAgSMAoHdmFyaWFudBgDIAEoCzIfLnByb3RvX29iamVjdC5XZWFwb25Ta2lu" + "VmFyaWFudCJTChpDU19DaG9pY2VWYXJpYW50V2VhcG9uU2tpbhINCgVpbmRl" + "eBgBIAEoBRIRCglpc1JlcGxhY2UYAiABKAgSEwoLcmVwbGFjZXNJZHgYAyAB" + "KAUi5gEKGlNDX0Nob2ljZVZhcmlhbnRXZWFwb25Ta2luEhEKCWVycm9yQ29k" + "ZRgBIAEoBRJFCgdpdGVtTWFwGAMgAygLMjQucHJvdG9fY3Ntc2cuU0NfQ2hv" + "aWNlVmFyaWFudFdlYXBvblNraW4uSXRlbU1hcEVudHJ5Ej4KFXdlYXBvblZh" + "cmlhbnRUZW1wTGlzdBgEIAMoCzIfLnByb3RvX29iamVjdC5XZWFwb25Ta2lu" + "VmFyaWFudBouCgxJdGVtTWFwRW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVl" + "GAIgASgDOgI4ASJUChdDU19Vc2VWYXJpYW50V2VhcG9uU2tpbhIQCgh3ZWFw" + "b25JZBgBIAEoBRITCgt2YXJpYW50VHlwZRgCIAEoBRISCgp2YXJpYW50SWR4" + "GAMgASgFIlUKF1NDX1VzZVZhcmlhbnRXZWFwb25Ta2luEhEKCWVycm9yQ29k" + "ZRgBIAEoBRITCgt2YXJpYW50VHlwZRgCIAEoBRISCgp2YXJpYW50SWR4GAMg" + "ASgFIigKFkNTX1dlYXBvblNraW5TeW50aGVzaXMSDgoGc2tpbklkGAEgASgF" + "IlkKFlNDX1dlYXBvblNraW5TeW50aGVzaXMSEQoJZXJyb3JDb2RlGAEgASgF" + "EiwKCndlYXBvblNraW4YAiABKAsyGC5wcm90b19vYmplY3QuV2VhcG9uU2tp" + "biJKChVXZWFwb25Ta2luV2l0aFZhcmlhbnQSDAoEZ3VpZBgBIAEoBBIQCgh3" + "ZWFwb25JZBgCIAEoBRIRCgl2YXJpYW50SWQYAyABKAUigAEKE1NDX05vdGlm" + "eUV4cGlyZVNraW4SEwoLcm9sZVNraW5JZHMYASADKAUSOQoNd2VhcG9uU2tp" + "bklkcxgCIAMoCzIiLnByb3RvX2NzbXNnLldlYXBvblNraW5XaXRoVmFyaWFu" + "dBIZChF0cmFpbGluZ0VmZmVjdElkcxgDIAMoBSI8ChZDU19Sb2xlU2tpblNl" + "dEJyZWFraW5nEg4KBnNraW5JZBgBIAEoBRISCgppc0JyZWFraW5nGAIgASgI" + "Ik8KFlNDX1JvbGVTa2luU2V0QnJlYWtpbmcSEQoJZXJyb3JDb2RlGAEgASgF" + "Eg4KBnNraW5JZBgCIAEoBRISCgppc0JyZWFraW5nGAMgASgIIjoKFkNTX0Vx" + "dWlwVHJhaWxpbmdFZmZlY3QSEAoIZWZmZWN0SWQYASABKAUSDgoGcm9sZUlk" + "GAIgASgFIk0KFlNDX0VxdWlwVHJhaWxpbmdFZmZlY3QSEQoJZXJyb3JDb2Rl" + "GAEgASgFEhAKCGVmZmVjdElkGAIgASgFEg4KBnJvbGVJZBgDIAEoBSI8ChhD" + "U19VbmVxdWlwVHJhaWxpbmdFZmZlY3QSEAoIZWZmZWN0SWQYASABKAUSDgoG" + "cm9sZUlkGAIgASgFIk8KGFNDX1VuZXF1aXBUcmFpbGluZ0VmZmVjdBIRCgll" + "cnJvckNvZGUYASABKAUSEAoIZWZmZWN0SWQYAiABKAUSDgoGcm9sZUlkGAMg" + "ASgFIikKFUNTX0xvb2tUcmFpbGluZ0VmZmVjdBIQCghlZmZlY3RJZBgBIAEo" + "BUIWWhRweC9wcm90by9wcm90b19jc21zZ2IGcHJvdG8z"), new FileDescriptor[1] { ProtoObject.SkinReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[27]
		{
			new GeneratedClrTypeInfo(typeof(CS_GetUserSkin), CS_GetUserSkin.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GetUserSkin), SC_GetUserSkin.Parser, new string[4] { "RoleSkins", "WeaponSkins", "WeaponVariantTempList", "TrailingEffects" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_NotifyRoleSkin), SC_NotifyRoleSkin.Parser, new string[1] { "RoleSkin" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_NotifyWeaponSkin), SC_NotifyWeaponSkin.Parser, new string[1] { "WeaponSkin" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_NotifyTrailingEffect), SC_NotifyTrailingEffect.Parser, new string[1] { "TrailingEffect" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_LookRoleSkin), CS_LookRoleSkin.Parser, new string[1] { "SkinId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_LookWeaponSkin), CS_LookWeaponSkin.Parser, new string[1] { "SkinId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_SwitchRoleSkin), CS_SwitchRoleSkin.Parser, new string[2] { "RoleId", "SkinId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_SwitchRoleSkin), SC_SwitchRoleSkin.Parser, new string[3] { "ErrorCode", "RoleId", "SkinId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_SwitchWeaponSkin), CS_SwitchWeaponSkin.Parser, new string[2] { "RoleId", "SkinId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_SwitchWeaponSkin), SC_SwitchWeaponSkin.Parser, new string[3] { "ErrorCode", "RoleId", "SkinId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_NotifyVariantWeaponSkin), SC_NotifyVariantWeaponSkin.Parser, new string[3] { "SkinId", "IsReplace", "Variant" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_ChoiceVariantWeaponSkin), CS_ChoiceVariantWeaponSkin.Parser, new string[3] { "Index", "IsReplace", "ReplacesIdx" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_ChoiceVariantWeaponSkin), SC_ChoiceVariantWeaponSkin.Parser, new string[3] { "ErrorCode", "ItemMap", "WeaponVariantTempList" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(CS_UseVariantWeaponSkin), CS_UseVariantWeaponSkin.Parser, new string[3] { "WeaponId", "VariantType", "VariantIdx" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_UseVariantWeaponSkin), SC_UseVariantWeaponSkin.Parser, new string[3] { "ErrorCode", "VariantType", "VariantIdx" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_WeaponSkinSynthesis), CS_WeaponSkinSynthesis.Parser, new string[1] { "SkinId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_WeaponSkinSynthesis), SC_WeaponSkinSynthesis.Parser, new string[2] { "ErrorCode", "WeaponSkin" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(WeaponSkinWithVariant), WeaponSkinWithVariant.Parser, new string[3] { "Guid", "WeaponId", "VariantId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_NotifyExpireSkin), SC_NotifyExpireSkin.Parser, new string[3] { "RoleSkinIds", "WeaponSkinIds", "TrailingEffectIds" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_RoleSkinSetBreaking), CS_RoleSkinSetBreaking.Parser, new string[2] { "SkinId", "IsBreaking" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_RoleSkinSetBreaking), SC_RoleSkinSetBreaking.Parser, new string[3] { "ErrorCode", "SkinId", "IsBreaking" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_EquipTrailingEffect), CS_EquipTrailingEffect.Parser, new string[2] { "EffectId", "RoleId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_EquipTrailingEffect), SC_EquipTrailingEffect.Parser, new string[3] { "ErrorCode", "EffectId", "RoleId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_UnequipTrailingEffect), CS_UnequipTrailingEffect.Parser, new string[2] { "EffectId", "RoleId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_UnequipTrailingEffect), SC_UnequipTrailingEffect.Parser, new string[3] { "ErrorCode", "EffectId", "RoleId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_LookTrailingEffect), CS_LookTrailingEffect.Parser, new string[1] { "EffectId" }, null, null, null)
		}));
	}
}
