namespace Patch
{
	public class PufferUpdateTester : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class <DelayedAction>d__76 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public float seconds;

			public System.Action action;

			public PufferUpdateTester <>4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <DelayedAction>d__76(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = <>1__state;
				PufferUpdateTester pufferUpdateTester = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					<>2__current = new WaitForSeconds(seconds);
					<>1__state = 1;
					return true;
				case 1:
					<>1__state = -1;
					try
					{
						action?.Invoke();
					}
					catch (Exception ex)
					{
						pufferUpdateTester.LogToUI("DelayedAction 异常: " + ex.Message);
					}
					return false;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[CompilerGenerated]
		private sealed class <MonitorConcurrencyCoroutine>d__66 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public PufferUpdateTester <>4__this;

			public float duration;

			private float <t>5__2;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <MonitorConcurrencyCoroutine>d__66(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = <>1__state;
				PufferUpdateTester pufferUpdateTester = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					<t>5__2 = 0f;
					break;
				case 1:
				{
					<>1__state = -1;
					<t>5__2 += 0.5f;
					DownloadStatistics statistics = pufferUpdateTester._mgr.GetStatistics();
					pufferUpdateTester.LogToUI($"[t={<t>5__2:F1}] {statistics}");
					break;
				}
				}
				if (<t>5__2 < duration)
				{
					<>2__current = new WaitForSeconds(0.5f);
					<>1__state = 1;
					return true;
				}
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[CompilerGenerated]
		private sealed class <MonitorSpeedCoroutine>d__58 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public PufferUpdateTester <>4__this;

			public float duration;

			private float <t>5__2;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <MonitorSpeedCoroutine>d__58(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = <>1__state;
				PufferUpdateTester pufferUpdateTester = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					<t>5__2 = 0f;
					break;
				case 1:
				{
					<>1__state = -1;
					<t>5__2++;
					double currentSpeed = pufferUpdateTester._mgr.GetCurrentSpeed();
					pufferUpdateTester.LogToUI($"当前速度: {currentSpeed / 1024.0:F2} KB/s");
					break;
				}
				}
				if (<t>5__2 < duration)
				{
					<>2__current = new WaitForSeconds(1f);
					<>1__state = 1;
					return true;
				}
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[CompilerGenerated]
		private sealed class <PauseResumeCoroutine>d__53 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public PufferUpdateTester <>4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <PauseResumeCoroutine>d__53(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = <>1__state;
				PufferUpdateTester pufferUpdateTester = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					<>2__current = new WaitForSeconds(2f);
					<>1__state = 1;
					return true;
				case 1:
					<>1__state = -1;
					pufferUpdateTester.LogToUI("Pause: " + pufferUpdateTester._mgr.PauseItem(pufferUpdateTester.TestFilePath));
					<>2__current = new WaitForSeconds(2f);
					<>1__state = 2;
					return true;
				case 2:
					<>1__state = -1;
					pufferUpdateTester.LogToUI("Resume: " + pufferUpdateTester._mgr.ResumeItem(pufferUpdateTester.TestFilePath));
					return false;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[CompilerGenerated]
		private sealed class <VerifyMP4Coroutine>d__72 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public PufferUpdateTester <>4__this;

			public string localPath;

			public ulong expectedSize;

			private float <waitTime>5__2;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <VerifyMP4Coroutine>d__72(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = <>1__state;
				PufferUpdateTester pufferUpdateTester = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					<waitTime>5__2 = 0f;
					break;
				case 1:
					<>1__state = -1;
					<waitTime>5__2 += 0.5f;
					break;
				}
				if (<waitTime>5__2 < 120f)
				{
					PufferDownloadItem item = pufferUpdateTester._mgr.GetItem(pufferUpdateTester.TestFilePath);
					if (item == null)
					{
						pufferUpdateTester.LogToUI("✗ 获取下载项失败");
						return false;
					}
					if (item.State != DownloadItemState.Completed)
					{
						if (item.State == DownloadItemState.Failed)
						{
							pufferUpdateTester.LogToUI($"✗ 下载失败: errCode={item.ErrorCode}, msg={item.ErrorMsg}");
							return false;
						}
						<>2__current = new WaitForSeconds(0.5f);
						<>1__state = 1;
						return true;
					}
				}
				if (!File.Exists(localPath))
				{
					pufferUpdateTester.LogToUI("✗ 本地文件不存在: " + localPath);
					return false;
				}
				FileInfo fileInfo = new FileInfo(localPath);
				pufferUpdateTester.LogToUI(string.Format("✓ 文件存在，实际大小={0} bytes，期望={1} bytes，{2}", fileInfo.Length, expectedSize, (fileInfo.Length == (long)expectedSize) ? "一致" : "⚠ 不一致"));
				try
				{
					using FileStream fileStream = File.OpenRead(localPath);
					byte[] array = new byte[12];
					if (fileStream.Read(array, 0, 12) >= 8 && array[4] == 102 && array[5] == 116 && array[6] == 121 && array[7] == 112)
					{
						pufferUpdateTester.LogToUI("✓ MP4 Header 校验通过（检测到 ftyp box）");
					}
					else
					{
						pufferUpdateTester.LogToUI($"⚠ 未检测到 ftyp box，前8字节=[{array[0]:X2} {array[1]:X2} {array[2]:X2} {array[3]:X2} {array[4]:X2} {array[5]:X2} {array[6]:X2} {array[7]:X2}]");
					}
				}
				catch (Exception ex)
				{
					pufferUpdateTester.LogToUI("✗ 读取文件头失败: " + ex.Message);
					return false;
				}
				pufferUpdateTester.LogToUI("★★★ MP4 Demo 验证结束，可用播放器打开以下路径验证:");
				pufferUpdateTester.LogToUI("  " + localPath);
				try
				{
					GUIUtility.systemCopyBuffer = localPath;
					pufferUpdateTester.LogToUI("  （路径已复制到剪贴板）");
				}
				catch
				{
				}
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[CompilerGenerated]
		private sealed class <WaitRestoreAndVerify>d__60 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public string localPath;

			public long sizeBefore;

			public PufferUpdateTester <>4__this;

			public float timeout;

			private float <waited>5__2;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <WaitRestoreAndVerify>d__60(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = <>1__state;
				PufferUpdateTester pufferUpdateTester = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					<waited>5__2 = 0f;
					break;
				case 1:
					<>1__state = -1;
					<waited>5__2 += 0.5f;
					break;
				}
				if (<waited>5__2 < timeout)
				{
					if (File.Exists(localPath))
					{
						long length = new FileInfo(localPath).Length;
						if (length == sizeBefore)
						{
							pufferUpdateTester._mgr.RefreshAllItemStatus();
							pufferUpdateTester.LogToUI($"✓ 文件已修复: 大小恢复为 {length} bytes（耗时 {<waited>5__2:F1}s）");
							return false;
						}
					}
					<>2__current = new WaitForSeconds(0.5f);
					<>1__state = 1;
					return true;
				}
				long num2 = (File.Exists(localPath) ? new FileInfo(localPath).Length : (-1));
				pufferUpdateTester.LogToUI($"⚠ 超过 {timeout}s 未恢复: 当前大小={num2} bytes，期望={sizeBefore} bytes");
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[Header("GCloud 基础配置（Puffer 前置依赖）")]
		[Tooltip("GCloud GameId（Puffer 依赖 GCloud 初始化，必须和后台注册的一致）\n默认从 PatchManager 同步：714456880")]
		public long GCloudGameId = 714456880L;

		[Tooltip("GCloud GameKey（Puffer 依赖 GCloud 初始化）\n默认从 PatchManager 同步")]
		public string GCloudGameKey = "6d6fd55bd75e661d9aa8ac7fc6f72ab7";

		[Header("Puffer 基础配置")]
		public string PufferServerUrl = "pre-puffer.714456880-11-2.gcloudsvcs.com";

		public uint PufferProductId = 1374081261u;

		public long PufferGameId = 714456880L;

		[Header("Puffer 版本线")]
		[Tooltip("版本标签：对应后台 上传页【版本标签】\n  NORMAL=正式版本  GRAY=灰度版本  SPECIAL=特殊版本(审核包)")]
		public PufferVersionType VersionType;

		[Tooltip("资源线路模式：\n  SeparateRes=独立模式(默认，拉 Puffer 最新发布版本)\n  Res4DolphinApp=关联 Dolphin App 版本\n  Res4DolphinRes=关联 Dolphin Res 版本")]
		public PufferUpdateInitType PufferUpdateType;

		[Tooltip("联动模式下：Dolphin 产品ID（SeparateRes 时不填）")]
		public uint DolphinProductId;

		[Tooltip("联动模式下：Dolphin App 版本号（SeparateRes 时不填）")]
		public string DolphinAppVersion = "";

		[Tooltip("联动模式下：Dolphin Res 版本号（仅 Res4DolphinRes 时填写）")]
		public string DolphinResVersion = "";

		[Tooltip("连接器类型（必须和后台 DMP 版本一致）\n  1 = Pebble (DMP 1.0) 旧后台\n  2 = UAP    (DMP 2.0) 新后台\n当前默认 2（后台已全部升级到 DMP 2.0）")]
		[Range(1f, 2f)]
		public int ConnectorType = 2;

		[Header("测试资源路径（Demo: video.zip 解压后结构）")]
		[Tooltip("单文件测试路径（必须对应后台已发布资源内的相对路径）\nDemo zip 内结构:\n  video/\n    └── LogiBgVideo1.mp4")]
		public string TestFilePath = "video/LogiBgVideo1.mp4";

		[Tooltip("第二个单文件测试路径（Demo zip 只有 1 个 mp4，暂与 TestFilePath 相同）")]
		public string TestFilePath2 = "video/LogiBgVideo1.mp4";

		[Tooltip("目录测试路径（Demo 只有 video/ 一个目录）")]
		public string TestDir = "video/";

		[Tooltip("批量文件列表（Demo 只有 1 个文件，此项可留空或保持单元素）")]
		public string[] TestBatchFiles = new string[1] { "video/LogiBgVideo1.mp4" };

		[Header("测试参数")]
		public int DefaultTestPriority = 50;

		public uint TestMaxSpeed = 1048576u;

		public int StressTestCount = 50;

		[Header("运行状态")]
		public bool ShowDebugGUI = true;

		private PufferDownloadManager _mgr;

		private readonly List<string> _logs = new List<string>();

		private Vector2 _scrollPos;

		private bool _autoRefresh = true;

		private int _downloadCompleteCount;

		private int _downloadFailCount;

		private DateTime _initStartTime;

		private DateTime _downloadStartTime;

		private static bool _gcloudInitialized;

		private void Start()
		{
			if (WrappersManagerImpl.IsPatched(763))
			{
				WrappersManagerImpl.GetPatch(763).__Gen_Wrap_4(this);
				return;
			}
			PatchLog.Initialize();
			_mgr = PufferDownloadManager.Instance;
			BindEvents();
			LogToUI("PufferUpdateTester 就绪，请点击 [Test_01_Initialize] 开始");
		}

		private void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(780))
			{
				WrappersManagerImpl.GetPatch(780).__Gen_Wrap_4(this);
			}
			else
			{
				UnbindEvents();
			}
		}

