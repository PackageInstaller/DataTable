namespace GCloud.Dolphin
{
	public class DolphinErrorStringEnglish : IDolphinErrorStringInterface
	{
		public string strUpdateErrorDefault = "Update Failed";

		public string strUpdateErrorNetError = "Connection Error. Please Check your Internet Connection.";

		public string strUpdateErrorNetTimeOut = "Connection Timeout. Please Check your Internet Connection.";

		public string strUpdateErrorNoSpace = "Not Enough Storage Space. Please Make Room for the Update.";

		public string strUpdateErrorOtherSystemError = "System Error. Please Try Again after Rebooting.";

		public string strUpdateErrorOtherError = "System Error. Please Try Again after Rebooting.";

		public string strUpdateErrorNotSupport = "The Current Version is Too Old. Please Download the Latest Version.";

		public string strUpdateErrorNotSure = "Unknown Error. Try Again after Checking Your Internet Connection and Storage Space.";

		public string strUpdateErrorNetNotSupport = "Connection Error. Please Get the Latest Version of the App.";

		public string strUpdateVersionCallbackError = "Connection Error. Please Check your Internet Connection.";

		public string strUpdateVersionCallbackAuthError = "Authentication Error.";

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
