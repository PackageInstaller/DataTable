using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ActionRemainTimeUIController : UIControllerBase
{
	private ControllerId m_activeControllerId = ControllerId.ControllerId_None;

	[AutoBind("./MineActionTip", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mineActionTip;

	[AutoBind("./MineActionTip/Detail/TextGroup/TextLimitNum", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_mineBaseTime;

	[AutoBind("./MineActionTip/Detail/TextGroup/TextLimitNum", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mineBaseTimeUIState;

	[AutoBind("./MineActionTip/Detail/TextGroup/TextSpareNum", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_mineExtraTime;

	[AutoBind("./MineActionTip/Detail/TextGroup/TextSpareNum", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mineExtraTimeUIState;

	[AutoBind("./OtherActionTip", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_otherActionTip;

	[AutoBind("./OtherActionTip/TextTitle", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_otherActionTitleText;

	[AutoBind("./OtherActionTip/TextGroup/TextNum1", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_otherBaseTime;

	[AutoBind("./OtherActionTip/TextGroup/TextNum1", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_otherBaseTimeUIState;

	[AutoBind("./OtherActionTip/TextGroup/TextNum2", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_otherExtraTime;

	[AutoBind("./OtherActionTip/TextGroup/TextNum2", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_otherExtraTimeUIState;

	[AutoBind("./MineActionTip_1", AutoBindAttribute.InitState.Inactive, false)]
	protected CommonUIStateController m_normalActionStateCtrl;

	[AutoBind("./MineActionTip_1/TextTitle", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_normalActionTitleStateCtrl;

	[AutoBind("./MineActionTip_1/TextGroup/TextNum1", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_normalBaseTimeStateCtrl;

	[AutoBind("./MineActionTip_1/TextGroup/TextNum1", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_normalBaseTime;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mineActionTip.SetToUIStateExtra("Close", p2: true);
		m_otherActionTip.SetToUIStateExtra("Close", p2: true);
		m_otherBaseTimeUIState.SetToUIStateExtra("Normal", p2: true);
		m_otherExtraTimeUIState.SetToUIStateExtra("Normal", p2: true);
	}

	public void UpdateActorActionRemainTimeText(float p1, float p2, ControllerId p3)
	{
		if (m_activeControllerId == ControllerId.ControllerId_None || p3 != m_activeControllerId)
		{
			return;
		}
		if (BattleHelper._0024Uvb())
		{
			if (BattleStaticVar.isSpectator)
			{
				m_normalActionTitleStateCtrl.SetActiveSafely(p2: false);
			}
			else
			{
				m_normalActionTitleStateCtrl.SetToUIStateExtra((p3 != BattleStaticVar.hostTeamControllerId) ? "Enemy" : "Mine");
			}
			if (p1 >= 0f)
			{
				m_normalBaseTimeStateCtrl.SetToUIStateExtra((p1 <= 10f) ? "Reciprocal" : "Normal");
				m_normalBaseTime.text = Mathf.CeilToInt(p1).ToString();
			}
			else
			{
				m_normalBaseTimeStateCtrl.SetToUIStateExtra("Reciprocal", p2: true, p3: false);
				m_normalBaseTime.text = "0";
			}
		}
		else if (p3 == BattleStaticVar.hostTeamControllerId)
		{
			if (p1 >= 0f)
			{
				m_mineBaseTimeUIState.SetToUIStateExtra((p1 <= 10f) ? "Reciprocal" : "Normal");
				m_mineBaseTime.text = Mathf.CeilToInt(p1).ToString();
				m_mineExtraTimeUIState.SetToUIStateExtra("Normal", p2: true, p3: false);
				m_mineExtraTime.text = Mathf.CeilToInt(p2).ToString();
			}
			else
			{
				m_mineBaseTimeUIState.SetToUIStateExtra("Reciprocal", p2: true, p3: false);
				m_mineBaseTime.text = "0";
				int num = Mathf.CeilToInt(p2 + p1);
				m_mineExtraTimeUIState.SetToUIStateExtra((num <= 10) ? "Reciprocal" : "Normal");
				m_mineExtraTime.text = num.ToString();
			}
		}
		else if (p1 >= 0f)
		{
			m_otherBaseTime.text = Mathf.CeilToInt(p1).ToString();
			m_otherExtraTime.text = Mathf.CeilToInt(p2).ToString();
		}
		else
		{
			m_otherBaseTime.text = "0";
			m_otherExtraTime.text = Mathf.CeilToInt(p2 + p1).ToString();
		}
	}

	public void StartActorActionRemainTiming(ControllerId p1)
	{
		m_activeControllerId = p1;
		ShowOrHideRemainTime(p1: true, p2: false, p3: false);
	}

	public void FinishActorActionRemainTiming()
	{
		if (m_activeControllerId != ControllerId.ControllerId_None)
		{
			m_activeControllerId = ControllerId.ControllerId_None;
			ShowOrHideRemainTime(p1: false, p2: false, p3: false);
		}
	}

	public void TryShowOrHideRemainTime(bool p1, bool p2 = false, bool p3 = true)
	{
		if (m_activeControllerId != ControllerId.ControllerId_None && BattleStaticVar.hostTeamControllerId != ControllerId.ControllerId_None)
		{
			ShowOrHideRemainTime(p1, p2, p3);
		}
	}

	private void ShowOrHideRemainTime(bool p1, bool p2 = false, bool p3 = true)
	{
		if (BattleHelper._0024Uvb())
		{
			m_mineActionTip.SetActiveSafely(p2: false);
			m_otherActionTip.SetActiveSafely(p2: false);
			m_normalActionStateCtrl.SetToUIStateExtra(p1 ? "Show" : "Close", p2, p3);
			return;
		}
		m_normalActionStateCtrl.SetActiveSafely(p2: false);
		string p4 = ((p1 && m_activeControllerId == BattleStaticVar.hostTeamControllerId) ? "Show" : "Close");
		m_mineActionTip.SetToUIStateExtra(p4, p2, p3);
		string p5 = ((p1 && m_activeControllerId != BattleStaticVar.hostTeamControllerId) ? "Show" : "Close");
		m_otherActionTip.SetToUIStateExtra(p5, p2, p3);
		m_otherActionTitleText.enabled = !BattleStaticVar.isSpectator;
	}
}
