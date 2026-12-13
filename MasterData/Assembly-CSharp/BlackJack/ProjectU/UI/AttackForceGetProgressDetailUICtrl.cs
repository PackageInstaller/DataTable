using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class AttackForceGetProgressDetailUICtrl : UIControllerBase
{
	public Action ActionOnCloseBtnClick;

	private GameObjectPool<AttackForceGetProgressDetailItemUICtrl> m_ruleItemCtrlPools = new GameObjectPool<AttackForceGetProgressDetailItemUICtrl>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/BuffDescPanel/BGImage/ValueGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_ruleItemProto;

	[AutoBind("./Detail/BuffDescPanel/BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_ruleItemRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_ruleItemCtrlPools.Setup(m_ruleItemProto, m_ruleItemRoot);
		m_ruleItemProto.SetActiveSafely(_1: false);
		m_closeBtn.AddClickListener(OnCloseBtnClick);
	}

	public void ShowRuleInfos(int _1, int _1)
	{
		m_ruleItemCtrlPools.Deactive();
		m_mainState.SetToUIStateExtra("Show");
	}

	public void CloseRuleInfos(Action _1)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void OnCloseBtnClick()
	{
		if (ActionOnCloseBtnClick != null)
		{
			ActionOnCloseBtnClick();
		}
	}
}
