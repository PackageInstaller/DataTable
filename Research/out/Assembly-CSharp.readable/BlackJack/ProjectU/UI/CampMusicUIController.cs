using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CampMusicUIController : UIControllerBase
{
	private GameObjectPool<CampMusicGroupUIController> m_groupPool = new GameObjectPool<CampMusicGroupUIController>();

	private List<CampMusicGroupUIController> m_groupList = new List<CampMusicGroupUIController>();

	private int m_selectedMusicId = -1;

	[AutoBind("./Detail/MiddlePanel/MusicPanel/MusicScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./Detail/MiddlePanel/MusicPanel/MusicScrollView/Viewport/Contect", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Detail/MiddlePanel/MusicPanel/MusicScrollView/Viewport/Contect/MusicGroupItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_musicGroupItem;

	[AutoBind("./Detail/MiddlePanel/MusicPanel/DiscIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_discIcon;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmButton;

	public event Action<CampMusicUIItemController> EventOnItemClick;

	public void UpdatePanel()
	{
		UpdateList();
		UpdateDiscIcon();
	}

	public void SetSelectedItem(int p1)
	{
		if (m_selectedMusicId == p1)
		{
			return;
		}
		m_selectedMusicId = p1;
		foreach (CampMusicGroupUIController group in m_groupList)
		{
			group.SetSelectedMusic(p1);
		}
		UpdateDiscIcon();
	}

	public int GetSelectedMusicId()
	{
		return m_selectedMusicId;
	}

	public bool IsSelectedMusicUnlock()
	{
		if (m_selectedMusicId < 0)
		{
			return false;
		}
		return CampMusicHelper.IsCampMusicUnlock(m_selectedMusicId);
	}

	public void ScrollToTop()
	{
		if (m_scrollRect != null)
		{
			m_scrollRect.ScrollToTop();
		}
	}

	public void InitPanel()
	{
		int currentCampMusicId = CampMusicHelper.GetCurrentCampMusicId();
		m_selectedMusicId = currentCampMusicId;
		UpdateList();
		UpdateDiscIcon();
		ScrollToSelectedMusic();
	}

	public void ResetSelection()
	{
		if (m_selectedMusicId < 0)
		{
			return;
		}
		if (m_selectedMusicId != GameStaticVar.gamePlayer._0024cMD() && CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		m_selectedMusicId = -1;
		foreach (CampMusicGroupUIController group in m_groupList)
		{
			group.SetSelectedMusic(-1);
		}
		UpdateDiscIcon();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_groupPool.Setup(m_musicGroupItem, m_content);
		m_musicGroupItem.SetActiveSafely(p2: false);
	}

	private void UpdateList()
	{
		m_groupPool.Deactive();
		m_groupList.Clear();
		IEnumerable allConfigDataCampMusicInfoEx = ConfigDataLoader.Instance.GetAllConfigDataCampMusicInfoEx();
		Dictionary<CampMusicType, List<ConfigDataCampMusicInfo>> dictionary = new Dictionary<CampMusicType, List<ConfigDataCampMusicInfo>>();
		foreach (ConfigDataCampMusicInfo item in allConfigDataCampMusicInfoEx)
		{
			if (item.Type != CampMusicType.CampMusicType_Unknow)
			{
				if (!dictionary.ContainsKey(item.Type))
				{
					dictionary.set_Item(item.Type, new List<ConfigDataCampMusicInfo>());
				}
				dictionary.get_Item(item.Type).Add(item);
			}
		}
		int currentCampMusicId = CampMusicHelper.GetCurrentCampMusicId();
		Dictionary<int, ConfigDataCampMusicCategoryInfo> allConfigDataCampMusicCategoryInfo = ConfigDataLoader.Instance.GetAllConfigDataCampMusicCategoryInfo();
		if (allConfigDataCampMusicCategoryInfo == null)
		{
			return;
		}
		foreach (ConfigDataCampMusicCategoryInfo item2 in from configDataCampMusicCategoryInfo in allConfigDataCampMusicCategoryInfo.Values
			orderby configDataCampMusicCategoryInfo.Sort, configDataCampMusicCategoryInfo.ID
			select configDataCampMusicCategoryInfo)
		{
			if (dictionary.TryGetValue((CampMusicType)item2.ID, out var value))
			{
				bool p = false;
				CampMusicGroupUIController campMusicGroupUIController = m_groupPool.Allocate(out p);
				if (p)
				{
					campMusicGroupUIController.EventOnItemClick += OnItemClick;
				}
				campMusicGroupUIController.ShowView((CampMusicType)item2.ID, value, m_selectedMusicId, currentCampMusicId);
				m_groupList.Add(campMusicGroupUIController);
			}
		}
	}

	private void UpdateDiscIcon()
	{
		if (m_selectedMusicId < 0)
		{
			m_discIcon.SetActiveSafely(p2: false);
			return;
		}
		ConfigDataCampMusicInfo configDataCampMusicInfo = ConfigDataLoader.Instance.GetConfigDataCampMusicInfo(m_selectedMusicId);
		if (configDataCampMusicInfo == null)
		{
			m_discIcon.SetActiveSafely(p2: false);
			return;
		}
		m_discIcon.SetActiveSafely(p2: true);
		m_discIcon.sprite = AssetUtility.GetSprite(configDataCampMusicInfo.MusicIconPath);
	}

	private void OnItemClick(CampMusicUIItemController p1)
	{
		if (p1.m_config == null || m_selectedMusicId == p1.m_config.ID)
		{
			return;
		}
		m_selectedMusicId = p1.m_config.ID;
		foreach (CampMusicGroupUIController group in m_groupList)
		{
			group.SetSelectedMusic(m_selectedMusicId);
		}
		UpdateDiscIcon();
		EventOnItemClick?.Invoke(p1);
	}

	private void ScrollToSelectedMusic()
	{
		if (m_selectedMusicId < 0)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < m_groupList.Count; i++)
		{
			if (m_groupList.get_Item(i).ContainsMusic(m_selectedMusicId))
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			m_scrollRect.ResetScrollNormalizedPosition(num);
		}
	}
}