		private void BindEvents()
		{
			if (WrappersManagerImpl.IsPatched(764))
			{
				WrappersManagerImpl.GetPatch(764).__Gen_Wrap_4(this);
				return;
			}
			_mgr.OnInitialized += OnMgrInitialized;
			_mgr.OnInitProgressEvent += OnMgrInitProgress;
			_mgr.OnVersionInfoEvent += OnMgrVersionInfo;
			_mgr.OnItemStateChanged += OnItemStateChanged;
			_mgr.OnItemProgressChanged += OnItemProgressChanged;
			_mgr.OnAllCompleted += OnAllCompleted;
			_mgr.OnBatchReturn += OnBatchReturn;
			_mgr.OnBatchProgress += OnBatchProgress;
			_mgr.OnPufferFileItem += OnPufferFileItem;
			_mgr.OnRestoreProgressEvent += OnRestoreProgress;
			_mgr.OnRestoreReturnEvent += OnRestoreReturn;
		}

		private void UnbindEvents()
		{
			if (WrappersManagerImpl.IsPatched(781))
			{
				WrappersManagerImpl.GetPatch(781).__Gen_Wrap_4(this);
			}
			else if (!(_mgr == null))
			{
				_mgr.OnInitialized -= OnMgrInitialized;
				_mgr.OnInitProgressEvent -= OnMgrInitProgress;
				_mgr.OnVersionInfoEvent -= OnMgrVersionInfo;
				_mgr.OnItemStateChanged -= OnItemStateChanged;
				_mgr.OnItemProgressChanged -= OnItemProgressChanged;
				_mgr.OnAllCompleted -= OnAllCompleted;
				_mgr.OnBatchReturn -= OnBatchReturn;
				_mgr.OnBatchProgress -= OnBatchProgress;
				_mgr.OnPufferFileItem -= OnPufferFileItem;
				_mgr.OnRestoreProgressEvent -= OnRestoreProgress;
				_mgr.OnRestoreReturnEvent -= OnRestoreReturn;
			}
		}

