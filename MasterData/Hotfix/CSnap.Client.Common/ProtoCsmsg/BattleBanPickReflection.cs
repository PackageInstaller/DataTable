using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class BattleBanPickReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BattleBanPickReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Ch1tZXNzYWdlL2JhdHRsZV9iYW5fcGljay5wcm90bxILcHJvdG9fY3Ntc2ca" + "HG9iamVjdC9iYXR0bGVfYmFuX3BpY2sucHJvdG8aE29iamVjdC9iYXR0bGUu" + "cHJvdG8aEW9iamVjdC91c2VyLnByb3RvIpIBChRTQ19CYXR0bGVCYW5QaWNr" + "Um9vbRI6Cg5icF9iYXR0bGVfaW5mbxgBIAMoCzIiLnByb3RvX29iamVjdC5V" + "c2VyQnBCYXR0bGVTaG93SW5mbxIZChFiYW5fcGlja19lbmRfdGltZRgCIAEo" + "AxIOCgZtYXBfaWQYAyABKAUSEwoLYmFuX3BpY2tfaWQYBCABKAUiPwoYU0Nf" + "VXBkYXRlVXNlckJhblBpY2tJbmZvEg0KBWluZGV4GAEgASgFEhQKDHBpY2tf" + "cm9sZV9pZBgCIAEoBSJtChNTQ19SZWFkeVRvRW50ZXJHYW1lEhcKD2VudGVy" + "X2dhbWVfdGltZRgCIAEoAxI9Cg1UZWFtbWF0ZVRyb29wGAMgAygLMiYucHJv" + "dG9fb2JqZWN0LlVzZXJSZWFkeUVudGVyQmF0dGxlSW5mbyIpChFDU19QaWNr" + "QmF0dGxlUm9sZRIUCgxwaWNrX3JvbGVfaWQYASABKAUiPQoRU0NfUGlja0Jh" + "dHRsZVJvbGUSFAoMcGlja19yb2xlX2lkGAEgASgFEhIKCmVycm9yX2NvZGUY" + "AiABKAVCFloUcHgvcHJvdG8vcHJvdG9fY3Ntc2diBnByb3RvMw=="), new FileDescriptor[3]
		{
			ProtoObject.BattleBanPickReflection.Descriptor,
			ProtoObject.BattleReflection.Descriptor,
			ProtoObject.UserReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[5]
		{
			new GeneratedClrTypeInfo(typeof(SC_BattleBanPickRoom), SC_BattleBanPickRoom.Parser, new string[4] { "BpBattleInfo", "BanPickEndTime", "MapId", "BanPickId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_UpdateUserBanPickInfo), SC_UpdateUserBanPickInfo.Parser, new string[2] { "Index", "PickRoleId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_ReadyToEnterGame), SC_ReadyToEnterGame.Parser, new string[2] { "EnterGameTime", "TeammateTroop" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_PickBattleRole), CS_PickBattleRole.Parser, new string[1] { "PickRoleId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_PickBattleRole), SC_PickBattleRole.Parser, new string[2] { "PickRoleId", "ErrorCode" }, null, null, null)
		}));
	}
}
