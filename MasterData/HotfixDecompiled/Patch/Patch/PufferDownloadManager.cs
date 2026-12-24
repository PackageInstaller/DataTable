namespace Patch
{
	public class PufferDownloadManager : MonoBehaviour, IPufferCallBack
	{
		private static PufferDownloadManager _instance;

		private const uint PufferCreateTaskFailedCode = 271581188u;

		private IPufferMgrInterface _pufferMgr;

		private PufferDownloadManagerConfig _config;

		private bool _isInitialized;

		private bool _isInitializing;

		private readonly Dictionary<ulong, PufferDownloadItem> _items = new Dictionary<ulong, PufferDownloadItem>();

		private readonly List<PufferDownloadItem> _pendingQueue = new List<PufferDownloadItem>();

		private readonly List<PufferDownloadItem> _downloadingList = new List<PufferDownloadItem>();

		private readonly Dictionary<ulong, PufferDownloadItem> _taskIdMap = new Dictionary<ulong, PufferDownloadItem>();

		private readonly HashSet<ulong> _batchTaskIds = new HashSet<ulong>();

		public static PufferDownloadManager Instance
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(35))
				{
					return WrappersManagerImpl.GetPatch(35).__Gen_Wrap_13();
				}
				if (_instance == null)
				{
					GameObject gameObject = new GameObject("[PufferDownloadManager]");
					_instance = gameObject.AddComponent<PufferDownloadManager>();
					UnityEngine.Object.DontDestroyOnLoad(gameObject);
				}
				return _instance;
			}
		}

		public static bool HasInstance
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(712))
				{
					return WrappersManagerImpl.GetPatch(712).__Gen_Wrap_34();
				}
				return _instance != null;
			}
		}

		public bool IsInitialized
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(36))
				{
					return WrappersManagerImpl.GetPatch(36).__Gen_Wrap_14(this);
				}
				return _isInitialized;
			}
		}

		public bool IsInitializing
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(713))
				{
					return WrappersManagerImpl.GetPatch(713).__Gen_Wrap_14(this);
				}
				return _isInitializing;
			}
		}

		public IPufferMgrInterface PufferMgr
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(714))
				{
					return WrappersManagerImpl.GetPatch(714).__Gen_Wrap_144(this);
				}
				return _pufferMgr;
			}
		}

		public int TotalItems
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(715))
				{
					return WrappersManagerImpl.GetPatch(715).__Gen_Wrap_1(this);
				}
				return _items.Count;
			}
		}

		public int PendingCount
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(716))
				{
					return WrappersManagerImpl.GetPatch(716).__Gen_Wrap_1(this);
				}
				return _pendingQueue.Count;
			}
		}

		public int DownloadingCount
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(717))
				{
					return WrappersManagerImpl.GetPatch(717).__Gen_Wrap_1(this);
				}
				return _downloadingList.Count;
			}
		}

		public event Action<bool, uint> OnInitialized;

		public event Action<PufferInitStage, ulong, ulong> OnInitProgressEvent;

		public event Action<PufferVersionInfo> OnVersionInfoEvent;

		public event Action<PufferDownloadItem> OnItemStateChanged;

		public event Action<PufferDownloadItem> OnItemProgressChanged;

		public event System.Action OnAllCompleted;

		public event Action<ulong, string> OnBatchReturn;

		public event Action<ulong, ulong, ulong> OnBatchProgress;

		public event Action<string, PufferFileListStatus> OnPufferFileItem;

		public event Action<PufferRestoreStage, ulong, ulong> OnRestoreProgressEvent;

		public event Action<bool, uint> OnRestoreReturnEvent;

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(718))
			{
				WrappersManagerImpl.GetPatch(718).__Gen_Wrap_4(this);
				return;
			}
			if (_instance != null && _instance != this)
			{
				UnityEngine.Object.Destroy(gameObject);
				return;
			}
			_instance = this;
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}

		private void Update()
		{
			if (WrappersManagerImpl.IsPatched(719))
			{
				WrappersManagerImpl.GetPatch(719).__Gen_Wrap_4(this);
				return;
			}
			if (_pufferMgr != null)
			{
				_pufferMgr.Update();
			}
			if (_isInitialized)
			{
				ProcessPendingQueue();
			}
		}

		private void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(727))
			{
				WrappersManagerImpl.GetPatch(727).__Gen_Wrap_4(this);
			}
			else if (_instance == this)
			{
				Shutdown();
				_instance = null;
			}
		}

		public bool Initialize(PufferDownloadManagerConfig config)
		{
			if (WrappersManagerImpl.IsPatched(586))
			{
				return WrappersManagerImpl.GetPatch(586).__Gen_Wrap_5(this, config);
			}
			if (_isInitialized)
			{
				PatchLog.Warning("[PufferDownloadManager] 已初始化，跳过");
				return true;
			}
			if (_isInitializing)
			{
				PatchLog.Warning("[PufferDownloadManager] 正在初始化中");
				return false;
			}
			if (config == null)
			{
				PatchLog.Error("[PufferDownloadManager] config 不能为空");
				return false;
			}
			_config = config;
			_isInitializing = true;
			try
			{
				PufferFactory.GetInstance().CreatePufferMgr();
				_pufferMgr = PufferFactory.GetInstance().GetPufferMgr();
				if (_pufferMgr == null)
				{
					PatchLog.Error("[PufferDownloadManager] 获取 PufferMgr 失败");
					_isInitializing = false;
					return false;
				}
				PufferConfig pufferConfig = new PufferConfig();
				pufferConfig.resDir = PatchPathLayout.DataRootPath + "/" + config.ResDir;
				pufferConfig.eifsDir = PatchPathLayout.DataRootPath + "/" + config.EifsDir;
				pufferConfig.pufferServerUrl = config.PufferServerUrl;
				pufferConfig.pufferProductId = config.PufferProductId;
				pufferConfig.pufferGameId = config.PufferGameId;
				pufferConfig.maxDownloadSpeed = ((config.MaxDownloadSpeed != 0) ? config.MaxDownloadSpeed : 104857600u);
				pufferConfig.maxDownTask = config.MaxDownTask;
				pufferConfig.maxDownloadsPerTask = config.MaxDownloadsPerTask;
				pufferConfig.needCheck = config.NeedCheck;
				pufferConfig.needFileRestore = config.NeedFileRestore;
				pufferConfig.removeOldWhenUpdate = config.RemoveOldWhenUpdate;
				pufferConfig.versionType = config.VersionType;
				pufferConfig.pufferUpdateType = config.PufferUpdateType;
				pufferConfig.dolphinProductId = config.DolphinProductId;
				pufferConfig.dolphinAppVersion = config.DolphinAppVersion ?? "";
				pufferConfig.dolphinResVersion = config.DolphinResVersion ?? "";
				pufferConfig.enableIOSBGDownload = config.EnableIOSBGDownload;
				pufferConfig.showFileList = config.ShowFileList;
				pufferConfig.connectorType = config.ConnectorType;
				try
				{
					if (!Directory.Exists(pufferConfig.resDir))
					{
						Directory.CreateDirectory(pufferConfig.resDir);
					}
					if (!Directory.Exists(pufferConfig.eifsDir))
					{
						Directory.CreateDirectory(pufferConfig.eifsDir);
					}
				}
				catch (Exception ex)
				{
					PatchLog.Error("[PufferDownloadManager] 创建目录失败: " + ex.Message);
				}
				BackupEifsBeforeInit();
				bool flag = _pufferMgr.InitResManager(pufferConfig, this);
				PatchLog.Info($"[PufferDownloadManager] InitResManager 调用返回={flag}, resDir={pufferConfig.resDir}, server={pufferConfig.pufferServerUrl}, productId={pufferConfig.pufferProductId}, gameId={pufferConfig.pufferGameId}, versionType={pufferConfig.versionType}, updateType={pufferConfig.pufferUpdateType}, connectorType={pufferConfig.connectorType}, dolphin(pid={pufferConfig.dolphinProductId}, app={pufferConfig.dolphinAppVersion}, res={pufferConfig.dolphinResVersion})");
				if (!flag)
				{
					_isInitializing = false;
					return false;
				}
				return true;
			}
			catch (Exception ex2)
			{
				PatchLog.Error("[PufferDownloadManager] Initialize 异常: " + ex2);
				_isInitializing = false;
				return false;
			}
		}

		private string GetEifsFilePath()
		{
			if (WrappersManagerImpl.IsPatched(588))
			{
				return WrappersManagerImpl.GetPatch(588).__Gen_Wrap_8(this);
			}
			if (_config == null)
			{
				return null;
			}
			return PatchPathLayout.DataRootPath + "/" + _config.EifsDir + "puffer_res.eifs";
		}

		private void BackupEifsBeforeInit()
		{
			if (WrappersManagerImpl.IsPatched(587))
			{
				WrappersManagerImpl.GetPatch(587).__Gen_Wrap_4(this);
				return;
			}
			try
			{
				string eifsFilePath = GetEifsFilePath();
				if (!string.IsNullOrEmpty(eifsFilePath) && File.Exists(eifsFilePath))
				{
					string text = eifsFilePath + ".bak";
					if (File.Exists(text))
					{
						File.Delete(text);
					}
					File.Copy(eifsFilePath, text);
					PatchLog.Info("[PufferDownloadManager] 备份 eifs 清单 -> " + text);
				}
			}
			catch (Exception ex)
			{
				PatchLog.Warning("[PufferDownloadManager] 备份 eifs 清单失败: " + ex.Message);
			}
		}

		private void DeleteEifsBackupOnSuccess()
		{
			if (WrappersManagerImpl.IsPatched(729))
			{
				WrappersManagerImpl.GetPatch(729).__Gen_Wrap_4(this);
				return;
			}
			try
			{
				string eifsFilePath = GetEifsFilePath();
				if (!string.IsNullOrEmpty(eifsFilePath))
				{
					string path = eifsFilePath + ".bak";
					if (File.Exists(path))
					{
						File.Delete(path);
					}
				}
			}
			catch (Exception ex)
			{
				PatchLog.Warning("[PufferDownloadManager] 删除 eifs 备份失败: " + ex.Message);
			}
		}

		private void RestoreEifsBackupOnFailure()
		{
			if (WrappersManagerImpl.IsPatched(730))
			{
				WrappersManagerImpl.GetPatch(730).__Gen_Wrap_4(this);
				return;
			}
			try
			{
				string eifsFilePath = GetEifsFilePath();
				if (string.IsNullOrEmpty(eifsFilePath))
				{
					return;
				}
				string text = eifsFilePath + ".bak";
				if (File.Exists(text))
				{
					if (File.Exists(eifsFilePath))
					{
						File.Delete(eifsFilePath);
					}
					File.Move(text, eifsFilePath);
					PatchLog.Info("[PufferDownloadManager] 初始化失败，已还原 eifs 清单备份");
				}
			}
			catch (Exception ex)
			{
				PatchLog.Warning("[PufferDownloadManager] 还原 eifs 备份失败: " + ex.Message);
			}
		}

		public void Shutdown()
		{
			if (WrappersManagerImpl.IsPatched(728))
			{
				WrappersManagerImpl.GetPatch(728).__Gen_Wrap_4(this);
				return;
			}
			if (_pufferMgr != null)
			{
				CancelAll();
				_pufferMgr.UnInitResManager();
				_pufferMgr = null;
			}
			PufferFactory.GetInstance().ReleasePufferMgr();
			_items.Clear();
			_pendingQueue.Clear();
			_downloadingList.Clear();
			_taskIdMap.Clear();
			_batchTaskIds.Clear();
			_isInitialized = false;
			_isInitializing = false;
			PatchLog.Info("[PufferDownloadManager] Shutdown");
		}

		public PufferDownloadItem AddToDownloadList(string gamePath, string category = "general", int priority = 50, string tag = null)
		{
			if (WrappersManagerImpl.IsPatched(39))
			{
				return WrappersManagerImpl.GetPatch(39).__Gen_Wrap_15(this, gamePath, category, priority, tag);
			}
			if (!CheckInitialized())
			{
				return null;
			}
			if (string.IsNullOrEmpty(gamePath))
			{
				PatchLog.Error("[PufferDownloadManager] gamePath 不能为空");
				return null;
			}
			ulong fileId = _pufferMgr.GetFileId(gamePath);
			if (fileId == ulong.MaxValue)
			{
				PatchLog.Warning("[PufferDownloadManager] 文件不存在于 EIFS: " + gamePath);
				return null;
			}
			if (_items.TryGetValue(fileId, out var value))
			{
				if (value.State == DownloadItemState.Failed || value.State == DownloadItemState.Cancelled)
				{
					value.State = DownloadItemState.Pending;
					value.RetryCount = 0;
					value.ErrorCode = 0u;
					value.ErrorMsg = null;
					value.NextRetryTime = default;
					if (!_pendingQueue.Contains(value))
					{
						_pendingQueue.Add(value);
					}
					OnItemStateChanged?.Invoke(value);
				}
				return value;
			}
			value = new PufferDownloadItem
			{
				PufferFileId = fileId,
				GamePath = gamePath,
				Category = category,
				Priority = priority,
				Tag = tag,
				FileSize = _pufferMgr.GetFileSizeCompressed(fileId),
				Md5 = _pufferMgr.GetFileMd5(fileId),
				DownloadedSize = _pufferMgr.GetFileSizeDownloaded(fileId),
				CreateTime = DateTime.Now
			};
			if (_pufferMgr.IsFileReady(fileId))
			{
				value.State = DownloadItemState.Completed;
				value.Progress = 1f;
				value.DownloadedSize = value.FileSize;
				value.EndTime = DateTime.Now;
			}
			else
			{
				value.State = DownloadItemState.Pending;
				_pendingQueue.Add(value);
			}
			_items[fileId] = value;
			PatchLog.Info($"[PufferDownloadManager] 添加下载项: {value}");
			OnItemStateChanged?.Invoke(value);
			return value;
		}

		public List<PufferDownloadItem> AddBatchToDownloadList(List<string> gamePaths, string category = "general", int priority = 50, string tag = null)
		{
			if (WrappersManagerImpl.IsPatched(38))
			{
				return WrappersManagerImpl.GetPatch(38).__Gen_Wrap_16(this, gamePaths, category, priority, tag);
			}
			List<PufferDownloadItem> list = new List<PufferDownloadItem>();
			if (gamePaths == null)
			{
				return list;
			}
			foreach (string gamePath in gamePaths)
			{
				PufferDownloadItem pufferDownloadItem = AddToDownloadList(gamePath, category, priority, tag);
				if (pufferDownloadItem != null)
				{
					list.Add(pufferDownloadItem);
				}
			}
			return list;
		}

		public bool RemoveFromDownloadList(string gamePath)
		{
			if (WrappersManagerImpl.IsPatched(731))
			{
				return WrappersManagerImpl.GetPatch(731).__Gen_Wrap_5(this, gamePath);
			}
			if (!CheckInitialized())
			{
				return false;
			}
			ulong fileId = _pufferMgr.GetFileId(gamePath);
			return RemoveByFileId(fileId);
		}

		public bool RemoveByFileId(ulong fileId)
		{
			if (WrappersManagerImpl.IsPatched(732))
			{
				return WrappersManagerImpl.GetPatch(732).__Gen_Wrap_148(this, fileId);
			}
			if (!_items.TryGetValue(fileId, out var value))
			{
				return false;
			}
			if (value.State == DownloadItemState.Downloading && value.PufferTaskId != ulong.MaxValue)
			{
				_pufferMgr.RemoveTask(value.PufferTaskId);
				_taskIdMap.Remove(value.PufferTaskId);
			}
			value.State = DownloadItemState.Cancelled;
			value.EndTime = DateTime.Now;
			_pendingQueue.Remove(value);
			_downloadingList.Remove(value);
			_items.Remove(fileId);
			OnItemStateChanged?.Invoke(value);
			PatchLog.Info("[PufferDownloadManager] 移除下载项: " + value.GamePath);
			ProcessPendingQueue();
			CheckAllCompleted();
			return true;
		}

		public bool PauseItem(string gamePath)
		{
			if (WrappersManagerImpl.IsPatched(734))
			{
				return WrappersManagerImpl.GetPatch(734).__Gen_Wrap_5(this, gamePath);
			}
			PufferDownloadItem item = GetItem(gamePath);
			if (item == null)
			{
				return false;
			}
			if (item.State != DownloadItemState.Downloading)
			{
				return false;
			}
			if (item.PufferTaskId == ulong.MaxValue)
			{
				return false;
			}
			bool flag = _pufferMgr.PauseTask(item.PufferTaskId);
			if (flag)
			{
				item.State = DownloadItemState.Paused;
				_downloadingList.Remove(item);
				OnItemStateChanged?.Invoke(item);
				ProcessPendingQueue();
			}
			return flag;
		}

		public bool ResumeItem(string gamePath)
		{
			if (WrappersManagerImpl.IsPatched(736))
			{
				return WrappersManagerImpl.GetPatch(736).__Gen_Wrap_5(this, gamePath);
			}
			PufferDownloadItem item = GetItem(gamePath);
			if (item == null)
			{
				return false;
			}
			if (item.State != DownloadItemState.Paused)
			{
				return false;
			}
			if (item.PufferTaskId != ulong.MaxValue && _downloadingList.Count < _config.MaxDownTask)
			{
				bool flag = _pufferMgr.ResumeTask(item.PufferTaskId);
				if (flag)
				{
					item.State = DownloadItemState.Downloading;
					if (!_downloadingList.Contains(item))
					{
						_downloadingList.Add(item);
					}
					Action<PufferDownloadItem> action = OnItemStateChanged;
					if (action == null)
					{
						return flag;
					}
					action(item);
				}
				return flag;
			}
			if (item.PufferTaskId != ulong.MaxValue)
			{
				_pufferMgr.RemoveTask(item.PufferTaskId);
				_taskIdMap.Remove(item.PufferTaskId);
				item.PufferTaskId = ulong.MaxValue;
			}
			item.State = DownloadItemState.Pending;
			item.NextRetryTime = default;
			if (!_pendingQueue.Contains(item))
			{
				_pendingQueue.Add(item);
			}
			OnItemStateChanged?.Invoke(item);
			ProcessPendingQueue();
			return true;
		}

		public void CancelAll()
		{
			if (WrappersManagerImpl.IsPatched(572))
			{
				WrappersManagerImpl.GetPatch(572).__Gen_Wrap_4(this);
				return;
			}
			foreach (PufferDownloadItem item in new List<PufferDownloadItem>(_downloadingList))
			{
				if (item.PufferTaskId != ulong.MaxValue)
				{
					_pufferMgr.RemoveTask(item.PufferTaskId);
					_taskIdMap.Remove(item.PufferTaskId);
				}
				item.State = DownloadItemState.Cancelled;
				item.EndTime = DateTime.Now;
				OnItemStateChanged?.Invoke(item);
			}
			foreach (PufferDownloadItem item2 in _pendingQueue)
			{
				item2.State = DownloadItemState.Cancelled;
				item2.EndTime = DateTime.Now;
				OnItemStateChanged?.Invoke(item2);
			}
			_pendingQueue.Clear();
			_downloadingList.Clear();
			PatchLog.Info("[PufferDownloadManager] CancelAll");
		}

		public void ClearDownloadList()
		{
			if (WrappersManagerImpl.IsPatched(737))
			{
				WrappersManagerImpl.GetPatch(737).__Gen_Wrap_4(this);
				return;
			}
			CancelAll();
			_items.Clear();
		}

		public ulong DownloadBatchDir(string dir, bool includeSubDir = true, bool forceSync = false, uint priority = 50u)
		{
			if (WrappersManagerImpl.IsPatched(738))
			{
				return WrappersManagerImpl.GetPatch(738).__Gen_Wrap_150(this, dir, includeSubDir, forceSync, priority);
			}
			if (!CheckInitialized())
			{
				return ulong.MaxValue;
			}
			ulong num = _pufferMgr.DownloadBatchDir(dir, includeSubDir, forceSync, priority);
			if (num != ulong.MaxValue)
			{
				_batchTaskIds.Add(num);
				PatchLog.Info($"[PufferDownloadManager] DownloadBatchDir: dir={dir}, includeSubDir={includeSubDir}, batchTaskId={num}");
			}
			return num;
		}

		public ulong DownloadBatchList(List<string> gamePaths, bool forceSync = false, uint priority = 50u)
		{
			if (WrappersManagerImpl.IsPatched(739))
			{
				return WrappersManagerImpl.GetPatch(739).__Gen_Wrap_151(this, gamePaths, forceSync, priority);
			}
			if (!CheckInitialized())
			{
				return ulong.MaxValue;
			}
			if (gamePaths == null || gamePaths.Count == 0)
			{
				return ulong.MaxValue;
			}
			ulong num = _pufferMgr.DownloadBatchList(gamePaths, forceSync, priority);
			if (num != ulong.MaxValue)
			{
				_batchTaskIds.Add(num);
				PatchLog.Info($"[PufferDownloadManager] DownloadBatchList: count={gamePaths.Count}, batchTaskId={num}");
			}
			return num;
		}

		public ulong StartRestoreFiles(uint priority = 50u)
		{
			if (WrappersManagerImpl.IsPatched(740))
			{
				return WrappersManagerImpl.GetPatch(740).__Gen_Wrap_152(this, priority);
			}
			if (!CheckInitialized())
			{
				return ulong.MaxValue;
			}
			ulong result = _pufferMgr.StartRestoreFiles(priority);
			PatchLog.Info("[PufferDownloadManager] StartRestoreFiles taskId=" + result);
			return result;
		}

		public void RefreshAllItemStatus()
		{
			if (WrappersManagerImpl.IsPatched(741))
			{
				WrappersManagerImpl.GetPatch(741).__Gen_Wrap_4(this);
			}
			else
			{
				if (!CheckInitialized())
				{
					return;
				}
				int num = 0;
				foreach (KeyValuePair<ulong, PufferDownloadItem> item in _items)
				{
					PufferDownloadItem value = item.Value;
					if (value.State == DownloadItemState.Downloading)
					{
						continue;
					}
					bool flag = _pufferMgr.IsFileReady(value.PufferFileId);
					if (flag && value.State != DownloadItemState.Completed)
					{
						value.State = DownloadItemState.Completed;
						value.Progress = 1f;
						value.DownloadedSize = value.FileSize;
						value.EndTime = DateTime.Now;
						OnItemStateChanged?.Invoke(value);
						num++;
					}
					else if (!flag && value.State == DownloadItemState.Completed)
					{
						value.State = DownloadItemState.Pending;
						value.Progress = 0f;
						value.DownloadedSize = 0uL;
						if (!_pendingQueue.Contains(value))
						{
							_pendingQueue.Add(value);
						}
						OnItemStateChanged?.Invoke(value);
						num++;
					}
				}
				PatchLog.Info("[PufferDownloadManager] RefreshAllItemStatus, changed=" + num);
			}
		}

		public bool SetMaxDownloadSpeed(ulong bytesPerSecond)
		{
			if (WrappersManagerImpl.IsPatched(742))
			{
				return WrappersManagerImpl.GetPatch(742).__Gen_Wrap_148(this, bytesPerSecond);
			}
			if (!CheckInitialized())
			{
				return false;
			}
			return _pufferMgr.SetDLMaxSpeed(bytesPerSecond);
		}

		public bool SetMaxDownTask(uint maxTask)
		{
			if (WrappersManagerImpl.IsPatched(743))
			{
				return WrappersManagerImpl.GetPatch(743).__Gen_Wrap_153(this, maxTask);
			}
			if (!CheckInitialized())
			{
				return false;
			}
			return _pufferMgr.SetDLMaxTask(maxTask);
		}

		public bool SetMaxDownloadsPerTask(uint value)
		{
			if (WrappersManagerImpl.IsPatched(744))
			{
				return WrappersManagerImpl.GetPatch(744).__Gen_Wrap_153(this, value);
			}
			if (!CheckInitialized())
			{
				return false;
			}
			return _pufferMgr.SetDLMaxDownloadsPerTask(value);
		}

		public double GetCurrentSpeed()
		{
			if (WrappersManagerImpl.IsPatched(550))
			{
				return WrappersManagerImpl.GetPatch(550).__Gen_Wrap_120(this);
			}
			if (!CheckInitialized())
			{
				return 0.0;
			}
			return _pufferMgr.GetCurrentSpeed();
		}

		public bool SetTaskPriority(string gamePath, uint priority)
		{
			if (WrappersManagerImpl.IsPatched(745))
			{
				return WrappersManagerImpl.GetPatch(745).__Gen_Wrap_154(this, gamePath, priority);
			}
			PufferDownloadItem item = GetItem(gamePath);
			if (item == null || item.PufferTaskId == ulong.MaxValue)
			{
				return false;
			}
			bool flag = _pufferMgr.SetTaskPriority(item.PufferTaskId, priority);
			if (flag)
			{
				item.Priority = (int)priority;
			}
			return flag;
		}

		public PufferDownloadItem GetItem(string gamePath)
		{
			if (WrappersManagerImpl.IsPatched(735))
			{
				return WrappersManagerImpl.GetPatch(735).__Gen_Wrap_149(this, gamePath);
			}
			if (!CheckInitialized())
			{
				return null;
			}
			ulong fileId = _pufferMgr.GetFileId(gamePath);
			if (fileId == ulong.MaxValue)
			{
				return null;
			}
			_items.TryGetValue(fileId, out var value);
			return value;
		}

		public PufferDownloadItem GetItemByFileId(ulong fileId)
		{
			if (WrappersManagerImpl.IsPatched(746))
			{
				return WrappersManagerImpl.GetPatch(746).__Gen_Wrap_155(this, fileId);
			}
			_items.TryGetValue(fileId, out var value);
			return value;
		}

		public List<PufferDownloadItem> GetAllItems()
		{
			if (WrappersManagerImpl.IsPatched(556))
			{
				return WrappersManagerImpl.GetPatch(556).__Gen_Wrap_122(this);
			}
			return new List<PufferDownloadItem>(_items.Values);
		}

		public List<PufferDownloadItem> GetItemsByCategory(string category)
		{
			if (WrappersManagerImpl.IsPatched(747))
			{
				return WrappersManagerImpl.GetPatch(747).__Gen_Wrap_156(this, category);
			}
			List<PufferDownloadItem> list = new List<PufferDownloadItem>();
			foreach (KeyValuePair<ulong, PufferDownloadItem> item in _items)
			{
				if (item.Value.Category == category)
				{
					list.Add(item.Value);
				}
			}
			return list;
		}

		public List<PufferDownloadItem> GetItemsByTag(string tag)
		{
			if (WrappersManagerImpl.IsPatched(748))
			{
				return WrappersManagerImpl.GetPatch(748).__Gen_Wrap_156(this, tag);
			}
			List<PufferDownloadItem> list = new List<PufferDownloadItem>();
			foreach (KeyValuePair<ulong, PufferDownloadItem> item in _items)
			{
				if (item.Value.Tag == tag)
				{
					list.Add(item.Value);
				}
			}
			return list;
		}

		public DownloadStatistics GetStatistics()
		{
			if (WrappersManagerImpl.IsPatched(42))
			{
				return WrappersManagerImpl.GetPatch(42).__Gen_Wrap_18(this);
			}
			DownloadStatistics result = new DownloadStatistics
			{
				Total = _items.Count
			};
			foreach (KeyValuePair<ulong, PufferDownloadItem> item in _items)
			{
				PufferDownloadItem value = item.Value;
				result.TotalSize += value.FileSize;
				result.DownloadedSize += value.DownloadedSize;
				switch (value.State)
				{
				case DownloadItemState.Pending:
					result.Pending++;
					break;
				case DownloadItemState.Downloading:
					result.Downloading++;
					break;
				case DownloadItemState.Paused:
					result.Paused++;
					break;
				case DownloadItemState.Completed:
					result.Completed++;
					break;
				case DownloadItemState.Failed:
					result.Failed++;
					break;
				case DownloadItemState.Cancelled:
					result.Cancelled++;
					break;
				}
			}
			return result;
		}

		public bool IsFileReadyInPuffer(string gamePath)
		{
			if (WrappersManagerImpl.IsPatched(749))
			{
				return WrappersManagerImpl.GetPatch(749).__Gen_Wrap_5(this, gamePath);
			}
			if (!CheckInitialized())
			{
				return false;
			}
			ulong fileId = _pufferMgr.GetFileId(gamePath);
			if (fileId == ulong.MaxValue)
			{
				return false;
			}
			return _pufferMgr.IsFileReady(fileId);
		}

		public bool IsDirReadyInPuffer(string dir, bool includeSubDir, out uint total, out uint ready, out uint notReady)
		{
			if (WrappersManagerImpl.IsPatched(750))
			{
				return WrappersManagerImpl.GetPatch(750).__Gen_Wrap_157(this, dir, includeSubDir, out total, out ready, out notReady);
			}
			total = 0u;
			ready = 0u;
			notReady = 0u;
			if (!CheckInitialized())
			{
				return false;
			}
			return _pufferMgr.IsBatchDirReady(dir, includeSubDir, ref total, ref ready, ref notReady);
		}

		private void ProcessPendingQueue()
		{
			if (WrappersManagerImpl.IsPatched(720))
			{
				WrappersManagerImpl.GetPatch(720).__Gen_Wrap_4(this);
			}
			else
			{
				if (_pendingQueue.Count == 0 || _downloadingList.Count >= _config.MaxDownTask)
				{
					return;
				}
				_pendingQueue.Sort((PufferDownloadItem a, PufferDownloadItem b) => a.Priority.CompareTo(b.Priority));
				DateTime now = DateTime.Now;
				int num = 0;
				while (num < _pendingQueue.Count && _downloadingList.Count < _config.MaxDownTask)
				{
					PufferDownloadItem pufferDownloadItem = _pendingQueue[num];
					if (pufferDownloadItem.NextRetryTime > now)
					{
						num++;
						continue;
					}
					_pendingQueue.RemoveAt(num);
					StartDownload(pufferDownloadItem);
				}
			}
		}

		private void StartDownload(PufferDownloadItem item)
		{
			if (WrappersManagerImpl.IsPatched(724))
			{
				WrappersManagerImpl.GetPatch(724).__Gen_Wrap_3(this, item);
			}
			else if (item != null)
			{
				item.StartTime = DateTime.Now;
				ulong num = _pufferMgr.DownloadFile(item.PufferFileId, forceDownload: false, (uint)item.Priority);
				if (num == ulong.MaxValue)
				{
					PatchLog.Error("[PufferDownloadManager] DownloadFile 返回无效 TaskId: " + item.GamePath);
					HandleItemFailed(item, 271581188u, "DownloadFile 返回无效 TaskId");
					return;
				}
				item.PufferTaskId = num;
				item.State = DownloadItemState.Downloading;
				_downloadingList.Add(item);
				_taskIdMap[num] = item;
				OnItemStateChanged?.Invoke(item);
				PatchLog.Info($"[PufferDownloadManager] 开始下载: {item.GamePath}, taskId={num}");
			}
		}

		private void HandleItemFailed(PufferDownloadItem item, uint errorCode, string errorMsg)
		{
			if (WrappersManagerImpl.IsPatched(725))
			{
				WrappersManagerImpl.GetPatch(725).__Gen_Wrap_147(this, item, errorCode, errorMsg);
				return;
			}
			item.ErrorCode = errorCode;
			item.ErrorMsg = errorMsg ?? GetErrorMessage(errorCode);
			item.EndTime = DateTime.Now;
			if (item.RetryCount < _config.MaxRetryCount)
			{
				item.RetryCount++;
				double num = Math.Min(item.RetryCount, 5);
				item.NextRetryTime = DateTime.Now.AddSeconds(num);
				item.State = DownloadItemState.Pending;
				if (!_pendingQueue.Contains(item))
				{
					_pendingQueue.Add(item);
				}
				OnItemStateChanged?.Invoke(item);
				PatchLog.Info($"[PufferDownloadManager] 重试({item.RetryCount}/{_config.MaxRetryCount}) 延迟{num}s: {item.GamePath} err={errorCode}");
			}
			else
			{
				item.State = DownloadItemState.Failed;
				OnItemStateChanged?.Invoke(item);
				PatchLog.Error($"[PufferDownloadManager] 达到最大重试次数，标记失败: {item.GamePath} err={errorCode}");
			}
		}

		private void CheckAllCompleted()
		{
			if (WrappersManagerImpl.IsPatched(733))
			{
				WrappersManagerImpl.GetPatch(733).__Gen_Wrap_4(this);
			}
			else
			{
				if (_items.Count == 0 || _pendingQueue.Count > 0 || _downloadingList.Count > 0)
				{
					return;
				}
				bool flag = true;
				foreach (KeyValuePair<ulong, PufferDownloadItem> item in _items)
				{
					if (!item.Value.IsTerminated)
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					PatchLog.Info("[PufferDownloadManager] 所有下载已结束");
					OnAllCompleted?.Invoke();
				}
			}
		}

		private bool CheckInitialized()
		{
			if (WrappersManagerImpl.IsPatched(40))
			{
				return WrappersManagerImpl.GetPatch(40).__Gen_Wrap_14(this);
			}
			if (!_isInitialized)
			{
				PatchLog.Error("[PufferDownloadManager] 未初始化");
				return false;
			}
			return true;
		}

		void IPufferCallBack.OnInitReturn(bool isSuccess, uint errorCode)
		{
			if (WrappersManagerImpl.IsPatched(751))
			{
				WrappersManagerImpl.GetPatch(751).__Gen_Wrap_128(this, isSuccess, errorCode);
				return;
			}
			_isInitializing = false;
			_isInitialized = isSuccess;
			PatchLog.Info($"[PufferDownloadManager] OnInitReturn: success={isSuccess}, errorCode={errorCode}");
			if (isSuccess)
			{
				DeleteEifsBackupOnSuccess();
			}
			else
			{
				RestoreEifsBackupOnFailure();
			}
			OnInitialized?.Invoke(isSuccess, errorCode);
			if (isSuccess)
			{
				RefreshAllItemStatus();
				ProcessPendingQueue();
			}
		}

		void IPufferCallBack.OnInitProgress(PufferInitStage stage, ulong nowSize, ulong totalSize)
		{
			if (WrappersManagerImpl.IsPatched(752))
			{
				WrappersManagerImpl.GetPatch(752).__Gen_Wrap_116(this, stage, nowSize, totalSize);
			}
			else
			{
				OnInitProgressEvent?.Invoke(stage, nowSize, totalSize);
			}
		}

		void IPufferCallBack.OnDownloadReturn(ulong taskId, ulong fileId, bool isSuccess, uint errorCode)
		{
			if (WrappersManagerImpl.IsPatched(753))
			{
				WrappersManagerImpl.GetPatch(753).__Gen_Wrap_158(this, taskId, fileId, isSuccess, errorCode);
				return;
			}
			PatchLog.Info($"[PufferDownloadManager] OnDownloadReturn: taskId={taskId}, fileId={fileId}, success={isSuccess}, err={errorCode}");
			if (!_taskIdMap.TryGetValue(taskId, out var value))
			{
				_items.TryGetValue(fileId, out value);
			}
			_pufferMgr.RemoveTask(taskId);
			_taskIdMap.Remove(taskId);
			if (value == null)
			{
				PatchLog.Info($"[PufferDownloadManager] 收到非业务列表文件回调（可能是 Restore）: fileId={fileId}, success={isSuccess}");
				return;
			}
			_downloadingList.Remove(value);
			value.PufferTaskId = ulong.MaxValue;
			value.EndTime = DateTime.Now;
			if (isSuccess)
			{
				value.State = DownloadItemState.Completed;
				value.Progress = 1f;
				value.DownloadedSize = value.FileSize;
				value.NextRetryTime = default;
				OnItemStateChanged?.Invoke(value);
			}
			else
			{
				HandleItemFailed(value, errorCode, GetErrorMessage(errorCode));
			}
			ProcessPendingQueue();
			CheckAllCompleted();
		}

		void IPufferCallBack.OnDownloadProgress(ulong taskId, ulong nowSize, ulong totalSize)
		{
			PufferDownloadItem value;
			if (WrappersManagerImpl.IsPatched(754))
			{
				WrappersManagerImpl.GetPatch(754).__Gen_Wrap_159(this, taskId, nowSize, totalSize);
			}
			else if (_taskIdMap.TryGetValue(taskId, out value))
			{
				value.DownloadedSize = nowSize;
				if (totalSize != 0)
				{
					value.FileSize = totalSize;
					value.Progress = (float)nowSize / (float)totalSize;
				}
				OnItemProgressChanged?.Invoke(value);
			}
		}

		void IPufferCallBack.OnRestoreReturn(bool isSuccess, uint errorCode)
		{
			if (WrappersManagerImpl.IsPatched(755))
			{
				WrappersManagerImpl.GetPatch(755).__Gen_Wrap_128(this, isSuccess, errorCode);
				return;
			}
			PatchLog.Info($"[PufferDownloadManager] OnRestoreReturn: success={isSuccess}, err={errorCode}");
			if (isSuccess)
			{
				RefreshAllItemStatus();
			}
			OnRestoreReturnEvent?.Invoke(isSuccess, errorCode);
		}

		void IPufferCallBack.OnRestoreProgress(PufferRestoreStage stage, ulong nowSize, ulong totalSize)
		{
			if (WrappersManagerImpl.IsPatched(756))
			{
				WrappersManagerImpl.GetPatch(756).__Gen_Wrap_117(this, stage, nowSize, totalSize);
				return;
			}
			PatchLog.Info($"[PufferDownloadManager] OnRestoreProgress: stage={stage}, {nowSize}/{totalSize}");
			OnRestoreProgressEvent?.Invoke(stage, nowSize, totalSize);
		}

		void IPufferCallBack.OnDownloadBatchReturn(ulong batchTaskId, ulong fileId, bool isSuccess, uint errorCode, PufferBatchDownloadType batchType, string strRet)
		{
			if (WrappersManagerImpl.IsPatched(757))
			{
				WrappersManagerImpl.GetPatch(757).__Gen_Wrap_160(this, batchTaskId, fileId, isSuccess, errorCode, batchType, strRet);
				return;
			}
			PatchLog.Info($"[PufferDownloadManager] OnDownloadBatchReturn: batchId={batchTaskId}, fileId={fileId}, type={batchType}, success={isSuccess}, err={errorCode}, ret={strRet}");
			if (batchType == PufferBatchDownloadType.PBT_BatchTask)
			{
				_batchTaskIds.Remove(batchTaskId);
				_pufferMgr.RemoveTask(batchTaskId);
				OnBatchReturn?.Invoke(batchTaskId, strRet);
			}
		}

		void IPufferCallBack.OnDownloadBatchProgress(ulong batchTaskId, ulong nowSize, ulong totalSize)
		{
			if (WrappersManagerImpl.IsPatched(758))
			{
				WrappersManagerImpl.GetPatch(758).__Gen_Wrap_159(this, batchTaskId, nowSize, totalSize);
			}
			else
			{
				OnBatchProgress?.Invoke(batchTaskId, nowSize, totalSize);
			}
		}

		void IPufferCallBack.OnPufferFileListItem(string fileName, PufferFileListStatus st)
		{
			if (WrappersManagerImpl.IsPatched(759))
			{
				WrappersManagerImpl.GetPatch(759).__Gen_Wrap_118(this, fileName, st);
			}
			else
			{
				OnPufferFileItem?.Invoke(fileName, st);
			}
		}

		void IPufferCallBack.OnExtractProgress(ulong taskId, ulong nowSize, ulong totalSize)
		{
			if (WrappersManagerImpl.IsPatched(760))
			{
				WrappersManagerImpl.GetPatch(760).__Gen_Wrap_159(this, taskId, nowSize, totalSize);
			}
		}

		void IPufferCallBack.OnVersionInfo(PufferVersionInfo info)
		{
			if (WrappersManagerImpl.IsPatched(761))
			{
				WrappersManagerImpl.GetPatch(761).__Gen_Wrap_123(this, info);
				return;
			}
			PatchLog.Info($"[PufferDownloadManager] OnVersionInfo: version={info.versionStr}, custom={info.customStr}, desc={info.description}");
			OnVersionInfoEvent?.Invoke(info);
		}

		private string GetErrorMessage(uint errorCode)
		{
			if (WrappersManagerImpl.IsPatched(726))
			{
				return WrappersManagerImpl.GetPatch(726).__Gen_Wrap_146(this, errorCode);
			}
			switch (errorCode)
			{
			case 0u:
				return "OK";
			case 271581191u:
				return "批量下载任务失败";
			case 271581190u:
				return "解压/校验失败";
			case 271581189u:
				return "清理 EIFS Bitmap 失败";
			case 271581188u:
				return "创建下载任务失败(0KB文件或任务创建异常)";
			case 271581187u:
				return "获取文件信息失败";
			case 271581186u:
				return "EIFS 文件句柄为空";
			case 271581185u:
				return "Puffer 尚未初始化";
			case 70254640u:
				return "连接服务器失败";
			case 70254639u:
				return "连接服务器超时";
			case 70254597u:
				return "初始化失败(检查网络)";
			case 69206048u:
				return "磁盘权限不足";
			case 70254604u:
				return "存储路径不可用(无权限/空间不足)";
			default:
				if (errorCode >= 338690049 && errorCode <= 338690057)
				{
					return $"资源修复错误({errorCode})";
				}
				if (errorCode >= 271581185 && errorCode <= 271581191)
				{
					return $"下载错误({errorCode})";
				}
				if (errorCode >= 204472321 && errorCode <= 204472324)
				{
					return $"解压错误({errorCode})";
				}
				if (errorCode >= 70254593 && errorCode <= 70254643)
				{
					return $"初始化/网络错误({errorCode})";
				}
				return $"未知错误({errorCode})";
			}
		}
	}
}
