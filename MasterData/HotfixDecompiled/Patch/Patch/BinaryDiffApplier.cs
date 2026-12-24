namespace Patch
{
	public class BinaryDiffApplier
	{
		public class BinaryDiffApplyResult
		{
			public int PatchSuccessCount;

			public int AddSuccessCount;

			public int FallbackCount;

			public int FailedCount;

			public List<string> FallbackBundles = new List<string>();

			public bool AllSuccess
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(54))
					{
						return WrappersManagerImpl.GetPatch(54).__Gen_Wrap_14(this);
					}
					if (FallbackCount == 0)
					{
						return FailedCount == 0;
					}
					return false;
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass35_0
		{
			public bool allDone;

			internal void <FallbackDownloadViaPuffer>b__0()
			{
				allDone = true;
			}
		}

		[CompilerGenerated]
		private sealed class <ApplyAsync>d__34 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public BinaryDiffApplier <>4__this;

			public string manifestDir;

			private int <total>5__2;

			private int <current>5__3;

			private List<BinaryDiffEntry>.Enumerator <>7__wrap3;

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
			public <ApplyAsync>d__34(int <>1__state)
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
					BinaryDiffApplier binaryDiffApplier = <>4__this;
					switch (num)
					{
					default:
						return false;
					case 0:
					{
						<>1__state = -1;
						string text = binaryDiffApplier.DetectManifest(manifestDir);
						if (string.IsNullOrEmpty(text))
						{
							PatchLog.Info("[BinaryDiffApplier] 未检测到 binary_diff_manifest.json，跳过增量应用");
							return false;
						}
						PatchLog.Info("[BinaryDiffApplier] 检测到增量描述文件: " + text);
						if (!binaryDiffApplier.LoadManifest(text))
						{
							PatchLog.Error("[BinaryDiffApplier] 加载 manifest 失败");
							return false;
						}
						binaryDiffApplier._diffRootDir = Path.GetDirectoryName(text);
						<total>5__2 = binaryDiffApplier._manifest.entries.Count;
						<current>5__3 = 0;
						binaryDiffApplier._patchSuccessCount = 0;
						binaryDiffApplier._addSuccessCount = 0;
						binaryDiffApplier._fallbackCount = 0;
						binaryDiffApplier._failedCount = 0;
						binaryDiffApplier._fallbackBundles.Clear();
						PatchLog.Info($"[BinaryDiffApplier] 开始处理 {<total>5__2} 个条目, 平台: {binaryDiffApplier._manifest.platform}");
						<>7__wrap3 = binaryDiffApplier._manifest.entries.GetEnumerator();
						<>1__state = -3;
						break;
					}
					case 1:
						<>1__state = -3;
						break;
					}
					if (<>7__wrap3.MoveNext())
					{
						BinaryDiffEntry current = <>7__wrap3.Current;
						<current>5__3++;
						binaryDiffApplier.OnProgress?.Invoke(<current>5__3, <total>5__2, current.bundleName);
						bool flag = false;
						string errorMsg = string.Empty;
						if (current.changeType == "modify")
						{
							flag = ((!current.diffFile.EndsWith(".diff")) ? binaryDiffApplier.ApplyModifyFull(current, out errorMsg) : binaryDiffApplier.ApplyModifyDiff(current, out errorMsg));
						}
						else if (current.changeType == "add")
						{
							flag = binaryDiffApplier.ApplyAdd(current, out errorMsg);
						}
						else
						{
							errorMsg = "未知的 changeType: " + current.changeType;
							PatchLog.Warning("[BinaryDiffApplier] " + errorMsg + ", bundle: " + current.bundleName);
						}
						if (!flag)
						{
							PatchLog.Warning("[BinaryDiffApplier] 处理失败，尝试 fallback: " + current.bundleName + ", 原因: " + errorMsg);
							binaryDiffApplier._fallbackBundles.Add(current.bundleName);
							binaryDiffApplier._fallbackCount++;
						}
						else if (current.changeType == "modify")
						{
							binaryDiffApplier._patchSuccessCount++;
						}
						else
						{
							binaryDiffApplier._addSuccessCount++;
						}
						binaryDiffApplier.OnItemResult?.Invoke(current.bundleName, flag, errorMsg);
						<>2__current = null;
						<>1__state = 1;
						return true;
					}
					<>m__Finally1();
					<>7__wrap3 = default;
					if (binaryDiffApplier._fallbackBundles.Count > 0)
					{
						PatchLog.Info($"[BinaryDiffApplier] 有 {binaryDiffApplier._fallbackBundles.Count} 个 bundle 需要 fallback 下载");
						binaryDiffApplier.OnFallbackRequired?.Invoke(new List<string>(binaryDiffApplier._fallbackBundles));
					}
					BinaryDiffApplyResult obj = new BinaryDiffApplyResult
					{
						PatchSuccessCount = binaryDiffApplier._patchSuccessCount,
						AddSuccessCount = binaryDiffApplier._addSuccessCount,
						FallbackCount = binaryDiffApplier._fallbackCount,
						FailedCount = binaryDiffApplier._failedCount,
						FallbackBundles = new List<string>(binaryDiffApplier._fallbackBundles)
					};
					PatchLog.Info($"[BinaryDiffApplier] 处理完成: patch成功={binaryDiffApplier._patchSuccessCount}, add成功={binaryDiffApplier._addSuccessCount}, fallback={binaryDiffApplier._fallbackCount}, 失败={binaryDiffApplier._failedCount}");
					binaryDiffApplier.OnCompleted?.Invoke(obj);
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
				((IDisposable)<>7__wrap3/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[CompilerGenerated]
		private sealed class <FallbackDownloadViaPuffer>d__35 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public List<string> bundleNames;

			public BinaryDiffApplier <>4__this;

			private <>c__DisplayClass35_0 <>8__1;

			private PufferDownloadManager <pufferMgr>5__2;

			private List<PufferDownloadItem> <items>5__3;

			private System.Action <onAllCompleted>5__4;

			private float <timeout>5__5;

			private float <waited>5__6;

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
			public <FallbackDownloadViaPuffer>d__35(int <>1__state)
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
				BinaryDiffApplier binaryDiffApplier = <>4__this;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					<>1__state = -1;
					<waited>5__6 += 0.5f;
					DownloadStatistics statistics = <pufferMgr>5__2.GetStatistics();
					if (statistics.Pending == 0 && statistics.Downloading == 0 && <items>5__3 != null)
					{
						bool flag = true;
						foreach (PufferDownloadItem item in <items>5__3)
						{
							if (!item.IsTerminated)
							{
								flag = false;
								break;
							}
						}
						if (flag)
						{
							goto IL_0258;
						}
					}
				}
				else
				{
					<>1__state = -1;
					<>8__1 = new <>c__DisplayClass35_0();
					if (bundleNames == null || bundleNames.Count == 0)
					{
						return false;
					}
					PatchLog.Info($"[BinaryDiffApplier] 开始 Puffer fallback 下载 {bundleNames.Count} 个 bundle");
					<pufferMgr>5__2 = PufferDownloadManager.Instance;
					if (!<pufferMgr>5__2.IsInitialized)
					{
						PatchLog.Error("[BinaryDiffApplier] PufferDownloadManager 未初始化，无法 fallback 下载");
						binaryDiffApplier._failedCount += bundleNames.Count;
						return false;
					}
					List<string> list = new List<string>();
					foreach (string item2 in bundleNames)
					{
						string text = binaryDiffApplier.ResolvePufferGamePath(item2);
						list.Add(text);
						PatchLog.Info("[BinaryDiffApplier] fallback gamePath: " + item2 + " → " + text);
					}
					<items>5__3 = <pufferMgr>5__2.AddBatchToDownloadList(list, "binary_diff_fallback", 10);
					int num2 = ((<items>5__3 != null) ? <items>5__3.Count : 0);
					PatchLog.Info($"[BinaryDiffApplier] 已添加 {num2}/{list.Count} 个文件到 Puffer 下载列表");
					<>8__1.allDone = false;
					<onAllCompleted>5__4 = () =>
					{
						<>8__1.allDone = true;
					};
					<pufferMgr>5__2.OnAllCompleted += <onAllCompleted>5__4;
					<timeout>5__5 = 300f;
					<waited>5__6 = 0f;
				}
				if (!<>8__1.allDone && <waited>5__6 < <timeout>5__5)
				{
					<>2__current = new WaitForSeconds(0.5f);
					<>1__state = 1;
					return true;
				}
				goto IL_0258;
				IL_0258:
				<pufferMgr>5__2.OnAllCompleted -= <onAllCompleted>5__4;
				int num3 = 0;
				int num4 = 0;
				if (<items>5__3 != null)
				{
					foreach (PufferDownloadItem item3 in <items>5__3)
					{
						if (item3.State == DownloadItemState.Completed)
						{
							if (binaryDiffApplier.CopyPufferFileToResUpdate(item3.GamePath))
							{
								num3++;
								continue;
							}
							num4++;
							PatchLog.Error("[BinaryDiffApplier] Puffer fallback 复制/校验失败: " + item3.GamePath);
						}
						else
						{
							num4++;
							PatchLog.Error($"[BinaryDiffApplier] Puffer fallback 下载失败: {item3.GamePath}, state={item3.State}, err={item3.ErrorMsg}");
						}
					}
				}
				PatchLog.Info($"[BinaryDiffApplier] Puffer fallback 完成: 成功={num3}, 失败={num4}");
				binaryDiffApplier._failedCount += num4;
				if (num3 > 0)
				{
					binaryDiffApplier._fallbackCount -= num3;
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

		public int MaxPatchRetryCount = 2;

		public int PatchCacheMemoryMB = 8;

		public int PatchThreadNum = 1;

		private readonly string _platformDir;

		private readonly string _aaStreamingRoot;

		private readonly string _resPlatformDir;

		private readonly string _resNoPlatformDir;

		private readonly string _downloadPlatformDir;

		private BinaryDiffManifest _manifest;

		private string _diffRootDir;

		private readonly List<string> _fallbackBundles = new List<string>();

		private readonly Dictionary<string, BinaryDiffEntry> _entryByBundle = new Dictionary<string, BinaryDiffEntry>(StringComparer.OrdinalIgnoreCase);

		private int _patchSuccessCount;

		private int _addSuccessCount;

		private int _fallbackCount;

		private int _failedCount;

		public int FailedCount
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1))
				{
					return WrappersManagerImpl.GetPatch(1).__Gen_Wrap_1(this);
				}
				return _failedCount;
			}
		}

		public event Action<int, int, string> OnProgress;

		public event Action<string, bool, string> OnItemResult;

		public event Action<List<string>> OnFallbackRequired;

		public event Action<BinaryDiffApplyResult> OnCompleted;

		public BinaryDiffApplier()
		{
			_platformDir = PatchPathLayout.PlatformDir;
			_aaStreamingRoot = Addressables.RuntimePath;
			_resPlatformDir = PatchPathLayout.ReadResPlatform;
			_resNoPlatformDir = PatchPathLayout.AppVersionRoot;
			_downloadPlatformDir = PatchPathLayout.DownloadPlatform;
		}

		public List<string> GetFallbackBundles()
		{
			if (WrappersManagerImpl.IsPatched(0))
			{
				return WrappersManagerImpl.GetPatch(0).__Gen_Wrap_0(this);
			}
			return new List<string>(_fallbackBundles);
		}

		public string DetectManifest(string manifestDir = null)
		{
			if (WrappersManagerImpl.IsPatched(2))
			{
				return WrappersManagerImpl.GetPatch(2).__Gen_Wrap_2(this, manifestDir);
			}
			string text = Path.Combine(manifestDir ?? _resNoPlatformDir, "binary_diff_manifest.json");
			if (!File.Exists(text))
			{
				return null;
			}
			return text;
		}

		[IteratorStateMachine(typeof(<ApplyAsync>d__34))]
		public IEnumerator ApplyAsync(string manifestDir = null)
		{
			if (WrappersManagerImpl.IsPatched(3))
			{
				return WrappersManagerImpl.GetPatch(3).__Gen_Wrap_12(this, manifestDir);
			}
			return new <ApplyAsync>d__34(0)
			{
				<>4__this = this,
				manifestDir = manifestDir
			};
		}

		[IteratorStateMachine(typeof(<FallbackDownloadViaPuffer>d__35))]
		public IEnumerator FallbackDownloadViaPuffer(List<string> bundleNames)
		{
			if (WrappersManagerImpl.IsPatched(29))
			{
				return WrappersManagerImpl.GetPatch(29).__Gen_Wrap_12(this, bundleNames);
			}
			return new <FallbackDownloadViaPuffer>d__35(0)
			{
				<>4__this = this,
				bundleNames = bundleNames
			};
		}

		private bool LoadManifest(string manifestPath)
		{
			if (WrappersManagerImpl.IsPatched(10))
			{
				return WrappersManagerImpl.GetPatch(10).__Gen_Wrap_5(this, manifestPath);
			}
			try
			{
				string value = File.ReadAllText(manifestPath);
				_manifest = JsonConvert.DeserializeObject<BinaryDiffManifest>(value);
				if (_manifest == null || _manifest.entries == null)
				{
					PatchLog.Error("[BinaryDiffApplier] manifest 反序列化结果为空");
					return false;
				}
				PatchLog.Info($"[BinaryDiffApplier] Manifest 加载成功: 旧版本={_manifest.oldVersion}, 新版本={_manifest.newVersion}, 平台={_manifest.platform}, 条目数={_manifest.entries.Count}");
				_entryByBundle.Clear();
				foreach (BinaryDiffEntry entry in _manifest.entries)
				{
					if (entry != null && !string.IsNullOrEmpty(entry.bundleName))
					{
						_entryByBundle[entry.bundleName] = entry;
					}
				}
				return true;
			}
			catch (Exception ex)
			{
				PatchLog.Error("[BinaryDiffApplier] 加载 manifest 异常: " + ex.Message);
				return false;
			}
		}

		private bool ApplyModifyDiff(BinaryDiffEntry entry, out string errorMsg)
		{
			if (WrappersManagerImpl.IsPatched(12))
			{
				return WrappersManagerImpl.GetPatch(12).__Gen_Wrap_10(this, entry, out errorMsg);
			}
			errorMsg = string.Empty;
			string text = (string.IsNullOrEmpty(entry.oldBundleName) ? entry.bundleName : entry.oldBundleName);
			string text2 = FindExistingBundlePath(text, entry.noPlatform);
			if (string.IsNullOrEmpty(text2))
			{
				errorMsg = "旧文件不存在: " + text;
				return false;
			}
			string text3 = Path.Combine(entry.noPlatform ? _resNoPlatformDir : _resPlatformDir, entry.diffFile);
			if (!File.Exists(text3))
			{
				errorMsg = "diff 文件不存在: " + text3;
				return false;
			}
			string newBundleOutputPath = GetNewBundleOutputPath(entry.bundleName, entry.noPlatform);
			string directoryName = Path.GetDirectoryName(newBundleOutputPath);
			if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			bool flag = false;
			int num = 0;
			string text4 = string.Empty;
			while (num <= MaxPatchRetryCount && !flag)
			{
				if (num > 0)
				{
					PatchLog.Info($"[BinaryDiffApplier] 重试 patch ({num}/{MaxPatchRetryCount}): {entry.bundleName}");
				}
				string text5 = newBundleOutputPath + ".tmp";
				SafeDeleteFile(text5);
				if (!HDiffPatchNative.Patch(text2, text3, text5, PatchCacheMemoryMB, PatchThreadNum))
				{
					text4 = "Patch 执行失败";
					SafeDeleteFile(text5);
					num++;
					continue;
				}
				if (!HDiffPatchNative.VerifyPatchResult(text5, entry.newFileHash, entry.newSize))
				{
					text4 = "Patch 还原文件校验失败(MD5/Size不匹配)";
					SafeDeleteFile(text5);
					num++;
					continue;
				}
				try
				{
					if (File.Exists(newBundleOutputPath))
					{
						File.Delete(newBundleOutputPath);
					}
					File.Move(text5, newBundleOutputPath);
					flag = true;
				}
				catch (Exception ex)
				{
					text4 = "移动 patch 结果失败: " + ex.Message;
					SafeDeleteFile(text5);
					num++;
				}
			}
			if (!flag)
			{
				errorMsg = text4;
				SafeDeleteFile(newBundleOutputPath + ".tmp");
				return false;
			}
			SafeDeleteFile(text3);
			PatchLog.Info("[BinaryDiffApplier] modify(diff) 成功: " + entry.bundleName);
			return true;
		}

		private bool ApplyModifyFull(BinaryDiffEntry entry, out string errorMsg)
		{
			if (WrappersManagerImpl.IsPatched(23))
			{
				return WrappersManagerImpl.GetPatch(23).__Gen_Wrap_10(this, entry, out errorMsg);
			}
			errorMsg = string.Empty;
			string newBundleOutputPath = GetNewBundleOutputPath(entry.bundleName, entry.noPlatform);
			if (!File.Exists(newBundleOutputPath))
			{
				errorMsg = "全量文件不存在(Dolphin未解压到位): " + newBundleOutputPath;
				return false;
			}
			if (!VerifyOutputFile(newBundleOutputPath, entry.newFileHash, entry.newSize))
			{
				errorMsg = "全量文件校验失败";
				return false;
			}
			PatchLog.Info("[BinaryDiffApplier] modify(full) 成功: " + entry.bundleName);
			return true;
		}

		private bool ApplyAdd(BinaryDiffEntry entry, out string errorMsg)
		{
			if (WrappersManagerImpl.IsPatched(25))
			{
				return WrappersManagerImpl.GetPatch(25).__Gen_Wrap_10(this, entry, out errorMsg);
			}
			errorMsg = string.Empty;
			string newBundleOutputPath = GetNewBundleOutputPath(entry.bundleName, entry.noPlatform);
			if (!File.Exists(newBundleOutputPath))
			{
				errorMsg = "新增文件不存在(Dolphin未解压到位): " + newBundleOutputPath;
				return false;
			}
			if (!VerifyOutputFile(newBundleOutputPath, entry.newFileHash, entry.newSize))
			{
				errorMsg = "新增文件校验失败";
				return false;
			}
			PatchLog.Info("[BinaryDiffApplier] add 成功: " + entry.bundleName);
			return true;
		}

		private string FindExistingBundlePath(string bundleName, bool noPlatform = false)
		{
			if (WrappersManagerImpl.IsPatched(13))
			{
				return WrappersManagerImpl.GetPatch(13).__Gen_Wrap_6(this, bundleName, noPlatform);
			}
			if (noPlatform)
			{
				string text = Path.Combine(_resNoPlatformDir, bundleName);
				if (File.Exists(text))
				{
					return text;
				}
				string text2 = Path.Combine(_aaStreamingRoot, bundleName);
				if (File.Exists(text2))
				{
					return text2;
				}
				PatchLog.Warning("[BinaryDiffApplier] 未找到旧文件(平台同级): " + bundleName);
				return null;
			}
			string text3 = Path.Combine(_resPlatformDir, bundleName);
			if (File.Exists(text3))
			{
				return text3;
			}
			string text4 = Path.Combine(_aaStreamingRoot, _platformDir, bundleName);
			if (File.Exists(text4))
			{
				return text4;
			}
			PatchLog.Warning("[BinaryDiffApplier] 未找到旧 bundle: " + bundleName);
			return null;
		}

		private string GetNewBundleOutputPath(string bundleName, bool noPlatform = false)
		{
			if (WrappersManagerImpl.IsPatched(15))
			{
				return WrappersManagerImpl.GetPatch(15).__Gen_Wrap_6(this, bundleName, noPlatform);
			}
			return Path.Combine(noPlatform ? _resNoPlatformDir : _resPlatformDir, bundleName);
		}

		private bool VerifyOutputFile(string filePath, string expectedHash, long expectedSize)
		{
			if (WrappersManagerImpl.IsPatched(24))
			{
				return WrappersManagerImpl.GetPatch(24).__Gen_Wrap_11(this, filePath, expectedHash, expectedSize);
			}
			if (!File.Exists(filePath))
			{
				PatchLog.Error("[BinaryDiffApplier] 校验文件不存在: " + filePath);
				return false;
			}
			long length = new FileInfo(filePath).Length;
			if (expectedSize > 0 && length != expectedSize)
			{
				PatchLog.Error($"[BinaryDiffApplier] 文件大小不匹配: expected={expectedSize}, actual={length}, file={filePath}");
				return false;
			}
			if (!string.IsNullOrEmpty(expectedHash))
			{
				string text = HDiffPatchNative.ComputeMD5(filePath);
				if (!string.Equals(text, expectedHash, StringComparison.OrdinalIgnoreCase))
				{
					PatchLog.Error("[BinaryDiffApplier] MD5 不匹配: expected=" + expectedHash + ", actual=" + text + ", file=" + filePath);
					return false;
				}
			}
			return true;
		}

		private string ResolvePufferGamePath(string bundleName)
		{
			if (WrappersManagerImpl.IsPatched(37))
			{
				return WrappersManagerImpl.GetPatch(37).__Gen_Wrap_2(this, bundleName);
			}
			if (_entryByBundle.TryGetValue(bundleName, out var value))
			{
				if (!string.IsNullOrEmpty(value.pufferRelPath))
				{
					return value.pufferRelPath.Replace('\\', '/');
				}
				if (!value.noPlatform)
				{
					return _platformDir + "/" + bundleName;
				}
				return bundleName;
			}
			return _platformDir + "/" + bundleName;
		}

		private bool CopyPufferFileToResUpdate(string gamePath)
		{
			if (WrappersManagerImpl.IsPatched(45))
			{
				return WrappersManagerImpl.GetPatch(45).__Gen_Wrap_5(this, gamePath);
			}
			try
			{
				string text = Path.Combine(PatchPathLayout.PufferRoot, gamePath);
				if (!File.Exists(text))
				{
					PatchLog.Warning("[BinaryDiffApplier] Puffer 下载文件不存在: " + text);
					return false;
				}
				string text2 = gamePath;
				if (text2.StartsWith(_platformDir + "/"))
				{
					text2 = text2.Substring(_platformDir.Length + 1);
				}
				_entryByBundle.TryGetValue(text2, out var value);
				bool noPlatform = value?.noPlatform ?? false;
				string newBundleOutputPath = GetNewBundleOutputPath(text2, noPlatform);
				string directoryName = Path.GetDirectoryName(newBundleOutputPath);
				if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				File.Copy(text, newBundleOutputPath, overwrite: true);
				if (value != null && !VerifyOutputFile(newBundleOutputPath, value.newFileHash, value.newSize))
				{
					PatchLog.Error("[BinaryDiffApplier] Puffer fallback 文件校验失败: " + gamePath);
					return false;
				}
				PatchLog.Info("[BinaryDiffApplier] Puffer fallback 文件已复制: " + gamePath + " → " + newBundleOutputPath);
				return true;
			}
			catch (Exception ex)
			{
				PatchLog.Error("[BinaryDiffApplier] Puffer fallback 文件复制失败: " + gamePath + ", " + ex.Message);
				return false;
			}
		}

		public void CleanupAfterApplySuccess()
		{
			if (WrappersManagerImpl.IsPatched(51))
			{
				WrappersManagerImpl.GetPatch(51).__Gen_Wrap_4(this);
			}
			else if (_failedCount > 0)
			{
				PatchLog.Warning($"[BinaryDiffApplier] 存在 {_failedCount} 个失败项，保留 manifest/diff 供下次重试，跳过清理");
			}
			else
			{
				CleanupDiffFiles();
			}
		}

		private void CleanupDiffFiles()
		{
			if (WrappersManagerImpl.IsPatched(52))
			{
				WrappersManagerImpl.GetPatch(52).__Gen_Wrap_4(this);
				return;
			}
			try
			{
				if (_manifest != null && _manifest.entries != null)
				{
					foreach (BinaryDiffEntry entry in _manifest.entries)
					{
						if (entry.changeType == "modify" && entry.diffFile != null && entry.diffFile.EndsWith(".diff"))
						{
							SafeDeleteFile(Path.Combine(entry.noPlatform ? _resNoPlatformDir : _resPlatformDir, entry.diffFile));
						}
					}
				}
				SafeDeleteFile(Path.Combine(_resNoPlatformDir, "binary_diff_manifest.json"));
				PatchLog.Info("[BinaryDiffApplier] diff 临时文件清理完成（保留最终 bundle/catalog）");
			}
			catch (Exception ex)
			{
				PatchLog.Warning("[BinaryDiffApplier] 清理 diff 文件时异常: " + ex.Message);
			}
		}

		private static void SafeDeleteFile(string filePath)
		{
			if (WrappersManagerImpl.IsPatched(16))
			{
				WrappersManagerImpl.GetPatch(16).__Gen_Wrap_4(filePath);
				return;
			}
			try
			{
				if (File.Exists(filePath))
				{
					File.Delete(filePath);
				}
			}
			catch
			{
			}
		}

		private static void TryDeleteEmptyDirectory(string dir)
		{
			if (WrappersManagerImpl.IsPatched(53))
			{
				WrappersManagerImpl.GetPatch(53).__Gen_Wrap_4(dir);
				return;
			}
			try
			{
				if (Directory.Exists(dir) && Directory.GetFileSystemEntries(dir).Length == 0)
				{
					Directory.Delete(dir);
				}
			}
			catch
			{
			}
		}
	}
}