		private void OnMgrInitialized(bool success, uint errorCode)
		{
			if (WrappersManagerImpl.IsPatched(765))
			{
				WrappersManagerImpl.GetPatch(765).__Gen_Wrap_128(this, success, errorCode);
				return;
			}
			double totalSeconds = (DateTime.Now - _initStartTime).TotalSeconds;
			LogToUI($"★ 初始化完成: success={success}, err={errorCode}, 耗时={totalSeconds:F2}s");
		}

		private void OnMgrInitProgress(PufferInitStage stage, ulong now, ulong total)
		{
			if (WrappersManagerImpl.IsPatched(767))
			{
				WrappersManagerImpl.GetPatch(767).__Gen_Wrap_116(this, stage, now, total);
			}
			else
			{
				LogToUI($"◆ Init 进度: stage={stage}, {now}/{total}");
			}
		}

		private void OnMgrVersionInfo(PufferVersionInfo info)
		{
			if (WrappersManagerImpl.IsPatched(768))
			{
				WrappersManagerImpl.GetPatch(768).__Gen_Wrap_123(this, info);
			}
			else
			{
				LogToUI($"◆ 版本信息: {info.versionStr} / custom={info.customStr} / {info.description}");
			}
		}

		private void OnItemStateChanged(PufferDownloadItem item)
		{
			if (WrappersManagerImpl.IsPatched(769))
			{
				WrappersManagerImpl.GetPatch(769).__Gen_Wrap_3(this, item);
				return;
			}
			LogToUI($"◆ 状态变化: [{item.Category}] {item.GamePath} → {item.State}");
			if (item.State == DownloadItemState.Completed)
			{
				_downloadCompleteCount++;
			}
			else if (item.State == DownloadItemState.Failed)
			{
				_downloadFailCount++;
			}
		}

		private void OnItemProgressChanged(PufferDownloadItem item)
		{
			if (WrappersManagerImpl.IsPatched(770))
			{
				WrappersManagerImpl.GetPatch(770).__Gen_Wrap_3(this, item);
			}
			else if (UnityEngine.Random.value < 0.05f)
			{
				LogToUI($"  进度: {item.GamePath} {item.Progress:P1} ({item.DownloadedSize}/{item.FileSize})");
			}
		}

		private void OnAllCompleted()
		{
			if (WrappersManagerImpl.IsPatched(771))
			{
				WrappersManagerImpl.GetPatch(771).__Gen_Wrap_4(this);
				return;
			}
			double totalSeconds = (DateTime.Now - _downloadStartTime).TotalSeconds;
			LogToUI($"★★★ 全部下载结束 耗时={totalSeconds:F2}s, 成功={_downloadCompleteCount}, 失败={_downloadFailCount}");
		}

		private void OnBatchReturn(ulong batchTaskId, string strRet)
		{
			if (WrappersManagerImpl.IsPatched(772))
			{
				WrappersManagerImpl.GetPatch(772).__Gen_Wrap_162(this, batchTaskId, strRet);
			}
			else
			{
				LogToUI($"★ 批量下载结束: batchId={batchTaskId}, ret={strRet}");
			}
		}

		private void OnBatchProgress(ulong batchTaskId, ulong now, ulong total)
		{
			if (WrappersManagerImpl.IsPatched(774))
			{
				WrappersManagerImpl.GetPatch(774).__Gen_Wrap_159(this, batchTaskId, now, total);
			}
			else if (UnityEngine.Random.value < 0.05f)
			{
				LogToUI($"  批量进度: batchId={batchTaskId}, {now}/{total}");
			}
		}

		private void OnPufferFileItem(string fileName, PufferFileListStatus st)
		{
			if (WrappersManagerImpl.IsPatched(776))
			{
				WrappersManagerImpl.GetPatch(776).__Gen_Wrap_118(this, fileName, st);
			}
			else
			{
				LogToUI($"  FileListItem: {fileName} / {st}");
			}
		}

		private void OnRestoreProgress(PufferRestoreStage stage, ulong now, ulong total)
		{
			if (WrappersManagerImpl.IsPatched(777))
			{
				WrappersManagerImpl.GetPatch(777).__Gen_Wrap_117(this, stage, now, total);
			}
			else if (total != 0 && (now == total || now == 1 || UnityEngine.Random.value < 0.1f))
			{
				LogToUI($"◇ Restore 校验进度: stage={stage}, {now}/{total}");
			}
		}

		private void OnRestoreReturn(bool success, uint err)
		{
			if (WrappersManagerImpl.IsPatched(778))
			{
				WrappersManagerImpl.GetPatch(778).__Gen_Wrap_128(this, success, err);
			}
			else
			{
				LogToUI($"◆ Restore 结束: success={success}, err={err}");
			}
		}

		public void Test_01_Initialize()
		{
			if (WrappersManagerImpl.IsPatched(785))
			{
				WrappersManagerImpl.GetPatch(785).__Gen_Wrap_4(this);
				return;
			}
			LogToUI("===== Test_01_Initialize 开始 =====");
			if (_mgr.IsInitialized)
			{
				LogToUI("已初始化，跳过");
			}
			else if (EnsureGCloudInitialized())
			{
				PufferDownloadManagerConfig config = new PufferDownloadManagerConfig
				{
					PufferServerUrl = PufferServerUrl,
					PufferProductId = PufferProductId,
					PufferGameId = PufferGameId,
					ResDir = "puffer_res/",
					EifsDir = "puffer_eifs/",
					MaxDownloadSpeed = 0u,
					MaxDownTask = 3u,
					MaxDownloadsPerTask = 3u,
					NeedCheck = true,
					NeedFileRestore = true,
					RemoveOldWhenUpdate = true,
					MaxRetryCount = 3,
					VersionType = VersionType,
					PufferUpdateType = PufferUpdateType,
					DolphinProductId = DolphinProductId,
					DolphinAppVersion = DolphinAppVersion,
					DolphinResVersion = DolphinResVersion,
					ConnectorType = ConnectorType,
					ShowFileList = ShowCurrentFileListType.Puffer_ShowCurrentFileList_ALL
				};
				_initStartTime = DateTime.Now;
				LogToUI("Initialize 调用返回: " + _mgr.Initialize(config));
			}
		}

