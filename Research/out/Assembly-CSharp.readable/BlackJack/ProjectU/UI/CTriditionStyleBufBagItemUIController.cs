using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CTriditionStyleBufBagItemUIController : UIControllerBase
{
	private int m_bufId;

	private CommonItemIconUIController m_itemCtrl;

	[AutoBind("./TagGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tagCtrl;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	public void Init(Action<int> p1)
	{
		m_itemCtrl = m_itemDummy.GetComponentInChildren<CommonItemIconUIController>();
		if (!(null == m_itemCtrl))
		{
			return;
		}
		m_itemCtrl = UIUtility.AttachCommonItemIconCtrl(m_itemDummy.transform, p2: true, p3: false, (UIControllerBase uIControllerBase) =>
		{
			if (p1 != null)
			{
				p1(m_bufId);
			}
		});
	}

	public void UpdateItem(int p1)
	{
		m_bufId = p1;
		ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufInfo(p1);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataCTriditionalStyleBufInfo?.ItemId ?? 0);
		if (configDataItemInfo != null)
		{
			m_itemCtrl.SetItemInfo(configDataItemInfo.ItemType, configDataItemInfo.ID, "", p4: false);
		}
		m_tagCtrl.SetToUIStateExtra(BattleCTriditionalStyleBufBagUITask.GetBufStateName(p1));
	}

	public void UpdateSelect(int p1)
	{
		m_itemCtrl.ShowFrame(m_bufId == p1);
	}
}
