namespace Patch
{
	public class PatchManager : MonoBehaviour, DolphinCallBackInterface, DolphinDateInterface
	{
		public enum StorageCheckScene
		{
			Program,
			Source,
			Puffer
		}

		[CompilerGenerated]
		private sealed class <ApplyBinaryDiffAndLoadCatalog>d__179 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public PatchManager <>4__this;

			private BinaryDiffApplier <diffApplier>5__2;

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
			public <ApplyBinaryDiffAndLoadCatalog>d__179(int <>1__state)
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
				PatchManager CS$<>8__locals9 = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					<diffApplier>5__2 = new BinaryDiffApplier();
					if (!string.IsNullOrEmpty(<diffApplier>5__2.DetectManifest()))
					{
						PatchLog.Info("[PatchManager] 检测到二进制增量更新包，开始应用...");
						CS$<>8__locals9.SetProgressTip("应用增量更新");
						CS$<>8__locals9.progress.EnterStage(PatchProgressStage.Extract);
						CS$<>8__locals9.progress.ReportStep(2001, -1f);
						<diffApplier>5__2.OnProgress += (int current, int total, string bundleName) =>
						{
							float ratio = ((total > 0) ? ((float)current / (float)total) : 0f);
							CS$<>8__locals9.progress.ReportStep(2001, ratio);
							CS$<>8__locals9.SetProgressTip($"应用增量更新 {current}/{total}: {Path.GetFileName(bundleName)}");
						};
						<diffApplier>5__2.OnItemResult += (string bundleName, bool success, string error) =>
						{
							if (!success)
							{
								PatchLog.Warning("[PatchManager] 增量应用失败: " + bundleName + ", 原因: " + error);
							}
						};
						<>2__current = <diffApplier>5__2.ApplyAsync();
						<>1__state = 1;
						return true;
					}
					PatchLog.Info("[PatchManager] 未检测到二进制增量更新包，跳过");
					goto IL_01b6;
				case 1:
					<>1__state = -1;
					<>2__current = <diffApplier>5__2.FallbackDownloadViaPuffer(<diffApplier>5__2.GetFallbackBundles());
					<>1__state = 2;
					return true;
				case 2:
					<>1__state = -1;
					<diffApplier>5__2.CleanupAfterApplySuccess();
					PatchLog.Info("[PatchManager] 二进制增量更新包应用完成");
					if (<diffApplier>5__2.FailedCount > 0)
					{
						PatchLog.Warning($"[PatchManager] 存在 {<diffApplier>5__2.FailedCount} 个失败项，" + "本次跳过 catalog 切换，保留当前资源版本，下次启动自动重试补齐");
						MSDKBeaconUtil.ReportHotUpdateEnd(success: false, $"diff_apply_failed_{<diffApplier>5__2.FailedCount}");
						IFixManager.Instance.ApplyFromHotUpdatePackage();
						CS$<>8__locals9.progress.EnterStage(PatchProgressStage.Finalize);
						CS$<>8__locals9.progress.CompleteStage();
						CS$<>8__locals9.InitGame(hasAAInitialized: true);
						return false;
					}
					goto IL_01b6;
				case 3:
					{
						<>1__state = -1;
						return false;
					}
					IL_01b6:
					IFixManager.Instance.ApplyFromHotUpdatePackage();
					<>2__current = CS$<>8__locals9.LoadCustomCatalog();
					<>1__state = 3;
					return true;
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
		private sealed class <CheckBundlesIntegrity>d__163 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public List<BundleVerifyEntry> mismatched;

			public PatchManager <>4__this;

			private string <rootDir>5__2;

			private int <total>5__3;

			private int <checkedCount>5__4;

			private List<BundleVerifyEntry>.Enumerator <>7__wrap4;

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
			public <CheckBundlesIntegrity>d__163(int <>1__state)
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
					PatchManager patchManager = <>4__this;
					switch (num)
					{
					default:
						return false;
					case 0:
					{
						<>1__state = -1;
						if (mismatched == null)
						{
							return false;
						}
						mismatched.Clear();
						string verifyManifestPath = patchManager.GetVerifyManifestPath();
						BundleVerifyManifest bundleVerifyManifest = patchManager.LoadVerifyManifest(verifyManifestPath);
						if (bundleVerifyManifest == null)
						{
							PatchLog.Warning("[BundleVerify] 无有效描述文件，跳过校验");
							return false;
						}
						<rootDir>5__2 = patchManager.GetVerifyBundleRootDir();
						<total>5__3 = bundleVerifyManifest.bundles.Count;
						<checkedCount>5__4 = 0;
						PatchLog.Info($"[BundleVerify] 开始校验 {<total>5__3} 个 bundle, 目录: {<rootDir>5__2}");
						<>7__wrap4 = bundleVerifyManifest.bundles.GetEnumerator();
						<>1__state = -3;
						break;
					}
					case 1:
						<>1__state = -3;
						break;
					}
					while (<>7__wrap4.MoveNext())
					{
						BundleVerifyEntry current = <>7__wrap4.Current;
						<checkedCount>5__4++;
						if (current == null || string.IsNullOrEmpty(current.bundleName))
						{
							continue;
						}
						string text = Path.Combine(<rootDir>5__2, current.bundleName);
						if (!File.Exists(text))
						{
							PatchLog.Warning("[BundleVerify] 缺失: " + current.bundleName);
							mismatched.Add(current);
						}
						else
						{
							bool flag;
							if (!(flag = current.size <= 0 || new FileInfo(text).Length == current.size))
							{
								PatchLog.Warning("[BundleVerify] 大小不一致: " + current.bundleName);
							}
							else if (!string.IsNullOrEmpty(current.hash))
							{
								string text2 = HDiffPatchNative.ComputeMD5(text);
								flag = string.Equals(text2, current.hash, StringComparison.OrdinalIgnoreCase);
								if (!flag)
								{
									PatchLog.Warning("[BundleVerify] hash 不一致: " + current.bundleName + ", expected=" + current.hash + ", actual=" + text2);
								}
							}
							if (!flag)
							{
								mismatched.Add(current);
							}
						}
						if (<checkedCount>5__4 % 4 == 0)
						{
							<>2__current = null;
							<>1__state = 1;
							return true;
						}
					}
					<>m__Finally1();
					<>7__wrap4 = default;
					PatchLog.Info($"[BundleVerify] 校验完成: 共 {<total>5__3} 个, 不一致 {mismatched.Count} 个");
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
				((IDisposable)<>7__wrap4/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[CompilerGenerated]
		private sealed class <DestroyPatchUIRoutine>d__86 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public PatchManager <>4__this;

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
			public <DestroyPatchUIRoutine>d__86(int <>1__state)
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
				PatchManager patchManager = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					if (!PatchOptions.EnableSkipPatch && patchManager.uiInstance != null)
					{
						UnityEngine.Object.Destroy(patchManager.uiInstance.gameObject);
						patchManager.uiInstance = null;
						try
						{
							ShaderPreloader_OnStart instance = ShaderPreloader_OnStart.GetInstance();
							if (instance != null)
							{
								instance.PauseShaderWarmup();
								instance.DoDestroy();
							}
						}
						catch (Exception ex)
						{
							PatchLog.Error("[PatchManager] DestroyPatchUI 销毁底包预热实例异常（继续释放资源）: " + ex);
						}
					}
					<>2__current = null;
					<>1__state = 1;
					return true;
				case 1:
				{
					<>1__state = -1;
					patchManager.releaseAllAssets();
					AsyncOperation asyncOperation = Resources.UnloadUnusedAssets();
					if (asyncOperation != null)
					{
						<>2__current = asyncOperation;
						<>1__state = 2;
						return true;
					}
					break;
				}
				case 2:
					<>1__state = -1;
					break;
				}
				PatchLog.Info("[PatchManager] PatchUI resources released and unloaded, hot-update assets can be loaded now");
				UnityEngine.Object.Destroy(patchManager.gameObject);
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
		private sealed class <DownloadBundles>d__165 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public List<BundleVerifyEntry> list;

			public string targetDir;

			private List<BundleVerifyEntry>.Enumerator <>7__wrap1;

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
			public <DownloadBundles>d__165(int <>1__state)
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
					switch (<>1__state)
					{
					default:
						return false;
					case 0:
						<>1__state = -1;
						if (list == null || list.Count == 0)
						{
							return false;
						}
						PatchLog.Info($"[BundleVerify] 待下载 {list.Count} 个 bundle -> {targetDir}");
						<>7__wrap1 = list.GetEnumerator();
						<>1__state = -3;
						break;
					case 1:
						<>1__state = -3;
						break;
					}
					if (<>7__wrap1.MoveNext())
					{
						BundleVerifyEntry current = <>7__wrap1.Current;
						PatchLog.Info("[BundleVerify] (TODO 下载) " + current.bundleName + " <- " + current.cdnUrl);
						<>2__current = null;
						<>1__state = 1;
						return true;
					}
					<>m__Finally1();
					<>7__wrap1 = default;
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
				((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[CompilerGenerated]
		private sealed class <EnqueuePendingPufferFilesCo>d__107 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public PatchManager <>4__this;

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
			public <EnqueuePendingPufferFilesCo>d__107(int <>1__state)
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
				PatchManager CS$<>8__locals17 = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					<>2__current = null;
					<>1__state = 1;
					return true;
				case 1:
				{
					<>1__state = -1;
					int num2 = ((CS$<>8__locals17.pendingPufferFiles != null) ? CS$<>8__locals17.pendingPufferFiles.Count : 0);
					PatchLog.Info($"[VGamePuffer] EnqueuePendingPufferFilesCo, collected file count={num2}");
					if (num2 == 0)
					{
						PatchLog.Warning("[VGamePuffer] puffer file list empty，判定为该渠道未发布对应 Puffer 资源，跳过 Puffer 直接进入 catalog 流程");
						CS$<>8__locals17.SkipPufferAndContinue("该渠道未发布对应 Puffer 资源（清单为空）");
						return false;
					}
					List<string> list = new List<string>(CS$<>8__locals17.pendingPufferFiles);
					CS$<>8__locals17.pufferItemsEnqueued = list.Count;
					CS$<>8__locals17.pufferMgr.AddBatchToDownloadList(list, "puffer_source");
					DownloadStatistics statistics = CS$<>8__locals17.pufferMgr.GetStatistics();
					int num3 = statistics.Pending + statistics.Downloading + statistics.Failed;
					PatchLog.Info($"[VGamePuffer] enqueued: total={statistics.Total}, completed={statistics.Completed}, notReady={num3}, totalSize={statistics.TotalSize}, downloadedSize={statistics.DownloadedSize}");
					if (num3 == 0)
					{
						PatchLog.Info($"[VGamePuffer] all resources already ready (total={statistics.Total}), skip network download");
						CS$<>8__locals17.OnPufferAllCompleted();
						return false;
					}
					PatchLog.Info($"[VGamePuffer] need download: total={statistics.Total}, ready={statistics.Completed}, notReady={num3}");
					long updateResouceSize = (long)((statistics.TotalSize > statistics.DownloadedSize) ? (statistics.TotalSize - statistics.DownloadedSize) : 0);
					if (!CS$<>8__locals17.CheckStorageSizeIsEnough(updateResouceSize, StorageCheckScene.Puffer))
					{
						CS$<>8__locals17.pufferMgr.CancelAll();
						CS$<>8__locals17.UnbindPufferEvents();
						CS$<>8__locals17.pufferSourceUpdating = false;
						return false;
					}
					if (Application.internetReachability != NetworkReachability.ReachableViaLocalAreaNetwork)
					{
						string msg = $"检测到新资源，需更新文件数: {num3}个，当前使用的网络非 Wifi 网络，是否继续下载？ 点击确认继续下载，点击取消退出游戏！";
						CS$<>8__locals17.uiInstance.ShowTipMessage("提示", msg, () =>
						{
							CS$<>8__locals17.ResetLoadingBar(showBar: true);
							CS$<>8__locals17.uiInstance.OnNeedShowNoticeTip(NoticeDefineType.BeforeLogin);
						}, () =>
						{
							Application.Quit();
						});
					}
					else
					{
						CS$<>8__locals17.ResetLoadingBar(showBar: true);
						CS$<>8__locals17.uiInstance.OnNeedShowNoticeTip(NoticeDefineType.BeforeLogin);
					}
					return false;
				}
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
		private sealed class <InitEnterLoginGame>d__84 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public bool hasAAInitialized;

			public PatchManager <>4__this;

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
			public <InitEnterLoginGame>d__84(int <>1__state)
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
				PatchManager patchManager = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					if (!hasAAInitialized)
					{
						AsyncOperationHandle<IResourceLocator> asyncOperationHandle = Addressables.InitializeAsync(autoReleaseHandle: true);
						<>2__current = asyncOperationHandle;
						<>1__state = 1;
						return true;
					}
					break;
				case 1:
					<>1__state = -1;
					<>2__current = null;
					<>1__state = 2;
					return true;
				case 2:
					<>1__state = -1;
					break;
				}
				MSDKBeaconUtil.ReportHotUpdateEnd(success: true);
				if (patchManager.onAfterPatch != null)
				{
					patchManager.onAfterPatch(string.Empty);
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
		private sealed class <LoadCustomCatalog>d__180 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public PatchManager <>4__this;

			private AsyncOperationHandle<IResourceLocator> <handle>5__2;

			private IResourceLocator <newLocator>5__3;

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
			public <LoadCustomCatalog>d__180(int <>1__state)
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
				PatchManager patchManager = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
				{
					<>1__state = -1;
					string text = patchManager.ResolvePatchCatalog();
					PatchLog.Info("[LoadCustomCatalog] patch catalogPath: " + (text ?? "<none>"));
					hotUpdatePathMap.Clear();
					patchManager.progress.EnterStage(PatchProgressStage.Finalize);
					patchManager.progress.ReportStep(2002, -1f);
					patchManager.SetProgressTip("加载资源配置");
					if (!string.IsNullOrEmpty(text) && File.Exists(text))
					{
						<handle>5__2 = Addressables.LoadContentCatalogAsync(text);
						<>2__current = <handle>5__2;
						<>1__state = 1;
						return true;
					}
					PatchLog.Info("[LoadCustomCatalog] ResPuffer/ResUpdate 下均无 catalog_patch.json，本次无资源热更，直接用底包 catalog");
					break;
				}
				case 1:
					<>1__state = -1;
					if (<handle>5__2.Status == AsyncOperationStatus.Succeeded)
					{
						<newLocator>5__3 = <handle>5__2.Result;
						PatchLog.Info("[LoadCustomCatalog] patch Catalog loaded, LocatorId: " + <newLocator>5__3.LocatorId);
						<>2__current = patchManager.UnloadBaseBundlesBeforeCatalogSwitchCo();
						<>1__state = 2;
						return true;
					}
					PatchLog.Warning("[LoadCustomCatalog] patch Catalog加载失败, Status: " + <handle>5__2.Status);
					MSDKBeaconUtil.ReportHotUpdateEnd(success: false, "catalog_load_failed");
					if (<handle>5__2.OperationException != null)
					{
						PatchLog.Warning("[LoadCustomCatalog] patch 异常: " + <handle>5__2.OperationException.Message);
					}
					goto IL_01dc;
				case 2:
					{
						<>1__state = -1;
						VersionManager.ChangeFirstResourceLocators(<newLocator>5__3);
						PatchLog.Info("[LoadCustomCatalog] patch ChangeFirstResourceLocators done（patch > 底包）");
						VersionManager.RedirectBaseLocatorBundlesToPatch(<newLocator>5__3);
						aaPrefix = (Addressables.RuntimePath + "/").Replace("\\", "/");
						PatchLog.Info("[LoadCustomCatalog] patch Catalog更新成功, aaPrefix: " + aaPrefix);
						<newLocator>5__3 = null;
						goto IL_01dc;
					}
					IL_01dc:
					<handle>5__2 = default;
					break;
				}
				patchManager.progress.CompleteStage();
				patchManager.InitGame(hasAAInitialized: true);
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
		private sealed class <SourceUpdateAfterIFixReadyCo>d__16 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public PatchManager <>4__this;

			private float <begin>5__2;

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
			public <SourceUpdateAfterIFixReadyCo>d__16(int <>1__state)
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
				PatchManager patchManager = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					<begin>5__2 = Time.realtimeSinceStartup;
					break;
				case 1:
					<>1__state = -1;
					break;
				}
				if (IFixManager.IsCdnRefreshRunning)
				{
					if (!(Time.realtimeSinceStartup - <begin>5__2 > 3f))
					{
						<>2__current = null;
						<>1__state = 1;
						return true;
					}
					PatchLog.Warning($"[PatchManager] 等待 IFix CDN Apply 超时({3f}s)，" + "继续执行 SourceUpdate（本次 IFix patch 可能不生效）");
				}
				patchManager.SourceUpdate();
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
		private sealed class <StartPufferAfterDolphinCo>d__97 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public PatchManager <>4__this;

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
			public <StartPufferAfterDolphinCo>d__97(int <>1__state)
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
				PatchManager patchManager = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					<>2__current = null;
					<>1__state = 1;
					return true;
				case 1:
					<>1__state = -1;
					patchManager.SourceUpdateByPuffer();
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
		private sealed class <UnloadBaseBundlesBeforeCatalogSwitchCo>d__59 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public PatchManager <>4__this;