		public void Test_01_1_DuplicateInitialize()
		{
			if (WrappersManagerImpl.IsPatched(787))
			{
				WrappersManagerImpl.GetPatch(787).__Gen_Wrap_4(this);
				return;
			}
			LogToUI("===== Test_01_1_DuplicateInitialize =====");
			Test_01_Initialize();
			Test_01_Initialize();
		}

		public void Test_02_SingleFileDownload()
		{
			if (WrappersManagerImpl.IsPatched(788))
			{
				WrappersManagerImpl.GetPatch(788).__Gen_Wrap_4(this);
				return;
			}
			LogToUI("===== Test_02_SingleFileDownload =====");
			if (RequireInitialized())
			{
				_downloadStartTime = DateTime.Now;
				_downloadCompleteCount = 0;
				_downloadFailCount = 0;
				PufferDownloadItem pufferDownloadItem = _mgr.AddToDownloadList(TestFilePath, "test_single", DefaultTestPriority);
				if (pufferDownloadItem == null)
				{
					LogToUI("✗ 文件不存在于 EIFS: " + TestFilePath);
				}
				else
				{
					LogToUI($"✓ 已加入列表: {pufferDownloadItem.GamePath}, 大小={pufferDownloadItem.FileSize}bytes, md5={pufferDownloadItem.Md5}");
				}
			}
		}

		public void Test_02_1_AddCompletedFile()
		{
			if (WrappersManagerImpl.IsPatched(790))
			{
				WrappersManagerImpl.GetPatch(790).__Gen_Wrap_4(this);
				return;
			}
			LogToUI("===== Test_02_1_AddCompletedFile =====");
			if (RequireInitialized())
			{
				if (!_mgr.IsFileReadyInPuffer(TestFilePath))
				{
					LogToUI("提示：文件未下载，请先运行 Test_02_SingleFileDownload");
				}
				PufferDownloadItem pufferDownloadItem = _mgr.AddToDownloadList(TestFilePath, "test_completed", DefaultTestPriority);
				if (pufferDownloadItem != null)
				{
					LogToUI($"✓ 初始状态: {pufferDownloadItem.State}（期望 Completed 表示已存在）");
				}
			}
		}

		public void Test_02_2_AddInvalidFile()
		{
			if (WrappersManagerImpl.IsPatched(791))
			{
				WrappersManagerImpl.GetPatch(791).__Gen_Wrap_4(this);
				return;
			}
			LogToUI("===== Test_02_2_AddInvalidFile =====");
			if (RequireInitialized())
			{
				PufferDownloadItem pufferDownloadItem = _mgr.AddToDownloadList("this/path/does/not/exist.bundle", "test_invalid");
				LogToUI((pufferDownloadItem == null) ? "✓ 返回 null，符合预期" : "✗ 应该返回 null");
			}
		}

		public void Test_03_BatchListDownload()
		{
			if (WrappersManagerImpl.IsPatched(792))
			{
				WrappersManagerImpl.GetPatch(792).__Gen_Wrap_4(this);
				return;
			}
			LogToUI("===== Test_03_BatchListDownload =====");
			if (RequireInitialized())
			{
				if (TestBatchFiles == null || TestBatchFiles.Length == 0)
				{
					LogToUI("✗ TestBatchFiles 为空，请在 Inspector 配置");
					return;
				}
				_downloadStartTime = DateTime.Now;
				List<string> list = new List<string>(TestBatchFiles);
				List<PufferDownloadItem> list2 = _mgr.AddBatchToDownloadList(list, "test_batch", DefaultTestPriority);
				LogToUI($"✓ 加入 {list2.Count}/{list.Count} 个文件");
			}
		}

		public void Test_03_1_PufferBatchDir()
		{
			if (WrappersManagerImpl.IsPatched(793))
			{
				WrappersManagerImpl.GetPatch(793).__Gen_Wrap_4(this);
				return;
			}
			LogToUI("===== Test_03_1_PufferBatchDir =====");
			if (RequireInitialized())
			{
				uint total = 0u;
				uint ready = 0u;
				uint notReady = 0u;
				bool flag = _mgr.IsDirReadyInPuffer(TestDir, includeSubDir: true, out total, out ready, out notReady);
				LogToUI($"目录查询: ok={flag}, 总数={total}, 已就绪={ready}, 未就绪={notReady}");
				ulong num = _mgr.DownloadBatchDir(TestDir, includeSubDir: true, forceSync: false, (uint)DefaultTestPriority);
				LogToUI((num != ulong.MaxValue) ? $"✓ 已发起批量下载: batchId={num}" : "✗ DownloadBatchDir 失败");
			}
		}

		public void Test_03_2_PufferBatchList()
		{
			if (WrappersManagerImpl.IsPatched(794))
			{
				WrappersManagerImpl.GetPatch(794).__Gen_Wrap_4(this);
				return;
			}
			LogToUI("===== Test_03_2_PufferBatchList =====");
			if (RequireInitialized() && TestBatchFiles != null && TestBatchFiles.Length != 0)
			{
				List<string> gamePaths = new List<string>(TestBatchFiles);
				ulong num = _mgr.DownloadBatchList(gamePaths, forceSync: false, (uint)DefaultTestPriority);
				LogToUI((num != ulong.MaxValue) ? $"✓ 已发起批量下载: batchId={num}" : "✗ DownloadBatchList 失败");
			}
		}

