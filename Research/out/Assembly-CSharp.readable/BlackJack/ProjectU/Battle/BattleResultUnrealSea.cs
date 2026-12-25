using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.ActivityCamp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultUnrealSea : BattleResultLocal
{
	protected int m_activityId;

	protected int m_levelId;

	protected bool m_isSectionCompleteBefore;

	protected int m_enterParam;

	protected override int sectionId => m_levelId;

	protected override void OnInit()
	{
		m_levelId = GameStaticVar.gamePlayer._0024KKd(0);
		m_activityId = GameStaticVar.gamePlayer._0024KKd(1);
		m_enterParam = GameStaticVar.gamePlayer._0024KKd(3);
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new UnRealSeaBattleNetTask(m_activityId, m_levelId, m_record);
	}

	protected override void OnLoadingEndAction()
	{
		ConfigDataUnrealSeaSetting value = null;
		ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(m_activityId, out value);
		if (value != null)
		{
			Debug.Log($"<color=#0055FF>[BattleResultUnrealSea] activityId {m_activityId}, {value.UI}</color>");
			if (value.UI != UnrealSeaUI.UnrealSeaUI_ActivityCamp)
			{
				_ = value.UI;
				_ = 4;
				base.OnLoadingEndAction();
				return;
			}
			if (isWin || ActivityCampMapTask.CanEnterMapAfterBattleFailed(value))
			{
				if (m_uiTask != null)
				{
					m_uiTask.Stop();
				}
				if (CommonUITask.Instance != null)
				{
					CommonUITask.Instance.EnterActivityCamp(m_activityId, () => true);
					return;
				}
			}
		}
		base.OnLoadingEndAction();
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("UnRealSeaLevelId", m_levelId);
		m_battleEndStepParamMap.Add("ActivityId", m_activityId);
		m_battleEndStepParamMap.Add("IsWin", isWin);
		m_battleEndStepParamMap.Add("IsWinBefore", m_collection != null && m_collection.isWinBefore);
		m_battleEndStepParamMap.Add("IsSectionCompleteBefore", m_isSectionCompleteBefore);
		m_battleEndStepParamMap.Add("EnterParam", m_enterParam);
	}

	protected override void OnStartResult()
	{
		m_isSectionCompleteBefore = IsSectionCompleted();
		base.OnStartResult();
	}

	protected override bool SendStartBattleNetTask()
	{
		UnrealSeaBattleStartNetTask unrealSeaBattleStartNetTask = new UnrealSeaBattleStartNetTask(m_activityId, m_levelId);
		unrealSeaBattleStartNetTask.EventOnStop += OnNetTaskEnd;
		unrealSeaBattleStartNetTask.Start();
		return true;
	}

	protected virtual void OnNetTaskEnd(Task p1)
	{
		int[] array = GameStaticVar.gamePlayer._0024lKd();
		array[3] = m_enterParam;
		GameStaticVar.gamePlayer._0024LKd(BattleType.BattleType_UnrealSea, array);
		UnrealSeaBattleStartNetTask unrealSeaBattleStartNetTask = p1 as UnrealSeaBattleStartNetTask;
		HandleRestartBattleNetTask(unrealSeaBattleStartNetTask.IsNetworkError, unrealSeaBattleStartNetTask.Result);
	}

	protected override bool IsLevelCompleted()
	{
		return GameStaticVar.gamePlayer._0024qae(m_levelId);
	}

	private bool IsSectionCompleted()
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(m_levelId);
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ((configDataUnrealSeaLevelInfo != null && configDataUnrealSeaLevelInfo.Belong != null) ? configDataUnrealSeaLevelInfo.Belong.Belong : null);
		if (configDataUnrealSeaInfo != null && GameStaticVar.gamePlayer != null)
		{
			return GameStaticVar.gamePlayer._0024Qae(configDataUnrealSeaInfo.ID);
		}
		return false;
	}
}
