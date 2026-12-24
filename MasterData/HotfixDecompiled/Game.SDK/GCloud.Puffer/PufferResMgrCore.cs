namespace GCloud.Puffer
{
	public class PufferResMgrCore : IPufferMgrInterface, IIPSMobilePufferCallbackInterface
	{
		private IPufferCallBack pufferCB;

		private IIPSMobilePufferInterface pufferPlugin;

		public bool InitResManager(PufferConfig config, IPufferCallBack cb)
		{
			if (cb == null || config == null)
			{
				return false;
			}
			pufferPlugin = IIPSMobilePuffer.CreateIIPSMobilePufferMgr();
			if (pufferPlugin == null)
			{
				return false;
			}
			pufferCB = cb;
			string text = "";
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string text5 = "";
			string text6 = "";
			string text7 = "";
			string text8 = "";
			string text9 = "{}";
			string text10 = "{}";
			string text11 = "";
			text = ((!config.needCheck) ? "\"need_check\":false" : "\"need_check\":true");
			string text12 = "";
			text12 = ((!config.isAuditVersion) ? "\"isAuditVersion\":false" : "\"isAuditVersion\":true");
			text2 = ((!config.needFileRestore) ? "\"need_fileRestore\":false" : "\"need_fileRestore\":true");
			text3 = ((!config.removeOldWhenUpdate) ? "\"remove_old_when_update\":false" : "\"remove_old_when_update\":true");
			text4 = ((!config.enableIOSBGDownload) ? "\"enable_ios_bgdownload\":false" : "\"enable_ios_bgdownload\":true");
			text5 = ((!config.enableSNI) ? "\"enable_sni\":false" : "\"enable_sni\":true");
			text6 = ((!config.enableNewQtcVFSUpdatePackage) ? "\"enable_new_qtcvfs\":false" : "\"enable_new_qtcvfs\":true");
			text7 = ((!config.enableExtractTempFile) ? "\"extract_temp_file\":false" : "\"extract_temp_file\":true");
			if (config.funDic.Count != 0 && config.pufferType == PufferImpType.CustomizePuffer_QTCVFS)
			{
				foreach (KeyValuePair<string, IntPtr> item in config.funDic)
				{
					text11 = text11 + "\\\"" + item.Key + "\\\":" + item.Value.ToInt64();
					if (!item.Equals(config.funDic.Last()))
					{
						text11 += ",";
					}
				}
				text9 = "{" + text11 + "}";
			}
			if (config.versionType != PufferVersionType.PufferVersionType_NORMAL)
			{
				if (config.versionType == PufferVersionType.PufferVersionType_GRAY)
				{
					text8 = "\"isGrayVersion\":true";
				}
				else
				{
					text8 = ((config.versionType != PufferVersionType.PufferVersionType_SPECIAL) ? "\"isNormalVerison\":true" : "\"isSpecialVersion\":true");
				}
			}
			else
			{
				text8 = "\"isNormalVerison\":true";
			}
			if (config.downloadConfigDic.Count != 0)
			{
				text11 = "";
				foreach (KeyValuePair<string, uint> item2 in config.downloadConfigDic)
				{
					text11 = text11 + "\\\"" + item2.Key + "\\\":" + item2.Value;
					if (!item2.Equals(config.downloadConfigDic.Last()))
					{
						text11 += ",";
					}
				}
				text10 = "{" + text11 + "}";
			}
			string config2 = $"{{\n                      \"eifs_dir\":\"{config.eifsDir}\",\n                      \"res_dir\":\"{config.resDir}\",\n                      \"puffer_server\":\"{config.pufferServerUrl}\",\n                      \"puffer_group_mark_id\":\"{config.pufferGroupMarkId}\",\n                      \"max_down_speed\":{config.maxDownloadSpeed},\n                      \"max_down_task\":{config.maxDownTask},\n                      \"max_download_pertask\":{config.maxDownloadsPerTask},\n                      {text},\n                      \"user_id\":\"{config.userId}\",\n                      \"puffer_product_id\":{config.pufferProductId},\n                      \"puffer_game_id\":{config.pufferGameId},\n                      \"update_type\":{(int)config.pufferUpdateType},\n                      \"dolphin_product_id\":{config.dolphinProductId},\n                      \"dolphin_app_version\":\"{config.dolphinAppVersion}\",\n                      \"dolphin_res_version\":\"{config.dolphinResVersion}\",\n                      {text2},{text12},{text3},{text4},{text5},{text6},{text7},\n                      \"show_filelist\":{(int)config.showFileList},\n                      \"puffer_imp_type\":{(int)config.pufferType},\n                      {text8},\n                      \"func_dic\":\"{text9}\",\n                      \"puffer_connector_type\":{config.connectorType},\n                      \"dns_mode_type\":{config.dnsModeType},\n                      \"download_config_dic\":\"{text10}\",\n                      \"puffer_engine_type\":{(int)config.pufferDownloadEngineType},\n                      \"max_concurrent_streams\":{config.maxConcurrentStreams}   \n\n                      }}";
			return pufferPlugin.PufferPluginInit(this, config2);
		}

		public void UnInitResManager()
		{
			if (pufferPlugin != null)
			{
				pufferPlugin.PufferPluginUninit();
				IIPSMobilePuffer.DestroyIIPSMobilePufferMgr(pufferPlugin);
				pufferPlugin = null;
			}
		}

		public void Update()
		{
			if (pufferPlugin != null)
			{
				pufferPlugin.PufferPluginUpdate();
			}
		}

		public ulong GetFileId(string filePath)
		{
			if (pufferPlugin != null)
			{
				return pufferPlugin.PufferPluginGetFileId(filePath);
			}
			return ulong.MaxValue;
		}

		public bool IsFileReady(ulong fileId)
		{
			if (pufferPlugin != null)
			{
				return pufferPlugin.PufferPluginIsFileReady(fileId);
			}
			return false;
		}

		public ulong GetFileSizeCompressed(ulong fileId)
		{
			if (pufferPlugin != null)
			{
				return pufferPlugin.PufferPluginGetFileSizeCompressed(fileId);
			}
			return 0uL;
		}

		public ulong GetFileSizeDownloaded(ulong fileId)
		{
			if (pufferPlugin != null)
			{
				return pufferPlugin.PufferPluginGetFileSizeDownloaded(fileId);
			}
			return 0uL;
		}

		public ulong DownloadFile(ulong fileId, bool forceDownload, uint priority)
		{
			if (pufferPlugin != null)
			{
				return pufferPlugin.PufferPluginDownloadFile(fileId, forceDownload, priority);
			}
			return ulong.MaxValue;
		}

		public ulong StartRestoreFiles(uint priority)
		{
			if (pufferPlugin != null)
			{
				return pufferPlugin.PufferPluginStartRestoreFiles(priority);
			}
			return ulong.MaxValue;
		}

		public bool RemoveTask(ulong taskId)
		{
			if (pufferPlugin != null)
			{
				return pufferPlugin.PufferPluginRemoveTask(taskId);
			}
			return false;
		}

		public bool SetDLMaxSpeed(ulong maxSpeed)
		{
			if (pufferPlugin != null)
			{
				return pufferPlugin.PufferPluginSetImmDLMaxSpeed(maxSpeed);
			}
			return false;
		}

		public bool SetDLMaxTask(uint maxTask)
		{
			if (pufferPlugin != null)
			{
				return pufferPlugin.PufferPluginSetImmDLMaxTask(maxTask);
			}
			return false;
		}

		public bool SetDLPollingTime(uint pollingTime)
		{
			if (pufferPlugin != null)
			{
				return pufferPlugin.PufferPluginSetImmDLPollingTime(pollingTime);
			}
			return false;
		}

		public bool SetDLMaxDownloadsPerTask(uint maxDownloadsPerTask)
		{
			if (pufferPlugin != null)
			{
				return pufferPlugin.PufferPluginSetImmDLMaxDownloadsPerTask(maxDownloadsPerTask);
			}
			return false;
		}

		public bool SetDLGapSize(uint gapSize)
		{
			if (pufferPlugin != null)
			{
				return pufferPlugin.PufferPluginSetImmDLGapSize(gapSize);
			}
			return false;
		}

		public bool SetTaskPriority(ulong taskId, uint priority)
		{
			if (pufferPlugin != null)
			{
				return pufferPlugin.PufferPluginSetTaskPriority(taskId, priority);
			}
			return false;
		}

		public double GetCurrentSpeed()
		{
			if (pufferPlugin != null)
			{
				return pufferPlugin.PufferPluginGetCurrentSpeed();
			}
			return 0.0;
		}

		public bool GetBatchDirFileCount(string dir, bool blSubDir, ref uint nTotal)
		{
			if (pufferPlugin != null)
			{
				return pufferPlugin.PufferPluginGetBatchDirFileCount(dir, blSubDir, ref nTotal);
			}
			return false;
		}

		public ulong DownloadBatchDir(string dir, bool blSubDir, bool forceSync, uint priority)
		{
			if (pufferPlugin != null)
			{
				return pufferPlugin.PufferPluginDownloadBatchDir(dir, blSubDir, forceSync, priority);
			}
			return ulong.MaxValue;
		}

		public ulong DownloadBatchList(List<string> lst, bool forceSync, uint priority)
		{
			if (pufferPlugin != null)
			{
				if (lst != null && lst.Count > 0)
				{
					pufferPlugin.PufferPluginPrepare4DownloadBatchList();
					bool flag = false;
					for (int i = 0; i < lst.Count; i++)
					{
						string filePath = lst[i];
						ulong fileId = GetFileId(filePath);
						if (fileId != ulong.MaxValue)
						{
							flag = pufferPlugin.PufferPluginAddBatchListItem(fileId) | flag;
						}
					}
					if (flag)
					{
						return pufferPlugin.PufferPluginDownloadBatchList(forceSync, priority);
					}
					return ulong.MaxValue;
				}
				return ulong.MaxValue;
			}
			return ulong.MaxValue;
		}

		public bool PauseTask(ulong taskId)
		{
			if (pufferPlugin != null)
			{
				return pufferPlugin.PufferPluginPauseTask(taskId);
			}
			return false;
		}

		public bool ResumeTask(ulong taskId)
		{
			if (pufferPlugin != null)
			{
				return pufferPlugin.PufferPluginResumeTask(taskId);
			}
			return false;
		}

		public void SetIOSBGDownloadPufferSettings(bool bEnableCellularAccess, bool bEnableResumeData, uint nSessionTimeout, uint nRetry, uint nMinFileSize, uint nMaxTasks)
		{
			if (pufferPlugin != null)
			{
				pufferPlugin.PufferPluginSetIOSBGDownloadPufferSettings(bEnableCellularAccess, bEnableResumeData, nSessionTimeout, nRetry, nMinFileSize, nMaxTasks);
			}
		}

		public ulong GetBatchDirSizeCompressed(string dir, bool blSubDir)
		{
			if (pufferPlugin != null)
			{
				return pufferPlugin.PufferPluginGetBatchDirSizeCompressed(dir, blSubDir);
			}
			return 0uL;
		}

		public ulong GetBatchDirSizeDownloaded(string dir, bool blSubDir)
		{
			if (pufferPlugin != null)
			{
				return pufferPlugin.PufferPluginGetBatchDirSizeDownloaded(dir, blSubDir);
			}
			return 0uL;
		}

		public bool IsBatchDirReady(string dir, bool blSubDir, ref uint nTotal, ref uint nReady, ref uint nNotReady)
		{
			if (pufferPlugin != null)
			{
				return pufferPlugin.PufferPluginIsBatchDirReady(dir, blSubDir, ref nTotal, ref nReady, ref nNotReady);
			}
			return false;
		}

		public string GetFileMd5(ulong fileId)
		{
			if (pufferPlugin != null)
			{
				return pufferPlugin.PufferPluginGetFileMd5(fileId);
			}
			return "";
		}

		public bool RemoveFile(ulong fileId, PufferRemoveFileMode removeType)
		{
			if (pufferPlugin != null)
			{
				return pufferPlugin.PufferPluginRemoveFile(fileId, (uint)removeType);
			}
			return false;
		}

		public bool SetFileStatus(ulong fileId, uint status, string md5)
		{
			if (pufferPlugin != null)
			{
				return pufferPlugin.PufferPluginSetFileStatus(fileId, status, md5);
			}
			return false;
		}

		public void DynamicAdjustPufferSystemParameter(SystemParameterKey key, string value)
		{
			if (pufferPlugin != null)
			{
				pufferPlugin.PufferPluginDynamicAdjustSystemParameter((int)key, value);
			}
		}

		public void OnPufferInitReturn(bool isSuccess, uint errorCode)
		{
			if (pufferCB != null)
			{
				pufferCB.OnInitReturn(isSuccess, errorCode);
			}
		}

		public void OnPufferInitProgress(uint stage, ulong nowSize, ulong totalSize)
		{
			if (pufferCB != null)
			{
				pufferCB.OnInitProgress((PufferInitStage)stage, nowSize, totalSize);
			}
		}

		public void OnPufferDownloadReturn(ulong taskId, ulong fileid, bool isSuccess, uint errorCode)
		{
			if (pufferCB != null)
			{
				pufferCB.OnDownloadReturn(taskId, fileid, isSuccess, errorCode);
			}
		}

		public void OnPufferDownloadProgress(ulong taskId, ulong nowSize, ulong totalSize)
		{
			if (pufferCB != null)
			{
				pufferCB.OnDownloadProgress(taskId, nowSize, totalSize);
			}
		}

		public void OnPufferRestoreReturn(bool isSuccess, uint errorCode)
		{
			if (pufferCB != null)
			{
				pufferCB.OnRestoreReturn(isSuccess, errorCode);
			}
		}

		public void OnPufferRestoreProgress(uint stage, ulong nowSize, ulong totalSize)
		{
			if (pufferCB != null)
			{
				pufferCB.OnRestoreProgress((PufferRestoreStage)stage, nowSize, totalSize);
			}
		}

		public void OnPufferDownloadBatchReturn(ulong batchTaskId, ulong fileid, bool isSuccess, uint errorCode, uint batchType, string strRet)
		{
			if (pufferCB != null)
			{
				pufferCB.OnDownloadBatchReturn(batchTaskId, fileid, isSuccess, errorCode, (PufferBatchDownloadType)batchType, strRet);
			}
		}

		public void OnPufferDownloadBatchProgress(ulong batchTaskId, ulong nowSize, ulong totalSize)
		{
			if (pufferCB != null)
			{
				pufferCB.OnDownloadBatchProgress(batchTaskId, nowSize, totalSize);
			}
		}

		public void OnPufferDownloadIOSBackgroundDone()
		{
		}

		public void OnPufferFileListItem(string strFileName, uint fileStatus)
		{
			if (pufferCB != null)
			{
				pufferCB.OnPufferFileListItem(strFileName, (PufferFileListStatus)fileStatus);
			}
		}

		public void OnPufferExtractProgress(ulong taskId, ulong nowSize, ulong totalSize)
		{
			if (pufferCB != null)
			{
				pufferCB.OnExtractProgress(taskId, nowSize, totalSize);
			}
		}

		public void OnPufferVersionInfo(IIPSPufferPluginCallBack.VERSIONINFO versionInfo, string strCustom, string strDesc)
		{
			if (pufferCB != null)
			{
				PufferVersionInfo versinInfo = default;
				versinInfo.versionStr = $"{versionInfo.MajorVersion_Number}.{versionInfo.MinorVersion_Number}.{versionInfo.Revision_Number}.{versionInfo.DataVersion}";
				versinInfo.customStr = strCustom;
				versinInfo.description = strDesc;
				pufferCB.OnVersionInfo(versinInfo);
			}
		}
	}
}
