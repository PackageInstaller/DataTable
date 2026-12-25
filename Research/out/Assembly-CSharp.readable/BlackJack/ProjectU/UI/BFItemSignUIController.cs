using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BFItemSignUIController : MonoBehaviour, IBFItemMissionUIController
{
	protected ActivityParam m_itemMissionInfo;

	protected Action<ConfigDataBackFlowActivity, ActivityParam> m_onPanelItemClickCb;

	public Text m_titleLText;

	public Text m_contentText;

	public CommonUIStateController m_buttonCtrl;

	public ButtonEx m_button;

	public Transform m_itemGroup;

	public ConfigDataBackFlowActivity ActivityInfo { get; set; }

	private void Awake()
	{
		m_titleLText = transform.Find("RechargeCountTextGroup/TitleText").GetComponent<Text>();
		m_button = transform.Find("GetButton").GetComponent<ButtonEx>();
		m_contentText = transform.Find("GetButton/CountText").GetComponent<Text>();
		m_buttonCtrl = m_button.transform.GetComponent<CommonUIStateController>();
		m_itemGroup = transform.Find("ItemGroup");
		m_button.onClick.AddListener(OnGetBtnClick);
	}

	public void SetInfo(ConfigDataBackFlowActivity p1, ActivityParam p2, Action<ConfigDataBackFlowActivity, ActivityParam> p3)
	{
		if (p1 != null && p2 != null)
		{
			m_itemMissionInfo = p2;
			m_onPanelItemClickCb = p3;
			ActivityInfo = p1;
			OperateActivityUIUtil.SetItemGroup(m_itemGroup, OperateBackFlowUtil.GetRewardItems(p1, p2));
			bool flag = OperateBackFlowUtil.CanSignGetReward(p1, p2);
			string p4;
			if (OperateBackFlowUtil.HaveSignGotReward(p1, p2))
			{
				p4 = "Got";
			}
			else
			{
				p4 = (flag ? "Normal" : "CountText");
			}
			m_button.GetComponent<Button>().interactable = flag;
			m_buttonCtrl.SetToUIStateExtra(p4);
			float num = OperateBackFlowUtil.GetSignProgress(p1, p2);
			float num2 = p2.P1;
			m_contentText.text = $"(<color=#FF0000FF>{num}</color>/{num2})";
			string arg = $": <color=#3BF88BFF><size=38>{OperateBackFlowUtil.GetMissionIndex(p1, p2) + 1}</size></color> ";
			m_titleLText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_OperationalAccumulateDaysLoginItem), arg);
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
