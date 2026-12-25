using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATItemMissionUIController : MonoBehaviour
{
	protected ActivityParam m_itemMissionInfo;

	protected Action<ILBOperationalActivityBase, ActivityParam> m_onPanelItemClickCb;

	public Text m_contentText;

	public Text m_titleLText;

	public Text m_valueLText;

	public Text m_titleRText;

	public Text m_valueRText;

	public Text m_symbolText;

	public GameObject m_textL;

	public GameObject m_textR;

	public CommonUIStateController m_buttonCtrl;

	public ButtonEx m_button;

	public CommonUIStateController m_itemCtrl;

	public Transform m_itemGroup;

	public ulong ActivityInstanceId { get; private set; }

	public ILBOperationalActivityBase ActivityInfo
	{
		get
		{
			if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
			{
				return null;
			}
			return projectUPlayerContext.GamePlayer._0024xZD(ActivityInstanceId);
		}
	}

	private void Awake()
	{
		m_titleLText = base.transform.Find("LiLianCountTextGroup/TitleText").GetComponent<Text>();
		m_valueLText = base.transform.Find("LiLianCountTextGroup/ValueText").GetComponent<Text>();
		m_titleRText = base.transform.Find("RechargeCountTextGroup/TitleText").GetComponent<Text>();
		m_valueRText = base.transform.Find("RechargeCountTextGroup/ValueText").GetComponent<Text>();
		m_textL = base.transform.Find("LiLianCountTextGroup").gameObject;
		m_textR = base.transform.Find("RechargeCountTextGroup").gameObject;
		m_itemCtrl = GetComponent<CommonUIStateController>();
		m_button = base.transform.Find("GetButton").GetComponent<ButtonEx>();
		m_contentText = base.transform.Find("GetButton/CountText").GetComponent<Text>();
		m_buttonCtrl = m_button.transform.GetComponent<CommonUIStateController>();
		m_itemGroup = base.transform.Find("ItemGroup");
		m_button.onClick.AddListener(OnGetBtnClick);
		Transform transform = base.transform.Find("RechargeCountTextGroup/SymbolImage/Image");
		if (null != transform)
		{
			m_symbolText = transform.GetComponent<Text>();
		}
	}

	public void SetInfo(ILBOperationalActivityBase p1, ActivityParam p2, Action<ILBOperationalActivityBase, ActivityParam> p3)
	{
		if (p1 != null && p2 != null)
		{
			m_itemMissionInfo = p2;
			ActivityInstanceId = p1._0024Eke();
			m_onPanelItemClickCb = p3;
			string missionUIState = OperateActivityUIUtil.GetMissionUIState(p1);
			if (!string.IsNullOrEmpty(missionUIState))
			{
				m_itemCtrl.SetToUIStateExtra(missionUIState);
			}
			OperateActivityUIUtil.SetItemGroup(m_itemGroup, p1, p2);
			bool flag = OperateActivityUIUtil.CanMissionGetReward(p1, p2);
			bool flag2 = OperateActivityUIUtil.GetMissionStatus(p1, p2) == OperationalActivityMissionStatus.GetReward;
			bool flag3 = OperateActivityUIUtil.CanMissionRewardSelect(p1, p2);
			string p4;
			if (flag2)
			{
				p4 = "Got";
			}
			else if (flag3)
			{
				p4 = "SelectReward";
			}
			else
			{
				p4 = (flag ? "Normal" : "CountText");
			}
			m_button.GetComponent<Button>().interactable = (flag | flag3) && !flag2;
			m_buttonCtrl.SetToUIStateExtra(p4);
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

	private void OnGetBtnClick()
	{
		if (m_onPanelItemClickCb != null)
		{
			m_onPanelItemClickCb(ActivityInfo, m_itemMissionInfo);
		}
	}
}
