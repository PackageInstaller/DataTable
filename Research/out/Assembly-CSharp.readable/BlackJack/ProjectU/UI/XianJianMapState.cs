using System;
using System.Collections;
using BlackJack.ProjectU.ActivityCamp;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class XianJianMapState : MapBaseState
{
	private bool m_stopLoading;

	private Action m_enterEndAction;

	public XianJianMapState()
	{
		m_state = WorldMapOrEnterBattleState.XianJianMap;
	}

	public void SetEnterMapParam(bool p1, Action p2)
	{
		m_stopLoading = p1;
		m_enterEndAction = p2;
	}

	public override void OnEnter()
	{
		int num = 16;
		if (WorldMapUtil.GetCurMapId() == num)
		{
			StopPreScene();
			m_corutineHelper.StartCorutine(OnLoadWorldMapCortine());
			return;
		}
		StopPreScene();
		Singleton<HappeningManager>.Instance.ChangeWorldMap(num, WorldMapPipeType.MapChange, (WorldMapPipeType p1) =>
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
			ActivityCampMapTask.PauseTask();
		}
		XuanYuanSwordMainSceneTask.StopTask();
		Singleton<BattleManager>.DestroyInstance();
		AudioPlayUtility.ClearMusicStack();
	}

	private IEnumerator LoadPreUI()
	{
		LoadingUITask p = LoadingUITask.StartLoadingUITask(LoadingType.Normal);
		yield return WaitUITask._0024mTb(p, WaitUITaskNtfType.LoadComplete);
		yield return new WaitSeconds(1.1f);
		GuideUITask p2 = GuideUITask.StartTask(null);
		yield return WaitUITask._0024mTb(p2, WaitUITaskNtfType.LoadComplete);
	}

	private IEnumerator LoadXianJianScene()
	{
		XianJianMapTask sceMapTask;
		if (XianJianMapTask.Instance() == null)
		{
			sceMapTask = XianJianMapTask.StartTask();
			yield return WaitSceneTask._0024PTb(sceMapTask, WaitUITaskNtfType.LoadComplete);
		}
		else
		{
			sceMapTask = XianJianMapTask.StartTask();
		}
		yield return 1;
		XianJianMapUITask p = sceMapTask.StartXianJianMapUITask();
		yield return WaitUITask._0024mTb(p, WaitUITaskNtfType.LoadComplete);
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
