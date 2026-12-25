using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class StoreGiftFilterUIController : UIControllerBase
{
	public Action<HashSet<int>> ActionOnFilter;

	private int m_selectFilterId;

	private GameObjectPool<GiftStoreFilterBtn> m_filterBtnCtrls = new GameObjectPool<GiftStoreFilterBtn>();

	[AutoBind("./ZhanKaiGoup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_filterBar;

	[AutoBind("./ZhanKaiGoup/AllButton/ScrollView/Viewport/Content/AllGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_filterAllBtn;

	[AutoBind("./ZhanKaiGoup/AllButton/ScrollView/Viewport/Content/AllGroup/SelectedImage1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_filterAllSelectState;

	[AutoBind("./ZhanKaiGoup/AllButton/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_filterItemBtnRoot;

	[AutoBind("./ZhanKaiGoup/AllButton/ScrollView/Viewport/Content/ItemGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_filterItemBtnProto;

	[AutoBind("./ShaiXuanButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_filterBtnGroup;

	[AutoBind("./ShaiXuanButtonGroup/HebinButton", AutoBindAttribute.InitState.Active, false)]
	public ButtonEx m_hebingBtn;

	[AutoBind("./ShaiXuanButtonGroup/ZhanKaiButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_zhankaiBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_filterBtnCtrls.Setup(m_filterItemBtnProto, m_filterItemBtnRoot);
		m_filterAllBtn.AddClickListener(OnFilterAllBtnClick);
		m_hebingBtn.AddClickListener(OnHeBindBtnClick);
		m_zhankaiBtn.AddClickListener(OnZhanKaiBtnClick);
	}

	public void UpdateFilter(bool p1, bool p2 = false, int p3 = 0)
	{
		if (p1)
		{
			m_selectFilterId = (p2 ? p3 : m_selectFilterId);
			m_filterBtnGroup.SetActiveSafely(p2: true);
			if (p2)
			{
				m_zhankaiBtn.SetActiveSafely(p3 == 0);
			}
			m_filterBar.SetActiveSafely(!m_zhankaiBtn.gameObject.activeSelf);
			if (m_filterBar.activeSelf)
			{
				UpdateFilterList(m_selectFilterId);
			}
		}
		else
		{
			m_filterBar.SetActiveSafely(p2: false);
			m_filterBtnGroup.SetActiveSafely(p2: false);
		}
	}

	private void OnFilterAllBtnClick()
	{
		if (ActionOnFilter != null)
		{
			ActionOnFilter(null);
		}
		UpdateFilterList(0);
	}

	private void OnHeBindBtnClick()
	{
		m_zhankaiBtn.SetActiveSafely(p2: true);
		m_filterBar.SetActiveSafely(!m_zhankaiBtn.gameObject.activeSelf);
		OnFilterAllBtnClick();
	}

	private void OnZhanKaiBtnClick()
	{
		m_zhankaiBtn.SetActiveSafely(p2: false);
		m_filterBar.SetActiveSafely(!m_zhankaiBtn.gameObject.activeSelf);
		UpdateFilterList(0);
	}

	private void UpdateFilterList(int p1)
	{
		m_filterBtnCtrls.Deactive();
		List<ConfigDataGiftItemFilter> list = ConfigDataLoader.Instance.GetAllConfigDataGiftItemFilter().Values.ToList();
		if (list.Count == 0)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			ConfigDataGiftItemFilter filter = list.get_Item(i);
			GiftStoreFilterBtn giftStoreFilterBtn = m_filterBtnCtrls.Allocate();
			giftStoreFilterBtn.FillInfo(filter, filter.ID == p1);
			giftStoreFilterBtn.ActionOnFilterBtnClick = () =>
			{
				UpdateFilterList(filter.ID);
				if (ActionOnFilter != null)
				{
					HashSet<int> obj = ((filter.ID > 0) ? new HashSet<int>(filter.FilterItems.Select((FilterItem filterItem) => filterItem.ItemId)) : null);
					ActionOnFilter(obj);
				}
			};
		}
		m_filterAllSelectState.SetActiveSafely(p1 <= 0);
		m_selectFilterId = p1;
	}
}
