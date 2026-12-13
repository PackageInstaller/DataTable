using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AtlasHeroListUIController : UIControllerBase
{
	private ConfigDataCharacterInfo m_selectInfo;

	private List<ConfigDataCharacterInfo> m_heroInfoList = new List<ConfigDataCharacterInfo>();

	private List<AtlasHeroListItemUIController> m_heroItemList = new List<AtlasHeroListItemUIController>();

	private Dictionary<int, CharacterShowInfo> m_tempCharShowDict = new Dictionary<int, CharacterShowInfo>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_heroItemPool;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_loopScroll;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Viewport/Content/HeroImagePrefab", AutoBindAttribute.InitState.NotInit, false)]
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

	public List<int> ShowHeroIDList
	{
		get
		{
			List<int> list = new List<int>();
			foreach (ConfigDataCharacterInfo heroInfo in m_heroInfoList)
			{
				list.Add(heroInfo.ID);
			}
			return list;
		}
	}

	public int OwnNum { get; private set; }

	public int SumNum { get; private set; }

	public event Action<int> EventOnSelectItem;

	protected override void OnBindFiledsCompleted()
	{
		GameObjectUtility.AddControllerToGameObject<AtlasHeroListItemUIController>(m_prefabItem);
		m_prefabItem.SetActiveSafely(_1: false);
		m_prefabItem.SetParent(m_loopScroll.gameObject);
		m_heroItemPool.GetPoolInfoByName(m_loopScroll.prefabPoolName).prefab = m_prefabItem;
		m_heroItemPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_heroItemPool.CreatePools();
	}

	public override void Clear()
	{
		base.Clear();
		m_tempCharShowDict.Clear();
	}

	public void RefreshScroll(CharFiltrateInfo _1, int _1 = 0)
	{
		m_heroInfoList.Clear();
		m_selectInfo = null;
		IGamePlayer gamePlayer = ControllerUtility.PlayerContext.GamePlayer;
		Dictionary<int, ConfigDataCharacterAtlasInfo>.ValueCollection values = ConfigDataLoader.Instance.GetAllConfigDataCharacterAtlasInfo().Values;
		int num = 0;
		int num2 = 0;
		foreach (ConfigDataCharacterAtlasInfo item in values)
		{
			if (item.AtlasPriority <= 0)
			{
				continue;
			}
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item.ID);
			if (configDataCharacterInfo.ID == _1)
			{
				m_selectInfo = configDataCharacterInfo;
			}
			if (_1.FiltrateChar(GenCharacterShowInfo(configDataCharacterInfo.ID)))
			{
				if (gamePlayer._0024qmD(item.ID) != null)
				{
					num++;
				}
				num2++;
				m_heroInfoList.Add(configDataCharacterInfo);
			}
		}
		OwnNum = num;
		SumNum = num2;
		m_heroInfoList.Sort(HeroItemCompare);
		m_loopScroll.totalCount = m_heroInfoList.Count;
		m_loopScroll.RefillCells();
		m_stateCtrl.SetToUIStateExtra((SumNum > 0) ? "Normal" : "Empty");
	}

	private int HeroItemCompare(ConfigDataCharacterInfo _1, ConfigDataCharacterInfo _1)
	{
		if (_1 == null)
		{
			return -1;
		}
		if (_1 == null)
		{
			return 1;
		}
		ConfigDataCharacterAtlasInfo configDataCharacterAtlasInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAtlasInfo(_1.ID);
		ConfigDataCharacterAtlasInfo configDataCharacterAtlasInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterAtlasInfo(_1.ID);
		if (configDataCharacterAtlasInfo.AtlasPriority != configDataCharacterAtlasInfo2.AtlasPriority)
		{
			return configDataCharacterAtlasInfo.AtlasPriority - configDataCharacterAtlasInfo2.AtlasPriority;
		}
		return _1.ID - _1.ID;
	}

	private void RefreshAllSelectState()
	{
		foreach (AtlasHeroListItemUIController heroItem in m_heroItemList)
		{
			heroItem.SetSelect(heroItem.HeroInfo.Equals(m_selectInfo));
		}
	}

	private CharacterShowInfo GenCharacterShowInfo(int _1)
	{
		if (!m_tempCharShowDict.TryGetValue(_1, out var value))
		{
			value = new CharacterShowInfo(StaticActor.Builder._0024NoB(_1, StaticActorSourceFromType.AtlasUI) as StaticActor, _1: true);
			m_tempCharShowDict.set_Item(_1, value);
		}
		return value;
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (_1 == m_loopScroll.prefabPoolName)
		{
			AtlasHeroListItemUIController component = _1.GetComponent<AtlasHeroListItemUIController>();
			component.Init(component);
			component.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnScrollItemNeedFill));
			component.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemClick, new Action<UIControllerBase>(OnScrollItemClick));
			m_heroItemList.Add(component);
		}
	}

	private void OnScrollItemNeedFill(UIControllerBase _1)
	{
		AtlasHeroListItemUIController atlasHeroListItemUIController = _1 as AtlasHeroListItemUIController;
		if (!(atlasHeroListItemUIController == null))
		{
			int itemIndex = atlasHeroListItemUIController.ItemIndex;
			if (itemIndex < m_heroInfoList.Count)
			{
				ConfigDataCharacterInfo configDataCharacterInfo = m_heroInfoList.get_Item(itemIndex);
				atlasHeroListItemUIController.RefreshView(configDataCharacterInfo);
				atlasHeroListItemUIController.SetSelect(configDataCharacterInfo.Equals(m_selectInfo));
			}
		}
	}

	private void OnScrollItemClick(UIControllerBase _1)
	{
		AtlasHeroListItemUIController atlasHeroListItemUIController = _1 as AtlasHeroListItemUIController;
		if (!(atlasHeroListItemUIController == null) && !atlasHeroListItemUIController.HeroInfo.Equals(m_selectInfo))
		{
			m_selectInfo = atlasHeroListItemUIController.HeroInfo;
			RefreshAllSelectState();
			if (EventOnSelectItem != null)
			{
				EventOnSelectItem(m_selectInfo.ID);
			}
		}
	}
}
