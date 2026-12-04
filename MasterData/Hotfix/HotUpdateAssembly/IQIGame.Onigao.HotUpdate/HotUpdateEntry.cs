using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.USDK;
using UnityEngine;

namespace IQIGame.Onigao.HotUpdate;

public static class HotUpdateEntry
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitSDK_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private int _003Ci_003E5__2;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private UniTask<AlertResult>.Awaiter _003C_003Eu__2;

		private UniTask.Awaiter _003C_003Eu__3;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				UniTask<bool>.Awaiter awaiter3;
				UniTask<AlertResult>.Awaiter awaiter2;
				UniTask.Awaiter awaiter;
				switch (num)
				{
				default:
					_003Ci_003E5__2 = 0;
					goto IL_0183;
				case 0:
					awaiter3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007b;
				case 1:
					awaiter2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fa;
				case 2:
					{
						awaiter = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_016a;
					}
					IL_0183:
					if (_003Ci_003E5__2 < 3)
					{
						awaiter3 = InitSDKInner().GetAwaiter();
						if (!awaiter3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
							return;
						}
						goto IL_007b;
					}
					result = false;
					break;
					IL_007b:
					if (awaiter3.GetResult())
					{
						result = true;
						break;
					}
					awaiter2 = UpdateUIMgr.ShowAlert(UpdateUIMgr.i18nAset.ERR_SDK_INIT_FAIL, UpdateUIMgr.i18nAset.TextButtonConform).GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
					goto IL_00fa;
					IL_016a:
					awaiter.GetResult();
					_003Ci_003E5__2++;
					goto IL_0183;
					IL_00fa:
					awaiter2.GetResult();
					awaiter = UniTask.Delay(1000).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__3 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_016a;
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

	private static readonly HashSet<string> _completedStagePatchTags = new HashSet<string>(StringComparer.Ordinal);

	public static bool EnableGamePlayPdbLoading { get; set; } = true;

	public static bool CanCheckResourceIntegrity => CheckHotUpdate();

	public static bool IsStagePatchRunning { get; private set; }

	public static async void Init()
	{
		_completedStagePatchTags.Clear();
		SetResolution(1080);
		UpdateUIMgr.ShowUI(autoPlayVideo: true);
		await InitSDK();
		await StartHotUpdate();
		if (!PatchLogicUtility.IsQuitting)
		{
			FrameworkEntry.GetModule<ResManager>().InitAssetBundle();
			UpdateUIMgr.useResManager = true;
			UpdateUIMgr.ShowUI();
			LoadGamePlayAndEnter().Forget();
		}
	}

	[AsyncStateMachine(typeof(_003CInitSDK_003Ed__7))]
	private static UniTask<bool> InitSDK()
	{
		_003CInitSDK_003Ed__7 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static UniTask<bool> InitSDKInner()
	{
		if (!FrameworkEntry.ProjectSetting.IsSDKMode())
		{
			return UniTask.FromResult(value: true);
		}
		AutoResetUniTaskCompletionSource<bool> autoResetUniTaskCompletionSource = AutoResetUniTaskCompletionSource<bool>.Create();
		IQIUSDK.Instance.OnInitFailed = (string msg) =>
		{
			LogGame.LogError("SDK Init Fail msg = " + msg);
			autoResetUniTaskCompletionSource.TrySetResult(result: false);
		};
		IQIUSDK.Instance.OnInitSuccess = () =>
		{
			autoResetUniTaskCompletionSource.TrySetResult(result: true);
		};
		IQIUSDK.Instance.init();
		return autoResetUniTaskCompletionSource.Task;
	}

	public static void SetResolution(int height)
	{
		int width = Screen.width;
		int height2 = Screen.height;
		float num = (float)width / (float)height2;
		Screen.SetResolution((int)((float)height * num), height, fullscreen: true);
	}

	private static bool CheckHotUpdate()
	{
		if (!Application.isEditor && !PatchLogicUtility.ActivePatchLogic)
		{
			return false;
		}
		return true;
	}

	public static async UniTask StartHotUpdate()
	{
		_completedStagePatchTags.Remove("2");
		if (!CheckHotUpdate())
		{
			return;
		}
		using PatchController patchController = new PatchController().Init();
		await patchController.StartPatch(true, 1);
		if (!PatchLogicUtility.IsQuitting && !PatchLogicUtility.RequiresRestart)
		{
			await ResourceRepair.RunIfRequestedAsync(patchController.patchLogicContext.remoteVersion?.resVersion);
		}
		if (!PatchLogicUtility.IsQuitting && !PatchLogicUtility.RequiresRestart && !patchController.patchLogicContext.needsStage2UpdateAfterPatch)
		{
			_completedStagePatchTags.Add("2");
		}
	}

	public static async UniTask StartPatchWithUI(params int[] tags)
	{
		PatchFileInfo.ValidateTags(tags, "StartPatchWithUI");
		if (PatchLogicUtility.IsQuitting || PatchLogicUtility.RequiresRestart)
		{
			throw new OperationCanceledException("更新流程已请求退出或重启。");
		}
		HashSet<int> hashSet = ((tags == null) ? new HashSet<int>() : new HashSet<int>(tags));
		int[] array = new int[hashSet.Count];
		hashSet.CopyTo(array);
		Array.Sort(array);
		string tagKey = string.Join(",", array);
		if (_completedStagePatchTags.Contains(tagKey))
		{
			return;
		}
		if (IsStagePatchRunning)
		{
			LogGame.LogError("阶段资源更新期间重复发起更新，退出游戏以避免共享缓存冲突。");
			PatchLogicUtility.QuitGame();
			throw new OperationCanceledException("重复阶段更新已终止游戏流程。");
		}
		if (!CheckHotUpdate())
		{
			return;
		}
		IsStagePatchRunning = true;
		try
		{
			using PatchController patchController = new PatchController().Init();
			await patchController.StartPatch(requestLatestVersion: false, array);
			if (PatchLogicUtility.IsQuitting || PatchLogicUtility.RequiresRestart)
			{
				throw new OperationCanceledException("阶段资源更新已终止游戏流程。");
			}
		}
		finally
		{
			try
			{
				UpdateUIMgr.CloseUI();
			}
			finally
			{
				IsStagePatchRunning = false;
			}
		}
		_completedStagePatchTags.Add(tagKey);
	}

	public static async UniTaskVoid LoadGamePlayAndEnter()
	{
		if (PatchLogicUtility.IsQuitting || PatchLogicUtility.RequiresRestart)
		{
			return;
		}
		if (!LoadHotDlls.IsMetadataLoaded)
		{
			LoadHotDlls.LoadMetadataForAOTAssemblies();
		}
		ResLoader resloader = ResLoader.Create();
		bool loadPdb = EnableGamePlayPdbLoading;
		Assembly rendering;
		Assembly renderingExt;
		Assembly frameworkExt;
		Assembly assembly;
		try
		{
			rendering = await LoadHotDlls.LoadHotUpdateAssembly(resloader, "IQIGameRendering.dll.bytes", loadPdb);
			renderingExt = await LoadHotDlls.LoadHotUpdateAssembly(resloader, "IQIGameRendering.Extension.dll.bytes", loadPdb);
			frameworkExt = await LoadHotDlls.LoadHotUpdateAssembly(resloader, "IQIGameFrameworkExtAssembly.dll.bytes", loadPdb);
			assembly = await LoadHotDlls.LoadHotUpdateAssembly(resloader, "IQIGameGamePlayAssembly.dll.bytes", loadPdb);
		}
		finally
		{
			resloader.Put2Pool();
		}
		if (frameworkExt == null || assembly == null || rendering == null || renderingExt == null)
		{
			LogGame.LogError("LoadHotDlls.LoadHotUpdateAssembly GamePlays failed!");
			return;
		}
		Type type = assembly.GetType("IQIGame.Onigao.GamePlay.ProcedureEntry");
		if (type != null)
		{
			type.InvokeMember("EnterGame", BindingFlags.InvokeMethod, null, null, null);
		}
		else
		{
			LogGame.LogError("Not find type GamePlay");
		}
	}
}
