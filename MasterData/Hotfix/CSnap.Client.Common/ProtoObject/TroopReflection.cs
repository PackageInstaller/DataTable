using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class TroopReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static TroopReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChJvYmplY3QvdHJvb3AucHJvdG8SDHByb3RvX29iamVjdBoRb2JqZWN0L3Nr" + "aW4ucHJvdG8iZwoJVXNlclRyb29wEjoKDXJvbGVzU2hvd0luZm8YASADKAsy" + "Iy5wcm90b19vYmplY3QuVXNlclRyb29wUm9sZVNob3dJbmZvEgwKBG5hbWUY" + "AiABKAkSEAoIdHJvb3BfaWQYAyABKAUirQUKFVVzZXJUcm9vcFJvbGVTaG93" + "SW5mbxINCgVjZmdJZBgBIAEoBRINCgVsZXZlbBgCIAEoBRIMCgRzdGFyGAMg" + "ASgFEjsKBGF0dHIYBCADKAsyLS5wcm90b19vYmplY3QuVXNlclRyb29wUm9s" + "ZVNob3dJbmZvLkF0dHJFbnRyeRI9CgVza2lsbBgFIAMoCzIuLnByb3RvX29i" + "amVjdC5Vc2VyVHJvb3BSb2xlU2hvd0luZm8uU2tpbGxFbnRyeRIoCghyb2xl" + "U2tpbhgGIAEoCzIWLnByb3RvX29iamVjdC5Sb2xlU2tpbhIsCgp3ZWFwb25T" + "a2luGAcgASgLMhgucHJvdG9fb2JqZWN0LldlYXBvblNraW4SNQoTc2Vjb25k" + "YXJ5V2VhcG9uU2tpbhgIIAEoCzIYLnByb3RvX29iamVjdC5XZWFwb25Ta2lu" + "EhAKCGJkSWRMaXN0GAkgAygFElsKFGF2YXRhckRlY29yYXRpb25XZWFyGAog" + "AygLMj0ucHJvdG9fb2JqZWN0LlVzZXJUcm9vcFJvbGVTaG93SW5mby5BdmF0" + "YXJEZWNvcmF0aW9uV2VhckVudHJ5EhQKDGFpQmVoYXZpb3JJZBgLIAEoBRIa" + "ChJ0cmFpbGluZ19lZmZlY3RfaWQYDCABKAUSEQoJbm9ybWFsX2JkGA0gAygF" + "EhEKCWJkX2dyb3VwcxgOIAMoBRorCglBdHRyRW50cnkSCwoDa2V5GAEgASgF" + "Eg0KBXZhbHVlGAIgASgDOgI4ARosCgpTa2lsbEVudHJ5EgsKA2tleRgBIAEo" + "BRINCgV2YWx1ZRgCIAEoBToCOAEaOwoZQXZhdGFyRGVjb3JhdGlvbldlYXJF" + "bnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiABKAU6AjgBImcKEVVzZXJU" + "cm9vcFNob3dCYXNlEkAKD3JvbGVzX3Nob3dfYmFzZRgBIAMoCzInLnByb3Rv" + "X29iamVjdC5Vc2VyVHJvb3BSb2xlU2hvd0luZm9CYXNlEhAKCHRyb29wX2lk" + "GAIgASgFIpwDChlVc2VyVHJvb3BSb2xlU2hvd0luZm9CYXNlEg0KBWNmZ0lk" + "GAEgASgFEg0KBWxldmVsGAIgASgFEgwKBHN0YXIYAyABKAUSLAoIcm9sZVNr" + "aW4YBiABKAsyGi5wcm90b19vYmplY3QuUm9sZVNraW5TaG93EjAKCndlYXBv" + "blNraW4YByABKAsyHC5wcm90b19vYmplY3QuV2VhcG9uU2tpblNob3cSOQoT" + "c2Vjb25kYXJ5V2VhcG9uU2tpbhgIIAEoCzIcLnByb3RvX29iamVjdC5XZWFw" + "b25Ta2luU2hvdxJfChRhdmF0YXJEZWNvcmF0aW9uV2VhchgKIAMoCzJBLnBy" + "b3RvX29iamVjdC5Vc2VyVHJvb3BSb2xlU2hvd0luZm9CYXNlLkF2YXRhckRl" + "Y29yYXRpb25XZWFyRW50cnkSGgoSdHJhaWxpbmdfZWZmZWN0X2lkGAwgASgF" + "GjsKGUF2YXRhckRlY29yYXRpb25XZWFyRW50cnkSCwoDa2V5GAEgASgFEg0K" + "BXZhbHVlGAIgASgFOgI4ASKYAQoZVXNlclRyb29wUm9sZUJhc2VTaG93SW5m" + "bxIOCgZjZmdfaWQYASABKAUSDQoFbGV2ZWwYAiABKAUSDAoEc3RhchgDIAEo" + "BRIUCgxyb2xlX3NraW5faWQYBCABKAUSFgoOd2VhcG9uX3NraW5faWQYBSAB" + "KAUSIAoYc2Vjb25kYXJ5X3dlYXBvbl9za2luX2lkGAYgASgFQhdaFXB4L3By" + "b3RvL3Byb3RvX29iamVjdGIGcHJvdG8z"), new FileDescriptor[1] { SkinReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[5]
		{
			new GeneratedClrTypeInfo(typeof(UserTroop), UserTroop.Parser, new string[3] { "RolesShowInfo", "Name", "TroopId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserTroopRoleShowInfo), UserTroopRoleShowInfo.Parser, new string[14]
			{
				"CfgId", "Level", "Star", "Attr", "Skill", "RoleSkin", "WeaponSkin", "SecondaryWeaponSkin", "BdIdList", "AvatarDecorationWear",
				"AiBehaviorId", "TrailingEffectId", "NormalBd", "BdGroups"
			}, null, null, new GeneratedClrTypeInfo[3]),
			new GeneratedClrTypeInfo(typeof(UserTroopShowBase), UserTroopShowBase.Parser, new string[2] { "RolesShowBase", "TroopId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserTroopRoleShowInfoBase), UserTroopRoleShowInfoBase.Parser, new string[8] { "CfgId", "Level", "Star", "RoleSkin", "WeaponSkin", "SecondaryWeaponSkin", "AvatarDecorationWear", "TrailingEffectId" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(UserTroopRoleBaseShowInfo), UserTroopRoleBaseShowInfo.Parser, new string[6] { "CfgId", "Level", "Star", "RoleSkinId", "WeaponSkinId", "SecondaryWeaponSkinId" }, null, null, null)
		}));
	}
}
