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

	public void Init(Action<int> _1)
	{
		m_itemCtrl = m_itemDummy.GetComponentInChildren<CommonItemIconUIController>();
		if (!(null == m_itemCtrl))
		{
			return;
		}
		m_itemCtrl = UIUtility.AttachCommonItemIconCtrl(m_itemDummy.transform, _1: true, _1: false, delegate
		{
			if (_1 != null)
			{
				_1(m_bufId);
			}
		});
	}

	public void UpdateItem(int _1)
	{
		m_bufId = _1;
		ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufInfo(_1);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataCTriditionalStyleBufInfo?.ItemId ?? 0);
		if (configDataItemInfo != null)
		{
			m_itemCtrl.SetItemInfo(configDataItemInfo.ItemType, configDataItemInfo.ID, "", _1: false);
		}
		m_tagCtrl.SetToUIStateExtra(BattleCTriditionalStyleBufBagUITask.GetBufStateName(_1));
	}

	public void UpdateSelect(int _1)
	{
		m_itemCtrl.ShowFrame(m_bufId == _1);
	}
}
