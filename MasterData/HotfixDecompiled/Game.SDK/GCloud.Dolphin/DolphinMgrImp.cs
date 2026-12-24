namespace GCloud.Dolphin
{
	public class DolphinMgrImp : DolphinMgrInterface, IIPSMobileVersionCallBackInterface
	{
		private DolphinCallBackInterface mCallBack;

		private DolphinDateInterface mDateMgr;

		private UpdateInitInfo mUpdateInitInfo = new UpdateInitInfo();

		private bool mNeedFirstExtract;

		private UpdateType mCurrentUpdateType = UpdateType.UpdateType_Program;

		private IIPSMobileVersion mVersionFactroy;

		private IIPSMobileVersionMgrInterface mVersionMgr;

		private bool mWaitMessageBox;

		private bool mWaitNewVersion;

		private bool mWaitNoticeExtract;

		private bool mShouldStop;

		private string mNewVersionStr;

		private UpdateVariables updateVariables;

		private IDolphinInfoStringInterface mUpdateInfoString;

		private IDolphinErrorStringInterface mUpdateErrorString;

		private IIPSMobileErrorCodeCheck mErrorCheck = new IIPSMobileErrorCodeCheck();

		private DolphinSpeedCounter speedCounter = new DolphinSpeedCounter();

		private IIPSMobileVersionCallBack.VERSIONSTAGE mCurVersionStage;

		private string funcInfoJson = "{}";

		private string downloadConfigDicJson = "";

		private string jsoncontent = "";

		public UpdateType GetCurrentUpdteType()
		{
			return mCurrentUpdateType;
		}

		public void SetCallBack(DolphinCallBackInterface callback)
		{
			mCallBack = callback;
		}

		public void SetDateMgr(DolphinDateInterface dateMgr)
		{
			mDateMgr = dateMgr;
		}

		public bool InitUpdateMgr(UpdateInitInfo updateInfo, bool needFirstExtract, StringInitType strType = StringInitType.Chinese)
		{
			if (strType == StringInitType.Chinese)
			{
				mUpdateInfoString = new DolphinInfoString();
				mUpdateErrorString = new DolphinErrorString();
			}
			else
			{
				mUpdateInfoString = new DolphinInfoStringEnglish();
				mUpdateErrorString = new DolphinErrorStringEnglish();
			}
			mUpdateInitInfo.qtsUpdateInfo = new QtsUpdateInfo();
			mUpdateInitInfo.updateInitType = updateInfo.updateInitType;
			mUpdateInitInfo.gameUpdateUrl = updateInfo.gameUpdateUrl;
			mUpdateInitInfo.versionUrl = updateInfo.versionUrl;
			mUpdateInitInfo.updateChannelId = updateInfo.updateChannelId;
			mNeedFirstExtract = needFirstExtract;
			mUpdateInitInfo.userId = updateInfo.userId;
			mUpdateInitInfo.worldId = updateInfo.worldId;
			mUpdateInitInfo.grayUpdate = updateInfo.grayUpdate;
			mUpdateInitInfo.isCheckFileMd5 = updateInfo.isCheckFileMd5;
			mUpdateInitInfo.getChannelConfig = updateInfo.getChannelConfig;
			mUpdateInitInfo.getRegionid = updateInfo.getRegionid;
			mUpdateInitInfo.bFirst_source_in_apk = updateInfo.bFirst_source_in_apk;
			mUpdateInitInfo.bObb_type = updateInfo.bObb_type;
			mUpdateInitInfo.mNeedExtractList = updateInfo.mNeedExtractList;
			mUpdateInitInfo.mCreateDiffFilelist = updateInfo.mCreateDiffFilelist;
			mUpdateInitInfo.mEnableIOSBgDownload = updateInfo.mEnableIOSBgDownload;
			mUpdateInitInfo.mEnableApkDiffUpdate = updateInfo.mEnableApkDiffUpdate;
			mUpdateInitInfo.sdCardPath = updateInfo.sdCardPath;
			mUpdateInitInfo.cdnVersionUrl = updateInfo.cdnVersionUrl;
			mUpdateInitInfo.versionGetMode = updateInfo.versionGetMode;
			mUpdateInitInfo.enableCDNGetVersion = updateInfo.enableCDNGetVersion;
			mUpdateInitInfo.mergeFilelistType = updateInfo.mergeFilelistType;
			mUpdateInitInfo.qtsUpdateInfo.useDolphinQts = updateInfo.qtsUpdateInfo.useDolphinQts;
			mUpdateInitInfo.qtsUpdateInfo.qtsUpdateMode = updateInfo.qtsUpdateInfo.qtsUpdateMode;
			mUpdateInitInfo.qtsUpdateInfo.subpatchInfo = updateInfo.qtsUpdateInfo.subpatchInfo;
			mUpdateInitInfo.enableSNI = updateInfo.enableSNI;
			mUpdateInitInfo.bNoticeExtract = updateInfo.bNoticeExtract;
			mUpdateInitInfo.isSkipVersionServer = updateInfo.isSkipVersionServer;
			mUpdateInitInfo.enableRemoveInvalidFilelist = updateInfo.enableRemoveInvalidFilelist;
			mUpdateInitInfo.funDic = updateInfo.funDic;
			mUpdateInitInfo.downloadConfigDic = updateInfo.downloadConfigDic;
			mUpdateInitInfo.dolphinType = updateInfo.dolphinType;
			mUpdateInitInfo.maxDLTask = updateInfo.maxDLTask;
			mUpdateInitInfo.maxDLPerTask = updateInfo.maxDLPerTask;
			mUpdateInitInfo.minDLGapSize = updateInfo.minDLGapSize;
			mUpdateInitInfo.maxConcurrentStreams = updateInfo.maxConcurrentStreams;
			mUpdateInitInfo.connectorType = updateInfo.connectorType;
			mUpdateInitInfo.dnsModeType = updateInfo.dnsModeType;
			mUpdateInitInfo.dolphinDownloadEngineType = updateInfo.dolphinDownloadEngineType;
			mUpdateInitInfo.clientAuthInfo = new ClientAuthInfo();
			mUpdateInitInfo.clientAuthInfo.msdkChannelId = updateInfo.clientAuthInfo.msdkChannelId;
			mUpdateInitInfo.clientAuthInfo.msdkToken = updateInfo.clientAuthInfo.msdkToken;
			mUpdateInitInfo.clientAuthInfo.moaToken = updateInfo.clientAuthInfo.moaToken;
			mUpdateInitInfo.clientAuthInfo.appIdentityKey = updateInfo.clientAuthInfo.appIdentityKey;
			mUpdateInitInfo.clientAuthInfo.authUserId = updateInfo.clientAuthInfo.authUserId;
			mUpdateInitInfo.dolphinSplitUpdateMode = updateInfo.dolphinSplitUpdateMode;
			if (mUpdateInitInfo.funDic.Count != 0 && mUpdateInitInfo.dolphinType == DolphinImpType.CustomizeDolphin_QTCVFS)
			{
				foreach (KeyValuePair<string, IntPtr> item in mUpdateInitInfo.funDic)
				{
					jsoncontent = jsoncontent + "\\\"" + item.Key + "\\\":" + item.Value.ToInt64();
					if (!item.Equals(mUpdateInitInfo.funDic.Last()))
					{
						jsoncontent += ",";
					}
				}
				funcInfoJson = "{" + jsoncontent + "}";
			}
			if (mUpdateInitInfo.downloadConfigDic.Count != 0)
			{
				string text = "";
				foreach (KeyValuePair<string, uint> item2 in mUpdateInitInfo.downloadConfigDic)
				{
					text = text + "\\\"" + item2.Key + "\\\":" + item2.Value;
					if (!item2.Equals(mUpdateInitInfo.downloadConfigDic.Last()))
					{
						text += ",";
					}
				}
				downloadConfigDicJson = "{" + text + "}";
			}
			return true;
		}

		public bool UninitUpdateMgr()
		{
			return true;
		}

		public bool StartUpdateService()
		{
			mShouldStop = false;
			if (mCallBack == null || mDateMgr == null)
			{
				return false;
			}
			switch (mUpdateInitInfo.updateInitType)
			{
			case UpdateInitType.UpdateInitType_OnlySource:
				if (mUpdateInitInfo.qtsUpdateInfo.useDolphinQts)
				{
					return StartQtsSourceUpdate();
				}
				return StartSourceUpdate();
			case UpdateInitType.UpdateInitType_OnlyProgram:
				return StartProgramUpdate();
			case UpdateInitType.UpdateInitType_SourceCheckAndSync:
				return StartSourceCheckAndSync();
			case UpdateInitType.UpdateInitType_SourceCheckAndSync_Optimize_Part:
				return StartSourceCheckAndSync_Part();
			case UpdateInitType.UpdateInitType_SourceCheckAndSync_Optimize_Full:
			case UpdateInitType.UpdateInitType_SourceCheckAndSync_Optimize_Full_Scatter:
				return StartSourceCheckAndSync_Full();
			case UpdateInitType.UpdateInitType_Only_FirstExtract_All:
				return StartFirstExtractAll();
			case UpdateInitType.UpdateInitType_Only_FirstExtract_Part:
				return StartFirstExtractPart();
			case UpdateInitType.UpdateInitType_Only_FirstExtract_Fix:
				return StartFirstExtractFix();
			case UpdateInitType.UpdateInitType_Normal:
				return StartProgramUpdate();
			default:
				return false;
			}
		}

		public bool Continue()
		{
			if (mVersionMgr != null && mWaitNewVersion)
			{
				mWaitNewVersion = false;
				mVersionMgr.MgrSetNextStage(goonWork: true);
			}
			if (mWaitMessageBox)
			{
				mWaitMessageBox = false;
				if (mCurrentUpdateType == UpdateType.UpdateType_Program)
				{
					StartProgramUpdate();
				}
				else if (mCurrentUpdateType == UpdateType.UpdateType_Source)
				{
					StartSourceUpdate();
				}
			}
			if (mWaitNoticeExtract)
			{
				mWaitNoticeExtract = false;
				mVersionMgr.MgrSetNextStage(goonWork: true);
			}
			return true;
		}

		public bool StopUpdateService()
		{
			if (mVersionMgr != null)
			{
				mShouldStop = true;
				mVersionMgr.MgrCancelUpdate();
				if (mVersionMgr != null)
				{
					if (mWaitNewVersion)
					{
						mWaitNewVersion = false;
						mVersionMgr.MgrSetNextStage(goonWork: false);
					}
					if (mWaitMessageBox)
					{
						mWaitMessageBox = false;
					}
					if (mWaitNoticeExtract)
					{
						mWaitNoticeExtract = false;
						mVersionMgr.MgrSetNextStage(goonWork: false);
					}
				}
				mVersionMgr.MgrPoll();
				mVersionMgr = null;
				if (mVersionFactroy != null)
				{
					mVersionFactroy.DeleteVersionMgr();
					mVersionFactroy = null;
				}
			}
			speedCounter.StopSpeedCounter();
			return true;
		}

		public void DriveUpdateService()
		{
			speedCounter.SpeedCounter();
			if (updateVariables == null || mWaitNewVersion || mWaitMessageBox || mWaitNoticeExtract)
			{
				return;
			}
			bool flag = false;
			if (mVersionMgr != null && updateVariables.uErr == 0)
			{
				mVersionMgr.MgrPoll();
				if (updateVariables.bGetVersion)
				{
					updateVariables.bGetVersion = false;
					mWaitNewVersion = true;
					mCallBack.OnNoticeNewVersionInfo(updateVariables.newVerInfo);
				}
				if (updateVariables.bSuccess)
				{
					updateVariables.bSuccess = false;
					if (mCurrentUpdateType == UpdateType.UpdateType_Program && mUpdateInitInfo.updateInitType == UpdateInitType.UpdateInitType_Normal)
					{
						StartSourceUpdate();
					}
					else
					{
						if (mCurrentUpdateType == UpdateType.UpdateType_Source)
						{
							mCallBack.OnNoticeChangeSourceVersion(mNewVersionStr);
						}
						flag = true;
						mCallBack.OnNoticeUpdateSuccess();
					}
				}
				if (updateVariables.bNoticeInstall)
				{
					mCallBack.OnNoticeInstallApk(updateVariables.ApkPath);
				}
			}
			if (updateVariables.uErr != 0)
			{
				if (mVersionMgr != null)
				{
					mVersionMgr = null;
				}
				if (mVersionFactroy != null)
				{
					mVersionFactroy.DeleteVersionMgr();
					mVersionFactroy = null;
				}
				mWaitMessageBox = true;
				IIPSMobileErrorCodeCheck.ErrorCodeInfo errorCodeInfo = mErrorCheck.CheckIIPSErrorCode((int)updateVariables.uErr);
				string updateErrorString = mUpdateErrorString.GetUpdateErrorString((IIPSMobileErrorCodeCheck.error_type)errorCodeInfo.m_nErrorType);
				mCallBack.OnUpdateMessageBoxInfo(updateErrorString, MessageBoxType.MessageBoxType_Retry, isError: true, updateVariables.uErr);
				updateVariables.uErr = 0u;
			}
			if (flag)
			{
				if (mVersionMgr != null)
				{
					mVersionMgr = null;
				}
				if (mVersionFactroy != null)
				{
					mVersionFactroy.DeleteVersionMgr();
					mVersionFactroy = null;
				}
			}
		}

		public uint GetCurrentDownSpeed()
		{
			return speedCounter.GetSpeed();
		}

		public void DynamicAdjustDolphinSystemParameter(SystemParameterKey key, string value)
		{
			if (mVersionMgr != null)
			{
				byte[] bytes = Encoding.UTF8.GetBytes(value);
				mVersionMgr.MgrDynamicAdjustDolphinSystemParameter((int)key, (uint)bytes.Length, bytes);
			}
		}

		public void SetNeedFirstExtract(bool needFirstExtract)
		{
			mNeedFirstExtract = needFirstExtract;
		}

		public void SetIOSBGDownloadAttribute(bool bEnableCellularAccess, bool bEnableResumeData, uint nSessionTimeout, uint nRetry)
		{
			if (mVersionMgr != null)
			{
				mVersionMgr.MgrSetIOSBGDownloadAttribute(bEnableCellularAccess, bEnableResumeData, nSessionTimeout, nRetry);
			}
		}

		public bool GetProgressDetail(ref uint curStage, ref uint file_info, ref ulong totalSize, ref ulong nowSize)
		{
			if (mVersionMgr != null)
			{
				return mVersionMgr.MgrGetProgressDetail(ref curStage, ref file_info, ref totalSize, ref nowSize);
			}
			return false;
		}

		private void InitUpdateParam()
		{
			if (mVersionMgr != null)
			{
				mVersionMgr = null;
			}
			if (mVersionFactroy != null)
			{
				mVersionFactroy.DeleteVersionMgr();
				mVersionFactroy = null;
			}
			updateVariables = new UpdateVariables();
			updateVariables.progress = 0uL;
			updateVariables.bSuccess = false;
			updateVariables.uErr = 0u;
			updateVariables.bNoticeInstall = false;
			updateVariables.bGetVersion = false;
			updateVariables.newVerInfo.isCurrentNewest = false;
			updateVariables.newVerInfo.isForce = false;
			updateVariables.newVerInfo.isApkDiffUpdating = false;
			updateVariables.newVerInfo.needDownloadSize = 0uL;
			updateVariables.newVerInfo.totalDownloadSize = 0uL;
			updateVariables.newVerInfo.fullApkSize = 0uL;
			updateVariables.newVerInfo.userDefineStr = null;
			updateVariables.newVerInfo.versionStr = null;
		}

		private string GetClientAuthInfoString()
		{
			return $"\n        \"moa_token\":\"{mUpdateInitInfo.clientAuthInfo.moaToken}\",\n        \"msdk_channel_id\":{mUpdateInitInfo.clientAuthInfo.msdkChannelId},\n        \"msdk_auth_token\":\"{mUpdateInitInfo.clientAuthInfo.msdkToken}\",\n        \"app_identity_key\":\"{mUpdateInitInfo.clientAuthInfo.appIdentityKey}\",\n        \"auth_user_id\": \"{mUpdateInitInfo.clientAuthInfo.authUserId}\"\n        ";
		}

		private bool StartSourceCheckAndSync_Part()
		{
			InitUpdateParam();
			mVersionFactroy = new IIPSMobileVersion();
			mVersionMgr = null;
			string text = "false";
			string text2 = "false";
			if (ADebug.Level == ADebug.LogPriority.None)
			{
				text = "false";
				text2 = "false";
			}
			else if (ADebug.Level == ADebug.LogPriority.Info)
			{
				text = "true";
				text2 = "true";
			}
			else if (ADebug.Level == ADebug.LogPriority.Error)
			{
				text = "false";
				text2 = "true";
			}
			string[] array = new string[1] { "" };
			string text3 = "";
			if (mUpdateInitInfo.mNeedExtractList != null)
			{
				array = mUpdateInitInfo.mNeedExtractList.Split('|', ',', ';', '#');
				for (int i = 0; i < array.Length; i++)
				{
					text3 += $"\"{array[i]}\"";
					if (i != array.Length - 1)
					{
						text3 += ",";
					}
				}
				string text4 = string.Format("\n              \"m_update_type\":{0},\n              \"log_debug\":{1},\n              \"log_error\":{2},\n              \"log_save_path\":\"{3}\",\n              \"need_down_size\":true,\n              \"apollo_path\":\"{4}\",\n              \"enable_sni\":{5},\n              \"connector_type\":{6},\n              \"dns_mode_type\":{7},\n              \"download_config_dic\":\"{8}\",\n              \"dolphin_engine_type\":{9},\n              \"max_concurrent_streams\":{10},\n            ", 19, text, text2, mDateMgr.GetUpdateTempPath(), mDateMgr.GetUpdateApolloPath(), mUpdateInitInfo.enableSNI ? "true" : "false", mUpdateInitInfo.connectorType, mUpdateInitInfo.dnsModeType, downloadConfigDicJson, (int)mUpdateInitInfo.dolphinDownloadEngineType, mUpdateInitInfo.maxConcurrentStreams);
				string text5 = string.Format("\n              \"basic_version\":\n                {{\n                  \"m_server_url_list\":[\"{0}\"],\n                  \"gcloud_service_id\":{1},\n                  \"m_cur_app_version_str\" : \"{2}\",\n                  \"m_cur_src_version_str\" : \"{5}\",\n                  \"gcloud_user_id\":\"{3}\",\n                  \"gcloud_world_id\":\"{4}\",\n                  {6}\n                }},\n            ", mUpdateInitInfo.gameUpdateUrl, mUpdateInitInfo.updateChannelId, mDateMgr.GetCurrentProgramVersion(), mUpdateInitInfo.userId, mUpdateInitInfo.worldId, mDateMgr.GetCurrentSourceVersion(), GetClientAuthInfoString());
				string text6 = $"\n              \"predownload_config\":\n              {{\n                \"m_cur_sdcard_path\" : \"{mUpdateInitInfo.sdCardPath}\",\n                \"m_cur_app_version_str\" : \"{mDateMgr.GetCurrentProgramVersion()}\",\n                \"m_cur_src_version_str\" : \"{mDateMgr.GetCurrentSourceVersion()}\"\n              }},\n            ";
				string firstExtractIfsPath = DolphinFunction.GetFirstExtractIfsPath(mUpdateInitInfo.bFirst_source_in_apk, mUpdateInitInfo.bObb_type);
				string text7 = string.Format("\n              \"filelist_check\":\n              {{\n                \"m_ifs_save_path\":\"{0}\",\n                \"m_file_extract_path\":\"{0}\",\n                \"m_app_ifs_path\":\"{1}\",\n                \"m_filelist_check_type\":{2},\n                \"m_need_extract_dir_list\":[{3}],\n                \"enable_ios_bgdownload\":{4},\n                \"notice_extract\":{5},\n                \"dolphin_split_update_mode\":{6},\n                \"m_check_file_md5\":{7}\n              }}\n            ", mDateMgr.GetUpdateSourceSavePath(), firstExtractIfsPath, 2, text3, mUpdateInitInfo.mEnableIOSBgDownload ? "true" : "false", mUpdateInitInfo.bNoticeExtract ? "true" : "false", (int)mUpdateInitInfo.dolphinSplitUpdateMode, mUpdateInitInfo.isCheckFileMd5 ? "true" : "false");
				string text8 = null;
				text8 = $"{{{text4}{text5}{text6}{text7}}}";
				mVersionMgr = mVersionFactroy.CreateVersionMgr(this, text8);
				if (mVersionMgr == null)
				{
					return false;
				}
				if (!mVersionMgr.MgrCheckAppUpdate())
				{
					return false;
				}
				mCurrentUpdateType = UpdateType.UpdateType_SourceCheckAndSync_Optimize_Part;
				return true;
			}
			return false;
		}

		private bool StartSourceCheckAndSync_Full()
		{
			InitUpdateParam();
			mVersionFactroy = new IIPSMobileVersion();
			mVersionMgr = null;
			string text = "false";
			string text2 = "false";
			if (ADebug.Level == ADebug.LogPriority.None)
			{
				text = "false";
				text2 = "false";
			}
			else if (ADebug.Level == ADebug.LogPriority.Info)
			{
				text = "true";
				text2 = "true";
			}
			else if (ADebug.Level == ADebug.LogPriority.Error)
			{
				text = "false";
				text2 = "true";
			}
			int num = 0;
			if (mUpdateInitInfo.updateInitType == UpdateInitType.UpdateInitType_SourceCheckAndSync_Optimize_Full)
			{
				num = 3;
			}
			else if (mUpdateInitInfo.updateInitType == UpdateInitType.UpdateInitType_SourceCheckAndSync_Optimize_Full_Scatter)
			{
				num = 4;
			}
			string text3 = string.Format("\n              \"m_update_type\":{0},\n              \"log_debug\":{1},\n              \"log_error\":{2},\n              \"log_save_path\":\"{3}\",\n              \"need_down_size\":true,\n              \"apollo_path\":\"{4}\",\n              \"enable_sni\":{5},\n              \"connector_type\":{6},\n              \"dns_mode_type\":{7},\n              \"download_config_dic\":\"{8}\",\n              \"dolphin_engine_type\":{9},\n              \"max_concurrent_streams\":{10},\n            ", 19, text, text2, mDateMgr.GetUpdateTempPath(), mDateMgr.GetUpdateApolloPath(), mUpdateInitInfo.enableSNI ? "true" : "false", mUpdateInitInfo.connectorType, mUpdateInitInfo.dnsModeType, downloadConfigDicJson, (int)mUpdateInitInfo.dolphinDownloadEngineType, mUpdateInitInfo.maxConcurrentStreams);
			string text4 = string.Format("\n              \"basic_version\":\n              {{\n                \"m_server_url_list\":[\"{0}\"],\n                \"gcloud_service_id\":{1},\n                \"m_cur_app_version_str\" : \"{2}\",\n                \"m_cur_src_version_str\" : \"{5}\",\n                \"gcloud_user_id\":\"{3}\",\n                \"gcloud_world_id\":\"{4}\",\n                {6}\n            }},\n            ", mUpdateInitInfo.gameUpdateUrl, mUpdateInitInfo.updateChannelId, mDateMgr.GetCurrentProgramVersion(), mUpdateInitInfo.userId, mUpdateInitInfo.worldId, mDateMgr.GetCurrentSourceVersion(), GetClientAuthInfoString());
			string text5 = $"\n              \"predownload_config\":\n              {{\n                \"m_cur_sdcard_path\" : \"{mUpdateInitInfo.sdCardPath}\",\n                \"m_cur_app_version_str\" : \"{mDateMgr.GetCurrentProgramVersion()}\",\n                \"m_cur_src_version_str\" : \"{mDateMgr.GetCurrentSourceVersion()}\"\n              }},\n            ";
			string firstExtractIfsPath = DolphinFunction.GetFirstExtractIfsPath(mUpdateInitInfo.bFirst_source_in_apk, mUpdateInitInfo.bObb_type);
			string text6 = string.Format("\n              \"filelist_check\":\n              {{\n                \"m_ifs_save_path\":\"{0}\",\n                \"m_file_extract_path\":\"{0}\",\n                \"m_app_ifs_path\":\"{1}\",\n                \"m_filelist_check_type\":{2},\n                \"enable_ios_bgdownload\":{3},\n                \"notice_extract\":{4},\n                \"dolphin_split_update_mode\":{5},\n                \"m_check_file_md5\":{6}\n              }}\n            ", mDateMgr.GetUpdateSourceSavePath(), firstExtractIfsPath, num, mUpdateInitInfo.mEnableIOSBgDownload ? "true" : "false", mUpdateInitInfo.bNoticeExtract ? "true" : "false", (int)mUpdateInitInfo.dolphinSplitUpdateMode, mUpdateInitInfo.isCheckFileMd5 ? "true" : "false");
			string text7 = null;
			text7 = $"{{{text3}{text4}{text5}{text6}}}";
			mVersionMgr = mVersionFactroy.CreateVersionMgr(this, text7);
			if (mVersionMgr == null)
			{
				return false;
			}
			if (!mVersionMgr.MgrCheckAppUpdate())
			{
				return false;
			}
			mCurrentUpdateType = UpdateType.UpdateType_SourceCheckAndSync_Optimize_Full;
			return true;
		}

		private bool StartFirstExtractAll()
		{
			InitUpdateParam();
			if (!mNeedFirstExtract)
			{
				return false;
			}
			mVersionFactroy = new IIPSMobileVersion();
			mVersionMgr = null;
			string text = "false";
			string text2 = "false";
			if (ADebug.Level == ADebug.LogPriority.None)
			{
				text = "false";
				text2 = "false";
			}
			else if (ADebug.Level == ADebug.LogPriority.Info)
			{
				text = "true";
				text2 = "true";
			}
			else if (ADebug.Level == ADebug.LogPriority.Error)
			{
				text = "false";
				text2 = "true";
			}
			string text3 = string.Format("\n              \"m_update_type\":{0},\n              \"log_debug\":{1},\n              \"log_error\":{2},\n              \"log_save_path\":\"{3}\",\n              \"need_down_size\":true,\n              \"apollo_path\":\"{4}\",\n              \"enable_sni\":{5},\n              \"connector_type\":{6},\n              \"dns_mode_type\":{7},\n              \"download_config_dic\":\"{8}\",\n              \"dolphin_engine_type\":{9},  \n              \"max_concurrent_streams\":{10},\n            ", 21, text, text2, mDateMgr.GetUpdateTempPath(), mDateMgr.GetUpdateApolloPath(), mUpdateInitInfo.enableSNI ? "true" : "false", mUpdateInitInfo.connectorType, mUpdateInitInfo.dnsModeType, downloadConfigDicJson, (int)mUpdateInitInfo.dolphinDownloadEngineType, mUpdateInitInfo.maxConcurrentStreams);
			string text4 = string.Format("\n              \"basic_version\":\n              {{\n                \"m_server_url_list\":[\"{0}\"],\n                \"gcloud_service_id\":{1},\n                \"m_cur_app_version_str\" : \"{2}\",\n                \"m_cur_src_version_str\" : \"{5}\",\n                \"gcloud_user_id\":\"{3}\",\n                \"gcloud_world_id\":\"{4}\",\n                \"m_version_url_list\":[\"{6}\"],\n                {7}\n              }},\n            ", mUpdateInitInfo.gameUpdateUrl, mUpdateInitInfo.updateChannelId, mDateMgr.GetCurrentProgramVersion(), mUpdateInitInfo.userId, mUpdateInitInfo.worldId, mDateMgr.GetCurrentSourceVersion(), mUpdateInitInfo.versionUrl, GetClientAuthInfoString());
			string text5 = $"\n              \"predownload_config\":\n              {{\n                \"m_cur_sdcard_path\" : \"{mUpdateInitInfo.sdCardPath}\",\n                \"m_cur_app_version_str\" : \"{mDateMgr.GetCurrentProgramVersion()}\",\n                \"m_cur_src_version_str\" : \"{mDateMgr.GetCurrentSourceVersion()}\"\n              }},\n            ";
			string text6 = string.Format("\n              \"full_diff\":\n              {{\n                \"m_ifs_save_path\":\"{0}\",\n                \"m_file_extract_path\":\"{0}\",\n                \"notice_extract\":{1}\n              }}\n            ", mDateMgr.GetUpdateSourceSavePath(), mUpdateInitInfo.bNoticeExtract ? "true" : "false");
			string text7 = null;
			if (mNeedFirstExtract)
			{
				string firstExtractIfsPath = DolphinFunction.GetFirstExtractIfsPath(mUpdateInitInfo.bFirst_source_in_apk, mUpdateInitInfo.bObb_type);
				string text8 = string.Format("\n                \"first_extract\":\n                {{\n                  \"m_ifs_extract_path\":\"{0}\",\n                  \"m_ifs_res_save_path\":\"{0}\",\n                  \"m_append_source_action\":false,\n                  \"m_extract_type\":{2},\n                  \"filelist\":\n                  [\n                    {{\n                      \"filepath\":\"{1}\",\n                      \"filename\":\"first_source.ifs\"\n                    }}\n                  ]\n                }},\n              ", mDateMgr.GetUpdateSourceSavePath(), firstExtractIfsPath, 1);
				text7 = $"{{{text3}{text4}{text5}{text8}{text6}}}";
			}
			else
			{
				text7 = $"{{{text3}{text4}{text5}{text6}}}";
			}
			mVersionMgr = mVersionFactroy.CreateVersionMgr(this, text7);
			if (mVersionMgr == null)
			{
				return false;
			}
			if (!mVersionMgr.MgrCheckAppUpdate())
			{
				return false;
			}
			mCurrentUpdateType = UpdateType.UpdateType_Only_FirstExtract_All;
			return true;
		}

		private bool StartFirstExtractPart()
		{
			InitUpdateParam();
			if (!mNeedFirstExtract)
			{
				return false;
			}
			mVersionFactroy = new IIPSMobileVersion();
			mVersionMgr = null;
			string text = "false";
			string text2 = "false";
			if (ADebug.Level == ADebug.LogPriority.None)
			{
				text = "false";
				text2 = "false";
			}
			else if (ADebug.Level == ADebug.LogPriority.Info)
			{
				text = "true";
				text2 = "true";
			}
			else if (ADebug.Level == ADebug.LogPriority.Error)
			{
				text = "false";
				text2 = "true";
			}
			string[] array = new string[1] { "" };
			string text3 = "";
			if (mUpdateInitInfo.mNeedExtractList != null)
			{
				array = mUpdateInitInfo.mNeedExtractList.Split('|', ',', ';', '#');
				for (int i = 0; i < array.Length; i++)
				{
					text3 += $"\"{array[i]}\"";
					if (i != array.Length - 1)
					{
						text3 += ",";
					}
				}
				string text4 = string.Format("\n              \"m_update_type\":{0},\n              \"log_debug\":{1},\n              \"log_error\":{2},\n              \"log_save_path\":\"{3}\",\n              \"need_down_size\":true,\n              \"apollo_path\":\"{4}\",\n              \"enable_sni\":{5},\n              \"connector_type\":{6},\n              \"dns_mode_type\":{7},\n              \"download_config_dic\":\"{8}\",\n              \"dolphin_engine_type\":{9},  \n              \"max_concurrent_streams\":{10},\n            ", 21, text, text2, mDateMgr.GetUpdateTempPath(), mDateMgr.GetUpdateApolloPath(), mUpdateInitInfo.enableSNI ? "true" : "false", mUpdateInitInfo.connectorType, mUpdateInitInfo.dnsModeType, downloadConfigDicJson, (int)mUpdateInitInfo.dolphinDownloadEngineType, mUpdateInitInfo.maxConcurrentStreams);
				string text5 = string.Format("\n              \"basic_version\":\n              {{\n                \"m_server_url_list\":[\"{0}\"],\n                \"gcloud_service_id\":{1},\n                \"m_cur_app_version_str\" : \"{2}\",\n                \"m_cur_src_version_str\" : \"{5}\",\n                \"gcloud_user_id\":\"{3}\",\n                \"gcloud_world_id\":\"{4}\",\n                \"m_version_url_list\":[\"{6}\"],\n                {7}\n              }},\n            ", mUpdateInitInfo.gameUpdateUrl, mUpdateInitInfo.updateChannelId, mDateMgr.GetCurrentProgramVersion(), mUpdateInitInfo.userId, mUpdateInitInfo.worldId, mDateMgr.GetCurrentSourceVersion(), mUpdateInitInfo.versionUrl, GetClientAuthInfoString());
				string text6 = $"\n              \"predownload_config\":\n              {{\n                  \"m_cur_sdcard_path\" : \"{mUpdateInitInfo.sdCardPath}\",\n                  \"m_cur_app_version_str\" : \"{mDateMgr.GetCurrentProgramVersion()}\",\n                  \"m_cur_src_version_str\" : \"{mDateMgr.GetCurrentSourceVersion()}\"\n              }},\n            ";
				string text7 = string.Format("\n              \"full_diff\":\n              {{\n                \"m_ifs_save_path\":\"{0}\",\n                \"m_file_extract_path\":\"{0}\",\n                \"notice_extract\":{1}\n              }}\n            ", mDateMgr.GetUpdateSourceSavePath(), mUpdateInitInfo.bNoticeExtract ? "true" : "false");
				string text8 = null;
				if (mNeedFirstExtract)
				{
					string firstExtractIfsPath = DolphinFunction.GetFirstExtractIfsPath(mUpdateInitInfo.bFirst_source_in_apk, mUpdateInitInfo.bObb_type);
					string text9 = string.Format("\n                \"first_extract\":\n                {{\n                  \"m_ifs_extract_path\":\"{0}\",\n                  \"m_ifs_res_save_path\":\"{0}\",\n                  \"m_append_source_action\":false,\n                  \"m_extract_type\":{2},\n                  \"m_need_extract_dir_list\":[{3}],\n                  \"filelist\":\n                  [\n                    {{\n                      \"filepath\":\"{1}\",\n                      \"filename\":\"first_source.ifs\"\n                  \n                    }}\n                  ]\n                }},\n              ", mDateMgr.GetUpdateSourceSavePath(), firstExtractIfsPath, 2, text3);
					text8 = $"{{{text4}{text5}{text6}{text9}{text7}}}";
				}
				else
				{
					text8 = $"{{{text4}{text5}{text6}{text7}}}";
				}
				mVersionMgr = mVersionFactroy.CreateVersionMgr(this, text8);
				if (mVersionMgr == null)
				{
					return false;
				}
				if (!mVersionMgr.MgrCheckAppUpdate())
				{
					return false;
				}
				mCurrentUpdateType = UpdateType.UpdateType_Only_FirstExtract_Part;
				return true;
			}
			return false;
		}

		private bool StartFirstExtractFix()
		{
			InitUpdateParam();
			if (!mNeedFirstExtract)
			{
				return false;
			}
			mVersionFactroy = new IIPSMobileVersion();
			mVersionMgr = null;
			string text = "false";
			string text2 = "false";
			if (ADebug.Level == ADebug.LogPriority.None)
			{
				text = "false";
				text2 = "false";
			}
			else if (ADebug.Level == ADebug.LogPriority.Info)
			{
				text = "true";
				text2 = "true";
			}
			else if (ADebug.Level == ADebug.LogPriority.Error)
			{
				text = "false";
				text2 = "true";
			}
			string text3 = string.Format("\n              \"m_update_type\":{0},\n              \"log_debug\":{1},\n              \"log_error\":{2},\n              \"log_save_path\":\"{3}\",\n              \"need_down_size\":true,\n              \"apollo_path\":\"{4}\",\n              \"enable_sni\":{5},\n              \"connector_type\":{6},\n              \"dns_mode_type\":{7},\n              \"download_config_dic\":\"{8}\",\n              \"dolphin_engine_type\":{9},\n              \"max_concurrent_streams\":{10},\n            ", 21, text, text2, mDateMgr.GetUpdateTempPath(), mDateMgr.GetUpdateApolloPath(), mUpdateInitInfo.enableSNI ? "true" : "false", mUpdateInitInfo.connectorType, mUpdateInitInfo.dnsModeType, downloadConfigDicJson, (int)mUpdateInitInfo.dolphinDownloadEngineType, mUpdateInitInfo.maxConcurrentStreams);
			string text4 = string.Format("\n              \"basic_version\":\n              {{\n                \"m_server_url_list\":[\"{0}\"],\n                \"gcloud_service_id\":{1},\n                \"m_cur_app_version_str\" : \"{2}\",\n                \"m_cur_src_version_str\" : \"{5}\",\n                \"gcloud_user_id\":\"{3}\",\n                \"gcloud_world_id\":\"{4}\",\n                \"m_version_url_list\":[\"{6}\"],\n                {7}\n              }},\n            ", mUpdateInitInfo.gameUpdateUrl, mUpdateInitInfo.updateChannelId, mDateMgr.GetCurrentProgramVersion(), mUpdateInitInfo.userId, mUpdateInitInfo.worldId, mDateMgr.GetCurrentSourceVersion(), mUpdateInitInfo.versionUrl, GetClientAuthInfoString());
			string text5 = $"\n              \"predownload_config\":\n              {{\n                \"m_cur_sdcard_path\" : \"{mUpdateInitInfo.sdCardPath}\",\n                \"m_cur_app_version_str\" : \"{mDateMgr.GetCurrentProgramVersion()}\",\n                \"m_cur_src_version_str\" : \"{mDateMgr.GetCurrentSourceVersion()}\"\n              }},\n            ";
			string text6 = string.Format("\n              \"full_diff\":\n              {{\n                \"m_ifs_save_path\":\"{0}\",\n                \"m_file_extract_path\":\"{0}\",\n                \"notice_extract\":{1}\n              }}\n            ", mDateMgr.GetUpdateSourceSavePath(), mUpdateInitInfo.bNoticeExtract ? "true" : "false");
			string text7 = null;
			if (mNeedFirstExtract)
			{
				string firstExtractIfsPath = DolphinFunction.GetFirstExtractIfsPath(mUpdateInitInfo.bFirst_source_in_apk, mUpdateInitInfo.bObb_type);
				string text8 = string.Format("\n                \"first_extract\":\n                {{\n                  \"m_ifs_extract_path\":\"{0}\",\n                  \"m_ifs_res_save_path\":\"{0}\",\n                  \"m_append_source_action\":false,\n                  \"m_extract_type\":{2},\n                  \"filelist\":\n                  [\n                    {{\n                      \"filepath\":\"{1}\",\n                      \"filename\":\"first_source.ifs\"\n                  \n                    }}\n                  ]\n                }},\n              ", mDateMgr.GetUpdateSourceSavePath(), firstExtractIfsPath, 3);
				text7 = $"{{{text3}{text4}{text5}{text8}{text6}}}";
			}
			else
			{
				text7 = $"{{{text3}{text4}{text5}{text6}}}";
			}
			mVersionMgr = mVersionFactroy.CreateVersionMgr(this, text7);
			if (mVersionMgr == null)
			{
				return false;
			}
			if (!mVersionMgr.MgrCheckAppUpdate())
			{
				return false;
			}
			mCurrentUpdateType = UpdateType.UpdateType_Only_FirstExtract_Fix;
			return true;
		}

		private bool StartSourceUpdate()
		{
			InitUpdateParam();
			mVersionFactroy = new IIPSMobileVersion();
			mVersionMgr = null;
			string text = null;
			text = ((!mUpdateInitInfo.mCreateDiffFilelist) ? "false" : "true");
			string text2 = "false";
			string text3 = "false";
			if (ADebug.Level == ADebug.LogPriority.None)
			{
				text2 = "false";
				text3 = "false";
			}
			else if (ADebug.Level == ADebug.LogPriority.Info)
			{
				text2 = "true";
				text3 = "true";
			}
			else if (ADebug.Level == ADebug.LogPriority.Error)
			{
				text2 = "false";
				text3 = "true";
			}
			string[] array = new string[1] { "" };
			string text4 = "";
			if (mUpdateInitInfo.cdnVersionUrl != null)
			{
				array = mUpdateInitInfo.cdnVersionUrl.Split('|', ',', ';', '#');
				for (int i = 0; i < array.Length; i++)
				{
					text4 += $"\"{array[i]}\"";
					if (i != array.Length - 1)
					{
						text4 += ",";
					}
				}
				string text5 = string.Format("\n              \"m_update_type\":{0},\n              \"log_debug\":{1},\n              \"log_error\":{2},\n              \"log_save_path\":\"{3}\",\n              \"need_down_size\":true,\n              \"apollo_path\":\"{4}\",\n              \"enable_sni\":{5},\n              \"connector_type\":{6},\n              \"dns_mode_type\":{7},\n              \"download_config_dic\":\"{8}\",\n              \"dolphin_engine_type\":{9},  \n              \"max_concurrent_streams\":{10},\n            ", mUpdateInitInfo.grayUpdate ? 23 : 21, text2, text3, mDateMgr.GetUpdateTempPath(), mDateMgr.GetUpdateApolloPath(), mUpdateInitInfo.enableSNI ? "true" : "false", mUpdateInitInfo.connectorType, mUpdateInitInfo.dnsModeType, downloadConfigDicJson, (int)mUpdateInitInfo.dolphinDownloadEngineType, mUpdateInitInfo.maxConcurrentStreams);
				string text6 = string.Format("\n              \"basic_version\":\n                {{\n                    \"m_server_url_list\":[\"{0}\"],\n                    \"gcloud_service_id\":{1},\n                    \"m_cur_app_version_str\" : \"{2}\",\n                    \"m_cur_src_version_str\" : \"{5}\",\n                    \"gcloud_user_id\":\"{3}\",\n                    \"gcloud_world_id\":\"{4}\",\n                    \"m_version_url_list\":[\"{6}\"],\n                    \"m_u32GetChannelConfig\":{7},\n                    \"m_u32GetRegionid\":{8},\n                    \"cdn_version_url\":[{9}],\n                    \"m_version_json_save_path\":\"{10}\",\n                    \"mVersionGetMode\":{11},\n                    \"m_enable_cdn_getversion\":{12},\n                    {13}\n                }},\n            ", mUpdateInitInfo.gameUpdateUrl, mUpdateInitInfo.updateChannelId, mDateMgr.GetCurrentProgramVersion(), mUpdateInitInfo.userId, mUpdateInitInfo.worldId, mDateMgr.GetCurrentSourceVersion(), mUpdateInitInfo.versionUrl, mUpdateInitInfo.getChannelConfig ? 1 : 0, mUpdateInitInfo.getRegionid ? 1 : 0, text4, mDateMgr.GetUpdateSourceSavePath(), (int)mUpdateInitInfo.versionGetMode, mUpdateInitInfo.enableCDNGetVersion ? "true" : "false", GetClientAuthInfoString());
				string text7 = $"\n              \"predownload_config\":\n              {{\n                  \"m_cur_sdcard_path\" : \"{mUpdateInitInfo.sdCardPath}\",\n                  \"m_cur_app_version_str\" : \"{mDateMgr.GetCurrentProgramVersion()}\",\n                  \"m_cur_src_version_str\" : \"{mDateMgr.GetCurrentSourceVersion()}\"\n              }},\n            ";
				string text8 = string.Format("\n              \"full_diff\":\n              {{\n                \"m_ifs_save_path\":\"{0}\",\n                \"m_file_extract_path\":\"{0}\",\n                \"UseDiffFlist\":{1},\n                \"enable_ios_bgdownload\":{2},\n                \"filelist_info_json_file_path\":\"{3}\",\n                \"merge_filelist_type\":{4},\n                \"dolphin_imp_type\":{5},\n                \"func_dic\":\"{6}\",\n                \"m_max_dl_task\" : {7},\n                \"m_max_dl_per_task\" : {8},\n                \"m_min_dl_gap_size\" : {9},\n                \"notice_extract\":{10},\n                \"dolphin_split_update_mode\":{11},\n                \"enable_remove_invalid_filelist\":{12}\n              }}\n            ", mDateMgr.GetUpdateSourceSavePath(), text, mUpdateInitInfo.mEnableIOSBgDownload ? "true" : "false", mDateMgr.GetUpdateSourceSavePath() + "/user_filelist.json", (int)mUpdateInitInfo.mergeFilelistType, (int)mUpdateInitInfo.dolphinType, funcInfoJson, mUpdateInitInfo.maxDLTask, mUpdateInitInfo.maxDLPerTask, mUpdateInitInfo.minDLGapSize, mUpdateInitInfo.bNoticeExtract ? "true" : "false", (int)mUpdateInitInfo.dolphinSplitUpdateMode, mUpdateInitInfo.enableRemoveInvalidFilelist ? "true" : "false");
				string text9 = null;
				if (mNeedFirstExtract)
				{
					string firstExtractIfsPath = DolphinFunction.GetFirstExtractIfsPath(mUpdateInitInfo.bFirst_source_in_apk, mUpdateInitInfo.bObb_type);
					string text10 = string.Format("\n                \"first_extract\":\n                {{\n                  \"m_ifs_extract_path\":\"{0}\",\n                  \"m_ifs_res_save_path\":\"{0}\",\n                  \"filelist\":\n                  [\n                    {{\n                      \"filepath\":\"{1}\",\n                      \"filename\":\"first_source.ifs\"\n                    }}\n                  ]\n                }},\n              ", mDateMgr.GetUpdateSourceSavePath(), firstExtractIfsPath);
					text9 = $"{{{text5}{text6}{text7}{text10}{text8}}}";
				}
				else
				{
					text9 = $"{{{text5}{text6}{text7}{text8}}}";
				}
				mVersionMgr = mVersionFactroy.CreateVersionMgr(this, text9);
				if (mVersionMgr == null)
				{
					return false;
				}
				if (!mVersionMgr.MgrCheckAppUpdate())
				{
					return false;
				}
				mCurrentUpdateType = UpdateType.UpdateType_Source;
				return true;
			}
			return false;
		}

		private bool StartQtsSourceUpdate()
		{
			if (mDateMgr is QtsDolphinDateInterface)
			{
				QtsDolphinDateInterface qtsDolphinDateInterface = (QtsDolphinDateInterface)mDateMgr;
				InitUpdateParam();
				mVersionFactroy = new IIPSMobileVersion();
				mVersionMgr = null;
				string text = null;
				text = ((!mUpdateInitInfo.mCreateDiffFilelist) ? "false" : "true");
				string text2 = "false";
				string text3 = "false";
				if (ADebug.Level == ADebug.LogPriority.None)
				{
					text2 = "false";
					text3 = "false";
				}
				else if (ADebug.Level == ADebug.LogPriority.Info)
				{
					text2 = "true";
					text3 = "true";
				}
				else if (ADebug.Level == ADebug.LogPriority.Error)
				{
					text2 = "false";
					text3 = "true";
				}
				int num = 21;
				bool flag = true;
				bool flag2 = mUpdateInitInfo.isSkipVersionServer;
				if (mUpdateInitInfo.qtsUpdateInfo.qtsUpdateMode == 1)
				{
					num = (mUpdateInitInfo.grayUpdate ? 23 : 21);
					flag = true;
				}
				else if (mUpdateInitInfo.qtsUpdateInfo.qtsUpdateMode == 2)
				{
					num = 24;
					flag = true;
				}
				else if (mUpdateInitInfo.qtsUpdateInfo.qtsUpdateMode == 3)
				{
					num = 25;
					flag = false;
				}
				else if (mUpdateInitInfo.qtsUpdateInfo.qtsUpdateMode == 4 || mUpdateInitInfo.qtsUpdateInfo.qtsUpdateMode == 5)
				{
					num = 26;
					flag = true;
					flag2 = mUpdateInitInfo.qtsUpdateInfo.qtsUpdateMode == 5;
				}
				string text4 = string.Format("\n              \"m_update_type\":{0},\n              \"log_debug\":{1},\n              \"log_error\":{2},\n              \"log_save_path\":\"{3}\",\n              \"need_down_size\":true,\n              \"apollo_path\":\"{4}\",\n              \"enable_sni\":{5},\n              \"connector_type\":{6},\n              \"dns_mode_type\":{7},\n              \"download_config_dic\":\"{8}\",\n              \"dolphin_engine_type\":{9},\n              \"max_concurrent_streams\":{10},\n              \"use_qts\":true,\n            ", num, text2, text3, qtsDolphinDateInterface.GetUpdateTempPath(), qtsDolphinDateInterface.GetUpdateApolloPath(), mUpdateInitInfo.enableSNI ? "true" : "false", mUpdateInitInfo.connectorType, mUpdateInitInfo.dnsModeType, downloadConfigDicJson, (int)mUpdateInitInfo.dolphinDownloadEngineType, mUpdateInitInfo.maxConcurrentStreams);
				string text5 = string.Format("\n              \"basic_version\":\n                {{\n                    \"m_server_url_list\":[\"{0}\"],\n                    \"gcloud_service_id\":{1},\n                    \"m_cur_app_version_str\" : \"{2}\",\n                    \"m_cur_src_version_str\" : \"{5}\",\n                    \"gcloud_user_id\":\"{3}\",\n                    \"gcloud_world_id\":\"{4}\",\n                    \"m_version_url_list\":[\"{6}\"],\n                    \"m_u32GetChannelConfig\":{7},\n                    \"m_u32GetRegionid\":{8},\n                    \"use_qts_dolphin\":true,\n                    \"fix_file_info_list_path\":\"{9}\",\n                    \"m_skip_version_srv\":{10},\n                    {11}\n                }},\n            ", mUpdateInitInfo.gameUpdateUrl, mUpdateInitInfo.updateChannelId, qtsDolphinDateInterface.GetCurrentProgramVersion(), mUpdateInitInfo.userId, mUpdateInitInfo.worldId, qtsDolphinDateInterface.GetCurrentSourceVersion(), mUpdateInitInfo.versionUrl, mUpdateInitInfo.getChannelConfig ? 1 : 0, mUpdateInitInfo.getRegionid ? 1 : 0, qtsDolphinDateInterface.GetQtsFixSourceFileJsonPath(), flag2 ? "true" : "false", GetClientAuthInfoString());
				string text6 = string.Format("\n              \"full_diff\":\n              {{\n                \"m_ifs_save_path\":\"{0}\",\n                \"m_file_extract_path\":\"{3}\",\n                \"m_ifs_diff_extract_path\":\"{4}\",\n                \"UseDiffFlist\":{1},\n                \"m_cur_src_version_str\" : \"{5}\",\n                \"update_mode\":{6},\n                \"use_patch_diff\":{7},\n                \"fix_file_info_list_path\":\"{8}\",\n                \"notice_extract\":{9},\n                \"m_pre_download_path\":\"{10}\",\n                \"m_skip_version_srv\":{11}\n              }},\n            ", mDateMgr.GetUpdateSourceSavePath(), text, mUpdateInitInfo.mEnableIOSBgDownload, qtsDolphinDateInterface.GetQtsUpdateSourcePatchExtractPath(), qtsDolphinDateInterface.GetQtsUpdateSourceDiffExtractPath(), qtsDolphinDateInterface.GetCurrentSourceVersion(), mUpdateInitInfo.qtsUpdateInfo.qtsUpdateMode, flag ? "true" : "false", qtsDolphinDateInterface.GetQtsFixSourceFileJsonPath(), mUpdateInitInfo.bNoticeExtract ? "true" : "false", qtsDolphinDateInterface.GetQtsPreDownloadPath(), mUpdateInitInfo.isSkipVersionServer ? "true" : "false");
				int num2 = 0;
				if (mUpdateInitInfo.qtsUpdateInfo.subpatchInfo != null)
				{
					num2 = mUpdateInitInfo.qtsUpdateInfo.subpatchInfo.Count;
				}
				string text7;
				if (num2 != 0)
				{
					text7 = $"\n                \"subpatch_info_list\":\n              [";
					for (int i = 0; i < num2; i++)
					{
						text7 = ((i != num2 - 1) ? (text7 + $"\n                    {{\n                      \"id\":{mUpdateInitInfo.qtsUpdateInfo.subpatchInfo.ToList()[i].Key},\n                      \"version\":\"{mUpdateInitInfo.qtsUpdateInfo.subpatchInfo.ToList()[i].Value.ToString()}\"\n                    }},\n                  ") : (text7 + $"\n                    {{\n                      \"id\":{mUpdateInitInfo.qtsUpdateInfo.subpatchInfo.ToList()[i].Key},\n                      \"version\":\"{mUpdateInitInfo.qtsUpdateInfo.subpatchInfo.ToList()[i].Value.ToString()}\"\n                    }}]\n                  "));
					}
				}
				else
				{
					text7 = $"\n                \"subpatch_info_list\":null";
				}
				string text8 = null;
				text8 = $"{{{text4}{text5}{text6}{text7}}}";
				mVersionMgr = mVersionFactroy.CreateVersionMgr(this, text8);
				if (mVersionMgr == null)
				{
					return false;
				}
				if (!mVersionMgr.MgrCheckAppUpdate())
				{
					return false;
				}
				mCurrentUpdateType = UpdateType.UpdateType_Source;
				return true;
			}
			return false;
		}

		private bool StartProgramUpdate()
		{
			InitUpdateParam();
			mVersionFactroy = new IIPSMobileVersion();
			mVersionMgr = null;
			string text = "false";
			string text2 = "false";
			if (ADebug.Level == ADebug.LogPriority.None)
			{
				text = "false";
				text2 = "false";
			}
			else if (ADebug.Level == ADebug.LogPriority.Info)
			{
				text = "true";
				text2 = "true";
			}
			else if (ADebug.Level == ADebug.LogPriority.Error)
			{
				text = "false";
				text2 = "true";
			}
			string[] array = new string[1] { "" };
			string text3 = "";
			if (mUpdateInitInfo.cdnVersionUrl != null)
			{
				array = mUpdateInitInfo.cdnVersionUrl.Split('|', ',', ';', '#');
				for (int i = 0; i < array.Length; i++)
				{
					text3 += $"\"{array[i]}\"";
					if (i != array.Length - 1)
					{
						text3 += ",";
					}
				}
				string currentVersionApkPath = DolphinFunction.GetCurrentVersionApkPath();
				string text4 = string.Format("\n              \"m_update_type\":{0},\n              \"log_debug\":{1},\n              \"log_error\":{2},\n              \"log_save_path\":\"{3}\",\n              \"need_down_size\":true,\n              \"apollo_path\":\"{4}\",\n              \"enable_sni\":{5},\n              \"connector_type\":{6},\n              \"dns_mode_type\":{7},\n              \"download_config_dic\":\"{8}\",\n              \"use_qts\":{9},\n              \"dolphin_engine_type\":{10},\n              \"max_concurrent_streams\":{11},\n            ", mUpdateInitInfo.grayUpdate ? 22 : 20, text, text2, mDateMgr.GetUpdateTempPath(), mDateMgr.GetUpdateApolloPath(), mUpdateInitInfo.enableSNI ? "true" : "false", mUpdateInitInfo.connectorType, mUpdateInitInfo.dnsModeType, downloadConfigDicJson, mUpdateInitInfo.qtsUpdateInfo.useDolphinQts ? "true" : "false", (int)mUpdateInitInfo.dolphinDownloadEngineType, mUpdateInitInfo.maxConcurrentStreams);
				string text5 = string.Format("\n              \"basic_version\":\n                {{\n                    \"m_server_url_list\":[\"{0}\"],\n                    \"gcloud_service_id\":{1},\n                    \"m_cur_app_version_str\" : \"{2}\",\n                    \"gcloud_user_id\":\"{3}\",\n                    \"gcloud_world_id\":\"{4}\",\n                    \"m_version_url_list\":[\"{5}\"],\n                    \"m_u32GetChannelConfig\":{6},\n                    \"m_u32GetRegionid\":{7},\n                    \"cdn_version_url\":[{8}],\n                    \"m_version_json_save_path\":\"{9}\",\n                    \"mVersionGetMode\":{10},\n                    \"m_enable_cdn_getversion\":{11},\n                    {12}\n                }},\n            ", mUpdateInitInfo.gameUpdateUrl, mUpdateInitInfo.updateChannelId, mDateMgr.GetCurrentProgramVersion(), mUpdateInitInfo.userId, mUpdateInitInfo.worldId, mUpdateInitInfo.versionUrl, mUpdateInitInfo.getChannelConfig ? 1 : 0, mUpdateInitInfo.getRegionid ? 1 : 0, text3, mDateMgr.GetUpdateSourceSavePath(), (int)mUpdateInitInfo.versionGetMode, mUpdateInitInfo.enableCDNGetVersion ? "true" : "false", GetClientAuthInfoString());
				string text6 = $"\n              \"predownload_config\":\n                {{\n                  \"m_cur_sdcard_path\" : \"{mUpdateInitInfo.sdCardPath}\",\n                  \"m_cur_app_version_str\" : \"{mDateMgr.GetCurrentProgramVersion()}\",\n                  \"m_cur_src_version_str\" : \"{mDateMgr.GetCurrentSourceVersion()}\"\n                }},\n            ";
				string text7 = string.Format("\n              \"basic_diffupdata\":\n              {{\n                  \"m_diff_config_save_path\" : \"{0}\",\n                  \"m_diff_temp_path\" : \"{0}\",\n                  \"m_nMaxDownloadSpeed\" : 102400000,\n                  \"m_apk_abspath\" : \"{1}\",\n                  \"m_max_dl_task\" : {2},\n                  \"m_max_dl_per_task\" : {3},\n                  \"m_min_dl_gap_size\" : {4},\n                  \"m_enable_apk_diff\" : {5}\n              }}\n            ", mDateMgr.GetUpdateTempPath(), currentVersionApkPath, mUpdateInitInfo.maxDLTask, mUpdateInitInfo.maxDLPerTask, mUpdateInitInfo.minDLGapSize, mUpdateInitInfo.mEnableApkDiffUpdate ? "true" : "false");
				string text8 = null;
				if (mNeedFirstExtract)
				{
					string firstExtractIfsPath = DolphinFunction.GetFirstExtractIfsPath(mUpdateInitInfo.bFirst_source_in_apk, mUpdateInitInfo.bObb_type);
					string text9 = string.Format("\n                \"first_extract\":\n                {{\n                  \"m_ifs_extract_path\":\"{0}\",\n                  \"m_ifs_res_save_path\":\"{0}\",\n                  \"filelist\":\n                  [\n                    {{\n                      \"filepath\":\"{1}\",\n                      \"filename\":\"first_source.ifs\"\n                    }}\n                  ]\n                }},\n              ", mDateMgr.GetUpdateSourceSavePath(), firstExtractIfsPath);
					text8 = $"{{{text4}{text5}{text6}{text9}{text7}}}";
				}
				else
				{
					text8 = $"{{{text4}{text5}{text6}{text7}}}";
				}
				mVersionMgr = mVersionFactroy.CreateVersionMgr(this, text8);
				if (mVersionMgr == null)
				{
					return false;
				}
				if (!mVersionMgr.MgrCheckAppUpdate())
				{
					return false;
				}
				mCurrentUpdateType = UpdateType.UpdateType_Program;
				return true;
			}
			return false;
		}

		private bool StartSourceCheckAndSync()
		{
			InitUpdateParam();
			mVersionFactroy = new IIPSMobileVersion();
			mVersionMgr = null;
			string text = "false";
			string text2 = "false";
			if (ADebug.Level == ADebug.LogPriority.None)
			{
				text = "false";
				text2 = "false";
			}
			else if (ADebug.Level == ADebug.LogPriority.Info)
			{
				text = "true";
				text2 = "true";
			}
			else if (ADebug.Level == ADebug.LogPriority.Error)
			{
				text = "false";
				text2 = "true";
			}
			string text3 = string.Format("\n              \"m_update_type\":{0},\n              \"log_debug\":{1},\n              \"log_error\":{2},\n              \"log_save_path\":\"{3}\",\n              \"need_down_size\":true,\n              \"apollo_path\":\"{4}\",\n              \"enable_sni\":{5},\n              \"connector_type\":{6},\n              \"dns_mode_type\":{7},\n              \"download_config_dic\":\"{8}\",\n              \"dolphin_engine_type\":{9},\n              \"max_concurrent_streams\":{10},\n            ", 19, text, text2, mDateMgr.GetUpdateTempPath(), mDateMgr.GetUpdateApolloPath(), mUpdateInitInfo.enableSNI ? "true" : "false", mUpdateInitInfo.connectorType, mUpdateInitInfo.dnsModeType, downloadConfigDicJson, (int)mUpdateInitInfo.dolphinDownloadEngineType, mUpdateInitInfo.maxConcurrentStreams);
			string text4 = string.Format("\n              \"basic_version\":\n                {{\n                    \"m_server_url_list\":[\"{0}\"],\n                    \"gcloud_service_id\":{1},\n                    \"m_cur_app_version_str\" : \"{2}\",\n                    \"m_cur_src_version_str\" : \"{5}\",\n                    \"gcloud_user_id\":\"{3}\",\n                    \"gcloud_world_id\":\"{4}\",\n                    \"m_u32GetChannelConfig\":{6},\n                    \"m_u32GetRegionid\":{7},\n                    {8}\n                }},\n            ", mUpdateInitInfo.gameUpdateUrl, mUpdateInitInfo.updateChannelId, mDateMgr.GetCurrentProgramVersion(), mUpdateInitInfo.userId, mUpdateInitInfo.worldId, mDateMgr.GetCurrentSourceVersion(), mUpdateInitInfo.getChannelConfig ? 1 : 0, mUpdateInitInfo.getRegionid ? 1 : 0, GetClientAuthInfoString());
			string text5 = $"\n              \"predownload_config\":\n              {{\n                \"m_cur_sdcard_path\" : \"{mUpdateInitInfo.sdCardPath}\",\n                \"m_cur_app_version_str\" : \"{mDateMgr.GetCurrentProgramVersion()}\",\n                \"m_cur_src_version_str\" : \"{mDateMgr.GetCurrentSourceVersion()}\"\n              }},\n            ";
			string text6 = string.Format("\n              \"filelist_check\":\n              {{\n                \"m_ifs_save_path\":\"{0}\",\n                \"m_file_extract_path\":\"{0}\",\n                \"m_filelist_check_type\":{1},\n                \"enable_ios_bgdownload\":{2},\n                \"dolphin_imp_type\":{3},\n                \"func_dic\":\"{4}\",\n                \"m_max_dl_task\" : {5},\n                \"m_max_dl_per_task\" : {6},\n                \"m_min_dl_gap_size\" : {7},\n                \"notice_extract\":{8},\n                \"dolphin_split_update_mode\":{9},\n                \"m_check_file_md5\":{10}\n              }}\n            ", mDateMgr.GetUpdateSourceSavePath(), 1, mUpdateInitInfo.mEnableIOSBgDownload ? "true" : "false", (int)mUpdateInitInfo.dolphinType, funcInfoJson, mUpdateInitInfo.maxDLTask, mUpdateInitInfo.maxDLPerTask, mUpdateInitInfo.minDLGapSize, mUpdateInitInfo.bNoticeExtract ? "true" : "false", (int)mUpdateInitInfo.dolphinSplitUpdateMode, mUpdateInitInfo.isCheckFileMd5 ? "true" : "false");
			string text7 = null;
			if (mNeedFirstExtract)
			{
				string firstExtractIfsPath = DolphinFunction.GetFirstExtractIfsPath(mUpdateInitInfo.bFirst_source_in_apk, mUpdateInitInfo.bObb_type);
				string text8 = string.Format("\n                \"first_extract\":\n                {{\n                  \"m_ifs_extract_path\":\"{0}\",\n                  \"m_ifs_res_save_path\":\"{0}\",\n                  \"filelist\":\n                  [\n                    {{\n                      \"filepath\":\"{1}\",\n                      \"filename\":\"first_source.ifs\"\n                    }}\n                  ]\n                }},\n              ", mDateMgr.GetUpdateSourceSavePath(), firstExtractIfsPath);
				text7 = $"{{{text3}{text4}{text5}{text8}{text6}}}";
			}
			else
			{
				text7 = $"{{{text3}{text4}{text5}{text6}}}";
			}
			mVersionMgr = mVersionFactroy.CreateVersionMgr(this, text7);
			if (mVersionMgr == null)
			{
				return false;
			}
			if (!mVersionMgr.MgrCheckAppUpdate())
			{
				return false;
			}
			mCurrentUpdateType = UpdateType.UpdateType_SourceCheckAndSync;
			return true;
		}

		public bool GetSubpatchNewVersion(uint subid, string version, ref ulong filesize)
		{
			InitUpdateParam();
			mVersionFactroy = new IIPSMobileVersion();
			mVersionMgr = null;
			if (mDateMgr is QtsDolphinDateInterface)
			{
				QtsDolphinDateInterface qtsDolphinDateInterface = (QtsDolphinDateInterface)mDateMgr;
				string text = null;
				text = ((!mUpdateInitInfo.mCreateDiffFilelist) ? "false" : "true");
				string text2 = "false";
				string text3 = "false";
				if (ADebug.Level == ADebug.LogPriority.None)
				{
					text2 = "false";
					text3 = "false";
				}
				else if (ADebug.Level == ADebug.LogPriority.Info)
				{
					text2 = "true";
					text3 = "true";
				}
				else if (ADebug.Level == ADebug.LogPriority.Error)
				{
					text2 = "false";
					text3 = "true";
				}
				string text4 = string.Format("\n              \"m_update_type\":{0},\n              \"log_debug\":{1},\n              \"log_error\":{2},\n              \"log_save_path\":\"{3}\",\n              \"need_down_size\":true,\n              \"apollo_path\":\"{4}\",\n              \"enable_sni\":{5},\n              \"connector_type\":{6},\n              \"dns_mode_type\":{7},\n              \"download_config_dic\":\"{8}\",\n              \"dolphin_engine_type\":{9},\n              \"max_concurrent_streams\":{10},\n              \"use_qts\":true,\n            ", 21, text2, text3, qtsDolphinDateInterface.GetUpdateTempPath(), qtsDolphinDateInterface.GetUpdateApolloPath(), mUpdateInitInfo.enableSNI ? "true" : "false", mUpdateInitInfo.connectorType, mUpdateInitInfo.dnsModeType, downloadConfigDicJson, (int)mUpdateInitInfo.dolphinDownloadEngineType, mUpdateInitInfo.maxConcurrentStreams);
				string text5 = string.Format("\n              \"basic_version\":\n                {{\n                    \"m_server_url_list\":[\"{0}\"],\n                    \"gcloud_service_id\":{1},\n                    \"m_cur_app_version_str\" : \"{2}\",\n                    \"m_cur_src_version_str\" : \"{5}\",\n                    \"gcloud_user_id\":\"{3}\",\n                    \"gcloud_world_id\":\"{4}\",\n                    \"m_version_url_list\":[\"{6}\"],\n                    \"m_u32GetChannelConfig\":{7},\n                    \"m_u32GetRegionid\":{8},\n                    \"use_qts_dolphin\":true,\n                    {9}\n                }},\n            ", mUpdateInitInfo.gameUpdateUrl, mUpdateInitInfo.updateChannelId, qtsDolphinDateInterface.GetCurrentProgramVersion(), mUpdateInitInfo.userId, mUpdateInitInfo.worldId, qtsDolphinDateInterface.GetCurrentSourceVersion(), mUpdateInitInfo.versionUrl, mUpdateInitInfo.getChannelConfig ? 1 : 0, mUpdateInitInfo.getRegionid ? 1 : 0, GetClientAuthInfoString());
				string text6 = string.Format("\n              \"full_diff\":\n              {{\n                \"m_ifs_save_path\":\"{0}\",\n                \"m_file_extract_path\":\"{3}\",\n                \"m_ifs_diff_extract_path\":\"{4}\",\n                \"UseDiffFlist\":{1},\n                \"update_mode\":2,\n                \"use_patch_diff\":true,\n                \"m_cur_src_version_str\" : \"{5}\",\n                \"notice_extract\":{6}\n              }},\n            ", mDateMgr.GetUpdateSourceSavePath(), text, mUpdateInitInfo.mEnableIOSBgDownload, qtsDolphinDateInterface.GetQtsUpdateSourcePatchExtractPath(), qtsDolphinDateInterface.GetQtsUpdateSourceDiffExtractPath(), qtsDolphinDateInterface.GetCurrentSourceVersion(), mUpdateInitInfo.bNoticeExtract ? "true" : "false");
				int count = mUpdateInitInfo.qtsUpdateInfo.subpatchInfo.Count;
				string text7;
				if (count != 0)
				{
					text7 = $"\n                \"subpatch_info_list\":\n          [";
					for (int i = 0; i < count; i++)
					{
						text7 = ((i != count - 1) ? (text7 + $"\n                    {{\n                      \"id\":{mUpdateInitInfo.qtsUpdateInfo.subpatchInfo.ToList()[i].Key},\n                      \"version\":\"{mUpdateInitInfo.qtsUpdateInfo.subpatchInfo.ToList()[i].Value.ToString()}\"\n                    }},\n                  ") : (text7 + $"\n                    {{\n                      \"id\":{mUpdateInitInfo.qtsUpdateInfo.subpatchInfo.ToList()[i].Key},\n                      \"version\":\"{mUpdateInitInfo.qtsUpdateInfo.subpatchInfo.ToList()[i].Value.ToString()}\"\n                    }}]\n                  "));
					}
				}
				else
				{
					text7 = $"\n                \"subpatch_info_list\":null";
				}
				string text8 = null;
				text8 = $"{{{text4}{text5}{text6}{text7}}}";
				mVersionMgr = mVersionFactroy.CreateVersionMgr(this, text8);
				if (mVersionMgr == null)
				{
					return false;
				}
				return mVersionMgr.MgrGetSubpatchNewVesion(subid, version, ref filesize);
			}
			return false;
		}

		public byte OnGetNewVersionInfo(IIPSMobileVersionCallBack.VERSIONINFO newVersionInfo, string fileInfo)
		{
			if (mShouldStop)
			{
				return 1;
			}
			updateVariables.bGetVersion = true;
			updateVariables.newVerInfo.isForce = newVersionInfo.isForcedUpdating > 0;
			updateVariables.newVerInfo.isApkDiffUpdating = newVersionInfo.isApkDiffUpdating > 0;
			updateVariables.newVerInfo.needDownloadSize = newVersionInfo.needDownloadSize;
			updateVariables.newVerInfo.totalDownloadSize = newVersionInfo.totalDownloadSize;
			updateVariables.newVerInfo.fullApkSize = newVersionInfo.fullApkSize;
			updateVariables.newVerInfo.updateType = GetCurrentUpdteType();
			string versionStr = $"{newVersionInfo.newAppVersion.programmeVersion.MajorVersion_Number}.{newVersionInfo.newAppVersion.programmeVersion.MinorVersion_Number}.{newVersionInfo.newAppVersion.programmeVersion.Revision_Number}.{newVersionInfo.newAppVersion.dataVersion.DataVersion}";
			updateVariables.newVerInfo.versionStr = versionStr;
			if (newVersionInfo.isNeedUpdating == 0)
			{
				updateVariables.newVerInfo.isCurrentNewest = true;
			}
			else
			{
				updateVariables.newVerInfo.isCurrentNewest = false;
				mNewVersionStr = versionStr;
			}
			updateVariables.newVerInfo.isNormalVersion = newVersionInfo.isNormalVersion > 0;
			updateVariables.newVerInfo.isAuditVersion = newVersionInfo.isAuditVersion > 0;
			updateVariables.newVerInfo.isGrayVersion = newVersionInfo.isGrayVersion > 0;
			updateVariables.newVerInfo.canGrayUpdate = newVersionInfo.canGrayUpdate > 0;
			updateVariables.newVerInfo.canPreUpdate = newVersionInfo.canPreUpdate > 0;
			updateVariables.newVerInfo.fileInfoStr = fileInfo;
			return 1;
		}

		public void OnProgress(IIPSMobileVersionCallBack.VERSIONSTAGE curVersionStage, ulong totalSize, ulong nowSize)
		{
			if (mShouldStop)
			{
				return;
			}
			if (curVersionStage != mCurVersionStage)
			{
				speedCounter.StopSpeedCounter();
			}
			bool isDownloading = false;
			string text = mUpdateInfoString.GetUpdateInfoString(curVersionStage, GetCurrentUpdteType(), ref isDownloading);
			if (nowSize <= totalSize && totalSize != 0)
			{
				if (isDownloading)
				{
					text = text + " " + GetDownSizeShowString(totalSize, nowSize);
					if (curVersionStage != mCurVersionStage)
					{
						mCurVersionStage = curVersionStage;
						speedCounter.StartSpeedCounter();
					}
					speedCounter.SetSize((uint)nowSize);
				}
				else if (curVersionStage != mCurVersionStage)
				{
					mCurVersionStage = curVersionStage;
				}
			}
			mCallBack.OnUpdateProgressInfo(curVersionStage, text, nowSize, totalSize, isDownloading);
		}

		public void OnProgressDetail(IIPSMobileVersionCallBack.VERSIONSTAGE curVersionStage, int file_info, ulong totalSize, ulong nowSize)
		{
			if (mShouldStop)
			{
				return;
			}
			if (curVersionStage != mCurVersionStage)
			{
				speedCounter.StopSpeedCounter();
			}
			bool isDownloading = false;
			string updateInfoString = mUpdateInfoString.GetUpdateInfoString(curVersionStage, GetCurrentUpdteType(), ref isDownloading);
			if (nowSize <= totalSize && totalSize != 0)
			{
				if (isDownloading)
				{
					updateInfoString = updateInfoString + " " + GetDownSizeShowString(totalSize, nowSize);
					if (curVersionStage != mCurVersionStage)
					{
						mCurVersionStage = curVersionStage;
						speedCounter.StartSpeedCounter();
					}
					speedCounter.SetSize((uint)nowSize);
				}
				else if (curVersionStage != mCurVersionStage)
				{
					mCurVersionStage = curVersionStage;
				}
			}
			mCallBack.OnUpdateProgressInfo(curVersionStage, file_info.ToString(), nowSize, totalSize, isDownloading);
		}

		public void OnError(IIPSMobileVersionCallBack.VERSIONSTAGE curVersionStage, uint errorCode)
		{
			if (!mShouldStop)
			{
				updateVariables.uErr = errorCode;
			}
		}

		public void OnSuccess()
		{
			if (!mShouldStop)
			{
				updateVariables.bSuccess = true;
			}
		}

		public byte OnNoticeInstallApk(string path)
		{
			if (mShouldStop)
			{
				return 1;
			}
			updateVariables.bNoticeInstall = true;
			updateVariables.ApkPath = path;
			return 1;
		}

		public byte OnNoticeSourceExtract()
		{
			mWaitNoticeExtract = true;
			return mCallBack.OnNoticeSourceExtract();
		}

		public byte OnNoticeNextAction(IIPSMobileVersionCallBack.NOTICEACTIONTYPE type)
		{
			mWaitNoticeExtract = true;
			return mCallBack.OnNoticeNextAction(type);
		}

		public byte OnActionMsg(string msg)
		{
			if (mShouldStop)
			{
				return 1;
			}
			if (msg.IndexOf("on_get_version_download_size") != -1)
			{
				mCallBack.OnActionMsgArrive(msg);
			}
			else if (msg.Equals("{\"first_extract\":\"success\"}"))
			{
				mNeedFirstExtract = false;
				mCallBack.OnNoticeFirstExtractSuccess();
			}
			else if (msg.IndexOf("predownload") != -1)
			{
				mCallBack.OnActionMsgArrive(msg);
			}
			else if (msg.IndexOf("on_get_new_version") != -1)
			{
				updateVariables.newVerInfo.userDefineStr = msg;
			}
			else
			{
				mCallBack.OnNoticeServerCfgInfo(msg);
			}
			return 1;
		}

		public void OnDolphinIOSBGDownloadDone()
		{
		}

		private string GetDownSizeShowString(ulong totalSize, ulong nowSize)
		{
			if (totalSize == 0L)
			{
				return "[-/-]";
			}
			if (totalSize < 1048576)
			{
				float num = (float)totalSize / 1024f;
				float num2 = (float)nowSize / 1024f;
				return $"[{num2:F2}KB/{num:F2}KB]";
			}
			float num3 = (float)totalSize / 1048576f;
			float num4 = (float)nowSize / 1048576f;
			return $"[{num4:F2}MB/{num3:F2}MB]";
		}
	}
}
