namespace GCloud.Dolphin
{
	internal class DolphinErrorString : IDolphinErrorStringInterface
	{
		public string strUpdateErrorDefault = "更新失败";

		public string strUpdateErrorNetError = "网络错误，请确认网络状态后重试";

		public string strUpdateErrorNetTimeOut = "网络超时，请确认网络状态后重试";

		public string strUpdateErrorNoSpace = "磁盘空间不足，请清理空间后重试";

		public string strUpdateErrorOtherSystemError = "系统错误，请重启手机";

		public string strUpdateErrorOtherError = "系统错误，请重启手机";

		public string strUpdateErrorNotSupport = "当前版本不支持更新，请到市场上下载最新版本";

		public string strUpdateErrorNotSure = "未知错误，检查网络，检查磁盘空间后重启更新";

		public string strUpdateErrorNetNotSupport = "当前的环境下载异常，请到市场下载最新版本";

		public string strUpdateVersionCallbackError = "连接版本服务器失败，请确认网络状态后重试";

		public string strUpdateVersionCallbackAuthError = "连接版本服务器鉴权失败";

		public string GetUpdateErrorString(IIPSMobileErrorCodeCheck.error_type errortype)
		{
			return errortype switch
			{
				IIPSMobileErrorCodeCheck.error_type.error_type_network => strUpdateErrorNetError, 
				IIPSMobileErrorCodeCheck.error_type.error_type_net_timeout => strUpdateErrorNetTimeOut, 
				IIPSMobileErrorCodeCheck.error_type.error_type_device_hasno_space => strUpdateErrorNoSpace, 
				IIPSMobileErrorCodeCheck.error_type.error_type_other_system_error => strUpdateErrorOtherSystemError, 
				IIPSMobileErrorCodeCheck.error_type.error_type_other_error => strUpdateErrorOtherError, 
				IIPSMobileErrorCodeCheck.error_type.error_type_cur_version_not_support_update => strUpdateErrorNotSupport, 
				IIPSMobileErrorCodeCheck.error_type.error_type_can_not_sure => strUpdateErrorNotSure, 
				IIPSMobileErrorCodeCheck.error_type.error_type_cur_net_not_support_update => strUpdateErrorNetNotSupport, 
				IIPSMobileErrorCodeCheck.error_type.error_type_version_callback_error => strUpdateVersionCallbackError, 
				IIPSMobileErrorCodeCheck.error_type.error_type_version_callback_auth_error => strUpdateVersionCallbackAuthError, 
				_ => strUpdateErrorDefault, 
			};
		}
	}
}
