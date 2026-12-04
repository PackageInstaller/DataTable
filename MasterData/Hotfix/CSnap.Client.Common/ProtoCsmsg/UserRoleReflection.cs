using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class UserRoleReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static UserRoleReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChdtZXNzYWdlL3VzZXJfcm9sZS5wcm90bxILcHJvdG9fY3Ntc2caFm9iamVj" + "dC91c2VyX3JvbGUucHJvdG8iLwoOQ1NfUm9sZUdyYWRlVXASDgoGcm9sZUlk" + "GAEgASgFEg0KBWdyYWRlGAIgASgFIlwKDlNDX1JvbGVHcmFkZVVwEhEKCWVy" + "cm9yQ29kZRgBIAEoBRIOCgZyb2xlSWQYAiABKAUSEwoLYmVmb3JlR3JhZGUY" + "AyABKAUSEgoKYWZ0ZXJHcmFkZRgEIAEoBSKkAQoTQ1NfUm9sZUFkZEFmZmVj" + "dGlvbhIOCgZyb2xlSWQYASABKAUSSAoMYWZmZWN0aW9uTWFwGAIgAygLMjIu" + "cHJvdG9fY3Ntc2cuQ1NfUm9sZUFkZEFmZmVjdGlvbi5BZmZlY3Rpb25NYXBF" + "bnRyeRozChFBZmZlY3Rpb25NYXBFbnRyeRILCgNrZXkYASABKAUSDQoFdmFs" + "dWUYAiABKAM6AjgBItQCChNTQ19Sb2xlQWRkQWZmZWN0aW9uEhEKCWVycm9y" + "Q29kZRgBIAEoBRIOCgZyb2xlSWQYAiABKAUSSAoMYWZmZWN0aW9uTWFwGAMg" + "AygLMjIucHJvdG9fY3Ntc2cuU0NfUm9sZUFkZEFmZmVjdGlvbi5BZmZlY3Rp" + "b25NYXBFbnRyeRINCgVncmFkZRgEIAEoBRIQCghncmFkZUV4cBgFIAEoAxJG" + "CgtiYWNrSXRlbU1hcBgGIAMoCzIxLnByb3RvX2NzbXNnLlNDX1JvbGVBZGRB" + "ZmZlY3Rpb24uQmFja0l0ZW1NYXBFbnRyeRozChFBZmZlY3Rpb25NYXBFbnRy" + "eRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiABKAM6AjgBGjIKEEJhY2tJdGVt" + "TWFwRW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIgASgDOgI4ASKVAQoU" + "U0NfTm90aWZ5QUxMUm9sZUluZm8SOwoFcm9sZXMYASADKAsyLC5wcm90b19j" + "c21zZy5TQ19Ob3RpZnlBTExSb2xlSW5mby5Sb2xlc0VudHJ5GkAKClJvbGVz" + "RW50cnkSCwoDa2V5GAEgASgFEiEKBXZhbHVlGAIgASgLMhIucHJvdG9fb2Jq" + "ZWN0LlJvbGU6AjgBIo8BChFTQ19Ob3RpZnlSb2xlSW5mbxI4CgVyb2xlcxgB" + "IAMoCzIpLnByb3RvX2NzbXNnLlNDX05vdGlmeVJvbGVJbmZvLlJvbGVzRW50" + "cnkaQAoKUm9sZXNFbnRyeRILCgNrZXkYASABKAUSIQoFdmFsdWUYAiABKAsy" + "Ei5wcm90b19vYmplY3QuUm9sZToCOAEiMwohQ1NfR2V0Um9sZUJ1aWxkUGFz" + "c2l2ZVNraWxsSWRMaXN0Eg4KBnJvbGVJZBgBIAEoBSJiCiFTQ19HZXRSb2xl" + "QnVpbGRQYXNzaXZlU2tpbGxJZExpc3QSEQoJZXJyb3JDb2RlGAEgASgFEg4K" + "BnJvbGVJZBgCIAEoBRIaChJwYXNzaXZlU2tpbGxJZExpc3QYAyADKAUiSgog" + "U0NfTm90aWZ5Um9sZUJ1aWxkUGFzc2l2ZVNraWxsSWQSDgoGcm9sZUlkGAEg" + "ASgFEhYKDnBhc3NpdmVTa2lsbElkGAIgASgFIiEKD0NTX0xvb2tVc2VyUm9s" + "ZRIOCgZyb2xlSWQYASABKAUiJgoTU0NfTm90aWZ5RXhwaXJlUm9sZRIPCgdy" + "b2xlSWRzGAEgAygFIjgKEUNTX0dldEdyYWRlUmV3YXJkEg4KBnJvbGVJZBgB" + "IAEoBRITCgtncmFkZUlkTGlzdBgCIAMoBSK5AQoRU0NfR2V0R3JhZGVSZXdh" + "cmQSEQoJZXJyb3JDb2RlGAEgASgFEg4KBnJvbGVJZBgCIAEoBRITCgtncmFk" + "ZUlkTGlzdBgDIAMoBRI8CgdpdGVtTWFwGAQgAygLMisucHJvdG9fY3Ntc2cu" + "U0NfR2V0R3JhZGVSZXdhcmQuSXRlbU1hcEVudHJ5Gi4KDEl0ZW1NYXBFbnRy" + "eRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiABKAM6AjgBQhZaFHB4L3Byb3Rv" + "L3Byb3RvX2NzbXNnYgZwcm90bzM="), new FileDescriptor[1] { ProtoObject.UserRoleReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[13]
		{
			new GeneratedClrTypeInfo(typeof(CS_RoleGradeUp), CS_RoleGradeUp.Parser, new string[2] { "RoleId", "Grade" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_RoleGradeUp), SC_RoleGradeUp.Parser, new string[4] { "ErrorCode", "RoleId", "BeforeGrade", "AfterGrade" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_RoleAddAffection), CS_RoleAddAffection.Parser, new string[2] { "RoleId", "AffectionMap" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(SC_RoleAddAffection), SC_RoleAddAffection.Parser, new string[6] { "ErrorCode", "RoleId", "AffectionMap", "Grade", "GradeExp", "BackItemMap" }, null, null, new GeneratedClrTypeInfo[2]),
			new GeneratedClrTypeInfo(typeof(SC_NotifyALLRoleInfo), SC_NotifyALLRoleInfo.Parser, new string[1] { "Roles" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(SC_NotifyRoleInfo), SC_NotifyRoleInfo.Parser, new string[1] { "Roles" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(CS_GetRoleBuildPassiveSkillIdList), CS_GetRoleBuildPassiveSkillIdList.Parser, new string[1] { "RoleId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GetRoleBuildPassiveSkillIdList), SC_GetRoleBuildPassiveSkillIdList.Parser, new string[3] { "ErrorCode", "RoleId", "PassiveSkillIdList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_NotifyRoleBuildPassiveSkillId), SC_NotifyRoleBuildPassiveSkillId.Parser, new string[2] { "RoleId", "PassiveSkillId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_LookUserRole), CS_LookUserRole.Parser, new string[1] { "RoleId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_NotifyExpireRole), SC_NotifyExpireRole.Parser, new string[1] { "RoleIds" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_GetGradeReward), CS_GetGradeReward.Parser, new string[2] { "RoleId", "GradeIdList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GetGradeReward), SC_GetGradeReward.Parser, new string[4] { "ErrorCode", "RoleId", "GradeIdList", "ItemMap" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