		public void Test_04_PriorityScheduling()
		{
			if (WrappersManagerImpl.IsPatched(795))
			{
				WrappersManagerImpl.GetPatch(795).__Gen_Wrap_4(this);
				return;
			}
			LogToUI("===== Test_04_PriorityScheduling =====");
			if (RequireInitialized())
			{
				if (TestBatchFiles == null || TestBatchFiles.Length < 3)
				{
					LogToUI("✗ 需要至少3个测试文件（TestBatchFiles）");
					return;
				}
				_mgr.SetMaxDownTask(1u);
				LogToUI("设置 MaxDownTask = 1 以观察调度");
				_mgr.AddToDownloadList(TestBatchFiles[0], "prio", 90);
				_mgr.AddToDownloadList(TestBatchFiles[1], "prio", 10);
				_mgr.AddToDownloadList(TestBatchFiles[2], "prio");
				LogToUI("✓ 已加入3个不同优先级文件，期望下载顺序: [1]=10 → [2]=50 → [0]=90");
			}
		}

		public void Test_04_1_ChangeTaskPriority()
		{
			if (WrappersManagerImpl.IsPatched(796))
			{
				WrappersManagerImpl.GetPatch(796).__Gen_Wrap_4(this);
				return;
			}
			LogToUI("===== Test_04_1_ChangeTaskPriority =====");
			if (RequireInitialized() && !string.IsNullOrEmpty(TestFilePath) && _mgr.AddToDownloadList(TestFilePath, "prio_change", 90) != null)
			{
				StartCoroutine(DelayedAction(1f, () =>
				{
					LogToUI("动态调整优先级到 1: " + _mgr.SetTaskPriority(TestFilePath, 1u));
				}));
			}
		}

		public void Test_05_PauseResume()
		{
			if (WrappersManagerImpl.IsPatched(805))
			{
				WrappersManagerImpl.GetPatch(805).__Gen_Wrap_4(this);
				return;
			}
			LogToUI("===== Test_05_PauseResume =====");
			if (RequireInitialized() && _mgr.AddToDownloadList(TestFilePath, "pause_test", DefaultTestPriority) != null)
			{
				StartCoroutine(PauseResumeCoroutine());
			}
		}

		[IteratorStateMachine(typeof(<PauseResumeCoroutine>d__53))]
		private IEnumerator PauseResumeCoroutine()
		{
			if (WrappersManagerImpl.IsPatched(806))
			{
				return WrappersManagerImpl.GetPatch(806).__Gen_Wrap_22(this);
			}
			return new <PauseResumeCoroutine>d__53(0)
			{
				<>4__this = this
			};
		}

		public void Test_06_CancelItem()
		{
			if (WrappersManagerImpl.IsPatched(813))
			{
				WrappersManagerImpl.GetPatch(813).__Gen_Wrap_4(this);
				return;
			}
			LogToUI("===== Test_06_CancelItem =====");
			if (RequireInitialized() && _mgr.AddToDownloadList(TestFilePath, "cancel_test") != null)
			{
				StartCoroutine(DelayedAction(1.5f, () =>
				{
					LogToUI("取消下载: " + _mgr.RemoveFromDownloadList(TestFilePath));
				}));
			}
		}

		public void Test_06_1_CancelAll()
		{
			if (WrappersManagerImpl.IsPatched(815))
			{
				WrappersManagerImpl.GetPatch(815).__Gen_Wrap_4(this);
				return;
			}
			LogToUI("===== Test_06_1_CancelAll =====");
			if (RequireInitialized())
			{
				if (TestBatchFiles != null)
				{
					_mgr.AddBatchToDownloadList(new List<string>(TestBatchFiles), "cancel_all");
				}
				StartCoroutine(DelayedAction(2f, () =>
				{
					_mgr.CancelAll();
					LogToUI("✓ 已取消全部");
				}));
			}
		}

		public void Test_07_SpeedLimit()
		{
			if (WrappersManagerImpl.IsPatched(817))
			{
				WrappersManagerImpl.GetPatch(817).__Gen_Wrap_4(this);
				return;
			}
			LogToUI("===== Test_07_SpeedLimit =====");
			if (RequireInitialized())
			{
				bool flag = _mgr.SetMaxDownloadSpeed(TestMaxSpeed);
				LogToUI($"限速到 {TestMaxSpeed / 1024} KB/s: {flag}");
				_mgr.AddToDownloadList(TestFilePath, "speed_test");
				StartCoroutine(MonitorSpeedCoroutine(10f));
			}
		}

		public void Test_07_1_DynamicSpeed()
		{
			if (WrappersManagerImpl.IsPatched(825))
			{
				WrappersManagerImpl.GetPatch(825).__Gen_Wrap_4(this);
				return;
			}
			LogToUI("===== Test_07_1_DynamicSpeed =====");
			if (RequireInitialized())
			{
				_mgr.SetMaxDownloadSpeed(0uL);
				_mgr.AddToDownloadList(TestFilePath, "speed_dyn");
				StartCoroutine(DelayedAction(2f, () =>
				{
					_mgr.SetMaxDownloadSpeed(524288uL);
					LogToUI("2s 后降速到 512KB/s");
				}));
				StartCoroutine(DelayedAction(5f, () =>
				{
					_mgr.SetMaxDownloadSpeed(0uL);
					LogToUI("5s 后恢复不限速");
				}));
				StartCoroutine(MonitorSpeedCoroutine(10f));
			}
		}

		[IteratorStateMachine(typeof(<MonitorSpeedCoroutine>d__58))]
		private IEnumerator MonitorSpeedCoroutine(float duration)
		{
			if (WrappersManagerImpl.IsPatched(818))
			{
				return WrappersManagerImpl.GetPatch(818).__Gen_Wrap_164(this, duration);
			}
			return new <MonitorSpeedCoroutine>d__58(0)
			{
				<>4__this = this,
				duration = duration
			};
		}

		public void Test_08_AutoRestore()
		{
			if (WrappersManagerImpl.IsPatched(828))
			{
				WrappersManagerImpl.GetPatch(828).__Gen_Wrap_4(this);
				return;
			}
			LogToUI("===== Test_08_AutoRestore (手动修复 StartRestoreFiles) =====");
			if (!RequireInitialized())
			{
				return;
			}
			string text = Path.Combine(Application.persistentDataPath, "puffer_res/" + TestFilePath);
			if (!File.Exists(text))
			{
				LogToUI("本地文件不存在，先下载一次: " + text);
				_mgr.AddToDownloadList(TestFilePath, "restore_prep");
				LogToUI("请等待下载完成后再点击本测试");
				return;
			}
			long length = new FileInfo(text).Length;
			LogToUI($"破坏前文件大小: {length} bytes");
			try
			{
				File.WriteAllBytes(text, new byte[4] { 0, 1, 2, 3 });
				LogToUI("✓ 已破坏本地文件（仅 4 字节）: " + text);
			}
			catch (Exception ex)
			{
				LogToUI("✗ 破坏文件失败: " + ex.Message);
				return;
			}
			ulong num = _mgr.StartRestoreFiles(10u);
			LogToUI($"✓ 触发 StartRestoreFiles taskId={num}，期待监听到 OnDownloadBatchProgress");
			StartCoroutine(WaitRestoreAndVerify(text, length, 30f));
		}

