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

	public void ShowView(CampMusicType p1, List<ConfigDataCampMusicInfo> p2, int p3, int p4)
	{
		m_musicType = p1;
		m_typeText.text = CampMusicHelper.GetLocTypeName(p1);
		m_selectedMusicId = p3;
		m_inUseMusicId = p4;
		RefreshList(p2);
		SetExpand(p1: true);
	}

	public void SetExpand(bool p1)
	{
		m_isExpand = p1;
		m_stateController.SetToUIStateExtra(p1 ? "Open" : "Close");
	}

	public void SetSelectedMusic(int p1)
	{
		m_selectedMusicId = p1;
		foreach (CampMusicUIItemController item in m_itemList)
		{
			if (item.m_config != null)
			{
				bool flag = item.m_config.ID == p1;
				bool inUse = item.m_config.ID == m_inUseMusicId;
				item.SetInUse(inUse);
				item.SetSelect(flag);
			}
		}
	}

	public bool ContainsMusic(int p1)
	{
		foreach (CampMusicUIItemController item in m_itemList)
		{
			if (item.m_config != null && item.m_config.ID == p1)
			{
				return true;
			}
		}
		return false;
	}

	public CampMusicUIItemController GetItemController(int p1)
	{
		foreach (CampMusicUIItemController item in m_itemList)
		{
			if (item.m_config != null && item.m_config.ID == p1)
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
		m_listItem.SetActiveSafely(p2: false);
		m_titleButton.onClick.AddListener(OnTitleClick);
	}

	private void RefreshList(List<ConfigDataCampMusicInfo> p1)
	{
		m_itemPool.Deactive();
		m_itemList.Clear();
		if (p1 == null)
		{
			return;
		}
		p1.Sort((ConfigDataCampMusicInfo configDataCampMusicInfo, ConfigDataCampMusicInfo configDataCampMusicInfo2) =>
		{
			bool value = CampMusicHelper.IsCampMusicUnlock(configDataCampMusicInfo.ID);
			int num = CampMusicHelper.IsCampMusicUnlock(configDataCampMusicInfo2.ID).CompareTo(value);
			return (num != 0) ? num : configDataCampMusicInfo.ID.CompareTo(configDataCampMusicInfo2.ID);
		});
		foreach (ConfigDataCampMusicInfo item in p1)
		{
			bool p2 = false;
			CampMusicUIItemController campMusicUIItemController = m_itemPool.Allocate(out p2);
			if (p2)
			{
				campMusicUIItemController.EventOnClick += OnItemClick;
			}
			bool p3 = CampMusicHelper.IsCampMusicUnlock(item.ID);
			bool p4 = item.ID == m_selectedMusicId;
			bool p5 = item.ID == m_inUseMusicId;
			campMusicUIItemController.ShowView(item, p3, p4, p5);
			m_itemList.Add(campMusicUIItemController);
		}
	}

	private void OnTitleClick()
	{
		SetExpand(!m_isExpand);
	}

	private void OnItemClick(CampMusicUIItemController p1)
	{
		m_selectedMusicId = p1.m_config.ID;
		EventOnItemClick?.Invoke(p1);
	}
}
