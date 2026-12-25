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
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterChooseUIController : UIControllerBase
{
	public int m_isAscend = 1;

	public CharacterSortType m_characterSortType;

	private int m_curHeroIndex;

	private HashSet<int> m_collectHeroHashSet;

	private readonly List<CharacterShowInfo> m_unLockedHeroList = new List<CharacterShowInfo>();

	public const string PrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Fetters_ABS/HeroOverviewUIPrefab.prefab";

	private const string PoolName = "HeroItem";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Detail/HeroListPanel/SortButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_sortBtn;

	[AutoBind("./Detail/HeroListPanel/SortGroupPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_sortUIState;

	[AutoBind("./ReturnBgImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_returnSortBtn;

	[AutoBind("./Detail/HeroListPanel/SortButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sortText;

	[AutoBind("./Detail/HeroListPanel/OrdertButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_orderBtn;

	[AutoBind("./Detail/HeroListPanel/OrdertButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_orderUIState;

	[AutoBind("./Detail/HeroListPanel/SortGroupPanel/Detail/ToggleGroup/LevelToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_lvSortToggleEx;

	[AutoBind("./Detail/HeroListPanel/SortGroupPanel/Detail/ToggleGroup/StarToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_starSortToggleEx;

	[AutoBind("./Detail/HeroListPanel/SortGroupPanel/Detail/ToggleGroup/RarityToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_raritySortToggleEx;

	[AutoBind("./Detail/HeroListPanel/SortGroupPanel/Detail/ToggleGroup/PowerToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_powerSortToggleEx;

	[AutoBind("./Detail/HeroListPanel/SortGroupPanel/Detail/ToggleGroup/ProfessionToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_professionSortToggleEx;

	[AutoBind("./Detail/HeroListPanel/SortGroupPanel/Detail/ToggleGroup/ZodiacToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_propertySortToggleEx;

	[AutoBind("./Detail/HeroListPanel/HeroListScrollView/Viewport", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItemRoot;

	[AutoBind("./Detail/HeroListPanel/HeroListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./Detail/HeroListPanel/HeroListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopScrollRect m_scrollRect;

	public int CurCharId
	{
		get
		{
			if (m_curHeroIndex >= m_unLockedHeroList.Count)
			{
				return 0;
			}
			return m_unLockedHeroList.get_Item(m_curHeroIndex).m_confInfo.ID;
		}
	}

	public event Action<int> EventOnUpdateViewInListAndDetail;

	public static CharacterChooseUIController CreateUIController(Transform p1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/Fetters_ABS/HeroOverviewUIPrefab.prefab"), p1, p3: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		return GameObjectUtility.AddControllerToGameObject<CharacterChooseUIController>(gameObject);
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, p1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_sortBtn.AddClickListener(ShowSortGroupPanel);
		m_orderBtn.AddClickListener(OnClickOrder);
		m_returnSortBtn.AddClickListener(CloseSortTypesPanel);
		SetToggleValueChangedListener("m_lvSortToggleEx", (UIControllerBase p1, bool p2) =>
		{
			OnSelectSortType(p2, CharacterSortType.Lv);
		});
		SetToggleValueChangedListener("m_starSortToggleEx", (UIControllerBase p1, bool p2) =>
		{
			OnSelectSortType(p2, CharacterSortType.StarLv);
		});
		SetToggleValueChangedListener("m_raritySortToggleEx", (UIControllerBase p1, bool p2) =>
		{
			OnSelectSortType(p2, CharacterSortType.Rarity);
		});
		SetToggleValueChangedListener("m_powerSortToggleEx", (UIControllerBase p1, bool p2) =>
		{
			OnSelectSortType(p2, CharacterSortType.Power);
		});
		SetToggleValueChangedListener("m_professionSortToggleEx", (UIControllerBase p1, bool p2) =>
		{
			OnSelectSortType(p2, CharacterSortType.Professsion);
		});
		SetToggleValueChangedListener("m_propertySortToggleEx", (UIControllerBase p1, bool p2) =>
		{
			OnSelectSortType(p2, CharacterSortType.Property);
		});
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_characterItemResPath), m_heroItemRoot.transform);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(gameObject);
		GameObjectUtility.AddControllerToGameObject<CharacterListItemUIController>(gameObject);
		gameObject.SetActiveSafely(p2: false);
		m_easyObjectPool.GetPoolInfoByName("HeroItem").prefab = gameObject;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (!("HeroItem" != p1))
		{
			CharacterListItemUIController component = p2.GetComponent<CharacterListItemUIController>();
			component.BindFields();
			component.Init();
			component.RegisterItemNeedFillEvent(OnRewardItemFill);
			component.EventOnHeroItemClick = (Action<CharacterListItemUIController>)Delegate.Combine(component.EventOnHeroItemClick, new Action<CharacterListItemUIController>(HeroIconClick));
		}
	}

	public void InitStatus(CharacterChooseUIFilterType p1)
	{
		m_sortUIState.SetActiveSafely(p2: false);
		if (LocalUserConfig.Instance.Data.m_characterSortType > 0)
		{
			m_characterSortType = (CharacterSortType)LocalUserConfig.Instance.Data.m_characterSortType;
			m_isAscend = LocalUserConfig.Instance.Data.m_isAscend;
		}
		m_unLockedHeroList.Clear();
		foreach (IStaticActor item2 in (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024SnD())
		{
			if (item2 is StaticActor staticActor)
			{
				int num = staticActor._0024IJC();
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(num);
				if (configDataCharacterInfo != null && !UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_CharacterLock, configDataCharacterInfo.ID, p3: false) && (p1 != CharacterChooseUIFilterType.Artifact || ArtifactUtils.IsDivineUnlock(staticActor)) && (p1 != CharacterChooseUIFilterType.Destiny || (!UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_CharacterListStarLock, num) && CharacterUtil.CheckCharacterDestinyOpen(staticActor))))
				{
					CharacterShowInfo item = new CharacterShowInfo(staticActor);
					m_unLockedHeroList.Add(item);
				}
			}
		}
	}

	public void UpdateView(int p1 = 0)
	{
		m_collectHeroHashSet = GameStaticVar.gamePlayer._0024OND() as HashSet<int>;
		m_unLockedHeroList.Sort(HeroListItemCompare);
		m_collectHeroHashSet = null;
		m_curHeroIndex = 0;
		for (int i = 0; i < m_unLockedHeroList.Count; i++)
		{
			if (m_unLockedHeroList.get_Item(i).m_confInfo.ID == p1)
			{
				m_curHeroIndex = i;
				break;
			}
		}
		UpdateListGroup(p1: true);
		UpdateSortInfo();
	}

	public void UpdateListGroup(bool p1)
	{
		m_scrollRect.totalCount = m_unLockedHeroList.Count;
		m_scrollRect.RefillCells((!p1) ? m_scrollRect.StartItemIndex : 0, p1);
	}

	private void OnRewardItemFill(UIControllerBase p1)
	{
		CharacterListItemUIController characterListItemUIController = p1 as CharacterListItemUIController;
		if (!(characterListItemUIController == null))
		{
			int itemIndex = characterListItemUIController.ScrollItemCtrl.ItemIndex;
			characterListItemUIController.Initialize(m_unLockedHeroList.get_Item(itemIndex), itemIndex);
			characterListItemUIController.SetSelect(m_curHeroIndex == itemIndex);
		}
	}

	private void UpdateSortToggle()
	{
		m_lvSortToggleEx.ResetOffColor();
		m_starSortToggleEx.ResetOffColor();
		m_raritySortToggleEx.ResetOffColor();
		m_powerSortToggleEx.ResetOffColor();
		m_professionSortToggleEx.ResetOffColor();
		m_propertySortToggleEx.ResetOffColor();
		if (m_characterSortType == CharacterSortType.Lv)
		{
			m_lvSortToggleEx.isOn = true;
			m_lvSortToggleEx.ResetOnColor();
		}
		else if (m_characterSortType == CharacterSortType.StarLv)
		{
			m_starSortToggleEx.isOn = true;
			m_starSortToggleEx.ResetOnColor();
		}
		else if (m_characterSortType == CharacterSortType.Rarity)
		{
			m_raritySortToggleEx.isOn = true;
			m_raritySortToggleEx.ResetOnColor();
		}
		else if (m_characterSortType == CharacterSortType.Power)
		{
			m_powerSortToggleEx.isOn = true;
			m_powerSortToggleEx.ResetOnColor();
		}
		else if (m_characterSortType == CharacterSortType.Professsion)
		{
			m_professionSortToggleEx.isOn = true;
			m_professionSortToggleEx.ResetOnColor();
		}
		else if (m_characterSortType == CharacterSortType.Property)
		{
			m_propertySortToggleEx.isOn = true;
			m_propertySortToggleEx.ResetOnColor();
		}
	}

	private void UpdateSortInfo()
	{
		string charSortTypeStr = CharacterUtil.GetCharSortTypeStr(m_characterSortType);
		if (!string.IsNullOrEmpty(charSortTypeStr))
		{
			m_sortText.text = charSortTypeStr;
		}
		m_orderUIState.SetToUIStateExtra((m_isAscend == 1) ? "Down" : "Up");
	}

	private void SaveSortType()
	{
		LocalUserConfig.Instance.Data.m_isAscend = m_isAscend;
		LocalUserConfig.Instance.Data.m_characterSortType = (int)m_characterSortType;
		LocalUserConfig.Instance.Save();
	}

	private int HeroListItemCompare(CharacterShowInfo p1, CharacterShowInfo p2)
	{
		int num = ((m_collectHeroHashSet == null || !m_collectHeroHashSet.Contains(p1.m_confInfo.ID)) ? 1 : 0) - ((m_collectHeroHashSet == null || !m_collectHeroHashSet.Contains(p2.m_confInfo.ID)) ? 1 : 0);
		if (num != 0)
		{
			return num;
		}
		int num2 = 0;
		int num3 = (p2.m_confInfo.InitStar - p1.m_confInfo.InitStar) * m_isAscend;
		int num4 = 0;
		int num5 = CharacterUtil.GetProessionSort(p2.m_confInfo.Career) - CharacterUtil.GetProessionSort(p1.m_confInfo.Career);
		num5 *= m_isAscend;
		int num6 = CharacterUtil.GetPropertySort(p2.m_confInfo.ActorSign) - CharacterUtil.GetPropertySort(p1.m_confInfo.ActorSign);
		num6 *= m_isAscend;
		int num7 = (int)p1.m_confInfo.Rarity;
		bool flag = CharacterUtil.IsURLCollectionChr(p1.m_confInfo.ID);
		if (flag)
		{
			num7++;
		}
		int num8 = (int)p2.m_confInfo.Rarity;
		bool flag2 = CharacterUtil.IsURLCollectionChr(p2.m_confInfo.ID);
		if (flag2)
		{
			num8++;
		}
		int num9 = num8 - num7;
		num9 *= m_isAscend;
		int num10 = p1.m_confInfo.ID - p2.m_confInfo.ID;
		num10 *= m_isAscend;
		if (p1.m_info != null && p2.m_info != null)
		{
			num2 = p2.m_info._0024WgC() - p1.m_info._0024WgC();
			num2 *= m_isAscend;
			num3 = p2.m_info._0024xgC() - p1.m_info._0024xgC();
			num3 *= m_isAscend;
			StaticActor info = p1.m_info;
			StaticActor info2 = p2.m_info;
			num4 = (info2._0024AKC() - info._0024AKC()) * m_isAscend;
			num7 = (int)info._0024aGC();
			if (flag)
			{
				num7++;
			}
			num8 = (int)info2._0024aGC();
			if (flag2)
			{
				num8++;
			}
			num9 = num8 - num7;
			num9 *= m_isAscend;
		}
		switch (m_characterSortType)
		{
		case CharacterSortType.Lv:
			if (num2 != 0)
			{
				return num2;
			}
			if (num3 != 0)
			{
				return num3;
			}
			if (num9 != 0)
			{
				return num9;
			}
			if (num4 != 0)
			{
				return num4;
			}
			if (num10 != 0)
			{
				return num10;
			}
			break;
		case CharacterSortType.StarLv:
			if (num3 != 0)
			{
				return num3;
			}
			if (num2 != 0)
			{
				return num2;
			}
			if (num9 != 0)
			{
				return num9;
			}
			if (num4 != 0)
			{
				return num4;
			}
			if (num10 != 0)
			{
				return num10;
			}
			break;
		case CharacterSortType.Rarity:
			if (num9 != 0)
			{
				return num9;
			}
			if (num2 != 0)
			{
				return num2;
			}
			if (num3 != 0)
			{
				return num3;
			}
			if (num4 != 0)
			{
				return num4;
			}
			if (num10 != 0)
			{
				return num10;
			}
			break;
		case CharacterSortType.Power:
			if (num4 != 0)
			{
				return num4;
			}
			if (num2 != 0)
			{
				return num2;
			}
			if (num3 != 0)
			{
				return num3;
			}
			if (num9 != 0)
			{
				return num9;
			}
			if (num10 != 0)
			{
				return num10;
			}
			break;
		case CharacterSortType.Professsion:
			if (num5 != 0)
			{
				return num5;
			}
			if (num2 != 0)
			{
				return num2;
			}
			if (num3 != 0)
			{
				return num3;
			}
			if (num9 != 0)
			{
				return num9;
			}
			if (num4 != 0)
			{
				return num4;
			}
			if (num10 != 0)
			{
				return num10;
			}
			break;
		case CharacterSortType.Property:
			if (num6 != 0)
			{
				return num6;
			}
			if (num2 != 0)
			{
				return num2;
			}
			if (num3 != 0)
			{
				return num3;
			}
			if (num9 != 0)
			{
				return num9;
			}
			if (num4 != 0)
			{
				return num4;
			}
			if (num10 != 0)
			{
				return num10;
			}
			break;
		}
		if (num2 != 0)
		{
			return num2;
		}
		if (num3 != 0)
		{
			return num3;
		}
		if (num9 != 0)
		{
			return num9;
		}
		return p1.m_confInfo.ID - p2.m_confInfo.ID;
	}

	private void HeroIconClick(CharacterListItemUIController p1)
	{
		CharacterShowInfo showInfo = p1.ShowInfo;
		m_curHeroIndex = p1.IndexCtrl;
		UpdateListGroup(p1: false);
		if (EventOnUpdateViewInListAndDetail != null)
		{
			EventOnUpdateViewInListAndDetail(showInfo.m_confInfo.ID);
		}
	}

	private void ShowSortGroupPanel()
	{
		m_sortUIState.SetToUIStateExtra("Show");
		m_returnSortBtn.SetActiveSafely(p2: true);
		UpdateSortToggle();
	}

	private void CloseSortTypesPanel()
	{
		m_sortUIState.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			m_returnSortBtn.SetActiveSafely(p2: false);
			m_sortUIState.SetActiveSafely(p2: false);
		});
	}

	private void OnClickOrder()
	{
		m_isAscend = -m_isAscend;
		SaveSortType();
		UpdateView(CurCharId);
	}

	private void OnSelectSortType(bool p1, CharacterSortType p2)
	{
		if (p1 && m_characterSortType != p2)
		{
			m_characterSortType = p2;
			SaveSortType();
			CloseSortTypesPanel();
			UpdateView(CurCharId);
		}
	}
}