		[IteratorStateMachine(typeof(<WaitRestoreAndVerify>d__60))]
		private IEnumerator WaitRestoreAndVerify(string localPath, long sizeBefore, float timeout)
		{
			if (WrappersManagerImpl.IsPatched(829))
			{
				return WrappersManagerImpl.GetPatch(829).__Gen_Wrap_165(this, localPath, sizeBefore, timeout);
			}
			return new <WaitRestoreAndVerify>d__60(0)
			{
				<>4__this = this,
				localPath = localPath,
				sizeBefore = sizeBefore,
				timeout = timeout
			};
		}

		public void Test_08_1_DeleteAndRedownload()
		{
			if (WrappersManagerImpl.IsPatched(836))
			{
				WrappersManagerImpl.GetPatch(836).__Gen_Wrap_4(this);
				return;
			}
			LogToUI("===== Test_08_1_DeleteAndRedownload =====");
			if (RequireInitialized())
			{
				string path = Path.Combine(Application.persistentDataPath, "puffer_res/" + TestFilePath);
				if (File.Exists(path))
				{
					File.Delete(path);
					LogToUI("✓ 已删除本地文件");
				}
				PufferDownloadItem pufferDownloadItem = _mgr.AddToDownloadList(TestFilePath, "redownload");
				if (pufferDownloadItem != null)
				{
					LogToUI($"✓ 状态: {pufferDownloadItem.State}（期望 Pending，触发重新下载）");
				}
			}
		}

		public void Test_08_2_CorruptThenRestart()
		{
			if (WrappersManagerImpl.IsPatched(837))
			{
				WrappersManagerImpl.GetPatch(837).__Gen_Wrap_4(this);
				return;
			}
			LogToUI("===== Test_08_2_CorruptThenRestart (初始化期校验 needFileRestore) =====");
			if (!RequireInitialized())
			{
				return;
			}
			string text = Path.Combine(Application.persistentDataPath, "puffer_res/" + TestFilePath);
			if (!File.Exists(text))
			{
				LogToUI("✗ 本地文件不存在，请先用 Test_14 / Test_02 下载: " + text);
				return;
			}
			long length = new FileInfo(text).Length;
			try
			{
				File.WriteAllBytes(text, new byte[4] { 222, 173, 190, 239 });
				LogToUI($"✓ 已破坏文件（{length} bytes → 4 bytes）: {text}");
			}
			catch (Exception ex)
			{
				LogToUI("✗ 破坏失败: " + ex.Message);
				return;
			}
			LogToUI("✓ 已完成：请【退出运行】后重新点 Test_01_InitPuffer");
			LogToUI("  期望：初始化过程中出现 ◇ Restore 校验进度 日志");
			LogToUI("  注意：SDK 在初始化期只做 MD5 校验，不会自动下载！");
			LogToUI("  初始化完成后需要再点【08.3 触发修复下载】才会真正重新下载");
		}

		public void Test_08_3_TriggerRestoreDownload()
		{
			if (WrappersManagerImpl.IsPatched(838))
			{
				WrappersManagerImpl.GetPatch(838).__Gen_Wrap_4(this);
				return;
			}
			LogToUI("===== Test_08_3_TriggerRestoreDownload (仅触发修复下载) =====");
			if (RequireInitialized())
			{
				string text = Path.Combine(Application.persistentDataPath, "puffer_res/" + TestFilePath);
				long num = (File.Exists(text) ? new FileInfo(text).Length : (-1));
				LogToUI($"当前本地文件大小: {num} bytes（-1 表示不存在）");
				ulong num2 = _mgr.StartRestoreFiles(10u);
				LogToUI($"✓ 已调用 StartRestoreFiles，taskId={num2}");
				LogToUI("  期望：监听到 OnDownloadBatchProgress / OnDownloadBatchReturn 日志");
				LogToUI("  若 taskId=0 或立即 Return 且 sucs_num=0，说明 SDK 认为没有文件需要修复");
				StartCoroutine(WaitRestoreAndVerify(text, (num > 0) ? num : 17647110, 60f));
			}
		}

		public void Test_09_FailRetry()
		{
			if (WrappersManagerImpl.IsPatched(839))
			{
				WrappersManagerImpl.GetPatch(839).__Gen_Wrap_4(this);
				return;
			}
			LogToUI("===== Test_09_FailRetry =====");
			LogToUI("提示：请在下载开始后手动断网观察重试逻辑");
			LogToUI("MaxRetryCount=" + 3 + "，达到上限会停止重试");
			if (RequireInitialized())
			{
				_mgr.AddToDownloadList(TestFilePath, "retry_test");
			}
		}

		public void Test_10_ConcurrencyControl()
		{
			if (WrappersManagerImpl.IsPatched(840))
			{
				WrappersManagerImpl.GetPatch(840).__Gen_Wrap_4(this);
				return;
			}
			LogToUI("===== Test_10_ConcurrencyControl =====");
			if (RequireInitialized() && TestBatchFiles != null && TestBatchFiles.Length >= 3)
			{
				_mgr.SetMaxDownTask(3u);
				LogToUI("SetMaxDownTask = 3");
				List<string> gamePaths = new List<string>(TestBatchFiles);
				_mgr.AddBatchToDownloadList(gamePaths, "concurrency");
				StartCoroutine(MonitorConcurrencyCoroutine(15f));
			}
		}

		[IteratorStateMachine(typeof(<MonitorConcurrencyCoroutine>d__66))]
		private IEnumerator MonitorConcurrencyCoroutine(float duration)
		{
			if (WrappersManagerImpl.IsPatched(841))
			{
				return WrappersManagerImpl.GetPatch(841).__Gen_Wrap_164(this, duration);
			}
			return new <MonitorConcurrencyCoroutine>d__66(0)
			{
				<>4__this = this,
				duration = duration
			};
		}

