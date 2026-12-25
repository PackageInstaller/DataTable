using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATRechargeSignGiftItemUIController : MonoBehaviour
{
	public Transform m_itemGroup1;

	public Transform m_itemGroup2;

	public CommonUIStateController m_stateCtrl;

	public Action<ILBOperationalActivityBase, ActivityParam> m_onPanelItemClickCb;

	private ActivityParam m_param = new ActivityParam();

	private int m_dayIdx;

	private int m_weekCnfId;

	private ulong m_instanceId;

	private List<ItemInfo> Reward
	{
		get
		{
			List<ItemInfo> result = null;
			ConfigDataWeekRechargeSignInfo configDataWeekRechargeSignInfo = ConfigDataLoader.Instance.GetConfigDataWeekRechargeSignInfo(m_weekCnfId);
			if (configDataWeekRechargeSignInfo == null)
			{
				return null;
			}
			if (m_dayIdx == 1)
			{
				result = configDataWeekRechargeSignInfo.Rewards1;
			}
			if (m_dayIdx == 2)
			{
				result = configDataWeekRechargeSignInfo.Rewards2;
			}
			if (m_dayIdx == 3)
			{
				result = configDataWeekRechargeSignInfo.Rewards3;
			}
			if (m_dayIdx == 4)
			{
				result = configDataWeekRechargeSignInfo.Rewards4;
			}
			if (m_dayIdx == 5)
			{
				result = configDataWeekRechargeSignInfo.Rewards5;
			}
			if (m_dayIdx == 6)
			{
				result = configDataWeekRechargeSignInfo.Rewards6;
			}
			if (m_dayIdx == 7)
			{
				result = configDataWeekRechargeSignInfo.Rewards7;
			}
			return result;
		}
	}

	private void Awake()
	{
		Transform transform = base.transform.Find("IconLayoutGroup");
		if (null == transform)
		{
			transform = base.transform;
		}
		m_itemGroup1 = transform.Find("IconGroup1");
		m_itemGroup2 = transform.Find("IconGroup2");
		m_stateCtrl = base.transform.GetComponent<CommonUIStateController>();
		base.transform.GetComponent<ButtonEx>().OnClick.AddListener(OnDayBtnClick);
		if (null != m_itemGroup2 && m_itemGroup2.GetComponent<Button>() != null)
		{
			m_itemGroup2.GetComponent<ButtonEx>().OnClick.AddListener(OnItemTipBtnClick);
		}
	}

	public void UpdateView(ulong p1, int p2, int p3, int p4)
	{
		m_instanceId = p1;
		m_weekCnfId = p3;
		m_dayIdx = p4;
		m_param.P1 = p2;
		m_param.P2 = p3;
		m_param.P3 = p4;
		LBRechargeSignOperationalActivityBase lBRechargeSignOperationalActivityBase = OperateActivityUIUtil.GetActivityInfo(p1) as LBRechargeSignOperationalActivityBase;
		ConfigDataWeekRechargeSignInfo configDataWeekRechargeSignInfo = ConfigDataLoader.Instance.GetConfigDataWeekRechargeSignInfo(p3);
		if (configDataWeekRechargeSignInfo == null || lBRechargeSignOperationalActivityBase == null)
		{
			return;
		}
		if (lBRechargeSignOperationalActivityBase._0024Tke(m_weekCnfId) && lBRechargeSignOperationalActivityBase._0024Uke(m_weekCnfId, p4) && !lBRechargeSignOperationalActivityBase._0024wke(m_weekCnfId, p4))
		{
			m_stateCtrl.SetToUIStateExtra("Available");
		}
		else if (lBRechargeSignOperationalActivityBase._0024wke(m_weekCnfId, p4))
		{
			m_stateCtrl.SetToUIStateExtra("Taken");
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra("Unavailable");
		}
		if (Reward != null && Reward.Count >= 1)
		{
			UIUtility.SetItemIcon(m_itemGroup1.Find("Icon").GetComponent<Image>(), Reward.get_Item(0).ItemId, Reward.get_Item(0).ItemType);
			m_itemGroup1.Find("Text").GetComponent<Text>().text = Reward.get_Item(0).Count.ToString();
			m_itemGroup2.SetActiveSafely(Reward.Count > 1);
			if (Reward.Count > 1 && null != m_itemGroup2)
			{
				UIUtility.SetItemIcon(m_itemGroup1.Find("Icon").GetComponent<Image>(), Reward.get_Item(1).ItemId, Reward.get_Item(1).ItemType);
				m_itemGroup2.Find("Text").GetComponent<Text>().text = Reward.get_Item(1).Count.ToString();
			}
		}
	}

	private void OnDayBtnClick()
	{
		if (OperateActivityUIUtil.GetActivityInfo(m_instanceId) is LBRechargeSignOperationalActivityBase lBRechargeSignOperationalActivityBase && lBRechargeSignOperationalActivityBase._0024Tke(m_weekCnfId) && lBRechargeSignOperationalActivityBase._0024Uke(m_weekCnfId, m_dayIdx) && !lBRechargeSignOperationalActivityBase._0024wke(m_weekCnfId, m_dayIdx) && m_onPanelItemClickCb != null)
		{
			m_onPanelItemClickCb(lBRechargeSignOperationalActivityBase, m_param);
		}
		else if (Reward != null && Reward.Count >= 1)
		{
			CommonItemIconUIController.ShowDefaultItemClickDesc(Reward.get_Item(0).ItemType, Reward.get_Item(0).ItemId, gameObject);
		}
	}

	private void OnItemTipBtnClick()
	{
		if (Reward != null && Reward.Count >= 2)
		{
			CommonItemIconUIController.ShowDefaultItemClickDesc(Reward.get_Item(1).ItemType, Reward.get_Item(1).ItemId, gameObject);
		}
	}
}
