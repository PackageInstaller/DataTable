using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using UnityEngine;
using UnityEngine.Networking;

namespace IQIGame.Onigao.HotUpdate;

internal class PatchLogic_RequestPatchManifest : IPatchLogic, IDisposable
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestRemotePatchManifest_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PatchLogicContext patchContext;

		private string _003CversionString_003E5__2;

		private string _003ChashValue_003E5__3;

		private string _003CcachePath_003E5__4;

		private UnityWebRequest _003CrequestHash_003E5__5;

		private UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter _003C_003Eu__1;

		private UniTask<WebRequestFileDownload.FileDownloadResult>.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				UniTask<WebRequestFileDownload.FileDownloadResult>.Awaiter awaiter;
				if (num != 0)
				{
					if (num == 1)
					{
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0257;
					}
					_003CversionString_003E5__2 = patchContext.remoteVersion.resVersion.ToString();
					string uri = PatchLogicUtility.GetGameUpdateUrl(_003CversionString_003E5__2) + "/patch/" + PatchLogicUtility.GetPatchManfistHashFileName(_003CversionString_003E5__2);
					_003ChashValue_003E5__3 = string.Empty;
					_003CrequestHash_003E5__5 = UnityWebRequest.Get(uri);
				}
				try
				{
					UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter awaiter2;
					if (num != 0)
					{
						_003CrequestHash_003E5__5.timeout = 10;
						awaiter2 = _003CrequestHash_003E5__5.SendWebRequest().GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
					}
					else
					{
						awaiter2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					awaiter2.GetResult();
					if (_003CrequestHash_003E5__5.result != UnityWebRequest.Result.Success || _003CrequestHash_003E5__5.responseCode != 200)
					{
						UnityEngine.Debug.LogError("request patch manifest hash value failed:" + _003CrequestHash_003E5__5.error);
						UpdateUIMgr.ShowError(string.Format(UpdateUIMgr.i18nAset.Err_DownloadPatchManifest_Server, _003CrequestHash_003E5__5.result, _003CrequestHash_003E5__5.responseCode));
						result = false;
					}
					else
					{
						_003ChashValue_003E5__3 = _003CrequestHash_003E5__5.downloadHandler.text;
						if (_003ChashValue_003E5__3.Length == 32)
						{
							goto end_IL_0065;
						}
						result = false;
					}
					goto end_IL_0007;
					end_IL_0065:;
				}
				finally
				{
					if (num < 0 && _003CrequestHash_003E5__5 != null)
					{
						((IDisposable)_003CrequestHash_003E5__5).Dispose();
					}
				}
				_003CrequestHash_003E5__5 = null;
				string url = PatchLogicUtility.GetGameUpdateUrl(_003CversionString_003E5__2) + "/patch/" + PatchLogicUtility.GetPatchManfistFileName(_003CversionString_003E5__2);
				_003CcachePath_003E5__4 = Singleton<FilePathHelper>.Instance.GetPersistentDataPath("patch/cache/" + _003ChashValue_003E5__3 + ".bytes");
				awaiter = new WebRequestFileDownload().DownloadFile(url, _003CcachePath_003E5__4).GetAwaiter();
				if (!awaiter.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = awaiter;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
				goto IL_0257;
				IL_0257:
				WebRequestFileDownload.FileDownloadResult result2 = awaiter.GetResult();
				string result3;
				if (result2 != WebRequestFileDownload.FileDownloadResult.Success)
				{
					UnityEngine.Debug.LogError($"Download patch manifest failed:{result2}");
					UpdateUIMgr.ShowError(string.Format(UpdateUIMgr.i18nAset.Err_DownloadPatchManifest_Download, result2));
					result = false;
				}
				else if (!HashUtility.TryFileMD5(_003CcachePath_003E5__4, out result3))
				{
					UnityEngine.Debug.LogError("Get patch manifest hash failed:" + _003CcachePath_003E5__4);
					if (File.Exists(_003CcachePath_003E5__4))
					{
						File.Delete(_003CcachePath_003E5__4);
					}
					UpdateUIMgr.ShowError(UpdateUIMgr.i18nAset.Err_DownloadPatchManifest_Md5Gen);
					result = false;
				}
				else if (result3 != _003ChashValue_003E5__3)
				{
					UnityEngine.Debug.LogError("Patch manifest hash not match:" + result3 + " != " + _003ChashValue_003E5__3);
					if (File.Exists(_003CcachePath_003E5__4))
					{
						File.Delete(_003CcachePath_003E5__4);
					}
					UpdateUIMgr.ShowError(UpdateUIMgr.i18nAset.Err_DownloadPatchManifest_Md5Match);
					result = false;
				}
				else
				{
					string persistentDataPath = Singleton<FilePathHelper>.Instance.GetPersistentDataPath("patch/" + PatchLogicUtility.GetPatchManfistFileName(_003CversionString_003E5__2));
					if (File.Exists(persistentDataPath))
					{
						File.Delete(persistentDataPath);
					}
					File.Move(_003CcachePath_003E5__4, persistentDataPath);
					if (!PatchLogicUtility.TryLoadLocalPatchManifestFile(_003CversionString_003E5__2, out var patchManifestData))
					{
						result = false;
					}
					else
					{
						patchContext.latestPatchManifest = patchManifestData;
						result = true;
					}
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CversionString_003E5__2 = null;
				_003ChashValue_003E5__3 = null;
				_003CcachePath_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CversionString_003E5__2 = null;
			_003ChashValue_003E5__3 = null;
			_003CcachePath_003E5__4 = null;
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

	public async UniTask Run(PatchLogicContext patchContext)
	{
		bool result = false;
		int retryCount = 0;
		while (!result)
		{
			try
			{
				result = await RequestRemotePatchManifest(patchContext);
			}
			catch (UnityWebRequestException arg)
			{
				UnityEngine.Debug.LogWarning($"request patch manifest failed:{arg}");
				if (await UpdateUIMgr.ShowAlert(UpdateUIMgr.i18nAset.Err_DownloadPatchManifest_Net, UpdateUIMgr.i18nAset.TextButtonRetry, UpdateUIMgr.i18nAset.TextButtonQuit) == AlertResult.Cancel)
				{
					PatchLogicUtility.QuitGame();
					return;
				}
			}
			catch (Exception arg2)
			{
				Singleton<EventLogUtil>.Instance.TrackHotUpdate(patchContext, 202, 2, "download manifest err");
				UnityEngine.Debug.LogError($"RequestRemotePatchManifest failed:{arg2}");
				await UpdateUIMgr.ShowAlert(UpdateUIMgr.i18nAset.Err_DownloadPatchManifest_Exception, UpdateUIMgr.i18nAset.TextButtonQuit);
				PatchLogicUtility.QuitGame();
				return;
			}
			if (!result)
			{
				if (retryCount > 3)
				{
					Singleton<EventLogUtil>.Instance.TrackHotUpdate(patchContext, 202, 2, "download manifest err1");
					await UpdateUIMgr.ShowAlert(UpdateUIMgr.i18nAset.Err_DownloadPatchManifest, UpdateUIMgr.i18nAset.TextButtonQuit);
					PatchLogicUtility.QuitGame();
					return;
				}
				retryCount++;
				await UniTask.Delay(3000);
			}
		}
		UpdateUIMgr.CleanError();
		await patchContext.RunPatchLogic<PatchLogic_VerifyExistResourceFiles>();
	}

	[AsyncStateMachine(typeof(_003CRequestRemotePatchManifest_003Ed__1))]
	public UniTask<bool> RequestRemotePatchManifest(PatchLogicContext patchContext)
	{
		_003CRequestRemotePatchManifest_003Ed__1 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine.patchContext = patchContext;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void Dispose()
	{
	}
}