		public void Test_11_QueryAPIs()
		{
			if (WrappersManagerImpl.IsPatched(848))
			{
				WrappersManagerImpl.GetPatch(848).__Gen_Wrap_4(this);
				return;
			}
			LogToUI("===== Test_11_QueryAPIs =====");
			if (RequireInitialized())
			{
				bool flag = _mgr.IsFileReadyInPuffer(TestFilePath);
				LogToUI($"IsFileReady({TestFilePath}) = {flag}");
				uint total = 0u;
				uint ready = 0u;
				uint notReady = 0u;
				_mgr.IsDirReadyInPuffer(TestDir, includeSubDir: true, out total, out ready, out notReady);
				LogToUI($"IsDirReady({TestDir}) total={total}, ready={ready}, notReady={notReady}");
				LogToUI("统计: " + _mgr.GetStatistics().ToString());
				List<PufferDownloadItem> itemsByCategory = _mgr.GetItemsByCategory("test_batch");
				LogToUI("Category=test_batch 数量: " + itemsByCategory.Count);
			}
		}

		public void Test_12_StressTest()
		{
			if (WrappersManagerImpl.IsPatched(849))
			{
				WrappersManagerImpl.GetPatch(849).__Gen_Wrap_4(this);
				return;
			}
			LogToUI("===== Test_12_StressTest =====");
			if (!RequireInitialized())
			{
				return;
			}
			if (TestBatchFiles == null || TestBatchFiles.Length == 0)
			{
				LogToUI("✗ TestBatchFiles 为空");
				return;
			}
			_downloadStartTime = DateTime.Now;
			_downloadCompleteCount = 0;
			_downloadFailCount = 0;
			List<string> list = new List<string>();
			for (int i = 0; i < StressTestCount; i++)
			{
				list.Add(TestBatchFiles[i % TestBatchFiles.Length]);
			}
			_mgr.AddBatchToDownloadList(list, "stress");
			LogToUI($"✓ 已加入 {list.Count} 个文件（去重后 {_mgr.TotalItems} 个）");
		}

		public void Test_13_Clear()
		{
			if (WrappersManagerImpl.IsPatched(850))
			{
				WrappersManagerImpl.GetPatch(850).__Gen_Wrap_4(this);
				return;
			}
			LogToUI("===== Test_13_Clear =====");
			if (RequireInitialized())
			{
				_mgr.ClearDownloadList();
				LogToUI("✓ ClearDownloadList 完成");
			}
		}

		public void Test_13_1_Shutdown()
		{
			if (WrappersManagerImpl.IsPatched(851))
			{
				WrappersManagerImpl.GetPatch(851).__Gen_Wrap_4(this);
				return;
			}
			LogToUI("===== Test_13_1_Shutdown =====");
			_mgr.Shutdown();
			LogToUI("✓ Shutdown 完成");
		}

		public void Test_14_MP4DemoEndToEnd()
		{
			if (WrappersManagerImpl.IsPatched(852))
			{
				WrappersManagerImpl.GetPatch(852).__Gen_Wrap_4(this);
				return;
			}
			LogToUI("===== Test_14_MP4DemoEndToEnd =====");
			if (RequireInitialized())
			{
				bool flag = _mgr.IsFileReadyInPuffer(TestFilePath);
				LogToUI($"EIFS 中文件就绪? {flag}（路径={TestFilePath}）");
				string text = Path.Combine(Application.persistentDataPath, "puffer_res/" + TestFilePath).Replace('\\', '/');
				LogToUI("预计落盘路径: " + text);
				_downloadStartTime = DateTime.Now;
				_downloadCompleteCount = 0;
				_downloadFailCount = 0;
				PufferDownloadItem pufferDownloadItem = _mgr.AddToDownloadList(TestFilePath, "mp4_demo", DefaultTestPriority);
				if (pufferDownloadItem == null)
				{
					LogToUI("✗ 文件不存在于 EIFS：请确认后台已发布对应资源版本，且 VersionType 对齐");
					return;
				}
				LogToUI($"✓ 已加入列表: 大小={pufferDownloadItem.FileSize} bytes（{(float)pufferDownloadItem.FileSize / 1024f / 1024f:F2} MB）, md5={pufferDownloadItem.Md5}, 初始状态={pufferDownloadItem.State}");
				StartCoroutine(VerifyMP4Coroutine(text, pufferDownloadItem.FileSize));
			}
		}

		[IteratorStateMachine(typeof(<VerifyMP4Coroutine>d__72))]
		private IEnumerator VerifyMP4Coroutine(string localPath, ulong expectedSize)
		{
			if (WrappersManagerImpl.IsPatched(853))
			{
				return WrappersManagerImpl.GetPatch(853).__Gen_Wrap_166(this, localPath, expectedSize);
			}
			return new <VerifyMP4Coroutine>d__72(0)
			{
				<>4__this = this,
				localPath = localPath,
				expectedSize = expectedSize
			};
		}

		private bool RequireInitialized()
		{
			if (WrappersManagerImpl.IsPatched(789))
			{
				return WrappersManagerImpl.GetPatch(789).__Gen_Wrap_14(this);
			}
			if (!_mgr.IsInitialized)
			{
				LogToUI("✗ 请先执行 Test_01_Initialize");
				return false;
			}
			return true;
		}

		private bool EnsureGCloudInitialized()
		{
			if (WrappersManagerImpl.IsPatched(786))
			{
				return WrappersManagerImpl.GetPatch(786).__Gen_Wrap_14(this);
			}
			if (_gcloudInitialized)
			{
				LogToUI("[GCloud] 已由本 Tester 初始化过，跳过");
				return true;
			}
			try
			{
				LogToUI($"[GCloud] 初始化中 gameId={GCloudGameId}");
				GCloudCore.Instance.Initialize();
				InitializeInfo initInfo = new InitializeInfo(GCloudGameId, GCloudGameKey);
				IGCloud.Instance.Initialize(initInfo);
				IGCloud.Instance.SetLogger(LogPriority.Debug, null);
				_gcloudInitialized = true;
				LogToUI("[GCloud] ✓ 初始化完成");
				return true;
			}
			catch (Exception ex)
			{
				LogToUI("[GCloud] 初始化异常（可能已由 PatchManager 初始化过，忽略）: " + ex.Message);
				_gcloudInitialized = true;
				return true;
			}
		}

