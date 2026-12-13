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

	public void SetInfo(ConfigDataBackFlowActivity _1, ActivityParam _1, Action<ConfigDataBackFlowActivity, ActivityParam> _1)
	{
		if (_1 != null && _1 != null)
		{
			m_itemMissionInfo = _1;
			m_onPanelItemClickCb = _1;
			ActivityInfo = _1;
			OperateActivityUIUtil.SetItemGroup(m_itemGroup, OperateBackFlowUtil.GetRewardItems(_1, _1));
			bool flag = OperateBackFlowUtil.CanSignGetReward(_1, _1);
			string text;
			if (OperateBackFlowUtil.HaveSignGotReward(_1, _1))
			{
				text = "Got";
			}
			else
			{
				text = (flag ? "Normal" : "CountText");
			}
			m_button.GetComponent<Button>().interactable = flag;
			m_buttonCtrl.SetToUIStateExtra(text);
			float num = OperateBackFlowUtil.GetSignProgress(_1, _1);
			float num2 = _1.P1;
			m_contentText.text = $"(<color=#FF0000FF>{num}</color>/{num2})";
			string arg = $": <color=#3BF88BFF><size=38>{OperateBackFlowUtil.GetMissionIndex(_1, _1) + 1}</size></color> ";
			m_titleLText.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_OperationalAccumulateDaysLoginItem), arg);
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
