using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CampDiaryMemoryListUIContrloller : UIControllerBase
{
	private MemoryBtnType m_btnType;

	private List<ConfigDataOperationInCamp> m_operationList = new List<ConfigDataOperationInCamp>();

	private GameObjectPool<CampDiaryMemoryItemUIController> m_itemPool = new GameObjectPool<CampDiaryMemoryItemUIController>();

	private GameObjectPool<CampDiaryMemoryTitleUIController> m_titlePool = new GameObjectPool<CampDiaryMemoryTitleUIController>();

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bg;

	[AutoBind("./Detail/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./Detail/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_contentObj;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/Part/LineItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_memoryItem;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/Part", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_memoryTitleItem;

	[AutoBind("./Detail/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	public event Action<CampDiaryMemoryItemUIController> EventOnItemClickCb;

	public void ShowView(List<ConfigDataOperationInCamp> p1, MemoryBtnType p2)
	{
		m_operationList.Clear();
		m_operationList.AddRange(p1);
		m_btnType = p2;
		m_panelState.SetToUIStateExtra("Show");
		ShowTitle();
		ShowList();
	}

	public void UpateInfo()
	{
		if (m_operationList.Count > 0)
		{
			ShowTitle();
			m_itemPool.Deactive();
			m_titlePool.Deactive();
			UpdateList();
		}
	}

	public void ShowTitle()
	{
		string text = "";
		if (m_btnType == MemoryBtnType.HeroId)
		{
			text = ConfigDataUtils._0024thb(StringTableId.StringTableId_CampDiary_Tip2);
		}
		else if (m_btnType == MemoryBtnType.MemoryId)
		{
			text = ConfigDataUtils._0024thb(StringTableId.StringTableId_CampDiary_Tip3);
		}
		else if (m_btnType == MemoryBtnType.PassengerId)
		{
			text = ConfigDataUtils._0024thb(StringTableId.StringTableId_CampDiary_Tip4);
		}
		else if (m_operationList.Count > 0)
		{
			int charInCampId = m_operationList.get_Item(0).CharInCampId;
			ConfigDataCharacterInCamp configDataCharacterInCamp = ConfigDataLoader.Instance.GetConfigDataCharacterInCamp(charInCampId);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataCharacterInCamp.CharacterID);
			if (configDataCharacterInfo != null)
			{
				text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_CampDiary_Tip5), ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey));
			}
		}
		m_titleText.text = text;
	}

	public void CloseView()
	{
		m_panelState.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			gameObject.SetActiveSafely(p2: false);
		});
	}

	private void ShowList()
	{
		m_itemPool.Destroy();
		m_titlePool.Destroy();
		m_scrollRect.normalizedPosition = Vector2.one;
		UpdateList();
	}

	private void UpdateList()
	{
		if (m_btnType == MemoryBtnType.HeroId || m_btnType == MemoryBtnType.PassengerId || m_btnType == MemoryBtnType.MemoryId)
		{
			ShowHeroList();
		}
		else
		{
			ShowChapterList();
		}
	}

	private void ShowChapterList()
	{
		Dictionary<int, List<ConfigDataOperationInCamp>> dictionary = new Dictionary<int, List<ConfigDataOperationInCamp>>();
		foreach (ConfigDataOperationInCamp operation in m_operationList)
		{
			int chapterId = operation.ChapterId;
			if (dictionary.TryGetValue(chapterId, out var value))
			{
				value.Add(operation);
				continue;
			}
			List<ConfigDataOperationInCamp> list = new List<ConfigDataOperationInCamp>();
			list.Add(operation);
			dictionary.Add(chapterId, list);
		}
		List<ConfigDataOperationInCamp> value2 = null;
		dictionary.TryGetValue(0, out value2);
		if (value2 != null && value2.Count > 0)
		{
			foreach (ConfigDataOperationInCamp item in value2)
			{
				CampDiaryMemoryItemUIController campDiaryMemoryItemUIController = m_itemPool.Allocate(out var p);
				if (p)
				{
					campDiaryMemoryItemUIController.EventOnClickCb += OnMemoryItemCb;
				}
				campDiaryMemoryItemUIController.ShowView(item);
			}
		}
		foreach (KeyValuePair<int, ConfigDataWayPointChapterInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataWayPointChapterInfo())
		{
			List<ConfigDataOperationInCamp> value3 = null;
			if (!dictionary.TryGetValue(item2.Value.ID, out value3) || value3 == null || value3.Count <= 0)
			{
				continue;
			}
			ConfigDataWayPointChapterInfo value4 = item2.Value;
			CampDiaryMemoryTitleUIController campDiaryMemoryTitleUIController = m_titlePool.Allocate();
			campDiaryMemoryTitleUIController.ShowView(value4);
			foreach (ConfigDataOperationInCamp item3 in value3)
			{
				CampDiaryMemoryItemUIController campDiaryMemoryItemUIController2 = m_itemPool.Allocate(out var p2, campDiaryMemoryTitleUIController.gameObject);
				if (p2)
				{
					campDiaryMemoryItemUIController2.EventOnClickCb += OnMemoryItemCb;
				}
				campDiaryMemoryItemUIController2.ShowView(item3);
			}
		}
	}

	private void ShowHeroList()
	{
		Dictionary<int, List<ConfigDataOperationInCamp>> dictionary = new Dictionary<int, List<ConfigDataOperationInCamp>>();
		foreach (ConfigDataOperationInCamp operation in m_operationList)
		{
			int charInCampId = operation.CharInCampId;
			int characterID = ConfigDataLoader.Instance.GetConfigDataCharacterInCamp(charInCampId).CharacterID;
			if (dictionary.TryGetValue(characterID, out var value))
			{
				value.Add(operation);
				continue;
			}
			List<ConfigDataOperationInCamp> list = new List<ConfigDataOperationInCamp>();
			list.Add(operation);
			dictionary.Add(characterID, list);
		}
		foreach (KeyValuePair<int, List<ConfigDataOperationInCamp>> item in dictionary)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item.Key);
			if (configDataCharacterInfo == null)
			{
				continue;
			}
			CampDiaryMemoryTitleUIController campDiaryMemoryTitleUIController = m_titlePool.Allocate();
			campDiaryMemoryTitleUIController.ShowView(configDataCharacterInfo);
			foreach (ConfigDataOperationInCamp item2 in item.Value)
			{
				CampDiaryMemoryItemUIController campDiaryMemoryItemUIController = m_itemPool.Allocate(out var p, campDiaryMemoryTitleUIController.gameObject);
				if (p)
				{
					campDiaryMemoryItemUIController.EventOnClickCb += OnMemoryItemCb;
				}
				campDiaryMemoryItemUIController.ShowView(item2);
			}
		}
	}

	private void OnMemoryItemCb(CampDiaryMemoryItemUIController p1)
	{
		if (EventOnItemClickCb != null)
		{
			EventOnItemClickCb(p1);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Setup(m_memoryItem, m_contentObj);
		m_memoryItem.SetActiveSafely(p2: false);
		m_titlePool.Setup(m_memoryTitleItem, m_contentObj);
		m_memoryTitleItem.SetActiveSafely(p2: false);
		m_bg.onClick.AddListener(() =>
		{
			CloseView();
		});
		m_backButton.onClick.AddListener(() =>
		{
			CloseView();
		});
	}
}
