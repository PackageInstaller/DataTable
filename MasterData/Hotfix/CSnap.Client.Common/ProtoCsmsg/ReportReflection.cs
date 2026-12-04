using System;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class ReportReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ReportReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChRtZXNzYWdlL3JlcG9ydC5wcm90bxILcHJvdG9fY3Ntc2caGG1lc3NhZ2Uv" + "ZXJyb3JfY29kZS5wcm90byKFAQoOUmVwb3J0Um9sZUluZm8SDgoGcm9sZUlk" + "GAEgASgFEg0KBWdyYWRlGAIgASgFEhIKCnJvbGVTa2luSWQYAyABKAUSFAoM" + "d2VhcG9uU2tpbklkGAQgASgFEhAKCGF2YXRhcklkGAUgASgFEhgKEHRyYWls" + "aW5nRWZmZWN0SWQYBiABKAUizQIKDENTX1JlcG9ydFJlcRIRCgl0YXJnZXRV" + "aWQYASABKA0SEgoKdGFyZ2V0TmFtZRgCIAEoCRIUCgxyZXBvcnRSZWFzb24Y" + "AyABKA0SFQoNcmVwb3J0Q29udGVudBgEIAEoCRINCgVpc1B2cBgFIAEoCBIM" + "CgRpc0FJGAYgASgIEg8KB21vZGVsSWQYByABKA0SEAoIYmF0dGxlSWQYCCAB" + "KA0SDgoGdGVhbUlkGAkgASgNEhQKDHRhcmdldFRlYW1JZBgKIAEoDRItCghy" + "b2xlSW5mbxgLIAEoCzIbLnByb3RvX2NzbXNnLlJlcG9ydFJvbGVJbmZvEjMK" + "DnRhcmdldFJvbGVJbmZvGAwgASgLMhsucHJvdG9fY3Ntc2cuUmVwb3J0Um9s" + "ZUluZm8SDwoHc2NlbmVJZBgNIAEoDRIOCgZzb3VyY2UYDyABKAUiawoMU0Nf" + "UmVwb3J0UnNwEg8KB2VyckNvZGUYASABKAUSEQoJdGFyZ2V0VWlkGAIgASgN" + "EhQKDHJlcG9ydFJlYXNvbhgDIAEoDRIPCgdtb2RlbElkGAUgASgNEhAKCGJh" + "dHRsZUlkGAYgASgNKmoKElJFUE9SVF9QTEFZRVJfVFlQRRIbChdSRVBPUlRf" + "UExBWUVSX1RZUEVfTlVMTBAAEhwKGFJFUE9SVF9QTEFZRVJfVFlQRV9IVU1B" + "ThABEhkKFVJFUE9SVF9QTEFZRVJfVFlQRV9BSRACQhZaFHB4L3Byb3RvL3By" + "b3RvX2NzbXNnYgZwcm90bzM="), new FileDescriptor[1] { ErrorCodeReflection.Descriptor }, new GeneratedClrTypeInfo(new Type[1] { typeof(REPORT_PLAYER_TYPE) }, new GeneratedClrTypeInfo[3]
		{
			new GeneratedClrTypeInfo(typeof(ReportRoleInfo), ReportRoleInfo.Parser, new string[6] { "RoleId", "Grade", "RoleSkinId", "WeaponSkinId", "AvatarId", "TrailingEffectId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_ReportReq), CS_ReportReq.Parser, new string[14]
			{
				"TargetUid", "TargetName", "ReportReason", "ReportContent", "IsPvp", "IsAI", "ModelId", "BattleId", "TeamId", "TargetTeamId",
				"RoleInfo", "TargetRoleInfo", "SceneId", "Source"
			}, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_ReportRsp), SC_ReportRsp.Parser, new string[5] { "ErrCode", "TargetUid", "ReportReason", "ModelId", "BattleId" }, null, null, null)
		}));
	}
}