			private int <releasedCount>5__2;

			private AssetBundleUnloadOperation[] <unloadingOps>5__3;

			private AssetBundleUnloadOperation[] <>7__wrap3;

			private int <>7__wrap4;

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
			public <UnloadBaseBundlesBeforeCatalogSwitchCo>d__59(int <>1__state)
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
				PatchManager patchManager = <>4__this;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					<>1__state = -1;
					goto IL_0192;
				}
				<>1__state = -1;
				ShaderPreloader_OnStart instance = ShaderPreloader_OnStart.GetInstance();
				if (instance != null)
				{
					try
					{
						instance.PauseShaderWarmup();
						instance.DoDestroy();
					}
					catch (Exception ex)
					{
						PatchLog.Error("[LoadCustomCatalog] 销毁底包预热实例异常（继续切 catalog）: " + ex);
					}
				}
				PatchLog.Info("[LoadCustomCatalog] 底包 shader 预热已停止，预热实例已销毁（交给热更侧正式预热）");
				<releasedCount>5__2 = 0;
				for (int num2 = patchManager.AAhandlerPathList.Count - 1; num2 >= 0; num2--)
				{
					if (!(patchManager.AAhandlerPathList[num2] == "Patch/PatchUI_New.prefab"))
					{
						if (num2 < patchManager.AAhandlerList.Count)
						{
							AsyncOperationHandle handle = patchManager.AAhandlerList[num2];
							if (handle.IsValid())
							{
								try
								{
									Addressables.Release(handle);
									<releasedCount>5__2++;
								}
								catch (Exception ex2)
								{
									PatchLog.Error("[LoadCustomCatalog] Release 异常 path=" + patchManager.AAhandlerPathList[num2] + " ex=" + ex2.Message);
								}
							}
							patchManager.AAhandlerList.RemoveAt(num2);
						}
						patchManager.AAhandlerPathList.RemoveAt(num2);
					}
				}
				<unloadingOps>5__3 = AssetBundleProvider.UnloadingBundles.Values.ToArray();
				<>7__wrap3 = <unloadingOps>5__3;
				<>7__wrap4 = 0;
				goto IL_01a0;
				IL_01a0:
				if (<>7__wrap4 < <>7__wrap3.Length)
				{
					AssetBundleUnloadOperation assetBundleUnloadOperation = <>7__wrap3[<>7__wrap4];
					if (assetBundleUnloadOperation != null && !assetBundleUnloadOperation.isDone)
					{
						<>2__current = assetBundleUnloadOperation;
						<>1__state = 1;
						return true;
					}
					goto IL_0192;
				}
				<>7__wrap3 = null;
				PatchLog.Info($"[LoadCustomCatalog] 底包 AB 卸载完成: releasedHandles={<releasedCount>5__2}, waitedUnloadOps={<unloadingOps>5__3.Length}");
				return false;
				IL_0192:
				<>7__wrap4++;
				goto IL_01a0;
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
		private sealed class <VerifyAndRepairBundles>d__164 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public PatchManager <>4__this;

			private List<BundleVerifyEntry> <mismatched>5__2;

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
			public <VerifyAndRepairBundles>d__164(int <>1__state)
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
				PatchManager patchManager = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					<mismatched>5__2 = new List<BundleVerifyEntry>();
					<>2__current = patchManager.CheckBundlesIntegrity(<mismatched>5__2);
					<>1__state = 1;
					return true;
				case 1:
					<>1__state = -1;
					if (<mismatched>5__2.Count == 0)
					{
						PatchLog.Info("[BundleVerify] 全部 bundle 校验通过，无需修复");
						return false;
					}
					PatchLog.Info($"[BundleVerify] 有 {<mismatched>5__2.Count} 个 bundle 需要重新下载");
					<>2__current = patchManager.DownloadBundles(<mismatched>5__2, patchManager.GetVerifyBundleRootDir());
					<>1__state = 2;
					return true;
				case 2:
					<>1__state = -1;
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

		private const float IFixReadyWaitTimeoutSeconds = 3f;

		private const string IFixPatchCdnUrlKey = "IFix_Patch_CdnUrl";

		private const int HeaderKeyLength = 32;

		public const bool HeaderEncryptionSupported = true;

		private const string DOPHIN_UPDATEURL = "download.714456880-1-1.gcloudsvcs.com";

		private const string DOPHIN_PRE_UPDATEURL = "pre-download.714456880-1-2.gcloudsvcs.com";

		private static readonly uint UPDATECHANNELID_DEV = 1976793586u;

		private static readonly uint UPDATECHANNELID_PUB = 1976793586u;

		private bool isOpen = true;

		private bool hadInit;

		private bool isUpdating;

		private bool exitUpdate;

		private bool appReadyBeginRes;

		private bool IsShaderPreload;

		private readonly PatchProgressTracker progress = new PatchProgressTracker();

		private string lastProgressTip = string.Empty;

		private string displayedTip = string.Empty;

		private bool isRepairMode;

		private bool repairSourceUpdateStarted;

		private bool repairFlowAdvanced;

		private DolphinFactory factory;

		private DolphinMgrInterface mgr;

		private Vector2 initOffsetMax;

		public static Action<bool> onInitLoadingBar;

		public static Action<bool> onShowTip;

		public static Action<float, bool> onUpdateBar;

		public static Action<string> onUpdateTip;

		public Action<string> onAfterPatch;

		private string isFirstStartTag = "IsFirstStart";

		private string installedVersion = "InstalledVersion";

		private PatchUI uiInstance;

		private List<AsyncOperationHandle> AAhandlerList = new List<AsyncOperationHandle>();

		private List<string> AAhandlerPathList = new List<string>();

		private Camera uiCamera;

		private GameObject _warmupPrefab;

		private const string PatchUIPrefabPath = "Patch/PatchUI_New.prefab";

		private const string HotUpdateRootDir = "ResUpdate";

		private const string PufferRootDir = "ResPuffer";

		private static string aaPrefix = "";

		private static Dictionary<string, string> hotUpdatePathMap = new Dictionary<string, string>();

		public static bool VerbosePathLog = false;

		private const string PatchCatalogFileName = "catalog_patch.json";

		private static readonly string[] StallDots = new string[4] { "", ".", "..", "..." };

		private int lastStallDotCount = -1;

		private PufferDownloadManager pufferMgr;

		private bool pufferSourceUpdating;

		private HashSet<string> pendingPufferFiles;

		private int pufferItemsEnqueued;

		private const long StorageExtraReserveBytes = 104857600L;

		private const string TestFlightHomeUrl = "itms-beta://";

		private const bool CloseOnUpdateClick = true;

		private IIPSMobileVersionCallBack.VERSIONSTAGE lastVersionState;

		private static readonly HashSet<IIPSMobileVersionCallBack.VERSIONSTAGE> ExtractLikeStages = new HashSet<IIPSMobileVersionCallBack.VERSIONSTAGE>
		{
			IIPSMobileVersionCallBack.VERSIONSTAGE.VS_SourceExtract,
			IIPSMobileVersionCallBack.VERSIONSTAGE.VS_SourceExtract_QTCVFSDB,
			IIPSMobileVersionCallBack.VERSIONSTAGE.VS_SourceExtractPredownloadPatch,
			IIPSMobileVersionCallBack.VERSIONSTAGE.VS_ExtractData,
			IIPSMobileVersionCallBack.VERSIONSTAGE.VS_FirstExtract,
			IIPSMobileVersionCallBack.VERSIONSTAGE.VS_FullUpdate_Extract,
			IIPSMobileVersionCallBack.VERSIONSTAGE.VS_FileDiff_ExtractFullFile,
			IIPSMobileVersionCallBack.VERSIONSTAGE.VS_MergeData,
			IIPSMobileVersionCallBack.VERSIONSTAGE.VS_MergeIFS,
			IIPSMobileVersionCallBack.VERSIONSTAGE.VS_FileDiff_MergeDiff,
			IIPSMobileVersionCallBack.VERSIONSTAGE.VS_RestoreIFS,
			IIPSMobileVersionCallBack.VERSIONSTAGE.VS_FileDiff_RetoreFullIfs,
			IIPSMobileVersionCallBack.VERSIONSTAGE.VS_ApkUpdateMergeDiff,
			IIPSMobileVersionCallBack.VERSIONSTAGE.VS_CreateApk
		};

		private const float HighFreqRefreshInterval = 1f;

		private float lastDownloadTipTime = float.NegativeInfinity;

		private float lastProgressLogTime = float.NegativeInfinity;

		private bool shaderCacheChecked;

		private string m_ApkPath = string.Empty;

		private const int VerifyBundlesPerFrame = 4;

		private const string DownloadTempFolderName = "gm_temp";

		private const uint GmChannelID = 1933225090u;

		private const string GmDownloadMarkerFileName = "downloadfinish.txt";

		private const string GmHasCopyMarkerFileName = "hasCopy.txt";

		private bool isNeedDownloadGm;

		private bool skipDownloadGM;

		public static bool HeaderKeyReady { get; private set; }

