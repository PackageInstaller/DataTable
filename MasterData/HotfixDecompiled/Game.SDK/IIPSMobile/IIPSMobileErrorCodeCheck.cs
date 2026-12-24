namespace IIPSMobile
{
	public class IIPSMobileErrorCodeCheck
	{
		public enum first_module
		{
			first_module_puffer,
			first_module_data,
			first_module_version
		}

		public enum second_module_puffer
		{
			second_module_puffer_none,
			second_module_puffer_init,
			second_module_puffer_eifs,
			second_module_puffer_eifs_wrapper,
			second_module_puffer_download,
			second_module_puffer_restore
		}

		public enum second_module_data
		{
			second_module_data_init,
			second_module_data_manager,
			second_module_data_downloader,
			second_module_data_queryer,
			second_module_data_reader
		}

		public enum second_module_dolphin
		{
			second_module_dolphin_init,
			second_module_dolphin_version_manager,
			second_module_dolphin_version_action,
			second_module_dolphin_update_action,
			second_module_dolphin_extract_action,
			second_module_dolphin_diffupdate_action,
			second_module_dolphin_fullupdate_action,
			second_module_dolphin_merg_action,
			second_module_dolphin_sourceupdate_action,
			second_module_dolphin_filediff_action,
			second_module_dolphin_apkupdate_action,
			second_module_dolphin_filelist_check_action
		}

		public enum error_type_inside
		{
			error_type_inside_init,
			error_type_inside_download_error,
			error_type_inside_system_error,
			error_type_inside_module_error,
			error_type_inside_ifs_error,
			error_type_inside_should_not_happen,
			error_type_inside_other_engine_down_error,
			error_type_inside_version_callback_error
		}

		public enum error_type
		{
			error_type_init,
			error_type_network,
			error_type_net_timeout,
			error_type_device_hasno_space,
			error_type_other_system_error,
			error_type_other_error,
			error_type_cur_version_not_support_update,
			error_type_can_not_sure,
			error_type_cur_net_not_support_update,
			error_type_version_callback_error,
			error_type_version_callback_auth_error
		}

		public struct ErrorCodeInfo(bool bOk)
		{
			public bool m_bCheckOk = bOk;

			public int m_nErrorType = 0;

			public int m_nFirstModule = 0;

			public int m_nSecondModule = 0;

			public int m_nInsideErrorType = 0;

			public int m_nErrorCodeDetail = 0;

			public int m_nErrorCode = 0;

			public int m_nLastCheckError = 0;
		}

		private int m_nLastCheckErrorCode;

		public ErrorCodeInfo CheckIIPSErrorCode(int nErrorCode)
		{
			m_nLastCheckErrorCode = nErrorCode;
			int firstModuleType = GetFirstModuleType();
			int secondModuleType = GetSecondModuleType();
			int errorCodeType = GetErrorCodeType();
			int num = GetRealErrorCode();
			int nErrorCodeDetail = num;
			int num2 = 0;
			switch (errorCodeType)
			{
			case 1:
			case 6:
			{
				int downloadErrorType = GetDownloadErrorType(num);
				int num3 = GetReadDownloadErrorCode(num);
				switch (downloadErrorType)
				{
				case 5:
					num2 = ((num3 != 112 && num3 != 39 && num3 != 28) ? 4 : 3);
					break;
				case 1:
					num2 = 2;
					num3 = num;
					break;
				case 2:
					num2 = 1;
					break;
				default:
					num2 = 5;
					break;
				}
				num = num3;
				break;
			}
			case 2:
				num2 = ((num != 112 && num != 39 && num != 28) ? 4 : 3);
				break;
			case 3:
				num2 = firstModuleType switch
				{
					0 => GetSecondModuleNoticeErrorType_Puffer(secondModuleType, num), 
					1 => 5, 
					2 => GetSecondModuleNoticeErrorType_Dolphin(secondModuleType, num), 
					_ => 5, 
				};
				break;
			case 4:
				num2 = ((num != 112 && num != 39 && num != 28) ? 4 : 3);
				break;
			case 5:
				num2 = 5;
				break;
			case 7:
				num2 = ((num < 7 || num > 14) ? 9 : 10);
				break;
			default:
				num2 = 5;
				break;
			}
			ErrorCodeInfo result = new ErrorCodeInfo(bOk: false);
			result.m_bCheckOk = true;
			result.m_nErrorType = num2;
			result.m_nFirstModule = firstModuleType;
			result.m_nSecondModule = secondModuleType;
			result.m_nInsideErrorType = errorCodeType;
			result.m_nErrorCodeDetail = nErrorCodeDetail;
			result.m_nErrorCode = num;
			result.m_nLastCheckError = m_nLastCheckErrorCode;
			return result;
		}

		private int GetFirstModuleType()
		{
			return (m_nLastCheckErrorCode >> 23) & 7;
		}

		private int GetSecondModuleType()
		{
			return (m_nLastCheckErrorCode >> 26) & 0x3F;
		}

		private int GetErrorCodeType()
		{
			return (m_nLastCheckErrorCode >> 20) & 7;
		}

		private int GetRealErrorCode()
		{
			return m_nLastCheckErrorCode & 0xFFFFF;
		}

		private int GetDownloadErrorType(int downloaderror)
		{
			return (downloaderror >> 16) & 0xF;
		}

		private int GetReadDownloadErrorCode(int downloaderror)
		{
			return downloaderror & 0xFFFF;
		}

		private int GetSecondModuleNoticeErrorType_Puffer(int secondModule, int errorcode)
		{
			int num = 0;
			switch (secondModule)
			{
			case 1:
				switch (errorcode)
				{
				case 12:
				case 13:
				case 14:
					return 4;
				case 47:
					return 2;
				default:
					return 5;
				}
			case 2:
				return 5;
			case 3:
				if (errorcode == 4)
				{
					return 4;
				}
				return 5;
			case 4:
				return 5;
			case 5:
				if (errorcode == 2 || errorcode == 7 || errorcode == 8)
				{
					return 4;
				}
				return 5;
			default:
				return 5;
			}
		}

		private int GetSecondModuleNoticeErrorType_Dolphin(int secondModule, int errorcode)
		{
			int num = 0;
			switch (secondModule)
			{
			case 1:
				return 5;
			case 2:
				if (errorcode == 15 || errorcode == 16 || errorcode == 17 || errorcode == 22)
				{
					return 6;
				}
				return 1;
			case 5:
				return errorcode switch
				{
					4 => 4, 
					4006 => 8, 
					_ => 5, 
				};
			case 6:
				return 7;
			case 10:
				if (errorcode == 7 || errorcode == 14 || errorcode == 15)
				{
					return 8;
				}
				return 5;
			default:
				return 5;
			}
		}
	}
}
