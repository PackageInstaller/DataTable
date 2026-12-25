using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class OPATPanelWeekFundItemUIController : MonoBehaviour
{
	private ConfigDataFundDailySignRewardInfo m_rewardInfo;

	public CommonUIStateController m_stateCtrl;

	public Transform m_itemGroup;

	public ButtonEx m_getBtn;

	public event Action<ConfigDataFundDailySignRewardInfo> EventOnGetBtnClick;

	public void Awake()
	{
		m_stateCtrl = transform.GetComponent<CommonUIStateController>();
		m_itemGroup = transform.Find("ItemGroup");
		m_getBtn = transform.GetComponent<ButtonEx>();
		m_getBtn.OnClick.AddListener(OnGetBtnClick);
	}

	public void UpdateView(ConfigDataFundDailySignRewardInfo p1, bool p2, bool p3)
	{
		m_rewardInfo = p1;
		m_getBtn.interactable = p2 && !p3;
		if (!p2)
		{
			m_stateCtrl.SetToUIStateExtra("Grey");
		}
		else if (p3)
		{
			m_stateCtrl.SetToUIStateExtra("Got");
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra("CanGet");
		}
		if (p1 != null)
		{
			OperateActivityUIUtil.SetItemGroup(m_itemGroup, m_rewardInfo.Reward);
		}
	}

	private void OnGetBtnClick()
	{
		if (EventOnGetBtnClick != null)
		{
			EventOnGetBtnClick(m_rewardInfo);
		}
	}
}
