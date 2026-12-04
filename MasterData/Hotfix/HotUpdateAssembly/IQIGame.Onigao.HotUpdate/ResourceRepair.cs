using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using UnityEngine;
using UnityEngine.Networking;

namespace IQIGame.Onigao.HotUpdate;

public static class ResourceRepair
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCollectLocalFilesAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<List<PatchFileInfo>> _003C_003Et__builder;

		public PatchManifestData manifest;

		public CancellationToken token;

		public IReadOnlyDictionary<string, PatchFileInfo> builtInFiles;

		private List<PatchFileInfo> _003Cfiles_003E5__2;

		private Stopwatch _003Ctimer_003E5__3;

		private List<PatchFileInfo>.Enumerator _003C_003E7__wrap3;

		private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			List<PatchFileInfo> result;
			try
			{
				if (num != 0)
				{
					_003Cfiles_003E5__2 = new List<PatchFileInfo>();
					_003Ctimer_003E5__3 = Stopwatch.StartNew();
					_003C_003E7__wrap3 = manifest.fileInfoList.GetEnumerator();
				}
				try
				{
					if (num != 0)
					{
						goto IL_00eb;
					}
					Cysharp.Threading.Tasks.YieldAwaitable.Awaiter awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d9;
					IL_00d9:
					awaiter.GetResult();
					_003Ctimer_003E5__3.Restart();
					goto IL_00eb;
					IL_00eb:
					while (_003C_003E7__wrap3.MoveNext())
					{
						PatchFileInfo current = _003C_003E7__wrap3.Current;
						ThrowIfStopped(token);
						if (ResourceIntegrityChecker.HasLocalResource(current, builtInFiles))
						{
							_003Cfiles_003E5__2.Add(current);
						}
						if (_003Ctimer_003E5__3.ElapsedMilliseconds < 8)
						{
							continue;
						}
						awaiter = UniTask.Yield().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00d9;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap3/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap3 = default;
				result = _003Cfiles_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cfiles_003E5__2 = null;
				_003Ctimer_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cfiles_003E5__2 = null;
			_003Ctimer_003E5__3 = null;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadBuiltInFilesAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IReadOnlyDictionary<string, PatchFileInfo>> _003C_003Et__builder;

		public CancellationToken token;

		private Dictionary<string, PatchFileInfo> _003Cfiles_003E5__2;

		private UnityWebRequest _003Crequest_003E5__3;

		private UniTask<UnityWebRequest>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			IReadOnlyDictionary<string, PatchFileInfo> result;
			try
			{
				if (num != 0)
				{
					_003Cfiles_003E5__2 = new Dictionary<string, PatchFileInfo>();
					string patchManfistFileName = PatchLogicUtility.GetPatchManfistFileName(new Version(Application.version).ToString());
					string streamingPathForWWW = Singleton<FilePathHelper>.Instance.GetStreamingPathForWWW("patch/" + patchManfistFileName);
					_003Crequest_003E5__3 = UnityWebRequest.Get(streamingPathForWWW);
				}
				try
				{
					if (num != 0)
					{
						_003Crequest_003E5__3.timeout = 30;
					}
					try
					{
						UniTask<UnityWebRequest>.Awaiter awaiter;
						if (num != 0)
						{
							awaiter = _003Crequest_003E5__3.SendWebRequest().WithCancellation(token).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
						}
						else
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
						}
						awaiter.GetResult();
					}
					catch (UnityWebRequestException ex)
					{
						token.ThrowIfCancellationRequested();
						LogGame.LogWarning("读取包内清单失败，资源修复将按无包内记录处理：" + ex.Message);
						result = _003Cfiles_003E5__2;
						goto end_IL_004d;
					}
					token.ThrowIfCancellationRequested();
					if (_003Crequest_003E5__3.result != UnityWebRequest.Result.Success)
					{
						throw new IOException("读取包内清单失败：" + _003Crequest_003E5__3.error);
					}
					MemoryStream memoryStream = new MemoryStream(_003Crequest_003E5__3.downloadHandler.data);
					try
					{
						BinaryReader binaryReader = new BinaryReader(memoryStream);
						try
						{
							PatchManifestData patchManifestData = new PatchManifestData();
							patchManifestData.Read4Binary(binaryReader);
							List<PatchFileInfo>.Enumerator enumerator = patchManifestData.fileInfoList.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									PatchFileInfo current = enumerator.Current;
									_003Cfiles_003E5__2.set_Item(current.filePath, current);
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								}
							}
							result = _003Cfiles_003E5__2;
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)binaryReader)?.Dispose();
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)memoryStream)?.Dispose();
						}
					}
					end_IL_004d:;
				}
				finally
				{
					if (num < 0 && _003Crequest_003E5__3 != null)
					{
						((IDisposable)_003Crequest_003E5__3).Dispose();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cfiles_003E5__2 = null;
				_003Crequest_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cfiles_003E5__2 = null;
			_003Crequest_003E5__3 = null;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadTargetManifestAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<PatchManifestData> _003C_003Et__builder;

		public string version;

		public CancellationToken token;

		private string _003CbaseUrl_003E5__2;

		private UnityWebRequest _003ChashRequest_003E5__3;

		private string _003CexpectedHash_003E5__4;

		private string _003CcachePath_003E5__5;

		private UniTask<UnityWebRequest>.Awaiter _003C_003Eu__1;

		private int _003Cattempt_003E5__6;

		private WebRequestFileDownload _003Cdownloader_003E5__7;

		private UniTask<WebRequestFileDownload.FileDownloadResult>.Awaiter _003C_003Eu__2;

		private UniTask.Awaiter _003C_003Eu__3;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			PatchManifestData result3;
			try
			{
				if ((uint)num > 2u)
				{
					_003CbaseUrl_003E5__2 = PatchLogicUtility.GetGameUpdateUrl(version) + "/patch/";
					_003ChashRequest_003E5__3 = UnityWebRequest.Get(_003CbaseUrl_003E5__2 + PatchLogicUtility.GetPatchManfistHashFileName(version));
				}
				try
				{
					UniTask<UnityWebRequest>.Awaiter awaiter3;
					UniTask<WebRequestFileDownload.FileDownloadResult>.Awaiter awaiter2;
					UniTask.Awaiter awaiter;
					WebRequestFileDownload.FileDownloadResult result;
					switch (num)
					{
					default:
						_003ChashRequest_003E5__3.timeout = 10;
						awaiter3 = _003ChashRequest_003E5__3.SendWebRequest().WithCancellation(token).GetAwaiter();
						if (!awaiter3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
							return;
						}
						goto IL_00ce;
					case 0:
						awaiter3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00ce;
					case 1:
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0224;
					case 2:
						{
							awaiter = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0329;
						}
						IL_0224:
						result = awaiter2.GetResult();
						ThrowIfStopped(token);
						if (result == WebRequestFileDownload.FileDownloadResult.Success)
						{
							if (!HashUtility.TryFileMD5(_003CcachePath_003E5__5, out var result2))
							{
								throw new IOException("无法读取修复清单：" + result2);
							}
							if (string.Equals(result2, _003CexpectedHash_003E5__4, StringComparison.OrdinalIgnoreCase))
							{
								result3 = ReadManifest(_003CcachePath_003E5__5);
								break;
							}
							File.Delete(_003CcachePath_003E5__5);
						}
						LogGame.LogWarning($"下载修复清单未通过，第 {_003Cattempt_003E5__6 + 1} 次，结果 {result}，{_003Cdownloader_003E5__7.error}");
						if (_003Cattempt_003E5__6 + 1 < 3)
						{
							awaiter = UniTask.Delay(1000, ignoreTimeScale: false, PlayerLoopTiming.Update, token).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__3 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0329;
						}
						goto IL_0330;
						IL_00ce:
						awaiter3.GetResult();
						if (_003ChashRequest_003E5__3.result != UnityWebRequest.Result.Success || _003ChashRequest_003E5__3.responseCode != 200)
						{
							throw new IOException("获取修复清单摘要失败：" + _003ChashRequest_003E5__3.error);
						}
						_003CexpectedHash_003E5__4 = _003ChashRequest_003E5__3.downloadHandler.text.Trim();
						if (!IsMd5(_003CexpectedHash_003E5__4))
						{
							throw new InvalidDataException("修复清单 MD5 格式错误。");
						}
						_003CcachePath_003E5__5 = Singleton<FilePathHelper>.Instance.GetPersistentDataPath("resource_repair/cache/manifest_" + _003CexpectedHash_003E5__4 + ".bytes");
						Directory.CreateDirectory(Path.GetDirectoryName(_003CcachePath_003E5__5));
						_003Cattempt_003E5__6 = 0;
						goto IL_0349;
						IL_0329:
						awaiter.GetResult();
						goto IL_0330;
						IL_0349:
						if (_003Cattempt_003E5__6 < 3)
						{
							ThrowIfStopped(token);
							_003Cdownloader_003E5__7 = new WebRequestFileDownload(10f);
							awaiter2 = _003Cdownloader_003E5__7.DownloadFile(_003CbaseUrl_003E5__2 + PatchLogicUtility.GetPatchManfistFileName(version), _003CcachePath_003E5__5, token).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_0224;
						}
						throw new IOException("修复清单下载或 MD5 校验失败。");
						IL_0330:
						_003Cdownloader_003E5__7 = null;
						_003Cattempt_003E5__6++;
						goto IL_0349;
					}
				}
				finally
				{
					if (num < 0 && _003ChashRequest_003E5__3 != null)
					{
						((IDisposable)_003ChashRequest_003E5__3).Dispose();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbaseUrl_003E5__2 = null;
				_003ChashRequest_003E5__3 = null;
				_003CexpectedHash_003E5__4 = null;
				_003CcachePath_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbaseUrl_003E5__2 = null;
			_003ChashRequest_003E5__3 = null;
			_003CexpectedHash_003E5__4 = null;
			_003CcachePath_003E5__5 = null;
			_003C_003Et__builder.SetResult(result3);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const string RequestKey = "Game_ResourceIntegrityCheck";

	private const string CacheRoot = "resource_repair/cache/";

	private const int DownloadAttempts = 3;

	private static bool _running;

	internal static bool IsRequested => PlayerPrefs.GetInt("Game_ResourceIntegrityCheck", 0) == 1;

	public static async UniTask RequestAsync()
	{
		PlayerPrefs.SetInt("Game_ResourceIntegrityCheck", 1);
		PlayerPrefs.Save();
		await UniTask.Delay(100);
		PatchLogicUtility.QuitGame();
	}

	internal static async UniTask RunIfRequestedAsync(Version targetVersion)
	{
		if (!IsRequested || PatchLogicUtility.IsQuitting || PatchLogicUtility.RequiresRestart)
		{
			return;
		}
		if (_running)
		{
			throw new InvalidOperationException("资源修复不能并发执行。");
		}
		_running = true;
		using CancellationTokenSource cancellation = new CancellationTokenSource();
		Action onQuit = cancellation.Cancel;
		Application.quitting += onQuit;
		string failureMessage = null;
		try
		{
			UpdateUIMgr.EnsureUI();
			UpdateUIMgr.Clean();
			UpdateUIMgr.ShowInfo(UpdateUIMgr.i18nAset.Info_ResPrepare);
			failureMessage = UpdateUIMgr.i18nAset.Err_DownloadPatchManifest;
			if (targetVersion == null)
			{
				throw new InvalidOperationException("普通热更新尚未确定目标版本。");
			}
			string version = targetVersion.ToString();
			CancellationToken token = cancellation.Token;
			PatchManifestData manifest = await LoadTargetManifestAsync(version, token);
			ValidateManifest(manifest, targetVersion);
			failureMessage = UpdateUIMgr.i18nAset.ERR_FILE_WRITE_FAIL;
			SaveManifest(PatchLogicUtility.GetPatchManfistFileName(version), manifest);
			byte[] buffer = new byte[65536];
			List<PatchFileInfo> repairFiles = new List<PatchFileInfo>();
			failureMessage = UpdateUIMgr.i18nAset.Err_IntegrityCheck;
			IReadOnlyDictionary<string, PatchFileInfo> builtInFiles = await LoadBuiltInFilesAsync(token);
			List<PatchFileInfo> localFiles = await CollectLocalFilesAsync(manifest, builtInFiles, token);
			Stopwatch scanTimer = Stopwatch.StartNew();
			long lastYieldTime = 0L;
			long lastProgressTime = 0L;
			UpdateUIMgr.UpdateProgress(0f);
			UpdateUIMgr.ShowInfo(string.Format(UpdateUIMgr.i18nAset.Info_IntegrityProgress, 0, localFiles.Count, 0));
			for (int i = 0; i < localFiles.Count; i++)
			{
				ThrowIfStopped(token);
				PatchFileInfo file = localFiles.get_Item(i);
				if (!(await ResourceIntegrityChecker.MatchesAsync(file, builtInFiles, buffer, token)))
				{
					repairFiles.Add(file);
				}
				long elapsedMilliseconds = scanTimer.ElapsedMilliseconds;
				if (elapsedMilliseconds - lastProgressTime >= 100 || i + 1 == localFiles.Count)
				{
					UpdateUIMgr.UpdateProgress((float)((double)(i + 1) / (double)localFiles.Count));
					UpdateUIMgr.ShowInfo(string.Format(UpdateUIMgr.i18nAset.Info_IntegrityProgress, i + 1, localFiles.Count, repairFiles.Count));
					lastProgressTime = elapsedMilliseconds;
				}
				if (elapsedMilliseconds - lastYieldTime >= 8)
				{
					await UniTask.Yield();
					lastYieldTime = scanTimer.ElapsedMilliseconds;
				}
			}
			LogGame.LogWarning($"资源检查完成：本地检查 {localFiles.Count} 个，跳过未安装 {manifest.fileInfoList.Count - localFiles.Count} 个，待修复 {repairFiles.Count} 个，扫描耗时 {scanTimer.ElapsedMilliseconds} 毫秒。");
			long totalBytes = 0L;
			foreach (PatchFileInfo item in repairFiles)
			{
				totalBytes = checked(totalBytes + item.fileSize);
			}
			if (totalBytes > 0 && Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork && await UpdateUIMgr.ShowAlert(string.Format(UpdateUIMgr.i18nAset.TextCarrierDataNetwork, UIUpdate.FormatTotalByte(totalBytes)), UpdateUIMgr.i18nAset.TextButtonConform, UpdateUIMgr.i18nAset.TextButtonCancel) != AlertResult.Confirm)
			{
				PatchLogicUtility.QuitGame();
				return;
			}
			failureMessage = UpdateUIMgr.i18nAset.Err_DownloadPatchFile;
			long completedBytes = 0L;
			Stopwatch downloadTimer = Stopwatch.StartNew();
			using (DownloadSpeedCalculator speedCalculator = new DownloadSpeedCalculator(3))
			{
				foreach (PatchFileInfo file in repairFiles)
				{
					ThrowIfStopped(token);
					await DownloadResourceAsync(version, file, completedBytes, totalBytes, buffer, token, speedCalculator);
					completedBytes += file.fileSize;
					UpdateUIMgr.ShowCurCount(completedBytes, totalBytes);
				}
			}
			if (repairFiles.Count > 0)
			{
				LogGame.LogWarning($"资源修复下载及缓存校验完成：{repairFiles.Count} 个，耗时 {downloadTimer.ElapsedMilliseconds} 毫秒。");
			}
			failureMessage = UpdateUIMgr.i18nAset.ERR_FILE_WRITE_FAIL;
			await InstallResourcesAsync(repairFiles, totalBytes, buffer, token);
			PatchManifestData patchManifestData = new PatchManifestData
			{
				version = manifest.version,
				patchVersion = manifest.patchVersion
			};
			foreach (PatchFileInfo item2 in localFiles)
			{
				if (File.Exists(Singleton<FilePathHelper>.Instance.GetPersistentDataPath(item2.filePath)))
				{
					patchManifestData.fileInfoList.Add(item2);
				}
			}
			ThrowIfStopped(token);
			SaveManifest(PatchLogicUtility.GetInstalledPatchManfistFileName(version), patchManifestData);
			UpdateUIMgr.ShowInfo(string.Format(UpdateUIMgr.i18nAset.Info_IntegrityComplete, repairFiles.Count));
			CompleteRequest();
			CleanupCache();
		}
		catch (OperationCanceledException) when (cancellation.IsCancellationRequested || PatchLogicUtility.IsQuitting)
		{
			PatchLogicUtility.QuitGame();
		}
		catch (Exception arg)
		{
			LogGame.LogError($"资源检查或修复未完成，保留请求供下次启动重试：{arg}");
			try
			{
				UpdateUIMgr.EnsureUI();
				await UpdateUIMgr.ShowAlert(failureMessage ?? UpdateUIMgr.i18nAset.Err_IntegrityCheck, UpdateUIMgr.i18nAset.TextButtonQuit);
			}
			finally
			{
				PatchLogicUtility.QuitGame();
			}
		}
		finally
		{
			Application.quitting -= onQuit;
			_running = false;
			UpdateUIMgr.ShowCurSpeed(0.0);
		}
	}

	[AsyncStateMachine(typeof(_003CCollectLocalFilesAsync_003Ed__8))]
	private static UniTask<List<PatchFileInfo>> CollectLocalFilesAsync(PatchManifestData manifest, IReadOnlyDictionary<string, PatchFileInfo> builtInFiles, CancellationToken token)
	{
		_003CCollectLocalFilesAsync_003Ed__8 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<List<PatchFileInfo>>.Create();
		stateMachine.manifest = manifest;
		stateMachine.builtInFiles = builtInFiles;
		stateMachine.token = token;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static async UniTask InstallResourcesAsync(List<PatchFileInfo> files, long totalBytes, byte[] buffer, CancellationToken token)
	{
		if (files.Count == 0)
		{
			return;
		}
		UpdateUIMgr.ShowCurSpeed(0.0);
		Stopwatch timer = Stopwatch.StartNew();
		long lastYieldTime = 0L;
		long lastProgressTime = -100L;
		long lastLogTime = 0L;
		long completedBytes = 0L;
		int fileIndex = 0;
		Action<long, long> onProgress = (long read, long length) =>
		{
			long elapsedMilliseconds = timer.ElapsedMilliseconds;
			if (elapsedMilliseconds - lastProgressTime >= 100 || (fileIndex + 1 == files.Count && read == length))
			{
				float num = ((totalBytes > 0) ? ((float)((double)(completedBytes + read) / (double)totalBytes)) : (((float)fileIndex + ((read == length) ? 1f : 0f)) / (float)files.Count));
				UpdateUIMgr.ShowInfo($"{UpdateUIMgr.i18nAset.Info_ResPrepare} {fileIndex + 1}/{files.Count} ({num * 100f:F0}%)");
				UpdateUIMgr.UpdateProgress(num);
				lastProgressTime = elapsedMilliseconds;
			}
			if (elapsedMilliseconds - lastLogTime >= 5000)
			{
				LogGame.LogWarning($"资源修复安装校验中：{fileIndex + 1}/{files.Count}，{files.get_Item(fileIndex).filePath}，{read}/{length} 字节，累计 {elapsedMilliseconds} 毫秒。");
				lastLogTime = elapsedMilliseconds;
			}
		};
		LogGame.LogWarning($"开始资源修复安装校验：{files.Count} 个，{totalBytes} 字节。");
		for (; fileIndex < files.Count; fileIndex++)
		{
			ThrowIfStopped(token);
			PatchFileInfo file = files.get_Item(fileIndex);
			string persistentDataPath = Singleton<FilePathHelper>.Instance.GetPersistentDataPath(file.filePath);
			Directory.CreateDirectory(Path.GetDirectoryName(persistentDataPath));
			InstallFile(GetCachePath(file), persistentDataPath);
			if (!(await ResourceIntegrityChecker.MatchesLocalAsync(persistentDataPath, file, buffer, token, onProgress)))
			{
				throw new InvalidDataException("修复后文件校验失败：" + file.filePath);
			}
			completedBytes += file.fileSize;
			if (timer.ElapsedMilliseconds - lastYieldTime >= 8)
			{
				await UniTask.Yield();
				lastYieldTime = timer.ElapsedMilliseconds;
			}
		}
		LogGame.LogWarning($"资源修复安装校验完成：{files.Count} 个，耗时 {timer.ElapsedMilliseconds} 毫秒。");
	}

	[AsyncStateMachine(typeof(_003CLoadBuiltInFilesAsync_003Ed__10))]
	private static UniTask<IReadOnlyDictionary<string, PatchFileInfo>> LoadBuiltInFilesAsync(CancellationToken token)
	{
		_003CLoadBuiltInFilesAsync_003Ed__10 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<IReadOnlyDictionary<string, PatchFileInfo>>.Create();
		stateMachine.token = token;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadTargetManifestAsync_003Ed__11))]
	private static UniTask<PatchManifestData> LoadTargetManifestAsync(string version, CancellationToken token)
	{
		_003CLoadTargetManifestAsync_003Ed__11 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<PatchManifestData>.Create();
		stateMachine.version = version;
		stateMachine.token = token;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static async UniTask DownloadResourceAsync(string version, PatchFileInfo file, long completed, long total, byte[] buffer, CancellationToken token, DownloadSpeedCalculator speedCalculator)
	{
		string cachePath = GetCachePath(file);
		Directory.CreateDirectory(Path.GetDirectoryName(cachePath));
		for (int attempt = 0; attempt < 3; attempt++)
		{
			WebRequestFileDownload downloader = new WebRequestFileDownload(10f);
			Stopwatch progressTimer = Stopwatch.StartNew();
			long lastSpeedTime = -250L;
			bool hasReportedSpeed = false;
			speedCalculator.ReportDownloadProgress(0uL);
			UpdateUIMgr.ShowCurCount(completed, total);
			downloader.onProcessUpdate = (WebRequestFileDownload progress) =>
			{
				UpdateUIMgr.ShowCurCount(completed + (long)(progress.fileExistSize + progress.fileDownloadedSize), total);
				if (progress.reportFileDownloadedSize != 0)
				{
					speedCalculator.ReportDownloadProgress(progress.reportFileDownloadedSize);
				}
				if (progressTimer.ElapsedMilliseconds - lastSpeedTime >= 250 || (!hasReportedSpeed && progress.reportFileDownloadedSize != 0))
				{
					speedCalculator.CalculateSpeeds();
					UpdateUIMgr.ShowCurSpeed(speedCalculator.GetTotalDownloadSpeed());
					hasReportedSpeed = speedCalculator.GetTotalDownloadSpeed() > 0.0;
					lastSpeedTime = progressTimer.ElapsedMilliseconds;
				}
			};
			WebRequestFileDownload.FileDownloadResult result;
			try
			{
				result = await downloader.DownloadFile(PatchLogicUtility.GetGameUpdateUrl(version) + "/" + file.filePath, cachePath, (ulong)file.fileSize, token);
			}
			finally
			{
				downloader.onProcessUpdate = null;
			}
			ThrowIfStopped(token);
			if (result == WebRequestFileDownload.FileDownloadResult.Success)
			{
				Stopwatch verifyTimer = Stopwatch.StartNew();
				if (await ResourceIntegrityChecker.MatchesLocalAsync(cachePath, file, buffer, token, (long read, long length) =>
				{
					if (verifyTimer.ElapsedMilliseconds >= 100)
					{
						UpdateUIMgr.ShowCurSpeed(0.0);
						UpdateUIMgr.ShowInfo($"{UpdateUIMgr.i18nAset.Info_ResPrepare} ({((length > 0) ? ((double)read * 100.0 / (double)length) : 100.0):F0}%)");
						UpdateUIMgr.UpdateProgress((total > 0) ? ((float)((double)(completed + read) / (double)total)) : 1f);
					}
				}))
				{
					return;
				}
				File.Delete(cachePath);
			}
			UpdateUIMgr.ShowCurSpeed(0.0);
			LogGame.LogWarning($"资源修复下载未通过：{file.filePath}，第 {attempt + 1} 次，结果 {result}，{downloader.error}");
			if (attempt + 1 < 3)
			{
				await UniTask.Delay(1000, ignoreTimeScale: false, PlayerLoopTiming.Update, token);
			}
		}
		throw new IOException("资源修复下载或 MD5 校验失败：" + file.filePath);
	}

	private static string GetCachePath(PatchFileInfo file)
	{
		return Singleton<FilePathHelper>.Instance.GetPersistentDataPath("resource_repair/cache/" + file.fileMd5.ToLowerInvariant() + "_" + HashUtility.StringMD5(file.filePath) + ".bin");
	}

	private static void ValidateManifest(PatchManifestData manifest, Version expectedVersion)
	{
		if (!Version.TryParse(manifest.patchVersion, out var result) || result != expectedVersion || manifest.fileInfoList.Count == 0)
		{
			throw new InvalidDataException("修复清单版本不符或内容为空。");
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (PatchFileInfo fileInfo in manifest.fileInfoList)
		{
			string text = fileInfo.filePath?.Replace('\\', '/');
			if (fileInfo.fileSize < 0 || !IsMd5(fileInfo.fileMd5) || string.IsNullOrEmpty(fileInfo.filePath) || Path.IsPathRooted(fileInfo.filePath) || fileInfo.filePath.IndexOf(':') >= 0 || text.StartsWith("resource_repair/", StringComparison.OrdinalIgnoreCase) || text.StartsWith("patch/", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "version.txt", StringComparison.OrdinalIgnoreCase) || !hashSet.Add(text))
			{
				throw new InvalidDataException("修复清单文件信息无效：" + fileInfo.filePath);
			}
			string[] array = text.Split('/');
			foreach (string text2 in array)
			{
				if (text2.Length == 0 || text2 == "." || text2 == "..")
				{
					throw new InvalidDataException("修复清单路径无效：" + fileInfo.filePath);
				}
			}
		}
	}

	private static bool IsMd5(string text)
	{
		if (text == null || text.Length != 32)
		{
			return false;
		}
		for (int i = 0; i < text.Length; i++)
		{
			if (!Uri.IsHexDigit(text.get_Chars(i)))
			{
				return false;
			}
		}
		return true;
	}

	private static PatchManifestData ReadManifest(string path)
	{
		using FileStream fileStream = File.OpenRead(path);
		using BinaryReader br = new BinaryReader(fileStream);
		PatchManifestData patchManifestData = new PatchManifestData();
		patchManifestData.Read4Binary(br);
		if (fileStream.Position != fileStream.Length)
		{
			throw new InvalidDataException("修复清单存在多余内容。");
		}
		return patchManifestData;
	}

	private static void SaveManifest(string name, PatchManifestData manifest)
	{
		string persistentDataPath = Singleton<FilePathHelper>.Instance.GetPersistentDataPath("patch/" + name);
		Directory.CreateDirectory(Path.GetDirectoryName(persistentDataPath));
		string text = persistentDataPath + ".repair.tmp";
		using (FileStream fileStream = new FileStream(text, FileMode.Create, FileAccess.Write, FileShare.None))
		{
			using (BinaryWriter binaryWriter = new BinaryWriter(fileStream, Encoding.UTF8, leaveOpen: true))
			{
				manifest.Write2Binary(binaryWriter);
				binaryWriter.Flush();
			}
			fileStream.Flush(flushToDisk: true);
		}
		ReadManifest(text);
		InstallFile(text, persistentDataPath);
	}

	private static void InstallFile(string source, string destination)
	{
		if (File.Exists(destination))
		{
			File.Replace(source, destination, null);
		}
		else
		{
			File.Move(source, destination);
		}
	}

	private static void ThrowIfStopped(CancellationToken token)
	{
		token.ThrowIfCancellationRequested();
		if (PatchLogicUtility.IsQuitting)
		{
			throw new OperationCanceledException();
		}
	}

	private static void CompleteRequest()
	{
		PlayerPrefs.DeleteKey("Game_ResourceIntegrityCheck");
		try
		{
			PlayerPrefs.Save();
		}
		catch
		{
			PlayerPrefs.SetInt("Game_ResourceIntegrityCheck", 1);
			throw;
		}
	}

	private static void CleanupCache()
	{
		try
		{
			string persistentDataPath = Singleton<FilePathHelper>.Instance.GetPersistentDataPath("resource_repair/cache/");
			if (Directory.Exists(persistentDataPath))
			{
				Directory.Delete(persistentDataPath, recursive: true);
			}
		}
		catch (Exception arg)
		{
			LogGame.LogWarning($"资源修复成功，清理缓存失败：{arg}");
		}
	}
}
