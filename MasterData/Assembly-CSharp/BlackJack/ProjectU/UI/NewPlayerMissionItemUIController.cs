using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class NewPlayerMissionItemUIController : ScrollItemBaseUIController
{
	public Action<ILBOperationalActivityBase, ActivityParam> ActionOnMissionItemClickCb;

	private ActivityParam m_itemMissionInfo;

	private ILBOperationalActivityBase m_activityInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemCtrl;

	[AutoBind("./GetButton/CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_contentText;

	[AutoBind("./LiLianCountTextGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleLText;

	[AutoBind("./LiLianCountTextGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueLText;

	[AutoBind("./RechargeCountTextGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleRText;

	[AutoBind("./RechargeCountTextGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueRText;

	[AutoBind("./LiLianCountTextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_textL;

	[AutoBind("./RechargeCountTextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_textR;

	[AutoBind("./GetButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buttonCtrl;

	[AutoBind("./GetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemGroup;

	[AutoBind("./RechargeCountTextGroup/SymbolImage/Image", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_symbolText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.AddClickListener(OnGetReward);
	}

	public void FillInfo(ILBOperationalActivityBase _1, ActivityParam _1)
	{
		if (_1 != null && _1 != null)
		{
			m_activityInfo = _1;
			m_itemMissionInfo = _1;
			string missionUIState = OperateActivityUIUtil.GetMissionUIState(_1);
			if (!string.IsNullOrEmpty(missionUIState))
			{
				m_itemCtrl.SetToUIStateExtra(missionUIState);
			}
			OperateActivityUIUtil.SetItemGroup(m_itemGroup, _1, _1);
			bool flag = OperateActivityUIUtil.CanMissionGetReward(_1, _1);
			bool flag2 = OperateActivityUIUtil.GetMissionStatus(_1, _1) == OperationalActivityMissionStatus.GetReward;
			bool flag3 = OperateActivityUIUtil.CanMissionRewardSelect(_1, _1);
			string text;
			if (flag2)
			{
				text = "Got";
			}
			else if (flag3)
			{
				text = "SelectReward";
			}
			else
			{
				text = (flag ? "Normal" : "CountText");
			}
			m_button.GetComponent<Button>().interactable = (flag | flag3) && !flag2;
			m_buttonCtrl.SetToUIStateExtra(text);
			float num = OperateActivityUIUtil.GetMissionProgress(_1, _1);
			num = ((_1._0024eCe() == OperationalActivityType.OperationalActivityType_RechargeRebates) ? (num / 100f) : num);
			float num2 = _1.P1;
			num2 = ((_1._0024eCe() == OperationalActivityType.OperationalActivityType_RechargeRebates) ? (num2 / 100f) : num2);
			m_contentText.text = $"(<color=#FF0000FF>{num}</color>/{num2})";
			m_textR.SetActiveSafely(_1._0024eCe() == OperationalActivityType.OperationalActivityType_RechargeRebates);
			m_textL.SetActiveSafely(_1._0024eCe() == OperationalActivityType.OperationalActivityType_PlayerLevelUp);
			Text titleRText = m_titleRText;
			string text2 = (m_titleLText.text = OperateActivityUIUtil.GetMissionItemText(_1, _1));
			titleRText.text = text2;
			Text valueRText = m_valueRText;
			text2 = (m_valueLText.text = OperateActivityUIUtil.GetMissionItemText2(_1, _1));
			valueRText.text = text2;
		}
	}

	private void OnGetReward()
	{
		if (ActionOnMissionItemClickCb != null)
		{
			ActionOnMissionItemClickCb(m_activityInfo, m_itemMissionInfo);
		}
	}
}
