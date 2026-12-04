#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using ProtoCsmsg;

namespace CSnap.Client;

public class LocalicationUserStatus
{
	private static Dictionary<UserStatus, string> USER_STATUS_LANGUAGE_DICT;

	static LocalicationUserStatus()
	{
		USER_STATUS_LANGUAGE_DICT = new Dictionary<UserStatus, string>();
		ResetUserStatusLanguageDict();
	}

	public static void ResetUserStatusLanguageDict()
	{
		USER_STATUS_LANGUAGE_DICT = new Dictionary<UserStatus, string>
		{
			{
				UserStatus.StatusNormal,
				LocalizationManager.Instance.GetLanguage(9114uL)
			},
			{
				UserStatus.StatusServerMaintain,
				LocalizationManager.Instance.GetLanguage(30181uL)
			},
			{
				UserStatus.StatusServerReadTimeOut,
				LocalizationManager.Instance.GetLanguage(9009uL)
			},
			{
				UserStatus.StatusMessageMaxFrequency,
				LocalizationManager.Instance.GetLanguage(9010uL)
			},
			{
				UserStatus.StatusUserNotLogin,
				LocalizationManager.Instance.GetLanguage(9011uL)
			},
			{
				UserStatus.StatusUserLogining,
				LocalizationManager.Instance.GetLanguage(9012uL)
			},
			{
				UserStatus.StatusForbinDevLogin,
				LocalizationManager.Instance.GetLanguage(9013uL)
			},
			{
				UserStatus.StatusUserLogined,
				LocalizationManager.Instance.GetLanguage(9115uL)
			},
			{
				UserStatus.StatusCritica,
				LocalizationManager.Instance.GetLanguage(9116uL)
			},
			{
				UserStatus.StatusGateRemain,
				LocalizationManager.Instance.GetLanguage(9026uL)
			},
			{
				UserStatus.StatusHeatbeatOvertime,
				LocalizationManager.Instance.GetLanguage(9027uL)
			},
			{
				UserStatus.StatusOtherDeviceLogin,
				LocalizationManager.Instance.GetLanguage(9028uL)
			},
			{
				UserStatus.StatusRegisterFailed,
				LocalizationManager.Instance.GetLanguage(9029uL)
			},
			{
				UserStatus.StatusCharacterNotExist,
				LocalizationManager.Instance.GetLanguage(9030uL)
			},
			{
				UserStatus.StatusGmkick,
				LocalizationManager.Instance.GetLanguage(9031uL)
			},
			{
				UserStatus.StatusLoginOvertime,
				LocalizationManager.Instance.GetLanguage(9032uL)
			},
			{
				UserStatus.StatusOperateAbnormal,
				LocalizationManager.Instance.GetLanguage(9033uL)
			},
			{
				UserStatus.StatusUserBanned,
				LocalizationManager.Instance.GetLanguage(9034uL)
			},
			{
				UserStatus.StatusClientNeedUpdate,
				LocalizationManager.Instance.GetLanguage(9035uL)
			},
			{
				UserStatus.StatusServerIsFull,
				LocalizationManager.Instance.GetLanguage(9036uL)
			},
			{
				UserStatus.StatusServerNotOpen,
				LocalizationManager.Instance.GetLanguage(9016uL)
			},
			{
				UserStatus.StatusServerLoginForbidden,
				LocalizationManager.Instance.GetLanguage(9152uL)
			},
			{
				UserStatus.StatusServerRegisterForbidden,
				LocalizationManager.Instance.GetLanguage(9153uL)
			},
			{
				UserStatus.StatusBanTime,
				LocalizationManager.Instance.GetLanguage(9173uL)
			}
		};
	}

	public static string GetUserStatusStr(UserStatus status)
	{
		if (USER_STATUS_LANGUAGE_DICT.TryGetValue(status, out var value))
		{
			return value;
		}
		CSnapLogInstance.Error("No UserStatus!!! {0}", status.ToString());
		return LocalizationManager.Instance.GetLanguage(9110uL);
	}
}
