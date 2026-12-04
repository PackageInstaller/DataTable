using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.USDK;
using UnityEngine;
using UnityEngine.Networking;

namespace IQIGame.Onigao.HotUpdate;

internal class PatchLogic_RequstVersionInfo : IPatchLogic, IDisposable
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequstRemoteVersionList_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<List<PatchRemoteVersion>> _003C_003Et__builder;

		public PatchLogicContext patchContext;

		private int _003CretryCount_003E5__2;

		private UnityWebRequest _003Crequest_003E5__3;

		private UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter _003C_003Eu__1;

		private UniTask<AlertResult>.Awaiter _003C_003Eu__2;

		private UniTask.Awaiter _003C_003Eu__3;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			List<PatchRemoteVersion> result;
			try
			{
				_ = 3;
				try
				{
					if ((uint)num > 3u)
					{
						UnityEngine.Debug.LogWarning("Request url = " + PatchLogicUtility.GetRequestVersionUrl());
						_003CretryCount_003E5__2 = 0;
						goto IL_002b;
					}
					goto IL_003c;
					IL_003c:
					try
					{
						UniTask<AlertResult>.Awaiter awaiter2;
						UniTask.Awaiter awaiter;
						switch (num)
						{
						default:
							_003Crequest_003E5__3.timeout = 10;
							goto case 0;
						case 0:
						{
							try
							{
								UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter awaiter3;
								if (num != 0)
								{
									awaiter3 = _003Crequest_003E5__3.SendWebRequest().GetAwaiter();
									if (!awaiter3.IsCompleted)
									{
										num = (_003C_003E1__state = 0);
										_003C_003Eu__1 = awaiter3;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
										return;
									}
								}
								else
								{
									awaiter3 = _003C_003Eu__1;
									_003C_003Eu__1 = default;
									num = (_003C_003E1__state = -1);
								}
								awaiter3.GetResult();
							}
							catch (UnityWebRequestException)
							{
							}
							if (_003Crequest_003E5__3.result != UnityWebRequest.Result.Success || _003Crequest_003E5__3.responseCode != 200)
							{
								if (_003CretryCount_003E5__2 > 3)
								{
									_003CretryCount_003E5__2 = 0;
									string msg = ((_003Crequest_003E5__3.result != UnityWebRequest.Result.ConnectionError) ? string.Format(UpdateUIMgr.i18nAset.Err_RequestVersion_Server, _003Crequest_003E5__3.result, _003Crequest_003E5__3.responseCode) : UpdateUIMgr.i18nAset.Err_RequestVersion_Net);
									awaiter2 = UpdateUIMgr.ShowAlert(msg, UpdateUIMgr.i18nAset.TextButtonRetry, UpdateUIMgr.i18nAset.TextButtonQuit).GetAwaiter();
									if (!awaiter2.IsCompleted)
									{
										num = (_003C_003E1__state = 1);
										_003C_003Eu__2 = awaiter2;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
										return;
									}
									goto IL_01bd;
								}
								goto IL_0263;
							}
							UpdateUIMgr.CleanError();
							RequestVersionInfo requestVersionInfo = (RequestVersionInfo)JsonUtility.FromJson(_003Crequest_003E5__3.downloadHandler.text, typeof(RequestVersionInfo));
							result = new List<PatchRemoteVersion>
							{
								new PatchRemoteVersion
								{
									appVersion = new Version(requestVersionInfo.appVersion),
									resVersion = new Version(requestVersionInfo.resVersion)
								}
							};
							break;
						}
						case 1:
							awaiter2 = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_01bd;
						case 2:
							awaiter = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0255;
						case 3:
							{
								awaiter = _003C_003Eu__3;
								_003C_003Eu__3 = default;
								num = (_003C_003E1__state = -1);
								goto IL_02ce;
							}
							IL_0255:
							awaiter.GetResult();
							result = null;
							break;
							IL_02ce:
							awaiter.GetResult();
							_003CretryCount_003E5__2++;
							goto IL_002b;
							IL_01bd:
							if (awaiter2.GetResult() == AlertResult.Cancel)
							{
								Singleton<EventLogUtil>.Instance.TrackHotUpdate(patchContext, 202, 2, "RequstRemoteVersionList err");
								PatchLogicUtility.QuitGame();
								awaiter = UniTask.Delay(3000).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = (_003C_003E1__state = 2);
									_003C_003Eu__3 = awaiter;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_0255;
							}
							goto IL_0263;
							IL_0263:
							awaiter = UniTask.Delay(1000).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__3 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_02ce;
						}
					}
					finally
					{
						if (num < 0 && _003Crequest_003E5__3 != null)
						{
							((IDisposable)_003Crequest_003E5__3).Dispose();
						}
					}
					goto end_IL_000c;
					IL_002b:
					_003Crequest_003E5__3 = UnityWebRequest.Get(PatchLogicUtility.GetRequestVersionUrl());
					goto IL_003c;
					end_IL_000c:;
				}
				catch (Exception message)
				{
					UnityEngine.Debug.LogError(message);
					result = null;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
		List<PatchRemoteVersion> list = await RequstRemoteVersionList(patchContext);
		if (list == null || list.Count == 0)
		{
			Singleton<EventLogUtil>.Instance.TrackHotUpdate(patchContext, 202, 2, "RequstRemoteVersionList err1");
			LogGame.LogError("RequstRemoteVersionList failed");
			await UpdateUIMgr.ShowAlert(UpdateUIMgr.i18nAset.Err_RequestVersion_Fail, UpdateUIMgr.i18nAset.TextButtonQuit);
			PatchLogicUtility.QuitGame();
			return;
		}
		UpdateUIMgr.CleanError();
		patchContext.remoteVersion = list.get_Item(0);
		if (patchContext.remoteVersion.appVersion < patchContext.localAppVersion)
		{
			UnityEngine.Debug.LogError("<ERROR>[PatchLogic_LoadLocalCacheVersionData] local app version is higher than remote app version");
			await UpdateUIMgr.ShowAlert(UpdateUIMgr.i18nAset.Err_RequestVersion_Version_Higher, UpdateUIMgr.i18nAset.TextButtonQuit);
			PatchLogicUtility.QuitGame();
		}
		else if (patchContext.remoteVersion.appVersion.Major != patchContext.localAppVersion.Major || patchContext.remoteVersion.appVersion.Minor != patchContext.localAppVersion.Minor)
		{
			Singleton<EventLogUtil>.Instance.TrackHotUpdate(patchContext, 202, 2, "whole package update");
			UnityEngine.Debug.LogWarning("[PatchLogic_LoadLocalCacheVersionData] whole package update");
			await UpdateUIMgr.ShowAlert(UpdateUIMgr.i18nAset.Err_RequestVersion_PackageVer, UpdateUIMgr.i18nAset.TextButtonConform);
			OpenUpdateAppUrl(patchContext.remoteVersion.appVersion.ToString());
			PatchLogicUtility.QuitGame();
		}
		else
		{
			await patchContext.RunPatchLogic<PatchLogic_LoadLocalCacheVersionData>();
		}
	}

	private void OpenUpdateAppUrl(string remoteVersion)
	{
		string channelId = FrameworkEntry.ProjectSetting.BuildInfo.ChannelName;
		int imgId = 0;
		if (FrameworkEntry.ProjectSetting.IsSDKMode())
		{
			channelId = IQIUSDK.Instance.getChannelId().ToString();
			imgId = IQIUSDK.Instance.getImgId();
		}
		Application.OpenURL(PatchLogicUtility.GetUpdateAppUrl(remoteVersion, channelId, imgId));
	}

	[AsyncStateMachine(typeof(_003CRequstRemoteVersionList_003Ed__2))]
	private UniTask<List<PatchRemoteVersion>> RequstRemoteVersionList(PatchLogicContext patchContext)
	{
		_003CRequstRemoteVersionList_003Ed__2 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<List<PatchRemoteVersion>>.Create();
		stateMachine.patchContext = patchContext;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void Dispose()
	{
	}
}