		[IteratorStateMachine(typeof(<DelayedAction>d__76))]
		private IEnumerator DelayedAction(float seconds, System.Action action)
		{
			if (WrappersManagerImpl.IsPatched(798))
			{
				return WrappersManagerImpl.GetPatch(798).__Gen_Wrap_163(this, seconds, action);
			}
			return new <DelayedAction>d__76(0)
			{
				<>4__this = this,
				seconds = seconds,
				action = action
			};
		}

		private void LogToUI(string msg)
		{
			if (WrappersManagerImpl.IsPatched(766))
			{
				WrappersManagerImpl.GetPatch(766).__Gen_Wrap_3(this, msg);
				return;
			}
			string text = $"[{DateTime.Now:HH:mm:ss}] {msg}";
			UnityEngine.Debug.Log(text);
			_logs.Add(text);
			if (_logs.Count > 200)
			{
				_logs.RemoveAt(0);
			}
			if (_autoRefresh)
			{
				_scrollPos = new Vector2(0f, float.MaxValue);
			}
		}

		private void OnGUI()
		{
			if (WrappersManagerImpl.IsPatched(860))
			{
				WrappersManagerImpl.GetPatch(860).__Gen_Wrap_4(this);
			}
			else
			{
				if (!ShowDebugGUI)
				{
					return;
				}
				GUILayout.BeginArea(new Rect(10f, 10f, 400f, Screen.height - 20), GUI.skin.box);
				GUILayout.Label("<b>Puffer 测试面板</b>", new GUIStyle(GUI.skin.label)
				{
					richText = true,
					fontSize = 16
				});
				if (_mgr != null)
				{
					string arg;
					if (_mgr.IsInitialized)
					{
						arg = "✓ Initialized";
					}
					else
					{
						arg = (_mgr.IsInitializing ? "… Initializing" : "✗ Not Init");
					}
					GUILayout.Label($"状态: {arg}");
					if (_mgr.IsInitialized)
					{
						GUILayout.Label(_mgr.GetStatistics().ToString());
						GUILayout.Label($"当前速度: {_mgr.GetCurrentSpeed() / 1024.0:F1} KB/s");
					}
				}
				GUILayout.Space(5f);
				if (GUILayout.Button("01. 初始化"))
				{
					Test_01_Initialize();
				}
				if (GUILayout.Button("02. 单文件下载"))
				{
					Test_02_SingleFileDownload();
				}
				if (GUILayout.Button("02.1 加入已完成文件"))
				{
					Test_02_1_AddCompletedFile();
				}
				if (GUILayout.Button("02.2 加入不存在文件"))
				{
					Test_02_2_AddInvalidFile();
				}
				if (GUILayout.Button("03. 批量列表（业务层）"))
				{
					Test_03_BatchListDownload();
				}
				if (GUILayout.Button("03.1 批量目录（Puffer原生）"))
				{
					Test_03_1_PufferBatchDir();
				}
				if (GUILayout.Button("03.2 批量列表（Puffer原生）"))
				{
					Test_03_2_PufferBatchList();
				}
				if (GUILayout.Button("04. 优先级调度"))
				{
					Test_04_PriorityScheduling();
				}
				if (GUILayout.Button("04.1 动态改优先级"))
				{
					Test_04_1_ChangeTaskPriority();
				}
				if (GUILayout.Button("05. 暂停/恢复"))
				{
					Test_05_PauseResume();
				}
				if (GUILayout.Button("06. 取消单项"))
				{
					Test_06_CancelItem();
				}
				if (GUILayout.Button("06.1 取消全部"))
				{
					Test_06_1_CancelAll();
				}
				if (GUILayout.Button("07. 速度限制"))
				{
					Test_07_SpeedLimit();
				}
				if (GUILayout.Button("07.1 动态速度"))
				{
					Test_07_1_DynamicSpeed();
				}
				if (GUILayout.Button("08. 自动修复"))
				{
					Test_08_AutoRestore();
				}
				if (GUILayout.Button("08.1 删除重下"))
				{
					Test_08_1_DeleteAndRedownload();
				}
				if (GUILayout.Button("08.2 破坏后重启验证初始化修复"))
				{
					Test_08_2_CorruptThenRestart();
				}
				if (GUILayout.Button("08.3 仅触发修复下载"))
				{
					Test_08_3_TriggerRestoreDownload();
				}
				if (GUILayout.Button("09. 失败重试"))
				{
					Test_09_FailRetry();
				}
				if (GUILayout.Button("10. 并发控制"))
				{
					Test_10_ConcurrencyControl();
				}
				if (GUILayout.Button("11. 查询接口"))
				{
					Test_11_QueryAPIs();
				}
				if (GUILayout.Button("12. 压力测试"))
				{
					Test_12_StressTest();
				}
				if (GUILayout.Button("13. 清空列表"))
				{
					Test_13_Clear();
				}
				if (GUILayout.Button("13.1 Shutdown"))
				{
					Test_13_1_Shutdown();
				}
				GUILayout.Space(3f);
				GUIStyle style = new GUIStyle(GUI.skin.button)
				{
					fontStyle = FontStyle.Bold
				};
				if (GUILayout.Button("★ 14. MP4 Demo 端到端（推荐）", style))
				{
					Test_14_MP4DemoEndToEnd();
				}
				GUILayout.Space(5f);
				if (GUILayout.Button("清空日志"))
				{
					_logs.Clear();
				}
				_autoRefresh = GUILayout.Toggle(_autoRefresh, "自动滚动");
				GUILayout.EndArea();
				GUILayout.BeginArea(new Rect(420f, 10f, Screen.width - 430, Screen.height - 20), GUI.skin.box);
				GUILayout.Label("<b>日志</b>", new GUIStyle(GUI.skin.label)
				{
					richText = true,
					fontSize = 14
				});
				_scrollPos = GUILayout.BeginScrollView(_scrollPos);
				foreach (string log in _logs)
				{
					GUILayout.Label(log);
				}
				GUILayout.EndScrollView();
				GUILayout.EndArea();
			}
		}
	}
}
