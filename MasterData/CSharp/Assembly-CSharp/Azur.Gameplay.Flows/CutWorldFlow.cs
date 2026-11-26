using System.Diagnostics;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;
using Lens.Gameplay.UI.BlackMask;
using Protocal.ProtoID;
using UnityEngine;

namespace Azur.Gameplay.Flows;

public class CutWorldFlow : BaseFlow
{
	private ProfilerTime _pt;

	private bool old_OPEN_ENTITY_FRAMES_LOAD;

	private bool m_isCloudGame;

	private readonly TransferPresentationController m_TransferPresentation = new TransferPresentationController();

	private Stopwatch m_Watch;

	protected override async UniTask OnStart()
	{
		ClientReadyTask.ClearReportedPlayerLoaded();
		m_isCloudGame = RuntimeConfigurationManager.IsCloudGame;
		if (Macro.OPEN_LOADINGSCENE_SYNC_LOAD && !m_isCloudGame)
		{
			Macro.forceSyncLoadAssetMask = ACF.SetFlag(Macro.forceSyncLoadAssetMask, 1);
			Macro.isLoadingSceneBlockFrames = true;
			Macro.isLoadingSceneClearPool = true;
		}
		_pt = new ProfilerTime("CutWorldFlow::OnStart");
		old_OPEN_ENTITY_FRAMES_LOAD = Macro.OPEN_ENTITY_FRAMES_LOAD;
		Macro.OPEN_ENTITY_FRAMES_LOAD = false;
		GameFlow.flowEvent.Dispatch(EGameFlowEvent.CutWorldStart);
		ServiceProxy.Instance.Get<MoveService>().IsCanEnableSend(canSend: false);
		SingletonMono<FrameRateManager>.Instance.SetDynamicFrameRateEnable(EDynamicFrameRateType.Loading, enable: true);
		m_Watch = Stopwatch.StartNew();
		MJLog.LogImportant("{0}: [{1}]切换场景流程开始 | 当前是否为加载最大值:{2}", "[GameFlow]", Time.frameCount, Macro.isLoadingSceneBlockFrames, ELogModule.GameFlowTask);
		LoadingTypeArgs taskRunningArgs = GetTaskRunningArgs<LoadingTypeArgs>();
		if (taskRunningArgs != null)
		{
			float num = ((taskRunningArgs.transferFadeIn > 0f) ? taskRunningArgs.transferFadeIn : 0f);
			float fadeOut = ((taskRunningArgs.transferFadeOut > 0f) ? taskRunningArgs.transferFadeOut : 0f);
			m_TransferPresentation.Open(taskRunningArgs.loadingType, ETransferPresentationContext.Standard, num, fadeOut, taskRunningArgs.transferIsContinuous, taskRunningArgs.transferCloseKiboLoading);
			if (m_TransferPresentation.UsesBlackMask)
			{
				await UniTask.WaitForSeconds(num + 0.167f);
			}
		}
		UIManager.BackToRoot();
		BattleManager.ForceOutBattle();
		float cutWorldDelay = ProxyHelper.GetCutWorldDelay();
		ProxyManager proxyCenter = AzurWorld.proxyCenter;
		if (proxyCenter == null || proxyCenter.curWorldType != EWorldType.KiboDuelArena)
		{
			await UniTask.WaitForSeconds(cutWorldDelay);
		}
		else
		{
			await UniTask.WhenAll(UniTask.WaitForSeconds(cutWorldDelay), PageKiboDuelPVPLoading.WaitForSceneLoaded());
		}
		CameraManager.SetWorldCameraColliderEnable(enable: false);
		AzurAssets.SetUnloadStatus(pause: true);
		CameraManager.ActivateTactics(ECameraType.NewWorld);
		GameFlow.flowEvent.Dispatch(EGameFlowEvent.LateCutWorldStart);
	}

	protected override void OnUpdate()
	{
		m_TransferPresentation.UpdateProgress(Progress);
	}

	protected override void OnComplete()
	{
		_pt.Stamp("CutWorldFlow::OnComplete");
		_pt.Finish();
		AzurAssets.UnloadAllPackagesUnusedAssets(needResUnloadUnusedAssets: false, ignoreDelayDestroyTime: true);
		m_Watch.Stop();
		MJLog.LogImportant("[LogTag.FLOW : {0}][切换场景流程 流程结束] [帧:{2}] 总计加载时长:{1}ms 切换场景流程完成", "[GameFlow]", m_Watch.ElapsedMilliseconds, Time.frameCount, ELogModule.GameFlowTask);
		GameFlow.flowEvent.Dispatch(EGameFlowEvent.CutWorldComplete);
		NetManager.SendMessage(CSProtoIDType.CSProtoMapLoadFinish);
		ServiceProxy.Instance.Get<MoveService>().IsCanEnableSend(canSend: true);
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.RefreshForbidFlyArea);
		CameraManager.PlayBindTarget(null);
		(CameraManager.GetTactics(ECameraType.NewWorld) as NewBigWorldCameraTacticsManager)?.ResetCameraDirectionToCharacterOrientation();
		m_TransferPresentation.Close("CutWorldFlow");
		AzurAssets.SetUnloadStatus(pause: false);
		if (Macro.OPEN_LOADINGSCENE_SYNC_LOAD && !m_isCloudGame)
		{
			if (ResStrategyMgr.battleConfig.preloadElementConfig)
			{
				SkillConfigManager.PreloadAllElement();
			}
			Macro.forceSyncLoadAssetMask = ACF.ClearFlag(Macro.forceSyncLoadAssetMask, 1);
			Macro.isLoadingSceneBlockFrames = false;
			Macro.isLoadingSceneClearPool = false;
		}
		Macro.OPEN_ENTITY_FRAMES_LOAD = old_OPEN_ENTITY_FRAMES_LOAD;
		SingletonMono<FrameRateManager>.Instance.SetDynamicFrameRateEnable(EDynamicFrameRateType.Loading, enable: false);
	}

	protected override void OnEnd()
	{
		GameFlow.flowEvent.Dispatch(EGameFlowEvent.CutWorldEnd);
		CameraManager.SetWorldCameraColliderEnable(enable: true);
	}

	protected override void OnReset()
	{
		m_TransferPresentation.Close("CutWorldFlow.Reset");
	}
}
