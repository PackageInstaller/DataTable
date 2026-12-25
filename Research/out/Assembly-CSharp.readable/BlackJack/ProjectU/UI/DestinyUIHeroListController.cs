using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DestinyUIHeroListController : UIControllerBase
{
	public Color m_blackColor = new Color(8f / 255f, 1f / 255f, 1f / 255f);

	public int m_isAscend = 1;

	private readonly List<CharacterShowInfo> m_HeroList = new List<CharacterShowInfo>();

	private int m_curHeroIndex;

	private int m_curChrId;

	private GameObjectPool<CharacterListItemUIController> m_heroCtrlPool;

	public CharacterSortType m_characterSortType;

	[AutoBind("./SortButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sortBtn;

	[AutoBind("./SortGroupPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_sortUIState;

	[AutoBind("./SortButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sortText;

	[AutoBind("./OrdertButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_ordertBtn;

	[AutoBind("./OrdertButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_orderUIState;

	[AutoBind("./SortGroupPanel/Detail/ToggleGroup/LevelToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_lvSortToggleEx;

	[AutoBind("./SortGroupPanel/Detail/ToggleGroup/StarToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_starSortToggleEx;

	[AutoBind("./SortGroupPanel/Detail/ToggleGroup/RarityToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_raritySortToggleEx;

	[AutoBind("./SortGroupPanel/Detail/ToggleGroup/PowerToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_powerSortToggleEx;

	[AutoBind("./HeroListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_listContent;

	[AutoBind("./HeroListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_listRect;

	public int CurHeroIndex => m_curHeroIndex;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<int> EventOnUpdateViewInListAndDetail;

	public CharacterShowInfo GetCurHeroInfo()
	{
		if (m_curHeroIndex < m_HeroList.Count)
		{
			return m_HeroList.get_Item(m_curHeroIndex);
		}
		return m_HeroList.get_Item(m_curHeroIndex - m_HeroList.Count);
	}

	public void Show(int p1)
	{
		m_HeroList.Clear();
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		foreach (IStaticActor item2 in projectUPlayerContext.GamePlayer._0024SnD())
		{
			if (ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(item2._0024IJC()) != null && !projectUPlayerContext.GamePlayer._0024bOD(item2._0024IJC(), out var _))
			{
				CharacterShowInfo item = new CharacterShowInfo(item2 as StaticActor);
				m_HeroList.Add(item);
			}
		}
		m_characterSortType = CharacterSortType.Lv;
		m_curChrId = p1;
		UpdateView();
	}

	public void UpdateView()
	{
		m_HeroList.Sort(HeroListItemCompare);
		m_curHeroIndex = CalCurHeroIndex(m_curChrId);
		UpdateListGroup();
		UpdateSortInfo();
	}

	public int CalCurHeroIndex(int p1)
	{
		int result = -1;
		for (int i = 0; i < m_HeroList.Count; i++)
		{
			if (p1 == m_HeroList.get_Item(i).m_confInfo.ID)
			{
				return i;
			}
		}
		return result;
	}

	public void ClearHeroList()
	{
		m_heroCtrlPool.Destroy();
	}

	public void UpdateListGroup()
	{
		m_heroCtrlPool.Deactive();
		for (int i = 0; i < m_HeroList.Count; i++)
		{
			CharacterListItemUIController characterListItemUIController = m_heroCtrlPool.Allocate(out var p);
			if (characterListItemUIController != null)
			{
				characterListItemUIController.Initialize(m_HeroList.get_Item(i), i);
				if (p)
				{
					characterListItemUIController.EventOnHeroItemClick = (Action<CharacterListItemUIController>)Delegate.Combine(characterListItemUIController.EventOnHeroItemClick, new Action<CharacterListItemUIController>(HeroIconClick));
				}
				characterListItemUIController.transform.SetParent(m_listContent);
			}
		}
		List<CharacterListItemUIController> list = m_heroCtrlPool.GetList();
		if (m_curHeroIndex < list.Count)
		{
			list.get_Item(m_curHeroIndex).SetSelect(p1: true);
		}
	}

	public GameObject GetHeroIconObj(int p1)
	{
		if (m_heroCtrlPool == null)
		{
			return null;
		}
		foreach (CharacterListItemUIController item in m_heroCtrlPool.GetList())
		{
			if (item.ShowInfo != null && item.ShowInfo.m_confInfo != null && item.ShowInfo.m_confInfo.ID == p1)
			{
				return item.gameObject;
			}
		}
		return null;
	}

	public void ShowSortGroupPanel()
	{
		m_sortUIState.SetToUIStateExtra("Show");
		if (m_characterSortType == CharacterSortType.Lv)
		{
			m_lvSortToggleEx.isOn = true;
		}
		else if (m_characterSortType == CharacterSortType.StarLv)
		{
			m_starSortToggleEx.isOn = true;
		}
		else if (m_characterSortType == CharacterSortType.Rarity)
		{
			m_raritySortToggleEx.isOn = true;
		}
		else if (m_characterSortType == CharacterSortType.Power)
		{
			m_powerSortToggleEx.isOn = true;
		}
	}

	private int HeroListItemCompare(CharacterShowInfo p1, CharacterShowInfo p2)
	{
		int num = 0;
		int num2 = (p2.m_confInfo.InitStar - p1.m_confInfo.InitStar) * m_isAscend;
		int num3 = 0;
		int num4 = p2.m_confInfo.Rarity - p1.m_confInfo.Rarity;
		num4 *= m_isAscend;
		int num5 = p1.m_confInfo.ID - p2.m_confInfo.ID;
		num5 *= m_isAscend;
		if (p1.m_info != null && p2.m_info != null)
		{
			num = p2.m_info._0024WgC() - p1.m_info._0024WgC();
			num *= m_isAscend;
			num2 = p2.m_info._0024xgC() - p1.m_info._0024xgC();
			num2 *= m_isAscend;
			IStaticActor staticActor = m_playerContext.GamePlayer._0024snD(p1.m_info._0024IJC());
			IStaticActor staticActor2 = m_playerContext.GamePlayer._0024snD(p2.m_info._0024IJC());
			num3 = (staticActor2._0024AKC() - staticActor._0024AKC()) * m_isAscend;
			num4 = staticActor2._0024aGC() - staticActor._0024aGC();
			int num6 = (int)staticActor._0024aGC();
			int num7 = (int)staticActor2._0024aGC();
			if (CharacterUtil.IsURLCollectionChr(staticActor._0024IJC()))
			{
				num6++;
			}
			if (CharacterUtil.IsURLCollectionChr(staticActor2._0024IJC()))
			{
				num7++;
			}
			num4 = num7 - num6;
			num4 *= m_isAscend;
		}
		switch (m_characterSortType)
		{
		case CharacterSortType.Lv:
			if (num != 0)
			{
				return num;
			}
			if (num2 != 0)
			{
				return num2;
			}
			if (num4 != 0)
			{
				return num4;
			}
			if (num3 != 0)
			{
				return num3;
			}
			if (num5 != 0)
			{
				return num5;
			}
			break;
		case CharacterSortType.StarLv:
			if (num2 != 0)
			{
				return num2;
			}
			if (num != 0)
			{
				return num;
			}
			if (num4 != 0)
			{
				return num4;
			}
			if (num3 != 0)
			{
				return num3;
			}
			if (num5 != 0)
			{
				return num5;
			}
			break;
		case CharacterSortType.Rarity:
			if (num4 != 0)
			{
				return num4;
			}
			if (num != 0)
			{
				return num;
			}
			if (num2 != 0)
			{
				return num2;
			}
			if (num3 != 0)
			{
				return num3;
			}
			if (num5 != 0)
			{
				return num5;
			}
			break;
		case CharacterSortType.Power:
			if (num3 != 0)
			{
				return num3;
			}
			if (num != 0)
			{
				return num;
			}
			if (num2 != 0)
			{
				return num2;
			}
			if (num4 != 0)
			{
				return num4;
			}
			if (num5 != 0)
			{
				return num5;
			}
			break;
		}
		if (num != 0)
		{
			return num;
		}
		if (num2 != 0)
		{
			return num2;
		}
		if (num4 != 0)
		{
			return num4;
		}
		return p1.m_confInfo.ID - p2.m_confInfo.ID;
	}

	private void UpdateSortInfo()
	{
		string text = string.Empty;
		if (m_characterSortType == CharacterSortType.Lv)
		{
			text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Character_Level);
		}
		else if (m_characterSortType == CharacterSortType.StarLv)
		{
			text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Character_StarLv);
		}
		else if (m_characterSortType == CharacterSortType.Rarity)
		{
			text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Character_Rarity);
		}
		else if (m_characterSortType == CharacterSortType.Power)
		{
			text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Character_Power);
		}
		if (!string.IsNullOrEmpty(text))
		{
			m_sortText.text = text;
		}
		m_orderUIState.SetToUIStateExtra((m_isAscend == 1) ? "Down" : "Up");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_characterItemResPath);
		m_heroCtrlPool = new GameObjectPool<CharacterListItemUIController>();
		m_heroCtrlPool.Setup(asset, m_listContent.gameObject);
		SetButtonClickListener("m_ordertBtn", OnOrderCb);
		SetButtonClickListener("m_sortBtn", OnSortBtnCb);
		SetToggleValueChangedListener("m_lvSortToggleEx", OnlvSortToggleCb);
		SetToggleValueChangedListener("m_starSortToggleEx", OnStarLvSortToggleCb);
		SetToggleValueChangedListener("m_raritySortToggleEx", OnRaritySortToggleCb);
		SetToggleValueChangedListener("m_powerSortToggleEx", OnPowerSortToggleCb);
	}

	public void CloseSortTypesPanel()
	{
		m_sortUIState.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
		});
	}

	private void HeroIconClick(CharacterListItemUIController p1)
	{
		List<CharacterListItemUIController> list = m_heroCtrlPool.GetList();
		if (m_curHeroIndex < list.Count)
		{
			list.get_Item(m_curHeroIndex).SetSelect(p1: false);
		}
		CharacterShowInfo showInfo = p1.ShowInfo;
		m_curHeroIndex = p1.IndexCtrl;
		m_curChrId = p1.ShowInfo.m_confInfo.ID;
		p1.SetSelect(p1: true);
		if (EventOnUpdateViewInListAndDetail != null)
		{
			EventOnUpdateViewInListAndDetail(showInfo.m_confInfo.ID);
		}
	}

	private void OnOrderCb(UIControllerBase p1)
	{
		m_isAscend = -m_isAscend;
		UpdateView();
	}

	private void OnSortBtnCb(UIControllerBase p1)
	{
		ShowSortGroupPanel();
	}

	private void OnlvSortToggleCb(UIControllerBase p1, bool p2)
	{
		if (p2 && m_characterSortType != CharacterSortType.Lv)
		{
			m_characterSortType = CharacterSortType.Lv;
			CloseSortTypesPanel();
			UpdateView();
		}
	}

	private void OnStarLvSortToggleCb(UIControllerBase p1, bool p2)
	{
		if (p2 && m_characterSortType != CharacterSortType.StarLv)
		{
			m_characterSortType = CharacterSortType.StarLv;
			CloseSortTypesPanel();
			UpdateView();
		}
	}

	private void OnRaritySortToggleCb(UIControllerBase p1, bool p2)
	{
		if (p2 && m_characterSortType != CharacterSortType.Rarity)
		{
			m_characterSortType = CharacterSortType.Rarity;
			CloseSortTypesPanel();
			UpdateView();
		}
	}

	private void OnPowerSortToggleCb(UIControllerBase p1, bool p2)
	{
		if (p2 && m_characterSortType != CharacterSortType.Power)
		{
			m_characterSortType = CharacterSortType.Power;
			CloseSortTypesPanel();
			UpdateView();
		}
	}
}
