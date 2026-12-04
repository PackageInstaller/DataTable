using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public enum UserStatus
{
	[OriginalName("StatusNormal")]
	StatusNormal = 0,
	[OriginalName("StatusServerMaintain")]
	StatusServerMaintain = 1,
	[OriginalName("StatusServerReadTimeOut")]
	StatusServerReadTimeOut = 2,
	[OriginalName("StatusMessageMaxFrequency")]
	StatusMessageMaxFrequency = 3,
	[OriginalName("StatusUserNotLogin")]
	StatusUserNotLogin = 4,
	[OriginalName("StatusUserLogining")]
	StatusUserLogining = 5,
	[OriginalName("StatusForbinDevLogin")]
	StatusForbinDevLogin = 6,
	[OriginalName("StatusUserLogined")]
	StatusUserLogined = 7,
	[OriginalName("StatusCritica")]
	StatusCritica = 8,
	[OriginalName("StatusLoginAuthFailed")]
	StatusLoginAuthFailed = 9,
	[OriginalName("StatusGateRemain")]
	StatusGateRemain = 20,
	[OriginalName("StatusHeatbeatOvertime")]
	StatusHeatbeatOvertime = 23,
	[OriginalName("StatusOtherDeviceLogin")]
	StatusOtherDeviceLogin = 24,
	[OriginalName("StatusRegisterFailed")]
	StatusRegisterFailed = 25,
	[OriginalName("StatusCharacterNotExist")]
	StatusCharacterNotExist = 26,
	[OriginalName("StatusGMKick")]
	StatusGmkick = 27,
	[OriginalName("StatusLoginOvertime")]
	StatusLoginOvertime = 28,
	[OriginalName("StatusOperateAbnormal")]
	StatusOperateAbnormal = 29,
	[OriginalName("StatusUserBanned")]
	StatusUserBanned = 30,
	[OriginalName("StatusClientNeedUpdate")]
	StatusClientNeedUpdate = 31,
	[OriginalName("StatusServerIsFull")]
	StatusServerIsFull = 32,
	[OriginalName("StatusServerNotOpen")]
	StatusServerNotOpen = 33,
	[OriginalName("StatusServerLoginForbidden")]
	StatusServerLoginForbidden = 34,
	[OriginalName("StatusServerRegisterForbidden")]
	StatusServerRegisterForbidden = 35,
	[OriginalName("StatusBanTime")]
	StatusBanTime = 36,
	[OriginalName("StatusServerHasBeenClosed")]
	StatusServerHasBeenClosed = 37
}
