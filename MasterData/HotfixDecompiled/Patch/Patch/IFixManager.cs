namespace Patch
{
	public class IFixManager
	{
		[CompilerGenerated]
		private sealed class <DownloadAsync>d__21 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public IFixCdnPatch patch;

			private string <localPath>5__2;

			private UnityWebRequest <req>5__3;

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
			public <DownloadAsync>d__21(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = <>1__state;
				if (num == -3 || num == 1)
				{
					try
					{
					}
					finally
					{
						<>m__Finally1();
					}
				}
			}

			private bool MoveNext()
			{
				bool result;
				try
				{
					switch (<>1__state)
					{
					default:
						result = false;
						break;
					case 0:
						<>1__state = -1;
						<localPath>5__2 = patch.LocalPath;
						if (File.Exists(<localPath>5__2))
						{
							PatchLog.Info("[IFixManager] 本地已存在 patch，跳过下载: " + <localPath>5__2);
							result = false;
							break;
						}
						<req>5__3 = UnityWebRequest.Get(patch.Url);
						<>1__state = -3;
						<req>5__3.timeout = DownloadTimeoutSeconds;
						<req>5__3.SetRequestHeader("Cache-Control", "no-cache");
						<>2__current = <req>5__3.SendWebRequest();
						<>1__state = 1;
						result = true;
						break;
					case 1:
						<>1__state = -3;
						if (!IsResultSuccess(<req>5__3))
						{
							PatchLog.Warning($"[IFixManager] 下载失败 code={<req>5__3.responseCode}, err={<req>5__3.error}, url={patch.Url}");
							result = false;
						}
						else
						{
							byte[] data = <req>5__3.downloadHandler.data;
							if (data != null && data.Length != 0)
							{
								bool flag = WriteBytesAtomic(<localPath>5__2, data);
								PatchLog.Info($"[IFixManager] 下载完成 size={data.Length}, wrote={flag}, path={<localPath>5__2}");
								<>m__Finally1();
								<req>5__3 = null;
								result = false;
								break;
							}
							PatchLog.Warning("[IFixManager] 下载内容为空 url=" + patch.Url);
							result = false;
						}
						<>m__Finally1();
						break;
					}
				}
				catch
				{
					//try-fault
					((IDisposable)this).Dispose();
					throw;
				}
				return result;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				<>1__state = -1;
				if (<req>5__3 != null)
				{
					((IDisposable)<req>5__3).Dispose();
				}
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[CompilerGenerated]
		private sealed class <RefreshFromCdnAsync>d__19 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public IFixManager <>4__this;

			public Action<int> onCompleted;

			private List<IFixCdnPatch> <patches>5__2;

			private List<IFixCdnPatch>.Enumerator <>7__wrap2;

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
			public <RefreshFromCdnAsync>d__19(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = <>1__state;
				if (num == -3 || num == 1)
				{
					try
					{
					}
					finally
					{
						<>m__Finally1();
					}
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = <>1__state;
					IFixManager fixManager = <>4__this;
					switch (num)
					{
					default:
						return false;
					case 0:
						<>1__state = -1;
						<patches>5__2 = s_cdnPatches;
						PatchLog.Info($"[IFixManager] CDN refresh begin, count={<patches>5__2.Count}, dir={PatchPathLayout.IFixPlatformRoot}");
						<>7__wrap2 = <patches>5__2.GetEnumerator();
						<>1__state = -3;
						break;
					case 1:
						<>1__state = -3;
						break;
					}
					if (<>7__wrap2.MoveNext())
					{
						IFixCdnPatch current = <>7__wrap2.Current;
						<>2__current = fixManager.DownloadAsync(current);
						<>1__state = 1;
						return true;
					}
					<>m__Finally1();
					<>7__wrap2 = default;
					int num2 = 0;
					foreach (IFixCdnPatch item in <patches>5__2)
					{
						if (IFixHotPatchService.ApplyPatchFromFile(item.LocalPath))
						{
							num2++;
						}
					}
					PatchLog.Info($"[IFixManager] CDN refresh done, applied={num2}/{<patches>5__2.Count}");
					onCompleted?.Invoke(num2);
					return false;
				}
				catch
				{
					//try-fault
					((IDisposable)this).Dispose();
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				<>1__state = -1;
				((IDisposable)<>7__wrap2/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		private static IFixManager s_Instance;

		public static readonly string[] HotUpdateAssemblies = IFixAssemblies.HotUpdateDistributed;

		public static int DownloadTimeoutSeconds = 15;

		private static string s_cdnUrlCfg;

		private static List<IFixCdnPatch> s_cdnPatches = new List<IFixCdnPatch>();

		public static IFixManager Instance
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(211))
				{
					return WrappersManagerImpl.GetPatch(211).__Gen_Wrap_59();
				}
				return s_Instance ?? (s_Instance = new IFixManager());
			}
		}

		public static bool IsCdnRefreshRunning { get; private set; }

		public static bool IsCdnRefreshFinished { get; private set; }

		public static List<IFixCdnPatch> ParseCdnPatches(string cdnUrlCfg)
		{
			if (WrappersManagerImpl.IsPatched(212))
			{
				return WrappersManagerImpl.GetPatch(212).__Gen_Wrap_60(cdnUrlCfg);
			}
			List<IFixCdnPatch> list = new List<IFixCdnPatch>();
			if (string.IsNullOrEmpty(cdnUrlCfg))
			{
				return list;
			}
			string[] array = cdnUrlCfg.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				string text2 = text.Substring(text.LastIndexOf('/') + 1);
				if (!string.IsNullOrEmpty(text2))
				{
					list.Add(new IFixCdnPatch
					{
						Url = text,
						FileName = text2
					});
				}
			}
			return list;
		}

		public static bool SetCdnUrl(string cdnUrlCfg)
		{
			if (WrappersManagerImpl.IsPatched(213))
			{
				return WrappersManagerImpl.GetPatch(213).__Gen_Wrap_14(cdnUrlCfg);
			}
			if (string.IsNullOrEmpty(cdnUrlCfg))
			{
				return false;
			}
			cdnUrlCfg = cdnUrlCfg.Trim();
			if (string.Equals(cdnUrlCfg, s_cdnUrlCfg, StringComparison.Ordinal))
			{
				return false;
			}
			s_cdnUrlCfg = cdnUrlCfg;
			s_cdnPatches = ParseCdnPatches(cdnUrlCfg);
			return s_cdnPatches.Count > 0;
		}

		public static bool HasCdnPatchOnDisk()
		{
			if (WrappersManagerImpl.IsPatched(214))
			{
				return WrappersManagerImpl.GetPatch(214).__Gen_Wrap_34();
			}
			foreach (IFixCdnPatch s_cdnPatch in s_cdnPatches)
			{
				if (File.Exists(s_cdnPatch.LocalPath))
				{
					return true;
				}
			}
			return false;
		}

		public void StartCdnRefresh(MonoBehaviour coroutineHost, Action<int> onCompleted = null)
		{
			if (WrappersManagerImpl.IsPatched(215))
			{
				WrappersManagerImpl.GetPatch(215).__Gen_Wrap_63(this, coroutineHost, onCompleted);
				return;
			}
			Action<int> onCompleted2 = onCompleted;
			if (IsCdnRefreshRunning)
			{
				PatchLog.Info("[IFixManager] CDN refresh 已在进行中，忽略重复调用");
				return;
			}
			if (coroutineHost == null)
			{
				PatchLog.Error("[IFixManager] StartCdnRefresh 失败：coroutineHost 为空");
				IsCdnRefreshRunning = false;
				IsCdnRefreshFinished = true;
				onCompleted2?.Invoke(0);
				return;
			}
			IsCdnRefreshRunning = true;
			IsCdnRefreshFinished = false;
			coroutineHost.StartCoroutine(RefreshFromCdnAsync((int applied) =>
			{
				IsCdnRefreshRunning = false;
				IsCdnRefreshFinished = true;
				onCompleted2?.Invoke(applied);
			}));
		}

		[IteratorStateMachine(typeof(<RefreshFromCdnAsync>d__19))]
		public IEnumerator RefreshFromCdnAsync(Action<int> onCompleted = null)
		{
			if (WrappersManagerImpl.IsPatched(221))
			{
				return WrappersManagerImpl.GetPatch(221).__Gen_Wrap_12(this, onCompleted);
			}
			return new <RefreshFromCdnAsync>d__19(0)
			{
				<>4__this = this,
				onCompleted = onCompleted
			};
		}

		public int ApplyFromHotUpdatePackage(string appVer = null)
		{
			if (WrappersManagerImpl.IsPatched(239))
			{
				return WrappersManagerImpl.GetPatch(239).__Gen_Wrap_64(this, appVer);
			}
			string patchVer = (string.IsNullOrEmpty(appVer) ? VersionManager.AppVersion : appVer);
			string[] hotUpdateAssemblies = HotUpdateAssemblies;
			int num = 0;
			for (int i = 0; i < hotUpdateAssemblies.Length; i++)
			{
				if (IFixHotPatchService.ApplyPatchFromHotUpdate(hotUpdateAssemblies[i], patchVer))
				{
					num++;
				}
			}
			return num;
		}

		[IteratorStateMachine(typeof(<DownloadAsync>d__21))]
		private IEnumerator DownloadAsync(IFixCdnPatch patch)
		{
			if (WrappersManagerImpl.IsPatched(226))
			{
				return WrappersManagerImpl.GetPatch(226).__Gen_Wrap_62(this, patch);
			}
			return new <DownloadAsync>d__21(0)
			{
				patch = patch
			};
		}

		private static bool IsResultSuccess(UnityWebRequest req)
		{
			if (WrappersManagerImpl.IsPatched(231))
			{
				return WrappersManagerImpl.GetPatch(231).__Gen_Wrap_14(req);
			}
			return req.result == UnityWebRequest.Result.Success;
		}

		private static bool WriteBytesAtomic(string path, byte[] bytes)
		{
			if (WrappersManagerImpl.IsPatched(232))
			{
				return WrappersManagerImpl.GetPatch(232).__Gen_Wrap_5(path, bytes);
			}
			try
			{
				string directoryName = Path.GetDirectoryName(path);
				if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				string text = path + ".tmp";
				File.WriteAllBytes(text, bytes);
				if (File.Exists(path))
				{
					File.Delete(path);
				}
				File.Move(text, path);
				return true;
			}
			catch (Exception ex)
			{
				PatchLog.Error("[IFixManager] 写入失败 " + path + ": " + ex.Message);
				return false;
			}
		}
	}
}
