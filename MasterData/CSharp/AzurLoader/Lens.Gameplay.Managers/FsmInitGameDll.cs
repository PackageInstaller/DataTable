using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AK.Wwise;
using Azur;
using Azur.Core.MMap;
using Azur.Gameplay.Log;
using Azur.VersionCheck;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Utility;
using MJUnionSDK;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers;

public class FsmInitGameDll : IStateNode
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CProcessAll_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FsmInitGameDll _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			FsmInitGameDll fsmInitGameDll = _003C_003E4__this;
			bool result;
			try
			{
				UniTask.Awaiter awaiter;
				if (num != 0)
				{
					if (!AssemblyHotfixUtil.IsHotfixEnabled(((FsmInfoData)fsmInitGameDll._machine.GetBlackboardValue("FsmInfoData")).PlayMode))
					{
						goto IL_008e;
					}
					awaiter = fsmInitGameDll.ProcessHotfixAssemblies().GetAwaiter();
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
				goto IL_008e;
				IL_008e:
				result = true;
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

	private const string WEGAME_CHANNEL_CODE = "C002";

	private const string WEGAME_SUB_CHANNEL_CODE = "SC020";

	private StateMachine _machine;

	private VersionUpdateUI _proxy;

	void IStateNode.OnCreate(StateMachine machine)
	{
		_machine = machine;
	}

	void IStateNode.OnEnter()
	{
		Run().Forget();
	}

	void IStateNode.OnUpdate()
	{
	}

	void IStateNode.OnExit()
	{
	}

	private async UniTaskVoid Run()
	{
		AzurAssets.ClearCache();
		FsmInfoData fsmInfoData = (FsmInfoData)_machine.GetBlackboardValue("FsmInfoData");
		SaveNewestAssetVersion();
		_proxy = fsmInfoData.VersionUpdateProxy as VersionUpdateUI;
		_proxy?.OnUpdateComplete();
		VStringManager.InitAfterHotfix();
		await ProcessAll();
		YooAssets.SetDefaultPackage(YooAssets.GetPackage(AzurAssets.DefaultPackageName));
		await UniTask.Yield();
		ReloadAudioConfigSync();
		if (fsmInfoData.NeedCloseGameAfterUpdate)
		{
			if (MJSDKManager.GetChannelCode() == "C002" && MJSDKManager.GetSubChannelCode() == "SC020")
			{
				CommonUtil.OpenSimpleTip(CommonUtil.QuitGame, BuiltInLangStringUtility.Get("update_complete_restart_other"));
			}
			else
			{
				CommonUtil.OpenSimpleTip(TryQuitAndRestartApp, BuiltInLangStringUtility.Get("update_complete_restart"));
			}
		}
		else
		{
			_machine.ChangeState<FsmShaderWarmUp>();
		}
	}

	private void ReloadAudioConfigSync()
	{
		AudioManager instance = AudioManager.instance;
		if (Define.projectType != EProjectType.Bundle)
		{
			return;
		}
		RawFileHandle rawFileHandle = AzurAssets.LoadRawFileSync("Assets/ResourcesAssets/WwiseData/BaseData/Config/" + AudioUtil.GetPlatformName() + "/SoundbanksInfo.bytes");
		string text = string.Empty;
		try
		{
			if (rawFileHandle.Status == EOperationStatus.Succeed)
			{
				text = rawFileHandle.GetRawFilePath();
			}
		}
		finally
		{
			rawFileHandle.Release();
		}
		if (!string.IsNullOrEmpty(text))
		{
			SoundBankRuntimeData soundBankRuntimeData = SoundBankRuntimeUtil.ReadFromFile(text);
			MethodInfo method = typeof(AudioManager).GetMethod("ConvertConfig", BindingFlags.Instance | BindingFlags.NonPublic, null, new Type[1] { typeof(SoundBankRuntimeData) }, null);
			if (method == null)
			{
				throw new MissingMethodException(typeof(AudioManager).FullName, "ConvertConfig");
			}
			method.Invoke(instance, new object[1] { soundBankRuntimeData });
		}
	}

	private void SaveNewestAssetVersion()
	{
		YooAssets.SetAllCachePackageVersion(InfoManager.AssetVersion);
		YooAssets.SaveCacheVersion(InfoManager.AssetVersion);
		PlayerPrefsUtility.Save();
	}

	[AsyncStateMachine(typeof(_003CProcessAll_003Ed__11))]
	private UniTask<bool> ProcessAll()
	{
		_003CProcessAll_003Ed__11 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private async UniTask ProcessHotfixAssemblies()
	{
		string[] gameDependencies = AssemblyHotfixUtil.Assembly.GameDependencies;
		for (int i = 0; i < gameDependencies.Length; i++)
		{
			await AssemblyHotfixUtil.LoadDifferentialHybridAssemblyFromPackage(gameDependencies[i]);
		}
		await AssemblyHotfixUtil.LoadDifferentialHybridAssemblyFromPackage(AssemblyHotfixUtil.Assembly.AzurGame);
	}

	private void TryQuitAndRestartApp()
	{
		try
		{
			ResCheckHelper.QuitAndRestartApp();
		}
		catch (Exception ex)
		{
			MJLog.LogError("QuitAndRestartApp 执行失败，降级为 Application.Quit。错误：{0}", ex.Message, ELogModule.Login);
			Application.Quit();
		}
	}
}
