using System;
using System.Linq;
using System.Reflection;
using Azur;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers;

internal class FsmVersionUpdateEnd : IStateNode
{
	private StateMachine _machine;

	private VersionUpdateUI _proxy;

	void IStateNode.OnCreate(StateMachine machine)
	{
		_machine = machine;
	}

	void IStateNode.OnEnter()
	{
		VersionUpdateEnd().Forget();
	}

	void IStateNode.OnUpdate()
	{
	}

	private void GameStartUp()
	{
		if (IsNoGameplayMode())
		{
			AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly a) => a.GetName().Name == AssemblyHotfixUtil.Assembly.AzurGame).GetType("GameStart.WithoutGameplay.GameStartWithoutGameplay")
				.GetMethod("Startup")
				.Invoke(null, null);
		}
		else
		{
			AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly a) => a.GetName().Name == AssemblyHotfixUtil.Assembly.AzurGame).GetType("Lens.GameStartNew")
				.GetMethod("Startup")
				.Invoke(null, null);
		}
	}

	private async UniTaskVoid VersionUpdateEnd()
	{
		FsmInfoData fsmInfoData = (FsmInfoData)_machine.GetBlackboardValue("FsmInfoData");
		ResourcePackage package = YooAssets.GetPackage(AzurAssets.DefaultPackageName);
		YooAssets.SetDefaultPackage(package);
		package.ReleaseHistoryManifest();
		await UniTask.Yield();
		fsmInfoData.FinishCallBack?.Invoke();
		if (fsmInfoData.PackageDownloadPage != null)
		{
			fsmInfoData.PackageDownloadPage.Release();
			fsmInfoData.PackageDownloadPage = null;
		}
		fsmInfoData.VersionUpdatePage?.Release();
		await UniTask.DelayFrame(1);
		GameStartUp();
		_machine.ChangeState<FsmUpdaterDone>();
	}

	void IStateNode.OnExit()
	{
	}

	private bool IsNoGameplayMode()
	{
		GameObject gameObject = GameObject.Find("AzurShell");
		if ((bool)gameObject)
		{
			return gameObject.GetComponent<AzurShell>().config.entryType == EEntryType.GameWithoutGameplay;
		}
		return false;
	}
}
