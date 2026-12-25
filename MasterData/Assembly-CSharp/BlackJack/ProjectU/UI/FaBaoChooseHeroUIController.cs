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

public class FaBaoChooseHeroUIController : UIControllerBase
{
	public class HeroUIData
	{
		public StaticActor sActor;

		public ConfigDataCharacterInfo m_heroCfg;

		public bool isSelect;

		public bool alreadyInUse;

		public void Clear()
		{
			sActor = null;
			m_heroCfg = null;
			isSelect = false;
			alreadyInUse = false;
		}
	}

	private int m_usedByHeroMaxNum = 3;

	private bool[] m_filterSelects;

	private FaBaoChooseHeroFilterItemUIController[] m_filterItems;

	private List<HeroUIData> m_showHeroDatas = new List<HeroUIData>();

	private List<HeroUIData> m_cacheHeroDatas = new List<HeroUIData>();

	private List<int> m_chooseHeros = new List<int>(3);

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	public CanvasGroup m_rootCanvasGroup;

	[AutoBind("./Root/RightGroup/BGGroup/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Root/BlackBG", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBGBtn;

	[AutoBind("./Root/ReturnBgImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_filterOutsideBtn;

	[AutoBind("./Root/RightGroup/Detail/FilterButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_filterBtn;

	[AutoBind("./Root/RightGroup/Detail/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_changeBtn;

	[AutoBind("./Root/LeftGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_filterStateCtrl;

	[AutoBind("./Root/LeftGroup/Detail/FilterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_filterGroup;

	[AutoBind("./Root/LeftGroup/Detail/FilterGroup/TieWei", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tieWei;

	[AutoBind("./Root/LeftGroup/Detail/FilterGroup/ZhouShi", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_zhouShi;

	[AutoBind("./Root/LeftGroup/Detail/FilterGroup/ZhuYou", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_zhuYou;

	[AutoBind("./Root/LeftGroup/Detail/FilterGroup/YuShi", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_yuShi;

	[AutoBind("./Root/LeftGroup/Detail/FilterGroup/YuFeng", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_yuFeng;

	[AutoBind("./Root/LeftGroup/Detail/FilterGroup/XiaKe", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_xiaKe;

	[AutoBind("./Root/LeftGroup/Detail/FilterGroup/DouJiang", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_douJiang;

	[AutoBind("./Root/LeftGroup/Detail/FilterGroup/Rider", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rider;

	[AutoBind("./Root/RightGroup/Detail/AmountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_usedByHeroNumTxt;

	[AutoBind("./Root/RightGroup/Detail/YingLingScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_heroListView;

	[AutoBind("./Root/RightGroup/Detail/YingLingScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_objPool;

	[AutoBind("./Root/RightGroup/Detail/YingLingScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroPrefab;

	private ProjectUPlayerContext playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<UIControllerBase> EventOnClose;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_objPool.EventOnPoolObjectCreated += OnHeroItemCreate;
		m_objPool.CreatePools();
		m_heroPrefab.SetActiveSafely(p2: false);
		m_filterStateCtrl.SetActiveSafely(p2: false);
		m_filterSelects = new bool[Enum.GetNames(typeof(CareerType)).Length + 1];
		m_filterItems = new FaBaoChooseHeroFilterItemUIController[m_filterSelects.Length - 1];
		m_filterItems[0] = CreateFilterItem(m_tieWei, CareerType.CareerType_Guard);
		m_filterItems[1] = CreateFilterItem(m_zhouShi, CareerType.CareerType_Warlock);
		m_filterItems[2] = CreateFilterItem(m_zhuYou, CareerType.CareerType_Physician);
		m_filterItems[3] = CreateFilterItem(m_yuShi, CareerType.CareerType_Rogue);
		m_filterItems[4] = CreateFilterItem(m_yuFeng, CareerType.CareerType_Assassin);
		m_filterItems[5] = CreateFilterItem(m_xiaKe, CareerType.CareerType_Swordsman);
		m_filterItems[6] = CreateFilterItem(m_douJiang, CareerType.CareerType_Melee);
		m_filterItems[7] = CreateFilterItem(m_rider, CareerType.CareerType_Rider);
		m_filterOutsideBtn.onClick.AddListener(OnCloseFilterBtnClick);
		SetButtonClickListener("m_filterBtn", OnFilterBtnClick);
		SetButtonClickListener("m_changeBtn", OnChangeBtnClick);
	}

	public override void Clear()
	{
		base.Clear();
		EventOnClose = null;
		m_filterSelects = null;
		m_filterItems = null;
		m_showHeroDatas.Clear();
		m_cacheHeroDatas.Clear();
	}

	public UIProcess GetUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(bool p1)
	{
		if (p1)
		{
			SetFilterSelect(-1);
		}
		UpdateShowHeroData();
		RefreshFilter();
		RefreshHeroListView();
	}

	private void RefreshFilter()
	{
		if (m_filterItems == null)
		{
			return;
		}
		for (int i = 0; i < m_filterItems.Length; i++)
		{
			FaBaoChooseHeroFilterItemUIController faBaoChooseHeroFilterItemUIController = m_filterItems[i];
			if (faBaoChooseHeroFilterItemUIController != null)
			{
				faBaoChooseHeroFilterItemUIController.Refresh(m_filterSelects[(int)faBaoChooseHeroFilterItemUIController.careerType]);
			}
		}
	}

	private void RefreshHeroListView(bool p1 = true)
	{
		m_heroListView.totalCount = m_showHeroDatas.Count;
		m_heroListView.RefillCells((!p1) ? m_heroListView.StartItemIndex : 0, p1);
		m_usedByHeroNumTxt.text = $"{m_chooseHeros.Count}/{m_usedByHeroMaxNum}";
	}

	private void OnFilterBtnClick(UIControllerBase p1)
	{
		m_filterStateCtrl.SetToUIStateExtra("Show", p2: false, p3: false);
	}

	private void OnCloseFilterBtnClick()
	{
		m_filterStateCtrl.SetToUIStateExtra("Close", p2: false, p3: false);
	}

	private void OnEventFilterItemClick(CareerType p1)
	{
		if (SetFilterSelect((int)p1))
		{
			RefreshView(p1: false);
		}
	}

	private void OnChangeBtnClick(UIControllerBase p1)
	{
		if (EventOnClose != null)
		{
			EventOnClose(p1);
		}
	}

	private void OnHeroItemCreate(string p1, GameObject p2)
	{
		FaBaoChooseHeroItemUIController faBaoChooseHeroItemUIController = GameObjectUtility.AddControllerToGameObject<FaBaoChooseHeroItemUIController>(p2);
		faBaoChooseHeroItemUIController.EventOnItemUpdate = (Action<FaBaoChooseHeroItemUIController>)Delegate.Combine(faBaoChooseHeroItemUIController.EventOnItemUpdate, new Action<FaBaoChooseHeroItemUIController>(OnHeroItemUpdate));
		faBaoChooseHeroItemUIController.EventOnClick = (Action<FaBaoChooseHeroItemUIController>)Delegate.Combine(faBaoChooseHeroItemUIController.EventOnClick, new Action<FaBaoChooseHeroItemUIController>(OnHeroItemClick));
	}

	private void OnHeroItemUpdate(FaBaoChooseHeroItemUIController p1)
	{
		if ((bool)p1)
		{
			p1.Refresh(m_showHeroDatas.GetValueSafely(p1.ItemIndex));
		}
	}

	private void OnHeroItemClick(FaBaoChooseHeroItemUIController p1)
	{
		if (!p1 || p1.Data == null)
		{
			return;
		}
		HeroUIData data = p1.Data;
		if (data.isSelect)
		{
			data.isSelect = false;
			m_chooseHeros.Remove(data.m_heroCfg.ID);
		}
		else
		{
			if (m_chooseHeros.Count >= m_usedByHeroMaxNum)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_FaBaoFuMoCantUsedByMoreHero));
				return;
			}
			data.isSelect = true;
			m_chooseHeros.Add(data.m_heroCfg.ID);
		}
		RefreshHeroListView(p1: false);
	}

	private FaBaoChooseHeroFilterItemUIController CreateFilterItem(GameObject p1, CareerType p2)
	{
		FaBaoChooseHeroFilterItemUIController faBaoChooseHeroFilterItemUIController = GameObjectUtility.AddControllerToGameObject<FaBaoChooseHeroFilterItemUIController>(p1);
		faBaoChooseHeroFilterItemUIController.careerType = p2;
		faBaoChooseHeroFilterItemUIController.EventOnClick = OnEventFilterItemClick;
		return faBaoChooseHeroFilterItemUIController;
	}

	private bool SetFilterSelect(int p1)
	{
		if (m_filterSelects == null || m_filterSelects.Length <= 1)
		{
			return false;
		}
		bool result = false;
		if (p1 < 0)
		{
			result = !m_filterSelects[m_filterSelects.Length - 1];
			m_filterSelects[m_filterSelects.Length - 1] = true;
			for (int i = 0; i < m_filterSelects.Length - 1; i++)
			{
				m_filterSelects[i] = false;
			}
		}
		else if (p1 < m_filterSelects.Length - 1)
		{
			m_filterSelects[p1] = !m_filterSelects[p1];
			bool flag = !m_filterSelects[p1];
			if (flag)
			{
				for (int j = 0; j < m_filterSelects.Length - 1; j++)
				{
					if (m_filterSelects[j])
					{
						flag = false;
						break;
					}
				}
			}
			m_filterSelects[m_filterSelects.Length - 1] = flag;
			result = true;
		}
		return result;
	}

	private bool IsFilterSelect(CareerType p1)
	{
		if (!m_filterSelects[(int)p1])
		{
			return m_filterSelects[m_filterSelects.Length - 1];
		}
		return true;
	}

	private void UpdateShowHeroData()
	{
		if (m_showHeroDatas.Count > 0)
		{
			m_cacheHeroDatas.AddRange(m_showHeroDatas);
			m_showHeroDatas.Clear();
		}
		foreach (IStaticActor item in playerContext.GamePlayer._0024SnD())
		{
			if (item is StaticActor staticActor)
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(staticActor._0024IJC());
				if (configDataCharacterInfo != null && IsFilterSelect(staticActor._0024ZgC()))
				{
					HeroUIData orCreateHeroData = GetOrCreateHeroData();
					orCreateHeroData.sActor = staticActor;
					orCreateHeroData.m_heroCfg = configDataCharacterInfo;
					orCreateHeroData.alreadyInUse = m_chooseHeros.Contains(configDataCharacterInfo.ID);
					orCreateHeroData.isSelect = orCreateHeroData.alreadyInUse;
					m_showHeroDatas.Add(orCreateHeroData);
				}
			}
		}
		m_showHeroDatas.Sort(HeroDataSorter);
	}

	private HeroUIData GetOrCreateHeroData()
	{
		if (m_cacheHeroDatas.Count > 0)
		{
			HeroUIData heroUIData = m_cacheHeroDatas.get_Item(m_cacheHeroDatas.Count - 1);
			m_cacheHeroDatas.RemoveAt(m_cacheHeroDatas.Count - 1);
			heroUIData.Clear();
			return heroUIData;
		}
		return new HeroUIData();
	}

	private int HeroDataSorter(HeroUIData p1, HeroUIData p2)
	{
		if (p2 == null)
		{
			return -1;
		}
		if (p1 == null)
		{
			return 1;
		}
		if (p1.alreadyInUse == p2.alreadyInUse)
		{
			return p1.m_heroCfg.ID - p2.m_heroCfg.ID;
		}
		if (!p1.alreadyInUse)
		{
			return 0;
		}
		return -1;
	}
}
