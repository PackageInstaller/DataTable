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

	public void FillInfo(ILBOperationalActivityBase p1, ActivityParam p2)
	{
		if (p1 != null && p2 != null)
		{
			m_activityInfo = p1;
			m_itemMissionInfo = p2;
			string missionUIState = OperateActivityUIUtil.GetMissionUIState(p1);
			if (!string.IsNullOrEmpty(missionUIState))
			{
				m_itemCtrl.SetToUIStateExtra(missionUIState);
			}
			OperateActivityUIUtil.SetItemGroup(m_itemGroup, p1, p2);
			bool flag = OperateActivityUIUtil.CanMissionGetReward(p1, p2);
			bool flag2 = OperateActivityUIUtil.GetMissionStatus(p1, p2) == OperationalActivityMissionStatus.GetReward;
			bool flag3 = OperateActivityUIUtil.CanMissionRewardSelect(p1, p2);
			string p3;
			if (flag2)
			{
				p3 = "Got";
			}
			else if (flag3)
			{
				p3 = "SelectReward";
			}
			else
			{
				p3 = (flag ? "Normal" : "CountText");
			}
			m_button.GetComponent<Button>().interactable = (flag | flag3) && !flag2;
			m_buttonCtrl.SetToUIStateExtra(p3);
			float num = OperateActivityUIUtil.GetMissionProgress(p1, p2);
			num = ((p1._0024fke() == OperationalActivityType.OperationalActivityType_RechargeRebates) ? (num / 100f) : num);
			float num2 = p2.P1;
			num2 = ((p1._0024fke() == OperationalActivityType.OperationalActivityType_RechargeRebates) ? (num2 / 100f) : num2);
			m_contentText.text = $"(<color=#FF0000FF>{num}</color>/{num2})";
			m_textR.SetActiveSafely(p1._0024fke() == OperationalActivityType.OperationalActivityType_RechargeRebates);
			m_textL.SetActiveSafely(p1._0024fke() == OperationalActivityType.OperationalActivityType_PlayerLevelUp);
			Text titleRText = m_titleRText;
			string text = (m_titleLText.text = OperateActivityUIUtil.GetMissionItemText(p1, p2));
			titleRText.text = text;
			Text valueRText = m_valueRText;
			text = (m_valueLText.text = OperateActivityUIUtil.GetMissionItemText2(p1, p2));
			valueRText.text = text;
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
