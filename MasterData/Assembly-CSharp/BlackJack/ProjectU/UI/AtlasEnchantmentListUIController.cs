using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AtlasEnchantmentListUIController : UIControllerBase
{
	private ConfigDataEnchantmentScrollInfo m_selectInfo;

	private List<ConfigDataEnchantmentScrollInfo> m_enchantmentInfoList = new List<ConfigDataEnchantmentScrollInfo>();

	private List<AtlasEnchantmentListItemUIController> m_enchantmentItemList = new List<AtlasEnchantmentListItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_enchantmentItemPool;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_loopScroll;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Viewport/Content/JeweryItemPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefabItem;

	public int SelectID
	{
		get
		{
			if (m_selectInfo == null)
			{
				return 0;
			}
			return m_selectInfo.ID;
		}
	}

	public int OwnNum { get; private set; }

	public int SumNum { get; private set; }

	public event Action<int> EventOnSelectItem;

	protected override void OnBindFiledsCompleted()
	{
		GameObjectUtility.AddControllerToGameObject<AtlasEnchantmentListItemUIController>(m_prefabItem);
		m_prefabItem.SetActiveSafely(_1: false);
		m_prefabItem.SetParent(m_loopScroll.gameObject);
		m_enchantmentItemPool.GetPoolInfoByName(m_loopScroll.prefabPoolName).prefab = m_prefabItem;
		m_enchantmentItemPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_enchantmentItemPool.CreatePools();
	}

	public void RefreshScroll(EnchantmentFiltrateInfo _1, int _1 = 0)
	{
		m_enchantmentInfoList.Clear();
		m_selectInfo = null;
		Dictionary<int, ConfigDataEnchantmentScrollInfo>.ValueCollection values = ConfigDataLoader.Instance.GetAllConfigDataEnchantmentScrollInfo().Values;
		int num = 0;
		int num2 = 0;
		foreach (ConfigDataEnchantmentScrollInfo item in values)
		{
			if (item.Hide > 0)
			{
				continue;
			}
			if (item.ID == _1)
			{
				m_selectInfo = item;
			}
			if (_1.Filtrate(item) && item.Rarity == Rarity.Rarity_SSR)
			{
				if (AtlasUtils.IsAtlasItemOpen(item.ID))
				{
					num++;
				}
				num2++;
				m_enchantmentInfoList.Add(item);
			}
		}
		OwnNum = num;
		SumNum = num2;
		m_enchantmentInfoList.Sort(EnchantmentItemCompare);
		m_loopScroll.totalCount = m_enchantmentInfoList.Count;
		m_loopScroll.RefillCells();
		m_stateCtrl.SetToUIStateExtra((SumNum > 0) ? "Normal" : "Empty");
	}

	private int EnchantmentItemCompare(ConfigDataEnchantmentScrollInfo _1, ConfigDataEnchantmentScrollInfo _1)
	{
		if (_1 == null)
		{
			return -1;
		}
		if (_1 == null)
		{
			return 1;
		}
		if (_1.Rarity != _1.Rarity)
		{
			return _1.Rarity - _1.Rarity;
		}
		return _1.ID - _1.ID;
	}

	private void RefreshAllSelectState()
	{
		foreach (AtlasEnchantmentListItemUIController enchantmentItem in m_enchantmentItemList)
		{
			enchantmentItem.SetSelect(enchantmentItem.EnchantmentInfo.Equals(m_selectInfo));
		}
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (_1 == m_loopScroll.prefabPoolName)
		{
			AtlasEnchantmentListItemUIController component = _1.GetComponent<AtlasEnchantmentListItemUIController>();
			component.Init(component);
			component.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnScrollItemNeedFill));
			component.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemClick, new Action<UIControllerBase>(OnScrollItemClick));
			m_enchantmentItemList.Add(component);
		}
	}

	private void OnScrollItemNeedFill(UIControllerBase _1)
	{
		AtlasEnchantmentListItemUIController atlasEnchantmentListItemUIController = _1 as AtlasEnchantmentListItemUIController;
		if (!(atlasEnchantmentListItemUIController == null))
		{
			int itemIndex = atlasEnchantmentListItemUIController.ItemIndex;
			if (itemIndex < m_enchantmentInfoList.Count)
			{
				ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = m_enchantmentInfoList.get_Item(itemIndex);
				atlasEnchantmentListItemUIController.RefreshView(configDataEnchantmentScrollInfo);
				atlasEnchantmentListItemUIController.SetSelect(configDataEnchantmentScrollInfo.Equals(m_selectInfo));
			}
		}
	}

	private void OnScrollItemClick(UIControllerBase _1)
	{
		AtlasEnchantmentListItemUIController atlasEnchantmentListItemUIController = _1 as AtlasEnchantmentListItemUIController;
		if (!(atlasEnchantmentListItemUIController == null) && !atlasEnchantmentListItemUIController.EnchantmentInfo.Equals(m_selectInfo))
		{
			m_selectInfo = atlasEnchantmentListItemUIController.EnchantmentInfo;
			RefreshAllSelectState();
			if (EventOnSelectItem != null)
			{
				EventOnSelectItem(m_selectInfo.ID);
			}
		}
	}
}
