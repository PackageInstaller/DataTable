using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATItemSevenDayUIController_V2 : UIControllerBase
{
	private int m_index;

	private CommonItemIconUIController m_itemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./TextDay (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_dayText;

	[AutoBind("./IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_getStateCtrl;

	[AutoBind("./IconGroup/ItemRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	private event Action<int, GameObject> EventOnItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = CommonItemIconUIController.CreateItemIcon(m_itemRoot.transform, null);
		m_itemCtrl.Init();
		m_itemCtrl.RegisterItemClickEvent(OnItemIconClick);
		RectTransform component = m_itemCtrl.GetComponent<RectTransform>();
		RectTransform component2 = m_itemRoot.GetComponent<RectTransform>();
		Vector2 vector = new Vector2(component2.rect.width / component.rect.width, component2.rect.width / component.rect.width);
		component.localScale = vector;
	}

	public void Init(Action<int, GameObject> _1)
	{
		EventOnItemClick = null;
		EventOnItemClick = _1;
	}

	public void UpdateItem(int _1, ILBOperationalActivityBase _1, ActivityParam _1, int _1)
	{
		m_index = _1;
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(_1, list);
		m_stateCtrl.SetToUIStateExtra("Blue");
		if (list.Count > 0)
		{
			m_itemCtrl.SetItemInfo(list.get_Item(0));
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(list.get_Item(0).ItemId);
			CommonUIStateController stateCtrl = m_stateCtrl;
			string text;
			if (_1.P2 == 1)
			{
				text = "Award";
			}
			else
			{
				text = ((configDataItemInfo.Rarity == Rarity.Rarity_SSR || configDataItemInfo.Rarity == Rarity.Rarity_LLR) ? "Yellow" : "Blue");
			}
			stateCtrl.SetToUIStateExtra(text);
		}
		m_dayText.SetTextSafely(_1.P1);
		bool flag = OperateActivityUIUtil.CanMissionGetReward(_1, _1);
		if (OperateActivityUIUtil.GetMissionStatus(_1, _1) == OperationalActivityMissionStatus.GetReward)
		{
			m_getStateCtrl.SetToUIStateExtra("Reached");
			m_itemCtrl.SetDark(_1: true);
		}
		else
		{
			m_getStateCtrl.SetToUIStateExtra(flag ? "Claimed" : "NotReached");
			m_itemCtrl.SetDark(_1: false);
		}
	}

	private void OnItemIconClick(UIControllerBase _1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(m_index, m_itemRoot);
		}
	}
}
