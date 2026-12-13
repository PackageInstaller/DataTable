using System;
using System.Collections;
using BlackJack.ConfigData;
using BlackJack.ProjectU.ActivityCamp;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class BaoQTMapState : MapBaseState
{
	private bool m_stopLoading;

	private Action m_enterEndAction;

	public BaoQTMapState()
	{
		m_state = WorldMapOrEnterBattleState.BaoQTMap;
	}

	public void SetEnterMapParam(bool _1, Action _1)
	{
		m_stopLoading = _1;
		m_enterEndAction = _1;
	}

	public override void OnEnter()
	{
		int num = 17;
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_BaoQingTian);
		if (activityInfo != null && activityInfo._0024ECe().ActivitionParam1 != 0)
		{
			num = activityInfo._0024ECe().ActivitionParam1;
		}
		if (WorldMapUtil.GetCurMapId() == num)
		{
			StopPreScene();
			m_corutineHelper.StartCorutine(OnLoadWorldMapCortine());
			return;
		}
		StopPreScene();
		Singleton<HappeningManager>.Instance.ChangeWorldMap(num, WorldMapPipeType.MapChange, delegate
		{
			StopPreScene();
			m_corutineHelper.StartCorutine(OnLoadWorldMapCortine());
		});
	}

	private IEnumerator OnLoadWorldMapCortine()
	{
		yield return LoadPreUI();
		yield return LoadXianJianScene();
		base.OnEnter();
	}

	private void StopPreScene()
	{
		if (WorldMapTask.Instance() != null)
		{
			WorldMapTask.StopTask();
		}
		if (CampMapTask.Instance != null)
		{
			CampMapTask.StopTask();
		}
		if (ActivityCampMapTask.Instance != null)
		{
			ActivityCampMapTask.StopTask();
		}
		Singleton<BattleManager>.DestroyInstance();
		AudioPlayUtility.ClearMusicStack();
	}

	private IEnumerator LoadPreUI()
	{
		LoadingUITask loadingUITask = LoadingUITask.StartLoadingUITask(LoadingType.Normal);
		yield return WaitUITask._0024atb(loadingUITask, WaitUITaskNtfType.LoadComplete);
		yield return new WaitSeconds(1.1f);
		GuideUITask guideUITask = GuideUITask.StartTask(null);
		yield return WaitUITask._0024atb(guideUITask, WaitUITaskNtfType.LoadComplete);
	}

	private IEnumerator LoadXianJianScene()
	{
		BaoQingTianMapTask sceMapTask;
		if (BaoQingTianMapTask.Instance() == null)
		{
			sceMapTask = BaoQingTianMapTask.StartTask();
			yield return WaitSceneTask._0024Dtb(sceMapTask, WaitUITaskNtfType.LoadComplete);
		}
		else
		{
			sceMapTask = BaoQingTianMapTask.StartTask();
		}
		yield return 1;
		BaoQTMapUITask baoQTMapUITask = sceMapTask.StartBaoQTMapUITask();
		yield return WaitUITask._0024atb(baoQTMapUITask, WaitUITaskNtfType.LoadComplete);
		sceMapTask.EnterWorldMapNextStep();
		yield return 1;
		if (m_stopLoading)
		{
			LoadingUITask.StopLoadingUITask();
		}
		sceMapTask.EnterWorldAftLoading();
		if (m_enterEndAction != null)
		{
			m_enterEndAction();
		}
	}
}
