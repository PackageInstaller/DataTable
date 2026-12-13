using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CampMusicGroupUIController : UIControllerBase
{
	private GameObjectPool<CampMusicUIItemController> m_itemPool = new GameObjectPool<CampMusicUIItemController>();

	private List<CampMusicUIItemController> m_itemList = new List<CampMusicUIItemController>();

	private CampMusicType m_musicType;

	private int m_selectedMusicId = -1;

	private int m_inUseMusicId;

	private bool m_isExpand = true;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateController;

	[AutoBind("./TitleItem/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_titleButton;

	[AutoBind("./TitleItem/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_typeText;

	[AutoBind("./TitleItem/Button/ArrowImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_arrowImage;

	[AutoBind("./List", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_list;

	[AutoBind("./List/ListItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_listItem;

	public event Action<CampMusicUIItemController> EventOnItemClick;

	public void ShowView(CampMusicType _1, List<ConfigDataCampMusicInfo> _1, int _1, int _1)
	{
		m_musicType = _1;
		m_typeText.text = CampMusicHelper.GetLocTypeName(_1);
		m_selectedMusicId = _1;
		m_inUseMusicId = _1;
		RefreshList(_1);
		SetExpand(_1: true);
	}

	public void SetExpand(bool _1)
	{
		m_isExpand = _1;
		m_stateController.SetToUIStateExtra(_1 ? "Open" : "Close");
	}

	public void SetSelectedMusic(int _1)
	{
		m_selectedMusicId = _1;
		foreach (CampMusicUIItemController item in m_itemList)
		{
			if (item.m_config != null)
			{
				bool flag = item.m_config.ID == _1;
				bool inUse = item.m_config.ID == m_inUseMusicId;
				item.SetInUse(inUse);
				item.SetSelect(flag);
			}
		}
	}

	public bool ContainsMusic(int _1)
	{
		foreach (CampMusicUIItemController item in m_itemList)
		{
			if (item.m_config != null && item.m_config.ID == _1)
			{
				return true;
			}
		}
		return false;
	}

	public CampMusicUIItemController GetItemController(int _1)
	{
		foreach (CampMusicUIItemController item in m_itemList)
		{
			if (item.m_config != null && item.m_config.ID == _1)
			{
				return item;
			}
		}
		return null;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Setup(m_listItem, m_list);
		m_listItem.SetActiveSafely(_1: false);
		m_titleButton.onClick.AddListener(OnTitleClick);
	}

	private void RefreshList(List<ConfigDataCampMusicInfo> _1)
	{
		m_itemPool.Deactive();
		m_itemList.Clear();
		if (_1 == null)
		{
			return;
		}
		_1.Sort((ConfigDataCampMusicInfo configDataCampMusicInfo, ConfigDataCampMusicInfo configDataCampMusicInfo2) =>
		{
			bool value = CampMusicHelper.IsCampMusicUnlock(configDataCampMusicInfo.ID);
			int num = CampMusicHelper.IsCampMusicUnlock(configDataCampMusicInfo2.ID).CompareTo(value);
			return (num != 0) ? num : configDataCampMusicInfo.ID.CompareTo(configDataCampMusicInfo2.ID);
		});
		foreach (ConfigDataCampMusicInfo item in _1)
		{
			bool _2 = false;
			CampMusicUIItemController campMusicUIItemController = m_itemPool.Allocate(out _2);
			if (_2)
			{
				campMusicUIItemController.EventOnClick += OnItemClick;
			}
			bool flag = CampMusicHelper.IsCampMusicUnlock(item.ID);
			bool flag2 = item.ID == m_selectedMusicId;
			bool flag3 = item.ID == m_inUseMusicId;
			campMusicUIItemController.ShowView(item, flag, flag2, flag3);
			m_itemList.Add(campMusicUIItemController);
		}
	}

	private void OnTitleClick()
	{
		SetExpand(!m_isExpand);
	}

	private void OnItemClick(CampMusicUIItemController _1)
	{
		m_selectedMusicId = _1.m_config.ID;
		EventOnItemClick?.Invoke(_1);
	}
}
