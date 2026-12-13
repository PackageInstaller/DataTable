using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_StartDialog)]
public class GuideActionStartDialog : GuideAction
{
	private bool m_needShowUi;

	public override void OnRelease()
	{
		base.OnRelease();
		m_needShowUi = false;
	}

	protected override void OnHandle()
	{
		StartTimer(0f, OnHandleInternal);
	}

	private void OnHandleInternal()
	{
		int param = GetParam<int>(0);
		m_needShowUi = GetParam<bool>(1);
		Debug.Log("StartGuide: Dialog " + param);
		if (!m_needShowUi)
		{
			if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null)
			{
				ShowBattleUI(_1: false);
			}
			else
			{
				ShowWorldUI(_1: false);
			}
		}
		DialogUITask.StartDialogUITask(param, DialogCallType.Guide, OnDialogEnd);
		Singleton<GuideManager>.Instance.SetEnableInput(EGuideEnableInputType.UIEvent, _1: true);
	}

	private void OnDialogEnd(int _1)
	{
		Singleton<GuideManager>.Instance.SetEnableInput(EGuideEnableInputType.UIEvent, _1: false);
		if (!m_needShowUi)
		{
			if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null)
			{
				ShowBattleUI(_1: true);
			}
			else
			{
				ShowWorldUI(_1: true);
			}
		}
		StartTimer(0f, End);
	}

	private void ShowBattleUI(bool _1)
	{
		if (BattleStaticVar.isInMainBattleState)
		{
			BattleUITask.GetUITask().ShowOrHideBattleUIPrefab(_1);
		}
	}

	private void ShowWorldUI(bool _1)
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(WorldMapUITask).Name) is WorldMapUITask worldMapUITask)
		{
			worldMapUITask.SetMapUIActive(WorldMapUITask.MapUIActiveType.GuideDialog, _1);
		}
	}

	protected override void OnAbort()
	{
		TaskManager.Instance.StopTaskWithTaskName(typeof(DialogUITask).Name);
		if (!m_needShowUi)
		{
			if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null)
			{
				ShowBattleUI(_1: true);
			}
			else
			{
				ShowWorldUI(_1: true);
			}
		}
		ShowWorldUI(_1: true);
	}
}