		public PatchUI InterceptUi
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(313))
				{
					return WrappersManagerImpl.GetPatch(313).__Gen_Wrap_85(this);
				}
				return uiInstance;
			}
		}

		public string platformDir
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(510))
				{
					return WrappersManagerImpl.GetPatch(510).__Gen_Wrap_8(this);
				}
				return GetPlatformDirName();
			}
		}

		public static void TestIFix()
		{
			if (WrappersManagerImpl.IsPatched(346))
			{
				WrappersManagerImpl.GetPatch(346).__Gen_Wrap_17();
			}
			else
			{
				UnityEngine.Debug.Log("[IFixTest] this is the PATCH console (PatchManager.TestIFix)");
			}
		}

		private void TryRefreshIFixPatchFromDolphin(NewVersionInfo info)
		{
			if (WrappersManagerImpl.IsPatched(347))
			{
				WrappersManagerImpl.GetPatch(347).__Gen_Wrap_95(this, info);
				return;
			}
			string text = PatchCustomConfig.GetString(PatchCustomConfig.ParseCustomDic(info.userDefineStr), "IFix_Patch_CdnUrl");
			if (IFixManager.SetCdnUrl(text))
			{
				PatchLog.Info("[PatchManager] 取到 Dolphin 配置的 IFix_Patch_CdnUrl=" + text + $" (isCurrentNewest={info.isCurrentNewest}, versionStr={info.versionStr})，开始拉取 CDN patch");
				IFixManager.Instance.StartCdnRefresh(this, (int applied) =>
				{
					PatchLog.Info($"[PatchManager] IFix CDN 下载+Apply 完成, applied={applied}");
					RefreshVersionText();
				});
			}
		}

		private void TryApplyBundleHeaderKeyFromDolphin(NewVersionInfo info)
		{
			if (WrappersManagerImpl.IsPatched(356))
			{
				WrappersManagerImpl.GetPatch(356).__Gen_Wrap_95(this, info);
				return;
			}
			if (HeaderKeyReady)
			{
				PatchLog.Info("[PatchManager][ABCrypto] 密钥已生效过，跳过重复设置");
				return;
			}
			Dictionary<string, object> dictionary = PatchCustomConfig.ParseCustomDic(info.userDefineStr);
			PatchLog.Info("[PatchManager][ABCrypto] 解析 Dolphin 下发内容，字段数=" + ((dictionary == null) ? "null(解析失败)" : dictionary.Count.ToString()));
			string text = PatchCustomConfig.GetString(dictionary, "abHeaderKey");
			if (string.IsNullOrEmpty(text))
			{
				PatchLog.Warning("[PatchManager][ABCrypto] Dolphin 下发内容中没有 abHeaderKey，加密的 AB 将无法加载");
				return;
			}
			byte[] array = PatchCustomConfig.HexToBytes(text);
			if (array == null || array.Length != 32)
			{
				PatchLog.Error($"[PatchManager][ABCrypto] abHeaderKey 非法，期望 {32} 字节 hex，" + $"实际长度={array?.Length ?? (-1)}");
				return;
			}
			try
			{
				AssetBundle.SetHeaderEncryptionKey(array);
			}
			catch (Exception ex)
			{
				PatchLog.Error("[PatchManager][ABCrypto] SetHeaderEncryptionKey 失败: " + ex.Message);
				return;
			}
			HeaderKeyReady = true;
			PatchLog.Info("[PatchManager][ABCrypto] AB header 密钥已生效，" + $"长度={array.Length} 字节，指纹={HeaderKeyFingerprint(array)}");
		}

		private static string HeaderKeyFingerprint(byte[] key)
		{
			if (WrappersManagerImpl.IsPatched(359))
			{
				return WrappersManagerImpl.GetPatch(359).__Gen_Wrap_8(key);
			}
			if (key == null || key.Length < 4)
			{
				return "<invalid>";
			}
			return $"{key[0]:X2}{key[1]:X2}..{key[key.Length - 2]:X2}{key[key.Length - 1]:X2}({key.Length})";
		}

		private bool EnsureHeaderKeyReady(string stage)
		{
			if (WrappersManagerImpl.IsPatched(360))
			{
				return WrappersManagerImpl.GetPatch(360).__Gen_Wrap_5(this, stage);
			}
			if (HeaderKeyReady)
			{
				PatchLog.Info("[PatchManager][ABCrypto] 密钥已就绪，放行。stage=" + stage);
				return true;
			}
			if (PatchOptions.EnableSkipPatch)
			{
				PatchLog.Info("[PatchManager][ABCrypto] EnableSkipPatch，跳过 AB header 密钥校验。stage=" + stage);
				return true;
			}
			PatchLog.Error("[PatchManager][ABCrypto] AB header 密钥未生效，阻断资源加载。stage=" + stage);
			ShowTipMessage("提示", "资源初始化失败，请检查网络后重启游戏", () =>
			{
				Application.Quit();
			}, "确定");
			return false;
		}

		private void TryApplyDllPackKeyFromDolphin(NewVersionInfo info)
		{
			if (WrappersManagerImpl.IsPatched(378))
			{
				WrappersManagerImpl.GetPatch(378).__Gen_Wrap_95(this, info);
			}
			else
			{
				if (DllPackCrypto.KeyReady)
				{
					return;
				}
				string text = PatchCustomConfig.GetString(PatchCustomConfig.ParseCustomDic(info.userDefineStr), "dllPackKey");
				if (string.IsNullOrEmpty(text))
				{
					PatchLog.Warning("[PatchManager] Dolphin 下发内容中没有 dllPackKey，dll 容器将沿用内置占位密钥（解不开正式容器）");
					return;
				}
				byte[] array = DllPackCrypto.ParseHexKey(text);
				if (array == null)
				{
					PatchLog.Error($"[PatchManager] dllPackKey 非法，期望 {32} 字节 hex");
				}
				else
				{
					DllPackCrypto.SetKey(array);
				}
			}
		}

		private bool EnsureDllPackReady(string stage)
		{
			if (WrappersManagerImpl.IsPatched(379))
			{
				return WrappersManagerImpl.GetPatch(379).__Gen_Wrap_5(this, stage);
			}
			if (PatchOptions.EnableSkipPatch)
			{
				return true;
			}
			if (!DllPackLoader.HasUnreadableLayers)
			{
				return true;
			}
			PatchLog.Error("[PatchManager] dll 容器无法解开，阻断启动。stage=" + stage + ", " + $"密钥来源={DllPackCrypto.KeySource}");
			ShowTipMessage("提示", "版本未开通，请稍后重试或联系客服", () =>
			{
				Application.Quit();
			}, "确定");
			return false;
		}

		private void RefreshVersionText()
		{
			if (WrappersManagerImpl.IsPatched(349))
			{
				WrappersManagerImpl.GetPatch(349).__Gen_Wrap_4(this);
			}
			else if (!(uiInstance == null))
			{
				uiInstance.SetVersionText();
			}
		}

		[IteratorStateMachine(typeof(<SourceUpdateAfterIFixReadyCo>d__16))]
		private IEnumerator SourceUpdateAfterIFixReadyCo()
		{
			if (WrappersManagerImpl.IsPatched(380))
			{
				return WrappersManagerImpl.GetPatch(380).__Gen_Wrap_22(this);
			}
			return new <SourceUpdateAfterIFixReadyCo>d__16(0)
			{
				<>4__this = this
			};
		}

		private void ConfigureProgressSteps()
		{
			if (WrappersManagerImpl.IsPatched(401))
			{
				WrappersManagerImpl.GetPatch(401).__Gen_Wrap_4(this);
				return;
			}
			progress.ConfigureStep(69, 0f, 0.2f);
			progress.ConfigureStep(91, 0.2f, 0.25f);
			progress.ConfigureStep(92, 0.45f, 0.3f);
			progress.ConfigureStep(93, 0.75f, 0.25f);
			progress.ConfigureStep(1001, 0f, 0.5f);
			progress.ConfigureStep(1002, 0.5f, 0.5f);
			progress.ConfigureStep(2001, 0f, 0.6f);
			progress.ConfigureStep(2002, 0.6f, 0.4f);
		}

		[IDTag(1)]
		private void ShowTipMessage(string title, string msg, UnityAction leftCallBack = null, UnityAction rightCallBack = null, string leftBtnLabel = "确定", string rightBtnLabel = "取消")
		{
			if (WrappersManagerImpl.IsPatched(396))
			{
				WrappersManagerImpl.GetPatch(396).__Gen_Wrap_97(this, title, msg, leftCallBack, rightCallBack, leftBtnLabel, rightBtnLabel);
			}
			else if (uiInstance == null)
			{
				PatchLog.Error("[PatchManager] uiInstance 为空，无法弹窗，降级强制退出。title=" + title + ", msg=" + msg);
			}
			else
			{
				uiInstance.ShowTipMessage(title, msg, leftCallBack, rightCallBack, leftBtnLabel, rightBtnLabel);
			}
		}

		[IDTag(0)]
		private void ShowTipMessage(string title, string msg, UnityAction callback = null, string btnLabel = "确定")
		{
			if (WrappersManagerImpl.IsPatched(377))
			{
				WrappersManagerImpl.GetPatch(377).__Gen_Wrap_65(this, title, msg, callback, btnLabel);
			}
			else if (uiInstance == null)
			{
				PatchLog.Error("[PatchManager] uiInstance 为空，无法弹窗，降级强制退出。title=" + title + ", msg=" + msg);
			}
			else
			{
				uiInstance.ShowTipMessage(title, msg, callback, btnLabel);
			}
		}

		[IDTag(2)]
		private void ShowTipMessage(string title, string msg, ButtonInfo[] buttons)
		{
			if (WrappersManagerImpl.IsPatched(403))
			{
				WrappersManagerImpl.GetPatch(403).__Gen_Wrap_21(this, title, msg, buttons);
			}
			else if (uiInstance == null)
			{
				PatchLog.Error("[PatchManager] uiInstance 为空，无法弹窗，降级强制退出。title=" + title + ", msg=" + msg);
			}
			else
			{
				uiInstance.ShowTipMessage(title, msg, buttons);
			}
		}

		private static void RegisterPathTransform()
		{
			if (WrappersManagerImpl.IsPatched(404))
			{
				WrappersManagerImpl.GetPatch(404).__Gen_Wrap_17();
				return;
			}
			aaPrefix = (Addressables.RuntimePath + "/").Replace("\\", "/");
			Addressables.InternalIdTransformFunc = TransformResourcePath;
		}

		private void Start()
		{
			if (WrappersManagerImpl.IsPatched(412))
			{
				WrappersManagerImpl.GetPatch(412).__Gen_Wrap_4(this);
				return;
			}
			PatchLog.Initialize(LogLevel.Info, enableFileLog: true);
			ConfigureProgressSteps();
			PatchLog.Info($"[PatchManager] 加载路径日志开关 EnableLoadPathLog = {VerbosePathLog = (PatchPathLayout.EnableLoadLog = PatchOptions.EnableLoadPathLog)}");
			PatchPathLayout.Init();
			PatchPathLayout.MigrateLatestAppVersionDir();
			PatchPathLayout.EnsureHotUpdateRoots();
			HDiffPatchNative.EnableNativeAndroid = true;
			GCloudCore.Instance.Initialize();
			int gCLOUD_GAME_ID = PatchOptions.GCLOUD_GAME_ID;
			string gCLOUD_GAME_KEY = PatchOptions.GCLOUD_GAME_KEY;
			InitializeInfo initInfo = new InitializeInfo(gCLOUD_GAME_ID, gCLOUD_GAME_KEY);
			IGCloud.Instance.Initialize(initInfo);
			if (GameOptions.EnableDebug)
			{
				IGCloud.Instance.SetLogger(LogPriority.Debug, null);
			}
			else
			{
				IGCloud.Instance.SetLogger(LogPriority.Error, null);
			}
			MSDK.isDebug = GameOptions.EnableDebug;
			MSDK.Init();
			if (GameOptions.MSDKChaneEnvEnable)
			{
				string text = (GameOptions.MSDKFormal ? "https://itop.qq.com" : "https://hktest.itop.qq.com");
				MSDKTools.UpdateConfig(new Dictionary<string, string> { { "MSDK_URL", text } });
				PatchLog.Info("[PatchManager] MSDK 已切换为:" + text);
			}
			RegisterPathTransform();
			if (!PatchOptions.EnableSkipPatch)
			{
				onUpdateTip = (Action<string>)Delegate.Combine(onUpdateTip, (Action<string>)((string tip) =>
				{
					if (uiInstance != null)
					{
						uiInstance.setTips(tip);
					}
				}));
				onShowTip = (Action<bool>)Delegate.Combine(onShowTip, (Action<bool>)((bool show) =>
				{
					if (uiInstance != null)
					{
						uiInstance.showTip(show);
					}
				}));
				onUpdateBar = (Action<float, bool>)Delegate.Combine(onUpdateBar, new Action<float, bool>(SetLoadingBar));
				GameObject gameObject = loadAASyncSafe<GameObject>("Patch/PatchUI_New.prefab");
				if (gameObject != null)
				{
					GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject);
					uiInstance = gameObject2.GetComponent<PatchUI>();
					uiInstance.Init(this);
					uiInstance.SetVersionText();
				}
				else
				{
					PatchLog.Error("[PatchManager]  PPatchUI_New.prefab load fail");
				}
			}
			Init();
			if (uiCamera != null)
			{
				SetUICamera(uiCamera);
			}
		}

		public uint GetUpdateChannelID()
		{
			if (WrappersManagerImpl.IsPatched(508))
			{
				return WrappersManagerImpl.GetPatch(508).__Gen_Wrap_68(this);
			}
			if (PatchOptions.OverridePatchChannel != 0)
			{
				return PatchOptions.OverridePatchChannel;
			}
			return UPDATECHANNELID_PUB;
		}

		private void DelayShaderPreloader()
		{
			if (WrappersManagerImpl.IsPatched(385))
			{
				WrappersManagerImpl.GetPatch(385).__Gen_Wrap_4(this);
			}
			else
			{
				if (IsShaderPreload)
				{
					return;
				}
				IsShaderPreload = true;
				try
				{
					AsyncOperationHandle<GameObject> handle = Addressables.InstantiateAsync("ShaderCollection/ShaderVariantsPrefab.prefab");
					handle.WaitForCompletion();
					_warmupPrefab = handle.Result;
					if (_warmupPrefab != null)
					{
						ShaderPreloader_OnStart.Instance.PreloadCommonShader(_warmupPrefab);
						return;
					}
					PatchLog.Error("[PatchManager] 底包预热 prefab 加载失败，跳过预热");
					if (handle.IsValid())
					{
						Addressables.Release(handle);
					}
				}
				catch (Exception ex)
				{
					PatchLog.Error("[PatchManager] DelayShaderPreloader 失败，跳过预热继续资源更新: " + ex.Message + "\n" + ex.StackTrace);
					try
					{
						if (_warmupPrefab != null)
						{
							Addressables.ReleaseInstance(_warmupPrefab);
						}
					}
					catch (Exception ex2)
					{
						PatchLog.Error("[PatchManager] 释放底包预热实例异常: " + ex2.Message);
					}
					_warmupPrefab = null;
				}
			}
		}

		[IteratorStateMachine(typeof(<UnloadBaseBundlesBeforeCatalogSwitchCo>d__59))]
		private IEnumerator UnloadBaseBundlesBeforeCatalogSwitchCo()
		{
			if (WrappersManagerImpl.IsPatched(491))
			{
				return WrappersManagerImpl.GetPatch(491).__Gen_Wrap_22(this);
			}
			return new <UnloadBaseBundlesBeforeCatalogSwitchCo>d__59(0)
			{
				<>4__this = this
			};
		}

		public void SetUICamera(Camera cam)
		{
			if (WrappersManagerImpl.IsPatched(507))
			{
				WrappersManagerImpl.GetPatch(507).__Gen_Wrap_3(this, cam);
				return;
			}
			if (!hadInit)
			{
				uiCamera = cam;
				return;
			}
			Canvas component = uiInstance.GetComponent<Canvas>();
			component.renderMode = RenderMode.ScreenSpaceCamera;
			component.worldCamera = cam;
		}

		private T loadAASyncSafe<T>(string path) where T : UnityEngine.Object
		{
			try
			{
				AsyncOperationHandle<T> asyncOperationHandle = Addressables.LoadAssetAsync<T>(path);
				AAhandlerList.Add(asyncOperationHandle);
				AAhandlerPathList.Add(path);
				asyncOperationHandle.WaitForCompletion();
				if (asyncOperationHandle.Status == AsyncOperationStatus.Succeeded && asyncOperationHandle.Result != null)
				{
					return asyncOperationHandle.Result;
				}
				PatchLog.Error("[loadAA] load aa fail path=" + path + " status=" + asyncOperationHandle.Status.ToString() + " ex=" + ((asyncOperationHandle.OperationException != null) ? asyncOperationHandle.OperationException.Message : "<none>"));
				return null;
			}
			catch (Exception ex)
			{
				PatchLog.Error("[loadAA] load aa Exception path=" + path + " ex=" + ex.Message);
				return null;
			}
		}

		private void releaseAllAssets()
		{
			if (WrappersManagerImpl.IsPatched(509))
			{
				WrappersManagerImpl.GetPatch(509).__Gen_Wrap_4(this);
				return;
			}
			if (_warmupPrefab != null)
			{
				Addressables.ReleaseInstance(_warmupPrefab);
				_warmupPrefab = null;
			}
			for (int i = 0; i < AAhandlerList.Count; i++)
			{
				string text = ((i < AAhandlerPathList.Count) ? AAhandlerPathList[i] : "<unknown>");
				AsyncOperationHandle handle = AAhandlerList[i];
				try
				{
					if (!handle.IsValid())
					{
						PatchLog.Info("[releaseAllAssets][" + i + "] SKIP  path=" + text + " 释放前 handle 已失效（重复 Release 或加载失败）");
					}
					else
					{
						Addressables.Release(handle);
					}
				}
				catch (Exception ex)
				{
					PatchLog.Error("[releaseAllAssets] Release 异常 index=" + i + " ex=" + ex.Message);
				}
			}
			AAhandlerList.Clear();
			AAhandlerPathList.Clear();
		}

		private static string GetPlatformDirName()
		{
			if (WrappersManagerImpl.IsPatched(407))
			{
				return WrappersManagerImpl.GetPatch(407).__Gen_Wrap_19();
			}
			return "Android";
		}

		private static string ToUnityFileUrl(string absolutePath)
		{
			if (WrappersManagerImpl.IsPatched(411))
			{
				return WrappersManagerImpl.GetPatch(411).__Gen_Wrap_8(absolutePath);
			}
			if (string.IsNullOrEmpty(absolutePath))
			{
				return absolutePath;
			}
			try
			{
				return new Uri(absolutePath).AbsoluteUri;
			}
			catch
			{
				return "file:///" + absolutePath.Replace("\\", "/");
			}
		}

		private static string TransformResourcePath(IResourceLocation location)
		{
			if (WrappersManagerImpl.IsPatched(405))
			{
				return WrappersManagerImpl.GetPatch(405).__Gen_Wrap_8(location);
			}
			string internalId = location.InternalId;
			internalId = internalId.Replace('\\', '/');
			bool flag = location.ProviderId == typeof(AssetBundleProvider).FullName;
			if (internalId.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || internalId.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
			{
				if (!hotUpdatePathMap.TryGetValue(internalId, out var value))
				{
					string text = new Uri(internalId).AbsolutePath.TrimStart('/');
					value = ResolveHotUpdateFile(text, flag);
					hotUpdatePathMap[internalId] = value;
					PatchLog.Info("[TransformPath][REMOTE] relativePath='" + text + "' | resolved='" + (value ?? "<null>") + "'");
				}
				if (!string.IsNullOrEmpty(value))
				{
					string text2 = (flag ? ToUnityFileUrl(value) : value);
					if (VerbosePathLog)
					{
						PatchLog.Info("[TransformPath][remote][" + (flag ? "bundle" : "file") + "] 命中热更: " + Path.GetFileName(value) + " <= " + internalId + " => " + text2);
					}
					return text2;
				}
				if (VerbosePathLog)
				{
					PatchLog.Info("[TransformPath][remote][" + (flag ? "bundle" : "file") + "] 未命中热更, 走原始地址(CDN/底包): " + location.InternalId);
				}
				return location.InternalId;
			}
			if (!internalId.StartsWith(aaPrefix, StringComparison.OrdinalIgnoreCase))
			{
				return location.InternalId;
			}
			string relativePath = internalId.Replace(aaPrefix, "");
			if (!hotUpdatePathMap.TryGetValue(internalId, out var value2))
			{
				value2 = ResolveHotUpdateFile(relativePath, flag);
				hotUpdatePathMap[internalId] = value2;
			}
			if (!string.IsNullOrEmpty(value2))
			{
				if (flag)
				{
					return "file:///" + value2.Replace("\\", "/");
				}
				return value2;
			}
			return location.InternalId;
		}

		private static string ResolveHotUpdateFile(string relativePath, bool isAABundle = false)
		{
			if (WrappersManagerImpl.IsPatched(406))
			{
				return WrappersManagerImpl.GetPatch(406).__Gen_Wrap_100(relativePath, isAABundle);
			}
			if (string.IsNullOrEmpty(relativePath))
			{
				return null;
			}
			relativePath = relativePath.Replace('\\', '/');
			string text = GetPlatformDirName() + "/";
			if (relativePath.StartsWith(text, StringComparison.OrdinalIgnoreCase))
			{
				relativePath = relativePath.Substring(text.Length);
			}
			return PatchPathLayout.GetReadPath(relativePath, isAABundle);
		}

		private string ResolvePatchCatalog()
		{
			if (WrappersManagerImpl.IsPatched(489))
			{
				return WrappersManagerImpl.GetPatch(489).__Gen_Wrap_8(this);
			}
			return PatchPathLayout.GetReadPathNoPlatform("catalog_patch.json");
		}

		private void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(511))
			{
				WrappersManagerImpl.GetPatch(511).__Gen_Wrap_4(this);
			}
		}

		private void Init()
		{
			if (WrappersManagerImpl.IsPatched(443))
			{
				WrappersManagerImpl.GetPatch(443).__Gen_Wrap_4(this);
				return;
			}
			isUpdating = false;
			exitUpdate = false;
			ResetLoadingBar(showBar: true);
			SetProgressTip("检测资源中");
			GameUpdateAndBegin();
		}

		private void Update()
		{
			if (WrappersManagerImpl.IsPatched(512))
			{
				WrappersManagerImpl.GetPatch(512).__Gen_Wrap_4(this);
			}
			else if (!PatchOptions.EnableSkipPatch && hadInit)
			{
				if (isUpdating && mgr != null)
				{
					mgr.DriveUpdateService();
				}
				if (exitUpdate && isUpdating && mgr != null)
				{
					mgr.StopUpdateService();
					ResetParam();
				}
				if (appReadyBeginRes)
				{
					appReadyBeginRes = false;
					StartCoroutine(SourceUpdateAfterIFixReadyCo());
				}
				progress.Tick(Time.unscaledDeltaTime);
				onUpdateBar?.Invoke(progress.Display, arg2: true);
				RefreshStallTip();
			}
		}

		private void RefreshStallTip()
		{
			if (WrappersManagerImpl.IsPatched(516))
			{
				WrappersManagerImpl.GetPatch(516).__Gen_Wrap_4(this);
			}
			else if (progress.Stage == PatchProgressStage.Download)
			{
				ExitStallTip();
			}
			else if (!progress.IsStalled)
			{
				ExitStallTip();
			}
			else if (!string.IsNullOrEmpty(lastProgressTip))
			{
				int num = (int)(Time.unscaledTime * 2f) % 4;
				if (num != lastStallDotCount)
				{
					lastStallDotCount = num;
					ApplyTipText(lastProgressTip + StallDots[num]);
				}
			}
		}

		private void ExitStallTip()
		{
			if (WrappersManagerImpl.IsPatched(518))
			{
				WrappersManagerImpl.GetPatch(518).__Gen_Wrap_4(this);
			}
			else if (lastStallDotCount >= 0)
			{
				lastStallDotCount = -1;
				lastDownloadTipTime = float.NegativeInfinity;
			}
		}

		private void InitGame(bool hasAAInitialized = false)
		{
			if (WrappersManagerImpl.IsPatched(477))
			{
				WrappersManagerImpl.GetPatch(477).__Gen_Wrap_103(this, hasAAInitialized);
			}
			else if (EnsureHeaderKeyReady("InitGame") && EnsureDllPackReady("InitGame"))
			{
				PlayerPrefs.SetInt("UpdateOver", 0);
				StartCoroutine(InitEnterLoginGame(hasAAInitialized));
			}
		}

		[IteratorStateMachine(typeof(<InitEnterLoginGame>d__84))]
		private IEnumerator InitEnterLoginGame(bool hasAAInitialized)
		{
			if (WrappersManagerImpl.IsPatched(478))
			{
				return WrappersManagerImpl.GetPatch(478).__Gen_Wrap_112(this, hasAAInitialized);
			}
			return new <InitEnterLoginGame>d__84(0)
			{
				<>4__this = this,
				hasAAInitialized = hasAAInitialized
			};
		}

		public void DestroyPatchUI()
		{
			if (WrappersManagerImpl.IsPatched(520))
			{
				WrappersManagerImpl.GetPatch(520).__Gen_Wrap_4(this);
				return;
			}
			PatchLog.Info("[PatchManager] DestroyPatchUI called, destroying PatchUI");
			StartCoroutine(DestroyPatchUIRoutine());
		}

		[IteratorStateMachine(typeof(<DestroyPatchUIRoutine>d__86))]
		private IEnumerator DestroyPatchUIRoutine()
		{
			if (WrappersManagerImpl.IsPatched(521))
			{
				return WrappersManagerImpl.GetPatch(521).__Gen_Wrap_22(this);
			}
			return new <DestroyPatchUIRoutine>d__86(0)
			{
				<>4__this = this
			};
		}

		private void GameUpdateAndBegin()
		{
			if (WrappersManagerImpl.IsPatched(447))
			{
				WrappersManagerImpl.GetPatch(447).__Gen_Wrap_4(this);
				return;
			}
			hadInit = true;
			MSDKBeaconUtil.ReportHotUpdateStart();
			CheckAndRepairResIfNeeded();
			if (PatchOptions.EnableClearPatch)
			{
				ClearPatchDirectory();
			}
			if (!PatchOptions.EnableSkipPatch)
			{
				if (!PatchOptions.EnableClearPatch)
				{
					ClearOldPatch();
				}
				AppUpdate();
			}
			else
			{
				BeginAdressableCatalogUpdate();
			}
		}

		private void CheckAndRepairResIfNeeded()
		{
			if (WrappersManagerImpl.IsPatched(448))
			{
				WrappersManagerImpl.GetPatch(448).__Gen_Wrap_4(this);
			}
			else if (PatchOptions.EnableResLoadRepair && ResLoadRepairFlag.IsResLoadFailed())
			{
				PatchLog.Info("[PatchManager][Repair] 检测到资源加载失败标志，本次 SourceUpdate 将切换为 Dolphin 资源修复模式(SourceCheckAndSync)");
				isRepairMode = true;
				SetProgressTip("检测到资源异常，正在修复中");
			}
		}

		private static bool IsSourceUpdateType(GCloud.Dolphin.UpdateType updateType)
		{
			if (WrappersManagerImpl.IsPatched(528))
			{
				return WrappersManagerImpl.GetPatch(528).__Gen_Wrap_115(updateType);
			}
			if (updateType == GCloud.Dolphin.UpdateType.UpdateType_Source || (uint)(updateType - 3) <= 3u)
			{
				return true;
			}
			return false;
		}

		private void FinishRepairIfNeeded(string reason)
		{
			if (WrappersManagerImpl.IsPatched(529))
			{
				WrappersManagerImpl.GetPatch(529).__Gen_Wrap_3(this, reason);
			}
			else if (isRepairMode)
			{
				PatchLog.Info("[PatchManager][Repair] 资源修复结束(" + reason + ")，清除资源加载失败标志");
				ResLoadRepairFlag.ClearResLoadFailed();
				isRepairMode = false;
				repairSourceUpdateStarted = false;
			}
		}

		private void ClearOldPatch()
		{
			if (WrappersManagerImpl.IsPatched(451))
			{
				WrappersManagerImpl.GetPatch(451).__Gen_Wrap_4(this);
				return;
			}
			string currentProgramVersion = GetCurrentProgramVersion();
			string currentSourceVersion = GetCurrentSourceVersion();
			if (currentProgramVersion.Split(".")[0] != currentSourceVersion.Split(".")[0])
			{
				PatchLog.Info("版本不一致，程序版本：" + currentProgramVersion + "，源版本：" + currentSourceVersion);
				ClearPatchDirectory();
			}
			else
			{
				PatchLog.Info("程序版本和源版本一致，无需删除补丁文件.");
			}
		}

		private void ClearPatchDirectory()
		{
			if (WrappersManagerImpl.IsPatched(449))
			{
				WrappersManagerImpl.GetPatch(449).__Gen_Wrap_4(this);
				return;
			}
			DeleteDirectorySafe(PatchPathLayout.Root, "ResUpdate");
			DeleteDirectorySafe(PatchPathLayout.PufferRoot, "ResPuffer");
			PatchPathLayout.EnsureHotUpdateRoots();
		}

		private bool DeleteDirectorySafe(string dirPath, string tag)
		{
			if (WrappersManagerImpl.IsPatched(450))
			{
				return WrappersManagerImpl.GetPatch(450).__Gen_Wrap_51(this, dirPath, tag);
			}
			if (!Directory.Exists(dirPath))
			{
				PatchLog.Info("[" + tag + "] 目录不存在，无需删除: " + dirPath);
				return true;
			}
			try
			{
				Directory.Delete(dirPath, recursive: true);
				PatchLog.Info("[" + tag + "] 目录已删除: " + dirPath);
				return true;
			}
			catch (Exception ex)
			{
				PatchLog.Warning("[" + tag + "] 整目录删除失败(" + ex.Message + ")，降级为逐文件删除");
			}
			PatchLog.Info("[" + tag + "] 目录已逐文件清空: " + dirPath);
			return true;
		}

		private void AppUpdate()
		{
			if (WrappersManagerImpl.IsPatched(454))
			{
				WrappersManagerImpl.GetPatch(454).__Gen_Wrap_4(this);
				return;
			}
			PatchLog.Info("[VGameDolphin] AppUpdate()-1");
			factory = new DolphinFactory();
			mgr = factory.CreateDolphinMgr(this, this);
			UpdateInitInfo updateInitInfo = new UpdateInitInfo();
			updateInitInfo.connectorType = 2;
			updateInitInfo.updateInitType = UpdateInitType.UpdateInitType_OnlyProgram;
			PatchLog.Info("[VGameDolphin] AppUpdate()-2");
			if (File.Exists(Path.Combine(Application.persistentDataPath, "predownloadtest.txt")))
			{
				updateInitInfo.gameUpdateUrl = "pre-download.714456880-1-2.gcloudsvcs.com";
			}
			else
			{
				updateInitInfo.gameUpdateUrl = (PatchOptions.DolphinPrePublish ? "pre-download.714456880-1-2.gcloudsvcs.com" : "download.714456880-1-1.gcloudsvcs.com");
			}
			updateInitInfo.updateChannelId = UPDATECHANNELID_PUB;
			updateInitInfo.grayUpdate = PatchOptions.EnablePatchGray;
			if (updateInitInfo.grayUpdate)
			{
				updateInitInfo.userId = PatchOptions.GrayUserName;
			}
			if (PatchOptions.OverridePatchChannel != 0)
			{
				updateInitInfo.updateChannelId = PatchOptions.OverridePatchChannel;
			}
			if (mgr != null)
			{
				PatchLog.Info("StartAppUpdate mgr != null");
				progress.BeginRound();
				mgr.InitUpdateMgr(updateInitInfo, needFirstExtract: false);
				mgr.StartUpdateService();
				isUpdating = true;
			}
			else
			{
				PatchLog.Error("[VGameDolphin] AppUpdate mgr is null, 更新服务初始化失败");
				ShowTipMessage("提示", "更新服务初始化失败，是否重试？", () =>
				{
					AppUpdate();
				}, () =>
				{
					Application.Quit();
				});
			}
		}

		private void SourceUpdate()
		{
			if (WrappersManagerImpl.IsPatched(384))
			{
				WrappersManagerImpl.GetPatch(384).__Gen_Wrap_4(this);
				return;
			}
			PatchLog.Info("[VGameDolphin] Begin SourceUpdate");
			DelayShaderPreloader();
			factory = new DolphinFactory();
			mgr = factory.CreateDolphinMgr(this, this);
			UpdateInitInfo info = new UpdateInitInfo();
			info.connectorType = 2;
			info.updateInitType = UpdateInitType.UpdateInitType_OnlySource;
			PatchLog.Info("[VGameDolphin] AppUpdate()-2");
			if (File.Exists(Path.Combine(Application.persistentDataPath, "VGamepredownloadtest.txt")))
			{
				info.gameUpdateUrl = "pre-download.714456880-1-2.gcloudsvcs.com";
			}
			else
			{
				info.gameUpdateUrl = (PatchOptions.DolphinPrePublish ? "pre-download.714456880-1-2.gcloudsvcs.com" : "download.714456880-1-1.gcloudsvcs.com");
			}
			info.updateChannelId = UPDATECHANNELID_PUB;
			info.grayUpdate = PatchOptions.EnablePatchGray;
			if (info.grayUpdate)
			{
				info.userId = PatchOptions.GrayUserName;
			}
			CheckGmStatusAndTryReady(ref info);
			if (isRepairMode && !isNeedDownloadGm)
			{
				info.updateInitType = UpdateInitType.UpdateInitType_SourceCheckAndSync;
				info.isCheckFileMd5 = true;
				repairSourceUpdateStarted = true;
				repairFlowAdvanced = false;
				PatchLog.Info("[VGameDolphin][Repair] SourceUpdate 使用资源修复模式 SourceCheckAndSync, isCheckFileMd5=true");
			}
			if (PatchOptions.OverridePatchChannel != 0 && !isNeedDownloadGm)
			{
				info.updateChannelId = PatchOptions.OverridePatchChannel;
			}
			if (mgr != null)
			{
				progress.BeginRound();
				mgr.InitUpdateMgr(info, needFirstExtract: false);
				mgr.StartUpdateService();
				isUpdating = true;
				return;
			}
			PatchLog.Error("[VGameDolphin] SourceUpdate mgr is null, 更新服务初始化失败");
			ShowTipMessage("提示", "更新服务初始化失败，是否重试？", () =>
			{
				SourceUpdate();
			}, () =>
			{
				Application.Quit();
			});
		}

		private void OnDolphinSourceUpdateFinished()
		{
			if (WrappersManagerImpl.IsPatched(530))
			{
				WrappersManagerImpl.GetPatch(530).__Gen_Wrap_4(this);
			}
			else if (PatchOptions.UsePufferForSourceUpdate)
			{
				PatchLog.Info("[VGamePuffer] Dolphin 资源更新完成，串联发起 Puffer 下载");
				StartCoroutine(StartPufferAfterDolphinCo());
			}
			else
			{
				BeginAdressableCatalogUpdate();
			}
		}

		[IteratorStateMachine(typeof(<StartPufferAfterDolphinCo>d__97))]
		private IEnumerator StartPufferAfterDolphinCo()
		{
			if (WrappersManagerImpl.IsPatched(531))
			{
				return WrappersManagerImpl.GetPatch(531).__Gen_Wrap_22(this);
			}
			return new <StartPufferAfterDolphinCo>d__97(0)
			{
				<>4__this = this
			};
		}

		private void SourceUpdateByPuffer()
		{
			if (WrappersManagerImpl.IsPatched(535))
			{
				WrappersManagerImpl.GetPatch(535).__Gen_Wrap_4(this);
				return;
			}
			PatchLog.Info("[VGamePuffer] Begin SourceUpdateByPuffer");
			if (pufferSourceUpdating)
			{
				PatchLog.Warning("[VGamePuffer] Puffer source update already running, skip duplicate call");
				return;
			}
			pufferSourceUpdating = true;
			progress.BeginRound();
			ResetLoadingBar(showBar: true);
			SetProgressTip("检测资源中");
			pufferMgr = PufferDownloadManager.Instance;
			pendingPufferFiles = new HashSet<string>();
			pufferItemsEnqueued = 0;
			pufferMgr.OnInitialized += OnPufferInitialized;
			pufferMgr.OnInitProgressEvent += OnPufferInitProgress;
			pufferMgr.OnRestoreProgressEvent += OnPufferRestoreProgress;
			pufferMgr.OnPufferFileItem += OnPufferFileListItem;
			pufferMgr.OnItemStateChanged += OnPufferSingleItemStateChanged;
			pufferMgr.OnItemProgressChanged += OnPufferSingleItemProgressChanged;
			pufferMgr.OnAllCompleted += OnPufferSingleAllCompleted;
			pufferMgr.OnVersionInfoEvent += OnPufferVersionInfo;
			string text;
			if (File.Exists(Path.Combine(Application.persistentDataPath, "VGamepredownloadtest.txt")))
			{
				text = PatchOptions.PufferPreUpdateUrl;
			}
			else
			{
				text = (PatchOptions.DolphinPrePublish ? PatchOptions.PufferPreUpdateUrl : PatchOptions.PufferUpdateUrl);
			}
			PatchLog.Info($"[VGamePuffer] PufferServer={text}, ProductId={PatchOptions.PufferProductId}");
			PufferDownloadManagerConfig config = new PufferDownloadManagerConfig
			{
				PufferServerUrl = text,
				PufferProductId = PatchOptions.PufferProductId,
				PufferGameId = 714456880L,
				ResDir = PatchPathLayout.PufferDownloadRelDir,
				EifsDir = "puffer_eifs/",
				MaxDownloadSpeed = 104857600u,
				MaxDownTask = 18u,
				MaxDownloadsPerTask = 1u,
				NeedCheck = false,
				NeedFileRestore = false,
				RemoveOldWhenUpdate = false,
				MaxRetryCount = 3,
				VersionType = (PatchOptions.EnablePatchGray ? PufferVersionType.PufferVersionType_GRAY : PufferVersionType.PufferVersionType_NORMAL),
				PufferUpdateType = PufferUpdateInitType.Puffer_UpdateInitType_Res4DolphinApp,
				DolphinProductId = GetUpdateChannelID(),
				DolphinAppVersion = GetCurrentProgramVersion(),
				ConnectorType = 2,
				ShowFileList = ShowCurrentFileListType.Puffer_ShowCurrentFileList_ALL
			};
			bool flag = pufferMgr.Initialize(config);
			PatchLog.Info($"[VGamePuffer] PufferDownloadManager.Initialize() returns {flag}");
			if (!flag)
			{
				PatchLog.Error("[VGamePuffer] Puffer init failed");
				MSDKBeaconUtil.ReportHotUpdateEnd(success: false, "puffer_init_failed");
				UnbindPufferEvents();
				pufferSourceUpdating = false;
				ShowTipMessage("提示", "资源服务初始化失败，是否重试？", () =>
				{
					SourceUpdateByPuffer();
				}, () =>
				{
					Application.Quit();
				});
			}
			else
			{
				isUpdating = true;
			}
		}

		private void OnPufferInitialized(bool success, uint errorCode)
		{
			if (WrappersManagerImpl.IsPatched(536))
			{
				WrappersManagerImpl.GetPatch(536).__Gen_Wrap_128(this, success, errorCode);
				return;
			}
			PatchLog.Info($"[VGamePuffer] OnPufferInitialized success={success}, errCode={errorCode}");
			if (!success)
			{
				if (errorCode == 70254641 || errorCode == 70254642)
				{
					PatchLog.Warning($"[VGamePuffer] init 失败但 errCode={errorCode} 属\"无对应 Puffer 资源\"白名单，按正常态跳过 Puffer，直接进入 catalog 流程");
					UnbindPufferEvents();
					pufferSourceUpdating = false;
					SkipPufferAndContinue($"该渠道/版本未发布对应 Puffer 资源（init errCode={errorCode}）");
					return;
				}
				MSDKBeaconUtil.ReportHotUpdateEnd(success: false, $"puffer_init_err_{errorCode}");
				string title = "提示";
				string msg = $"资源服务初始化失败,错误码：{errorCode},是否重试？";
				ShowTipMessage(title, msg, () =>
				{
					UnbindPufferEvents();
					pufferSourceUpdating = false;
					SourceUpdateByPuffer();
				}, () =>
				{
					Application.Quit();
				});
			}
			else
			{
				StartCoroutine(EnqueuePendingPufferFilesCo());
			}
		}

		private void OnPufferInitProgress(PufferInitStage stage, ulong nowSize, ulong totalSize)
		{
			if (WrappersManagerImpl.IsPatched(539))
			{
				WrappersManagerImpl.GetPatch(539).__Gen_Wrap_116(this, stage, nowSize, totalSize);
				return;
			}
			SetProgressTip("资源服务初始化中");
			progress.EnterStage(PatchProgressStage.Prepare);
			progress.ReportStep(1001, (totalSize != 0) ? ((float)nowSize / (float)totalSize) : (-1f));
		}

		private void OnPufferRestoreProgress(PufferRestoreStage stage, ulong nowSize, ulong totalSize)
		{
			if (WrappersManagerImpl.IsPatched(541))
			{
				WrappersManagerImpl.GetPatch(541).__Gen_Wrap_117(this, stage, nowSize, totalSize);
				return;
			}
			SetProgressTip($"资源校验:{stage}");
			progress.EnterStage(PatchProgressStage.Prepare);
			progress.ReportStep(1002, (totalSize != 0) ? ((float)nowSize / (float)totalSize) : (-1f));
		}

		private void OnPufferFileListItem(string fileName, PufferFileListStatus st)
		{
			if (WrappersManagerImpl.IsPatched(543))
			{
				WrappersManagerImpl.GetPatch(543).__Gen_Wrap_118(this, fileName, st);
				return;
			}
			PatchLog.Info("[VGamePuffer] OnPufferFileListItem, fileName=" + fileName);
			if (!string.IsNullOrEmpty(fileName) && st != PufferFileListStatus.Puffer_FileListStatus_Delete && pendingPufferFiles != null)
			{
				pendingPufferFiles.Add(fileName);
			}
		}

		[IteratorStateMachine(typeof(<EnqueuePendingPufferFilesCo>d__107))]
		private IEnumerator EnqueuePendingPufferFilesCo()
		{
			if (WrappersManagerImpl.IsPatched(562))
			{
				return WrappersManagerImpl.GetPatch(562).__Gen_Wrap_22(this);
			}
			return new <EnqueuePendingPufferFilesCo>d__107(0)
			{
				<>4__this = this
			};
		}

		private void OnPufferAllCompleted()
		{
			if (WrappersManagerImpl.IsPatched(557))
			{
				WrappersManagerImpl.GetPatch(557).__Gen_Wrap_4(this);
				return;
			}
			PatchLog.Info("[VGamePuffer] OnPufferAllCompleted, puffer resources stay in ResPuffer (no copy to ResUpdate)");
			progress.CompleteStage();
			exitUpdate = true;
			PlayerPrefs.SetInt("UpdateOver", 1);
			UnbindPufferEvents();
			pufferSourceUpdating = false;
			BeginAdressableCatalogUpdate();
		}

		private void SkipPufferAndContinue(string reason)
		{
			if (WrappersManagerImpl.IsPatched(560))
			{
				WrappersManagerImpl.GetPatch(560).__Gen_Wrap_3(this, reason);
				return;
			}
			PatchLog.Info("[VGamePuffer] SkipPufferAndContinue, reason=" + reason);
			progress.CompleteStage();
			exitUpdate = true;
			PlayerPrefs.SetInt("UpdateOver", 1);
			UnbindPufferEvents();
			pufferSourceUpdating = false;
			BeginAdressableCatalogUpdate();
		}

		private void UnbindPufferEvents()
		{
			if (WrappersManagerImpl.IsPatched(537))
			{
				WrappersManagerImpl.GetPatch(537).__Gen_Wrap_4(this);
			}
			else if (!(pufferMgr == null))
			{
				pufferMgr.OnInitialized -= OnPufferInitialized;
				pufferMgr.OnInitProgressEvent -= OnPufferInitProgress;
				pufferMgr.OnRestoreProgressEvent -= OnPufferRestoreProgress;
				pufferMgr.OnPufferFileItem -= OnPufferFileListItem;
				pufferMgr.OnItemStateChanged -= OnPufferSingleItemStateChanged;
				pufferMgr.OnItemProgressChanged -= OnPufferSingleItemProgressChanged;
				pufferMgr.OnAllCompleted -= OnPufferSingleAllCompleted;
				pufferMgr.OnVersionInfoEvent -= OnPufferVersionInfo;
			}
		}

		private void OnPufferVersionInfo(PufferVersionInfo info)
		{
			if (WrappersManagerImpl.IsPatched(558))
			{
				WrappersManagerImpl.GetPatch(558).__Gen_Wrap_123(this, info);
				return;
			}
			PatchLog.Info("[VGamePuffer] OnPufferVersionInfo: versionStr=" + info.versionStr);
			PatchLog.Info("[VGamePuffer] OnPufferVersionInfo: customStr=" + info.customStr);
			PatchLog.Info("[VGamePuffer] OnPufferVersionInfo: description=" + info.description);
			if (string.IsNullOrEmpty(info.customStr))
			{
				return;
			}
			try
			{
				if (!(Json.Deserialize(info.customStr) is Dictionary<string, object> dictionary))
				{
					return;
				}
				foreach (KeyValuePair<string, object> item in dictionary)
				{
					PatchLog.Info($"[VGamePuffer] OnPufferVersionInfo customStr[{item.Key}] = {item.Value}");
				}
			}
			catch (Exception ex)
			{
				PatchLog.Warning("[VGamePuffer] OnPufferVersionInfo customStr 非 json 或解析失败: " + ex.Message);
			}
		}

		public void RequestPufferSingleFiles(List<string> gamePaths, string category = "ondemand", int priority = 50)
		{
			if (WrappersManagerImpl.IsPatched(593))
			{
				WrappersManagerImpl.GetPatch(593).__Gen_Wrap_129(this, gamePaths, category, priority);
			}
			else if (pufferMgr == null || !pufferMgr.IsInitialized)
			{
				PatchLog.Warning("[VGamePuffer] RequestPufferSingleFiles ignored: puffer not initialized");
			}
			else if (gamePaths != null && gamePaths.Count != 0)
			{
				pufferMgr.AddBatchToDownloadList(gamePaths, category, priority);
				PatchLog.Info($"[VGamePuffer] RequestPufferSingleFiles count={gamePaths.Count}, category={category}");
			}
		}

		private void OnPufferSingleItemStateChanged(PufferDownloadItem item)
		{
			if (WrappersManagerImpl.IsPatched(545))
			{
				WrappersManagerImpl.GetPatch(545).__Gen_Wrap_3(this, item);
			}
			else if (item != null && (item.State == DownloadItemState.Failed || item.State == DownloadItemState.Cancelled))
			{
				PatchLog.Warning($"[VGamePuffer] single item {item.State}: {item.GamePath}, errCode={item.ErrorCode}");
			}
		}

		private void OnPufferSingleItemProgressChanged(PufferDownloadItem item)
		{
			if (WrappersManagerImpl.IsPatched(547))
			{
				WrappersManagerImpl.GetPatch(547).__Gen_Wrap_3(this, item);
			}
			else
			{
				if (!pufferSourceUpdating || pufferMgr == null)
				{
					return;
				}
				DownloadStatistics statistics = pufferMgr.GetStatistics();
				if (statistics.Total > 0)
				{
					progress.EnterStage(PatchProgressStage.Download);
					progress.ReportStep(1003, statistics.OverallProgress);
					if (ShouldRefreshDownloadTip())
					{
						double currentSpeed = pufferMgr.GetCurrentSpeed();
						SetProgressTip("正在下载，当前下载速度:" + FormatDownloadSpeed(currentSpeed));
					}
					TryInvalidateShaderCacheOnce();
				}
			}
		}

		private void OnPufferSingleAllCompleted()
		{
			if (WrappersManagerImpl.IsPatched(554))
			{
				WrappersManagerImpl.GetPatch(554).__Gen_Wrap_4(this);
				return;
			}
			if (!pufferSourceUpdating)
			{
				PatchLog.Info("[VGamePuffer] single-file queue all completed (not in main puffer flow, ignore)");
				return;
			}
			if (pufferItemsEnqueued <= 0)
			{
				PatchLog.Warning("[VGamePuffer] single-file queue all completed but no items enqueued, ignore");
				return;
			}
			if (pufferMgr == null)
			{
				PatchLog.Warning("[VGamePuffer] single-file queue all completed but pufferMgr is null");
				return;
			}
			DownloadStatistics statistics = pufferMgr.GetStatistics();
			PatchLog.Info($"[VGamePuffer] single-file queue all completed: {statistics}");
			if (statistics.Failed > 0)
			{
				int failed = statistics.Failed;
				MSDKBeaconUtil.ReportHotUpdateEnd(success: false, $"puffer_download_failed_{failed}");
				uiInstance.ShowTipMessage("提示", $"资源下载未完成({failed}个文件失败),是否重试？", () =>
				{
					ResetLoadingBar(showBar: true);
					List<string> list = new List<string>();
					foreach (PufferDownloadItem allItem in pufferMgr.GetAllItems())
					{
						if (allItem.State == DownloadItemState.Failed)
						{
							list.Add(allItem.GamePath);
						}
					}
					if (list.Count > 0)
					{
						pufferMgr.AddBatchToDownloadList(list, "puffer_source_retry");
					}
				}, () =>
				{
					Application.Quit();
				});
			}
			else
			{
				OnPufferAllCompleted();
			}
		}

		private static float GetStorageSafetyFactor(StorageCheckScene scene)
		{
			if (WrappersManagerImpl.IsPatched(570))
			{
				return WrappersManagerImpl.GetPatch(570).__Gen_Wrap_125(scene);
			}
			return scene switch
			{
				StorageCheckScene.Source => 2.1f, 
				StorageCheckScene.Puffer => 1.1f, 
				_ => 1.1f, 
			};
		}

		private string GetStorageCheckDir(StorageCheckScene scene)
		{
			if (WrappersManagerImpl.IsPatched(567))
			{
				return WrappersManagerImpl.GetPatch(567).__Gen_Wrap_124(this, scene);
			}
			return scene switch
			{
				StorageCheckScene.Source => GetUpdateSourceSavePath(), 
				StorageCheckScene.Puffer => PatchPathLayout.PufferRoot, 
				_ => GetUpdateTempPath(), 
			};
		}

		public void TestStorageSize()
		{
			if (WrappersManagerImpl.IsPatched(594))
			{
				WrappersManagerImpl.GetPatch(594).__Gen_Wrap_4(this);
			}
			else
			{
				CheckStorageSizeIsEnough(10000L, StorageCheckScene.Source);
			}
		}

		public bool CheckStorageSizeIsEnough(long updateResouceSize, StorageCheckScene scene = StorageCheckScene.Program, string targetDir = null)
		{
			if (WrappersManagerImpl.IsPatched(566))
			{
				return WrappersManagerImpl.GetPatch(566).__Gen_Wrap_126(this, updateResouceSize, scene, targetDir);
			}
			if (updateResouceSize <= 0)
			{
				return true;
			}
			string text = (string.IsNullOrEmpty(targetDir) ? GetStorageCheckDir(scene) : targetDir);
			if (string.IsNullOrEmpty(text))
			{
				text = PatchPathLayout.PersistentDataPath;
			}
			float storageSafetyFactor = GetStorageSafetyFactor(scene);
			long num = (long)((double)updateResouceSize * (double)storageSafetyFactor) + 104857600;
			long availableFreeSpace = DeviceStorage.GetAvailableFreeSpace(text);
			double num2 = (double)updateResouceSize / 1024.0 / 1024.0;
			double num3 = (double)num / 1024.0 / 1024.0;
			if (availableFreeSpace < 0)
			{
				PatchLog.Warning($"[StorageCheck][{scene}] 可用空间查询失败(dir={text})，跳过空间检查。need={num3:F1}MB");
				return true;
			}
			double num4 = (double)availableFreeSpace / 1024.0 / 1024.0;
			PatchLog.Info($"[StorageCheck][{scene}] dir={text}, free={num4:F1}MB, need={num3:F1}MB" + $" (下载量={num2:F1}MB, 系数={storageSafetyFactor}, 预留={100L}MB)");
			if (availableFreeSpace >= num)
			{
				return true;
			}
			PatchLog.Error($"[StorageCheck][{scene}] 存储空间不足: free={num4:F1}MB < need={num3:F1}MB, dir={text}");
			ShowStorageNotEnoughAndQuit($"本次更新需要约 {num3:F1}MB 存储空间，当前设备可用空间仅 {num4:F1}MB。\n请清理存储空间后重新进入游戏。");
			return false;
		}

		private void ShowStorageNotEnoughAndQuit(string message)
		{
			if (WrappersManagerImpl.IsPatched(571))
			{
				WrappersManagerImpl.GetPatch(571).__Gen_Wrap_3(this, message);
				return;
			}
			ShowTipMessage("存储空间不足", message, () =>
			{
				Application.Quit();
			}, "退出游戏");
		}

		private bool CheckStorageForDolphinVersion(NewVersionInfo info)
		{
			if (WrappersManagerImpl.IsPatched(595))
			{
				return WrappersManagerImpl.GetPatch(595).__Gen_Wrap_130(this, info);
			}
			long updateResouceSize = Math.Max((long)info.totalDownloadSize, (long)info.needDownloadSize);
			StorageCheckScene scene = (IsSourceUpdateType(info.updateType) ? StorageCheckScene.Source : StorageCheckScene.Program);
			return CheckStorageSizeIsEnough(updateResouceSize, scene);
		}

		private void ContinueDolphinSourceDownload(NewVersionInfo info)
		{
			if (WrappersManagerImpl.IsPatched(596))
			{
				WrappersManagerImpl.GetPatch(596).__Gen_Wrap_95(this, info);
			}
			else if (CheckStorageForDolphinVersion(info))
			{
				ResetLoadingBar(showBar: true);
				if (mgr != null)
				{
					mgr.Continue();
				}
			}
		}

		public void OpenURL(string url, bool isBrowser = false, bool isFullScreen = false, MSDKWebViewOrientation screenType = MSDKWebViewOrientation.Portrait)
		{
			if (WrappersManagerImpl.IsPatched(597))
			{
				WrappersManagerImpl.GetPatch(597).__Gen_Wrap_131(this, url, isBrowser, isFullScreen, screenType);
				return;
			}
			url = MSDKWebView.GetEncodeUrl(url);
			MSDKWebView.OpenUrl(url, screenType, isFullScreen, isUseURLEcode: false, "", isBrowser);
		}

		private void OpenStorePage()
		{
			if (WrappersManagerImpl.IsPatched(598))
			{
				WrappersManagerImpl.GetPatch(598).__Gen_Wrap_4(this);
			}
		}

		public void OnNoticeNewVersionInfo(NewVersionInfo info)
		{
			if (WrappersManagerImpl.IsPatched(599))
			{
				WrappersManagerImpl.GetPatch(599).__Gen_Wrap_95(this, info);
				return;
			}
			NewVersionInfo info2 = info;
			PatchLog.Info($"[VGameDolphin] NewVersionInfo,updateType:{info2.updateType}");
			TryApplyBundleHeaderKeyFromDolphin(info2);
			TryApplyDllPackKeyFromDolphin(info2);
			if (PatchDeviceIntercept.TryRunBeforeUpdate(this, info2.updateType, info2.userDefineStr, (bool open) =>
			{
				isOpen = open;
			}, () =>
			{
				OnNoticeNewVersionInfo(info2);
			}))
			{
				return;
			}
			if (info2.updateType == GCloud.Dolphin.UpdateType.UpdateType_Program)
			{
				TryRefreshIFixPatchFromDolphin(info2);
			}
			if (info2.isCurrentNewest)
			{
				PatchLog.Info("[VGameDolphin] new isCurrentNewest=" + info2.versionStr + "," + info2.updateType);
				exitUpdate = true;
				SetProgressTip("资源检测中");
				if (info2.updateType == GCloud.Dolphin.UpdateType.UpdateType_Program)
				{
					PatchLog.Info("[VGameDolphin] info.userDefineStr = " + info2.userDefineStr);
					ApplyAuditEnvFromDolphin(info2);
					if (!string.IsNullOrEmpty(info2.userDefineStr))
					{
						try
						{
							Dictionary<string, object> dictionary = PatchCustomConfig.ParseCustomDic(info2.userDefineStr);
							if (dictionary != null)
							{
								if (PatchCustomConfig.TryGetBool(dictionary, "isGray", out var value))
								{
									PatchOptions.EnablePatchGray = value;
									PatchLog.Info("[VGameDolphin] dic[isGray] = " + value);
								}
								if (PatchCustomConfig.TryGetBool(dictionary, "isOpen", out var value2))
								{
									isOpen = value2;
									PatchLog.Info("[VGameDolphin] dic[isOpen] = " + value2);
								}
								string text = PatchCustomConfig.GetString(dictionary, "DeploymentEnvironment");
								if (text != null)
								{
									PatchLog.Info("[VGameDolphin] dic[DeploymentEnvironment] = " + text);
								}
							}
						}
						catch (Exception message)
						{
							PatchLog.Error(message);
						}
					}
					if (isOpen)
					{
						appReadyBeginRes = true;
					}
					else
					{
						ShowCloseTip(info2);
					}
				}
				else if (IsSourceUpdateType(info2.updateType))
				{
					PatchLog.Info("[VGameDolphin] begin AdressableCatalogUpdate()");
					FinishRepairIfNeeded("isCurrentNewest，资源已是最新无需修复");
					OnDolphinSourceUpdateFinished();
				}
				return;
			}
			PatchLog.Info("[VGameDolphin] UpdateType_Source not isCurrentNewest =" + info2.versionStr + "," + info2.updateType);
			PatchLog.Info($"[VGameDolphin] New Version:{info2.versionStr}, TotalSize:{(float)info2.needDownloadSize / 1024f / 1024f}M");
			if (info2.updateType == GCloud.Dolphin.UpdateType.UpdateType_Program)
			{
				if (info2.isForce)
				{
					if (CheckStorageForDolphinVersion(info2))
					{
						PatchLog.Info("[VGameDolphin] Program isForce");
						ShowForcedProgramUpdateTip(info2);
					}
				}
				else
				{
					ShowOptionalProgramUpdateTip(info2);
				}
			}
			else if (IsSourceUpdateType(info2.updateType))
			{
				PatchLog.Info("[VGameDolphin] ShowMessage Source Update!");
				if (info2.needDownloadSize > 3145728 && NetUtils.IsAvailable() && !NetUtils.IsWifi())
				{
					PatchLog.Info("[VGameDolphin] Source Update - 1");
					string msg = $"检测到新资源，需下载: {(float)info2.needDownloadSize / 1024f / 1024f}M，当前使用的网络非 Wifi 网络，是否继续下载？ 点击确认继续下载，点击取消退出游戏！";
					string title = "提示";
					ShowTipMessage(title, msg, () =>
					{
						ContinueDolphinSourceDownload(info2);
					}, () =>
					{
						Application.Quit();
					});
				}
				else
				{
					ContinueDolphinSourceDownload(info2);
				}
			}
			else
			{
				PatchLog.Info("[VGameDolphin] ShowMessage Not Update!");
				ShowOptionalProgramUpdateTip(info2);
			}
		}

		private void ApplyAuditEnvFromDolphin(NewVersionInfo info)
		{
			if (WrappersManagerImpl.IsPatched(604))
			{
				WrappersManagerImpl.GetPatch(604).__Gen_Wrap_95(this, info);
				return;
			}
			PatchLog.Info($"[VGameDolphin] info.isAuditVersion = {info.isAuditVersion}, 当前环境={GameOptions.VGameEnv}");
			if (info.isAuditVersion)
			{
				GameOptions.VGameEnv = GameEnvironment.Audit;
			}
		}

		private void ShowSourceSeleciveTip(NewVersionInfo info)
		{
			if (WrappersManagerImpl.IsPatched(614))
			{
				WrappersManagerImpl.GetPatch(614).__Gen_Wrap_95(this, info);
				return;
			}
			NewVersionInfo info2 = info;
			string title = "有新版本可用";
			string msg = "存在新资源，点击‘确定’继续，点击‘取消’跳过";
			ShowTipMessage(title, msg, () =>
			{
				PatchLog.Info("[VGameDolphin] Source Update - 2");
				if (CheckStorageForDolphinVersion(info2))
				{
					if (info2.needDownloadSize != 0)
					{
						PatchLog.Info("[VGameDolphin] Source Update - 3");
						uiInstance.OnNeedShowNoticeTip(NoticeDefineType.BeforeLogin);
					}
					ResetLoadingBar(showBar: true);
					onShowTip(obj: false);
					if (mgr != null)
					{
						PatchLog.Info("[VGameDolphin] Source Update - 4");
						mgr.Continue();
						uiInstance.OnNeedShowNoticeTip(NoticeDefineType.BeforeLogin);
					}
				}
			}, () =>
			{
				InitGame();
				PatchLog.Info("[VGameDolphin] InitGame()");
				exitUpdate = true;
			});
		}

		private void ShowCloseTip(NewVersionInfo info)
		{
			if (WrappersManagerImpl.IsPatched(605))
			{
				WrappersManagerImpl.GetPatch(605).__Gen_Wrap_95(this, info);
				return;
			}
			string title = "维护说明";
			string msg = "\n\n虚环联赛系统维护准备中，暂时无法进入。\n\n\n3月24日10:00「初见回」测试不见不散。";
			ShowTipMessage(title, msg, () =>
			{
				Application.Quit();
			}, "退出");
		}

		private void OnClickProgramUpdate(NewVersionInfo info)
		{
			if (WrappersManagerImpl.IsPatched(609))
			{
				WrappersManagerImpl.GetPatch(609).__Gen_Wrap_95(this, info);
				return;
			}
			PatchLog.Info("[VGameDolphin] click update button");
			onShowTip(obj: false);
			if (CheckStorageForDolphinVersion(info))
			{
				PatchLog.Info("[VGameDolphin] android update Program");
				ResetLoadingBar(showBar: true);
				if (mgr != null)
				{
					mgr.Continue();
					uiInstance.OnNeedShowNoticeTip(NoticeDefineType.BeforeLogin);
				}
			}
		}

		private void ShowOptionalProgramUpdateTip(NewVersionInfo info)
		{
			if (WrappersManagerImpl.IsPatched(610))
			{
				WrappersManagerImpl.GetPatch(610).__Gen_Wrap_95(this, info);
				return;
			}
			NewVersionInfo info2 = info;
			string title = "更新提示";
			string msg = "检测到新版本，建议更新后再进入游戏。是否现在更新？";
			ShowTipMessage(title, msg, new ButtonInfo[2]
			{
				new ButtonInfo("取消", () =>
				{
					PatchLog.Info("[VGameDolphin] click not update button");
					appReadyBeginRes = true;
				}),
				new ButtonInfo("更新", () =>
				{
					OnClickProgramUpdate(info2);
				})
			});
		}

		private void ShowForcedProgramUpdateTip(NewVersionInfo info)
		{
			if (WrappersManagerImpl.IsPatched(606))
			{
				WrappersManagerImpl.GetPatch(606).__Gen_Wrap_95(this, info);
				return;
			}
			NewVersionInfo info2 = info;
			string title = "当前客户端版本过旧";
			ShowTipMessage(title, "请前往应用商店，点击更新或下载最新版本安装包。", () =>
			{
				OnClickProgramUpdate(info2);
			}, "确定");
		}

		private static PatchProgressStage ClassifyDolphinStage(IIPSMobileVersionCallBack.VERSIONSTAGE stage, ulong totalSize, bool isDownloading)
		{
			if (WrappersManagerImpl.IsPatched(618))
			{
				return WrappersManagerImpl.GetPatch(618).__Gen_Wrap_132(stage, totalSize, isDownloading);
			}
			if (isDownloading && totalSize != 0)
			{
				return PatchProgressStage.Download;
			}
			if (ExtractLikeStages.Contains(stage))
			{
				return PatchProgressStage.Extract;
			}
			return PatchProgressStage.Prepare;
		}

		public void OnUpdateProgressInfo(IIPSMobileVersionCallBack.VERSIONSTAGE curVersionStage, string msg, ulong nowSize, ulong totalSize, bool isDownloading)
		{
			if (WrappersManagerImpl.IsPatched(619))
			{
				WrappersManagerImpl.GetPatch(619).__Gen_Wrap_134(this, curVersionStage, msg, nowSize, totalSize, isDownloading);
				return;
			}
			bool flag = curVersionStage != lastVersionState;
			if (flag || ShouldWriteProgressLog())
			{
				PatchLog.Info($"[VGameDolphin] OnUpdateProgressInfo stage: {curVersionStage}, msg: {msg}, nowSize: {nowSize}, totalSize: {totalSize}, isDownloading: {isDownloading}");
			}
			progress.EnterStage(ClassifyDolphinStage(curVersionStage, totalSize, isDownloading));
			progress.ReportStep((int)curVersionStage, (totalSize != 0) ? ((float)((double)nowSize / (double)totalSize)) : (-1f));
			lastVersionState = curVersionStage;
			if (flag)
			{
				PatchLog.Info($"[VGameDolphin] 进度步骤切换 -> {curVersionStage}" + ", 分段=" + PatchProgressTracker.GetStageName(progress.Stage) + $", 段内进度={progress.Target:P1}");
			}
			if (isDownloading)
			{
				if (totalSize != 0)
				{
					if (flag || ShouldRefreshDownloadTip())
					{
						double bytesPerSecond = ((mgr != null) ? ((double)mgr.GetCurrentDownSpeed()) : 0.0);
						SetProgressTip(msg + "，下载速度:" + FormatDownloadSpeed(bytesPerSecond));
					}
					TryInvalidateShaderCacheOnce();
				}
				else
				{
					SetProgressTip(msg);
				}
			}
			else if (ExtractLikeStages.Contains(curVersionStage))
			{
				if (flag || ShouldRefreshDownloadTip())
				{
					string text = ((totalSize != 0) ? $"正在解压，当前进度:{(int)((float)nowSize / (float)totalSize * 100f)}%" : msg);
					SetProgressTip(text, text);
				}
			}
			else
			{
				SetProgressTip(msg, msg);
			}
		}

		private bool ShouldRefreshDownloadTip()
		{
			if (WrappersManagerImpl.IsPatched(549))
			{
				return WrappersManagerImpl.GetPatch(549).__Gen_Wrap_14(this);
			}
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if (realtimeSinceStartup - lastDownloadTipTime < 1f)
			{
				return false;
			}
			lastDownloadTipTime = realtimeSinceStartup;
			return true;
		}

		private bool ShouldWriteProgressLog()
		{
			if (WrappersManagerImpl.IsPatched(620))
			{
				return WrappersManagerImpl.GetPatch(620).__Gen_Wrap_14(this);
			}
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if (realtimeSinceStartup - lastProgressLogTime < 1f)
			{
				return false;
			}
			lastProgressLogTime = realtimeSinceStartup;
			return true;
		}

		private void TryInvalidateShaderCacheOnce()
		{
			if (WrappersManagerImpl.IsPatched(552))
			{
				WrappersManagerImpl.GetPatch(552).__Gen_Wrap_4(this);
			}
			else if (!shaderCacheChecked)
			{
				shaderCacheChecked = true;
				if (ShaderWarmup.CheckHasFullShaderCache() && !isNeedDownloadGm)
				{
					ShaderWarmup.SetHasFullShaderCache(hasFullShaderCache: false);
					PatchLog.Info("[PatchManager] 有新的热更，强制清理 shader cache 标记");
				}
			}
		}

		private static string FormatDownloadSpeed(double bytesPerSecond)
		{
			if (WrappersManagerImpl.IsPatched(551))
			{
				return WrappersManagerImpl.GetPatch(551).__Gen_Wrap_121(bytesPerSecond);
			}
			bytesPerSecond = Math.Max(0.0, bytesPerSecond);
			if (bytesPerSecond >= 1048576.0)
			{
				return $"{bytesPerSecond / 1048576.0:0.0}MB/s";
			}
			return $"{(int)(bytesPerSecond / 1024.0)}KB/s";
		}

		private void SetProgressTip(string tip, string stallBase = null)
		{
			if (WrappersManagerImpl.IsPatched(445))
			{
				WrappersManagerImpl.GetPatch(445).__Gen_Wrap_63(this, tip, stallBase);
				return;
			}
			string text = tip ?? string.Empty;
			lastProgressTip = (string.IsNullOrEmpty(stallBase) ? text : stallBase);
			ApplyTipText(text);
		}

		private void ApplyTipText(string text)
		{
			if (WrappersManagerImpl.IsPatched(446))
			{
				WrappersManagerImpl.GetPatch(446).__Gen_Wrap_3(this, text);
			}
			else if (!(text == displayedTip))
			{
				displayedTip = text;
				onUpdateTip?.Invoke(text);
			}
		}

		public void OnUpdateMessageBoxInfo(string msg, MessageBoxType msgBoxType, bool isError, uint errorCode)
		{
			if (WrappersManagerImpl.IsPatched(623))
			{
				WrappersManagerImpl.GetPatch(623).__Gen_Wrap_136(this, msg, msgBoxType, isError, errorCode);
				return;
			}
			PatchLog.Info($"[VGameDolphin] OnUpdateMessageBoxInfo msg: {msg}, msgBoxType: {msgBoxType}, isError: {isError}, errorCode: {errorCode}");
			if (isError)
			{
				if (isNeedDownloadGm && !skipDownloadGM)
				{
					HandleGmDownloadFailedAndFallback(msg, errorCode);
					return;
				}
				MSDKBeaconUtil.ReportHotUpdateEnd(success: false, $"dolphin_err_{errorCode}");
				string title = "提示";
				string msg2 = msg + ",错误码：" + errorCode + ",是否重试？";
				ShowTipMessage(title, msg2, () =>
				{
					if (mgr != null)
					{
						mgr.Continue();
					}
				}, () =>
				{
					Application.Quit();
				});
			}
			else if (mgr != null)
			{
				mgr.Continue();
			}
		}

		public void OnNoticeInstallApk(string apkPath)
		{
			if (WrappersManagerImpl.IsPatched(628))
			{
				WrappersManagerImpl.GetPatch(628).__Gen_Wrap_3(this, apkPath);
				return;
			}
			PatchLog.Info("[VGameDolphin] OnNoticeInstallApk: " + apkPath);
			PlayerPrefs.DeleteAll();
			SetProgressTip("下载成功");
			exitUpdate = true;
			m_ApkPath = apkPath;
			if (!InstallApk(apkPath))
			{
				string title = "提示";
				string msg = "加载资源失败，是否重试？";
				ShowTipMessage(title, msg, () =>
				{
					OnNoticeInstallApk(m_ApkPath);
				}, () =>
				{
					Application.Quit();
				});
			}
		}

		private bool InstallApk(string path)
		{
			if (WrappersManagerImpl.IsPatched(629))
			{
				return WrappersManagerImpl.GetPatch(629).__Gen_Wrap_5(this, path);
			}
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			if (androidJavaClass == null)
			{
				return false;
			}
			AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			if (androidJavaObject == null)
			{
				return false;
			}
			AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.tencent.gcloud.dolphin.CuIIPSMobile");
			if (androidJavaClass2 == null)
			{
				return false;
			}
			int num = androidJavaClass2.CallStatic<int>("installAPK", new object[2] { path, androidJavaObject });
			if (num != 0)
			{
				PatchLog.Info($"InstallApk Fail: {num}");
				return false;
			}
			return true;
		}

		private void OnApplicationPause(bool pause)
		{
			if (WrappersManagerImpl.IsPatched(631))
			{
				WrappersManagerImpl.GetPatch(631).__Gen_Wrap_103(this, pause);
			}
			else if (!pause && !string.IsNullOrEmpty(m_ApkPath))
			{
				OnNoticeInstallApk(m_ApkPath);
			}
		}

		private void ResetParam()
		{
			if (WrappersManagerImpl.IsPatched(513))
			{
				WrappersManagerImpl.GetPatch(513).__Gen_Wrap_4(this);
				return;
			}
			mgr = null;
			factory = null;
			isUpdating = false;
			exitUpdate = false;
		}

		public string GetCurrentProgramVersion()
		{
			if (WrappersManagerImpl.IsPatched(452))
			{
				return WrappersManagerImpl.GetPatch(452).__Gen_Wrap_8(this);
			}
			string appVersion = VersionManager.AppVersion;
			PatchLog.Info("[VGameDolphin] [GCloud Dolphin] App version: =======> " + appVersion);
			return appVersion;
		}

		public string GetCurrentSourceVersion()
		{
			if (WrappersManagerImpl.IsPatched(453))
			{
				return WrappersManagerImpl.GetPatch(453).__Gen_Wrap_8(this);
			}
			if (isNeedDownloadGm)
			{
				return "0.0.0.0";
			}
			string resVersion = VersionManager.Instance.ResVersion;
			PatchLog.Info("[VGameDolphin] [Dolphin] GetCurrentSourceVersion from app,localResVersion : " + resVersion);
			return resVersion;
		}

		public string GetUpdateSourceSavePath()
		{
			if (WrappersManagerImpl.IsPatched(568))
			{
				return WrappersManagerImpl.GetPatch(568).__Gen_Wrap_8(this);
			}
			if (isNeedDownloadGm)
			{
				return GetGmVersionPath();
			}
			return NormalizePathForDolphinJson(PatchPathLayout.ReadResDir);
		}

		private string GetVerifyBundleRootDir()
		{
			if (WrappersManagerImpl.IsPatched(632))
			{
				return WrappersManagerImpl.GetPatch(632).__Gen_Wrap_8(this);
			}
			return PatchPathLayout.CurrentResPlatform;
		}

		private string GetVerifyManifestPath()
		{
			if (WrappersManagerImpl.IsPatched(636))
			{
				return WrappersManagerImpl.GetPatch(636).__Gen_Wrap_8(this);
			}
			return Path.Combine(GetVerifyBundleRootDir(), "bundle_verify_manifest.json");
		}

		private BundleVerifyManifest LoadVerifyManifest(string manifestPath)
		{
			if (WrappersManagerImpl.IsPatched(637))
			{
				return WrappersManagerImpl.GetPatch(637).__Gen_Wrap_137(this, manifestPath);
			}
			try
			{
				if (!File.Exists(manifestPath))
				{
					PatchLog.Warning("[BundleVerify] 描述文件不存在: " + manifestPath);
					return null;
				}
				BundleVerifyManifest bundleVerifyManifest = JsonConvert.DeserializeObject<BundleVerifyManifest>(File.ReadAllText(manifestPath));
				if (bundleVerifyManifest == null || bundleVerifyManifest.bundles == null)
				{
					PatchLog.Error("[BundleVerify] 描述文件反序列化为空");
					return null;
				}
				PatchLog.Info($"[BundleVerify] 描述文件加载成功: 版本={bundleVerifyManifest.version}, 平台={bundleVerifyManifest.platform}, 条目数={bundleVerifyManifest.bundles.Count}");
				return bundleVerifyManifest;
			}
			catch (Exception ex)
			{
				PatchLog.Error("[BundleVerify] 读取描述文件异常: " + ex.Message);
				return null;
			}
		}

		[IteratorStateMachine(typeof(<CheckBundlesIntegrity>d__163))]
		public IEnumerator CheckBundlesIntegrity(List<BundleVerifyEntry> mismatched)
		{
			if (WrappersManagerImpl.IsPatched(638))
			{
				return WrappersManagerImpl.GetPatch(638).__Gen_Wrap_12(this, mismatched);
			}
			return new <CheckBundlesIntegrity>d__163(0)
			{
				<>4__this = this,
				mismatched = mismatched
			};
		}

		[IteratorStateMachine(typeof(<VerifyAndRepairBundles>d__164))]
		public IEnumerator VerifyAndRepairBundles()
		{
			if (WrappersManagerImpl.IsPatched(646))
			{
				return WrappersManagerImpl.GetPatch(646).__Gen_Wrap_22(this);
			}
			return new <VerifyAndRepairBundles>d__164(0)
			{
				<>4__this = this
			};
		}

		[IteratorStateMachine(typeof(<DownloadBundles>d__165))]
		private IEnumerator DownloadBundles(List<BundleVerifyEntry> list, string targetDir)
		{
			if (WrappersManagerImpl.IsPatched(650))
			{
				return WrappersManagerImpl.GetPatch(650).__Gen_Wrap_138(this, list, targetDir);
			}
			return new <DownloadBundles>d__165(0)
			{
				list = list,
				targetDir = targetDir
			};
		}

		public string GetUpdateApolloPath()
		{
			if (WrappersManagerImpl.IsPatched(661))
			{
				return WrappersManagerImpl.GetPatch(661).__Gen_Wrap_8(this);
			}
			if (isNeedDownloadGm)
			{
				return GetGmTempPath();
			}
			return NormalizePathForDolphinJson(PatchPathLayout.DataRootPath);
		}

		public string GetUpdateTempPath()
		{
			if (WrappersManagerImpl.IsPatched(569))
			{
				return WrappersManagerImpl.GetPatch(569).__Gen_Wrap_8(this);
			}
			if (isNeedDownloadGm)
			{
				return GetGmTempPath();
			}
			return NormalizePathForDolphinJson(PatchPathLayout.DataRootPath);
		}

		public string GetUserDateString()
		{
			if (WrappersManagerImpl.IsPatched(662))
			{
				return WrappersManagerImpl.GetPatch(662).__Gen_Wrap_8(this);
			}
			return "";
		}

		public void OnNoticeUpdateSuccess()
		{
			if (WrappersManagerImpl.IsPatched(663))
			{
				WrappersManagerImpl.GetPatch(663).__Gen_Wrap_4(this);
				return;
			}
			PatchLog.Info("[VGameDolphin] OnNoticeUpdateSuccess");
			if (!repairSourceUpdateStarted)
			{
				return;
			}
			FinishRepairIfNeeded("OnNoticeUpdateSuccess");
			if (!repairFlowAdvanced)
			{
				repairFlowAdvanced = true;
				exitUpdate = true;
				PlayerPrefs.SetInt("UpdateOver", 1);
				if (isNeedDownloadGm)
				{
					PatchLog.Info("[PatchManager][Repair] GM 通道，修复收尾交由 OnNoticeChangeSourceVersion");
				}
				else
				{
					OnDolphinSourceUpdateFinished();
				}
			}
		}

		public void OnNoticeChangeSourceVersion(string newVersionStr)
		{
			if (WrappersManagerImpl.IsPatched(664))
			{
				WrappersManagerImpl.GetPatch(664).__Gen_Wrap_3(this, newVersionStr);
				return;
			}
			PatchLog.Info("[VGameDolphin] OnNoticeChangeSourceVersion: " + newVersionStr);
			exitUpdate = true;
			FinishRepairIfNeeded("OnNoticeChangeSourceVersion");
			PlayerPrefs.SetInt("UpdateOver", 1);
			if (isNeedDownloadGm)
			{
				PatchLog.Info("[PatchManager] GM source update finished, skip writing formal SourceVersion.");
				GmResourcesDownloadFinishHandle();
				return;
			}
			VersionManager.AppConfig.AndroidSourceVersion = newVersionStr;
			VersionManager.AppConfig.iOSSourceVersion = newVersionStr;
			VersionManager.AppConfig.StandaloneSourceVersion = newVersionStr;
			VersionManager.Instance.SaveAppConfig();
			if (repairFlowAdvanced)
			{
				PatchLog.Info("[PatchManager][Repair] 流程已在 OnNoticeUpdateSuccess 推进过，此处仅落盘版本号");
			}
			else
			{
				OnDolphinSourceUpdateFinished();
			}
		}

		public void OnNoticeFirstExtractSuccess()
		{
			if (WrappersManagerImpl.IsPatched(672))
			{
				WrappersManagerImpl.GetPatch(672).__Gen_Wrap_4(this);
				return;
			}
			PatchLog.Info("[VGameDolphin] OnNoticeFirstExtractSuccess");
			PlayerPrefs.SetInt(isFirstStartTag, 1);
		}

		public void OnNoticeServerCfgInfo(string config)
		{
			if (WrappersManagerImpl.IsPatched(673))
			{
				WrappersManagerImpl.GetPatch(673).__Gen_Wrap_3(this, config);
			}
			else
			{
				PatchLog.Info("[VGameDolphin] OnNoticeServerCfgInfo: " + config);
			}
		}

		public byte OnNoticeSourceExtract()
		{
			if (WrappersManagerImpl.IsPatched(674))
			{
				return WrappersManagerImpl.GetPatch(674).__Gen_Wrap_139(this);
			}
			return 0;
		}

		public byte OnNoticeNextAction(IIPSMobileVersionCallBack.NOTICEACTIONTYPE type)
		{
			if (WrappersManagerImpl.IsPatched(675))
			{
				return WrappersManagerImpl.GetPatch(675).__Gen_Wrap_140(this, type);
			}
			return 0;
		}

		public void OnActionMsgArrive(string msg)
		{
			if (WrappersManagerImpl.IsPatched(676))
			{
				WrappersManagerImpl.GetPatch(676).__Gen_Wrap_3(this, msg);
			}
			else
			{
				PatchLog.Info("[VGameDolphin] OnActionMsgArrive: " + msg);
			}
		}

		private void ResetLoadingBar(bool showBar)
		{
			if (WrappersManagerImpl.IsPatched(444))
			{
				WrappersManagerImpl.GetPatch(444).__Gen_Wrap_103(this, showBar);
				return;
			}
			PatchLog.Info("ResetLoadingBar");
			onInitLoadingBar?.Invoke(showBar);
		}

		private void SetLoadingBar(float rate, bool showPercent)
		{
			if (WrappersManagerImpl.IsPatched(439))
			{
				WrappersManagerImpl.GetPatch(439).__Gen_Wrap_105(this, rate, showPercent);
			}
			else if (!(uiInstance == null))
			{
				uiInstance.setPercent(rate, showPercent);
			}
		}

		public void BeginAdressableCatalogUpdate()
		{
			if (WrappersManagerImpl.IsPatched(456))
			{
				WrappersManagerImpl.GetPatch(456).__Gen_Wrap_4(this);
				return;
			}
			progress.BeginRound();
			TryCopyGmResourcesToTargetPosition();
			StartCoroutine(ApplyBinaryDiffAndLoadCatalog());
		}

		[IteratorStateMachine(typeof(<ApplyBinaryDiffAndLoadCatalog>d__179))]
		private IEnumerator ApplyBinaryDiffAndLoadCatalog()
		{
			if (WrappersManagerImpl.IsPatched(465))
			{
				return WrappersManagerImpl.GetPatch(465).__Gen_Wrap_22(this);
			}
			return new <ApplyBinaryDiffAndLoadCatalog>d__179(0)
			{
				<>4__this = this
			};
		}

		[IteratorStateMachine(typeof(<LoadCustomCatalog>d__180))]
		private IEnumerator LoadCustomCatalog()
		{
			if (WrappersManagerImpl.IsPatched(485))
			{
				return WrappersManagerImpl.GetPatch(485).__Gen_Wrap_22(this);
			}
			return new <LoadCustomCatalog>d__180(0)
			{
				<>4__this = this
			};
		}

		private void CheckGmStatusAndTryReady(ref UpdateInitInfo info)
		{
			if (WrappersManagerImpl.IsPatched(386))
			{
				WrappersManagerImpl.GetPatch(386).__Gen_Wrap_96(this, ref info);
				return;
			}
			isNeedDownloadGm = IsNeedDownloadGmResource();
			if (!isNeedDownloadGm)
			{
				return;
			}
			info.updateChannelId = 1933225090u;
			info.gameUpdateUrl = "pre-download.714456880-1-2.gcloudsvcs.com";
			string gmTempPath = GetGmTempPath();
			if (!Directory.Exists(gmTempPath))
			{
				return;
			}
			try
			{
				Directory.Delete(gmTempPath, recursive: true);
			}
			catch (Exception ex)
			{
				PatchLog.Info("[PatchManager] " + gmTempPath + " folder delete failed, " + ex.Message);
			}
		}

		private bool IsNeedDownloadGmResource()
		{
			if (WrappersManagerImpl.IsPatched(387))
			{
				return WrappersManagerImpl.GetPatch(387).__Gen_Wrap_14(this);
			}
			if (skipDownloadGM)
			{
				PatchLog.Info("[PatchManager] GM already skipped in this session, no need download gm resource");
				return false;
			}
			if (GameOptions.EnableDebug && !File.Exists(GetGmDownloadMarkerFile()))
			{
				PatchLog.Info("[PatchManager] Need download gm resource, version: " + VersionManager.AppVersion);
				return true;
			}
			PatchLog.Info("[PatchManager] No need download gm resource");
			return false;
		}

		private string GetGmDownloadMarkerFile()
		{
			if (WrappersManagerImpl.IsPatched(388))
			{
				return WrappersManagerImpl.GetPatch(388).__Gen_Wrap_8(this);
			}
			return Path.Combine(GetGmVersionPath(), "downloadfinish.txt");
		}

		private string GetGmHasCopyMarkerFile()
		{
			if (WrappersManagerImpl.IsPatched(459))
			{
				return WrappersManagerImpl.GetPatch(459).__Gen_Wrap_8(this);
			}
			return Path.Combine(GetGmVersionPath(), "hasCopy.txt");
		}

		private string GetGmTempPath()
		{
			if (WrappersManagerImpl.IsPatched(390))
			{
				return WrappersManagerImpl.GetPatch(390).__Gen_Wrap_8(this);
			}
			return NormalizePathForDolphinJson(Path.Combine(PatchPathLayout.DataRootPath, "ResUpdate", "gm_temp"));
		}

		private string GetGmVersionPath()
		{
			if (WrappersManagerImpl.IsPatched(389))
			{
				return WrappersManagerImpl.GetPatch(389).__Gen_Wrap_8(this);
			}
			return NormalizePathForDolphinJson(Path.Combine(GetGmTempPath(), VersionManager.AppVersion));
		}

		private static string NormalizePathForDolphinJson(string path)
		{
			if (WrappersManagerImpl.IsPatched(391))
			{
				return WrappersManagerImpl.GetPatch(391).__Gen_Wrap_8(path);
			}
			if (!string.IsNullOrEmpty(path))
			{
				return path.Replace('\\', '/');
			}
			return path;
		}

		private string GetHotUpdateDllPath()
		{
			if (WrappersManagerImpl.IsPatched(461))
			{
				return WrappersManagerImpl.GetPatch(461).__Gen_Wrap_8(this);
			}
			return Path.Combine(GetHotUpdateResourcesPath(), "ae4c7e11acc1d072a82a20d9a181bd7f");
		}

		private string GetHotUpdateResourcesPath()
		{
			if (WrappersManagerImpl.IsPatched(460))
			{
				return WrappersManagerImpl.GetPatch(460).__Gen_Wrap_8(this);
			}
			return PatchPathLayout.ReadResPlatform;
		}

		private void GmResourcesDownloadFinishHandle()
		{
			if (WrappersManagerImpl.IsPatched(665))
			{
				WrappersManagerImpl.GetPatch(665).__Gen_Wrap_4(this);
				return;
			}
			WirteGMMarker(GetGmDownloadMarkerFile());
			ShowGmResourceDownloadedTip();
		}

		private void WirteGMMarker(string markerPath)
		{
			if (WrappersManagerImpl.IsPatched(464))
			{
				WrappersManagerImpl.GetPatch(464).__Gen_Wrap_3(this, markerPath);
				return;
			}
			if (string.IsNullOrEmpty(markerPath))
			{
				PatchLog.Info("[PatchManager] Write gm marker failed: markerPath is null or empty");
				return;
			}
			try
			{
				string directoryName = Path.GetDirectoryName(markerPath);
				if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				File.WriteAllText(markerPath, DateTime.UtcNow.ToString("O"));
				PatchLog.Info("[PatchManager] Write gm marker success: " + markerPath);
			}
			catch (Exception ex)
			{
				PatchLog.Error("[PatchManager] Write gm marker failed: " + ex.Message);
			}
		}

		private bool IsNeedCopyGmResources()
		{
			if (WrappersManagerImpl.IsPatched(458))
			{
				return WrappersManagerImpl.GetPatch(458).__Gen_Wrap_14(this);
			}
			if (GameOptions.EnableDebug && File.Exists(GetGmDownloadMarkerFile()) && !File.Exists(GetGmHasCopyMarkerFile()))
			{
				PatchLog.Info("[PatchManager] Need copy gm resource, version: " + VersionManager.AppVersion);
				return true;
			}
			PatchLog.Info("[PatchManager] No need copy gm resource, version: " + VersionManager.AppVersion);
			return false;
		}

		private void TryCopyGmResourcesToTargetPosition()
		{
			if (WrappersManagerImpl.IsPatched(457))
			{
				WrappersManagerImpl.GetPatch(457).__Gen_Wrap_4(this);
			}
			else
			{
				if (!IsNeedCopyGmResources())
				{
					return;
				}
				try
				{
					string hotUpdateResourcesPath = GetHotUpdateResourcesPath();
					string hotUpdateDllPath = GetHotUpdateDllPath();
					if (!Directory.Exists(hotUpdateResourcesPath))
					{
						Directory.CreateDirectory(hotUpdateResourcesPath);
					}
					if (!Directory.Exists(hotUpdateDllPath))
					{
						Directory.CreateDirectory(hotUpdateDllPath);
					}
					PatchLog.Info("[PatchManager] Copy gm resources to: " + hotUpdateResourcesPath);
					string[] directories = Directory.GetDirectories(GetGmVersionPath());
					foreach (string text in directories)
					{
						string[] files = Directory.GetFiles(text, "*", SearchOption.AllDirectories);
						foreach (string text2 in files)
						{
							if (text2.EndsWith(".dll.bytes", StringComparison.OrdinalIgnoreCase))
							{
								string fileName = Path.GetFileName(text2);
								string text3 = Path.Combine(hotUpdateDllPath, fileName);
								File.Copy(text2, text3, overwrite: true);
								PatchLog.Info("[PatchManager] dll.bytes copy succeed: " + text2 + " -> " + text3);
							}
							else if (text2.EndsWith(".mv.bytes", StringComparison.OrdinalIgnoreCase))
							{
								string relativePath = text2.Substring(text.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
								relativePath = NormalizeHotUpdateDllRelativePath(relativePath);
								string text4 = Path.Combine(hotUpdateDllPath, relativePath);
								string directoryName = Path.GetDirectoryName(text4);
								if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
								{
									Directory.CreateDirectory(directoryName);
								}
								File.Copy(text2, text4, overwrite: true);
								PatchLog.Info("[PatchManager] mv.bytes copy succeed: " + text2 + " -> " + text4);
							}
							else if (text2.EndsWith(".bundle", StringComparison.OrdinalIgnoreCase))
							{
								string path = text2.Substring(text.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
								string text5 = Path.Combine(hotUpdateResourcesPath, path);
								Directory.CreateDirectory(Path.GetDirectoryName(text5));
								File.Copy(text2, text5, overwrite: true);
								PatchLog.Info("[PatchManager] Bundle copy succeed: " + text2 + " -> " + text5);
							}
						}
					}
					FillGmCurrentMetaVersionsFromOriginal(hotUpdateDllPath);
					WirteGMMarker(GetGmHasCopyMarkerFile());
				}
				catch (Exception ex)
				{
					PatchLog.Info("[PatchManager] Copy gm resources has error, " + ex.Message);
				}
			}
		}

		private static string NormalizeHotUpdateDllRelativePath(string relativePath)
		{
			if (WrappersManagerImpl.IsPatched(462))
			{
				return WrappersManagerImpl.GetPatch(462).__Gen_Wrap_8(relativePath);
			}
			if (string.IsNullOrEmpty(relativePath))
			{
				return relativePath;
			}
			string text = relativePath.Replace('\\', '/');
			string text2 = "ae4c7e11acc1d072a82a20d9a181bd7f/";
			int num = text.IndexOf(text2, StringComparison.OrdinalIgnoreCase);
			if (num >= 0)
			{
				return text.Substring(num + text2.Length);
			}
			return relativePath;
		}

		private static void FillGmCurrentMetaVersionsFromOriginal(string hotUpdateDllFolder)
		{
			if (WrappersManagerImpl.IsPatched(463))
			{
				WrappersManagerImpl.GetPatch(463).__Gen_Wrap_4(hotUpdateDllFolder);
				return;
			}
			string path = Path.Combine(hotUpdateDllFolder, "OriginalMetaVersions");
			if (!Directory.Exists(path))
			{
				return;
			}
			string[] files = Directory.GetFiles(path, "*.mv.bytes", SearchOption.TopDirectoryOnly);
			foreach (string text in files)
			{
				string fileName = Path.GetFileName(text);
				string text2 = Path.Combine(hotUpdateDllFolder, fileName);
				if (!File.Exists(text2))
				{
					try
					{
						File.Copy(text, text2, overwrite: true);
						PatchLog.Info("[PatchManager] current mv filled from original: " + text + " -> " + text2);
					}
					catch (Exception ex)
					{
						PatchLog.Info("[PatchManager] fill current mv failed: " + ex.Message);
					}
				}
			}
		}

		private void ShowGmResourceDownloadedTip()
		{
			if (WrappersManagerImpl.IsPatched(666))
			{
				WrappersManagerImpl.GetPatch(666).__Gen_Wrap_4(this);
				return;
			}
			string title = "提示";
			ShowTipMessage(title, "GM资源已下载到本地,即将继续下载正式资源", () =>
			{
				FallbackFromGmToFormalChannel();
			}, "确定");
		}

		private void HandleGmDownloadFailedAndFallback(string msg, uint errorCode)
		{
			if (WrappersManagerImpl.IsPatched(624))
			{
				WrappersManagerImpl.GetPatch(624).__Gen_Wrap_135(this, msg, errorCode);
				return;
			}
			PatchLog.Info($"[PatchManager] GM download failed, errorCode={errorCode}, msg={msg}, will fallback to formal channel.");
			string title = "提示";
			string msg2 = $"GM调试资源不可用(错误码{errorCode}),将跳过GM资源继续启动";
			ShowTipMessage(title, msg2, () =>
			{
				FallbackFromGmToFormalChannel();
			}, "知道了");
		}

		private void FallbackFromGmToFormalChannel()
		{
			if (WrappersManagerImpl.IsPatched(626))
			{
				WrappersManagerImpl.GetPatch(626).__Gen_Wrap_4(this);
				return;
			}
			PatchLog.Info("[PatchManager] FallbackFromGmToFormalChannel");
			if (mgr != null)
			{
				try
				{
					mgr.StopUpdateService();
				}
				catch (Exception ex)
				{
					PatchLog.Error("[PatchManager] Stop GM update service failed: " + ex.Message);
				}
			}
			isNeedDownloadGm = false;
			skipDownloadGM = true;
			ResetParam();
			SourceUpdate();
		}
	}
}
