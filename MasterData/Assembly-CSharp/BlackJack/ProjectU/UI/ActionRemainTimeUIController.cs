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
		m_mineActionTip.SetToUIStateExtra("Close", true);
		m_otherActionTip.SetToUIStateExtra("Close", true);
		m_otherBaseTimeUIState.SetToUIStateExtra("Normal", true);
		m_otherExtraTimeUIState.SetToUIStateExtra("Normal", true);
	}

	public void UpdateActorActionRemainTimeText(float _1, float _1, ControllerId _1)
	{
		if (m_activeControllerId == ControllerId.ControllerId_None || _1 != m_activeControllerId)
		{
			return;
		}
		if (BattleHelper._0024nUb())
		{
			if (BattleStaticVar.isSpectator)
			{
				m_normalActionTitleStateCtrl.SetActiveSafely(_1: false);
			}
			else
			{
				m_normalActionTitleStateCtrl.SetToUIStateExtra((_1 != BattleStaticVar.hostTeamControllerId) ? "Enemy" : "Mine");
			}
			if (_1 >= 0f)
			{
				m_normalBaseTimeStateCtrl.SetToUIStateExtra((_1 <= 10f) ? "Reciprocal" : "Normal");
				m_normalBaseTime.text = Mathf.CeilToInt(_1).ToString();
			}
			else
			{
				m_normalBaseTimeStateCtrl.SetToUIStateExtra("Reciprocal", true, false);
				m_normalBaseTime.text = "0";
			}
		}
		else if (_1 == BattleStaticVar.hostTeamControllerId)
		{
			if (_1 >= 0f)
			{
				m_mineBaseTimeUIState.SetToUIStateExtra((_1 <= 10f) ? "Reciprocal" : "Normal");
				m_mineBaseTime.text = Mathf.CeilToInt(_1).ToString();
				m_mineExtraTimeUIState.SetToUIStateExtra("Normal", true, false);
				m_mineExtraTime.text = Mathf.CeilToInt(_1).ToString();
			}
			else
			{
				m_mineBaseTimeUIState.SetToUIStateExtra("Reciprocal", true, false);
				m_mineBaseTime.text = "0";
				int num = Mathf.CeilToInt(_1 + _1);
				m_mineExtraTimeUIState.SetToUIStateExtra((num <= 10) ? "Reciprocal" : "Normal");
				m_mineExtraTime.text = num.ToString();
			}
		}
		else if (_1 >= 0f)
		{
			m_otherBaseTime.text = Mathf.CeilToInt(_1).ToString();
			m_otherExtraTime.text = Mathf.CeilToInt(_1).ToString();
		}
		else
		{
			m_otherBaseTime.text = "0";
			m_otherExtraTime.text = Mathf.CeilToInt(_1 + _1).ToString();
		}
	}

	public void StartActorActionRemainTiming(ControllerId _1)
	{
		m_activeControllerId = _1;
		ShowOrHideRemainTime(true, false, false);
	}

	public void FinishActorActionRemainTiming()
	{
		if (m_activeControllerId != ControllerId.ControllerId_None)
		{
			m_activeControllerId = ControllerId.ControllerId_None;
			ShowOrHideRemainTime(false, false, false);
		}
	}

	public void TryShowOrHideRemainTime(bool _1, bool _1 = false, bool _1 = true)
	{
		if (m_activeControllerId != ControllerId.ControllerId_None && BattleStaticVar.hostTeamControllerId != ControllerId.ControllerId_None)
		{
			ShowOrHideRemainTime(_1, _1, _1);
		}
	}

	private void ShowOrHideRemainTime(bool _1, bool _1 = false, bool _1 = true)
	{
		if (BattleHelper._0024nUb())
		{
			m_mineActionTip.SetActiveSafely(_1: false);
			m_otherActionTip.SetActiveSafely(_1: false);
			m_normalActionStateCtrl.SetToUIStateExtra(_1 ? "Show" : "Close", _1, _1);
			return;
		}
		m_normalActionStateCtrl.SetActiveSafely(_1: false);
		string text = ((_1 && m_activeControllerId == BattleStaticVar.hostTeamControllerId) ? "Show" : "Close");
		m_mineActionTip.SetToUIStateExtra(text, _1, _1);
		string text2 = ((_1 && m_activeControllerId != BattleStaticVar.hostTeamControllerId) ? "Show" : "Close");
		m_otherActionTip.SetToUIStateExtra(text2, _1, _1);
		m_otherActionTitleText.enabled = !BattleStaticVar.isSpectator;
	}
}
