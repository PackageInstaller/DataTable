using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using ProximaWebSocketSharp;
using UnityEngine;

namespace Azur.Gameplay.UI;

[CSPage("pageHomeDormitory")]
public class PageHomeDormitory : CheckBattleStatePageBase, IEscSystem, IUISystem
{
	private const int CommonTextBoxTypeRename = 1;

	private bool m_firstRefresh = true;

	private Animation m_pageAnimation;

	private LGridView m_cellHomeDormitoryHeroGridView;

	private TableComponent<CellHomeDormitoryHero> m_cellHomeDormitoryHeroTableComponent;

	private LTextMeshProUGUI m_buildingLevelText;

	private LTextMeshProUGUI m_homeDormNameText;

	private LImage m_dormitoryPixelImg;

	private LButton m_buildingUpgradeBtn;

	private LButton m_editHomeDormNameBtn;

	private ModulePixelImg m_heroPixelImgModule;

	private LList m_cellHomeDormitoryHeroPixelList;

	private TableComponent<CellHomeDormitoryHeroPixel> m_cellHomeDormitoryHeroPixelTableComponent;

	private RectTransform m_imgRoleDailyTopicTip;

	private HomeStore m_homeStore;

	private HomeModule_Dorm m_homeModuleDorm;

	private HomeDormStore m_homeDormStore;

	private uint m_buildingGuid;

	private HomeBuildData m_homeBuildData;

	private int m_buildingLevel;

	private int m_curMaxDormCharactorNum;

	private string m_homeDormName;

	private string m_dormitoryPixelImgPath;

	private List<ulong> m_allHeroGuidList;

	private string m_dormitoryHeroPixelEndImgPath;

	private int m_selectAllHeroListIndex = -1;

	private ulong m_selectInAllHeroListHeroGuid;

	private int m_selectHomeDormIndex = 1;

	private ulong m_selectInDormHeroGuid;

	private LButton m_visitBtn;

	private LButton m_exitBtn;

	private LButton m_exchangeInBtn;

	private LButton m_directInBtn;

	private RectTransform m_checkInTipRectTrans;

	private LButton m_styleBtn;

	private LTextMeshProUGUI m_styleBtnText;

	private const string GAMEPAD_AREA_HERO = "heroArea";

	private const string GAMEPAD_AREA_DORMITORY = "dormitoryArea";

	private UINavigationBinding m_navBinding;

	public override void Created()
	{
		m_pageAnimation = bind.GetComponent<Animation>("pageAnimation");
		m_cellHomeDormitoryHeroGridView = bind.GetComponent<LGridView>("cellHomeDormitoryHeroGridView");
		LGridView cellHomeDormitoryHeroGridView = m_cellHomeDormitoryHeroGridView;
		cellHomeDormitoryHeroGridView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(cellHomeDormitoryHeroGridView.cellOnUseDelegate, new CellOnUseDelegate(OnHeroGridViewAddCell));
		m_cellHomeDormitoryHeroTableComponent = AddComponent<TableComponent<CellHomeDormitoryHero>>();
		m_buildingLevelText = bind.GetComponent<LTextMeshProUGUI>("buildingLevelText");
		m_homeDormNameText = bind.GetComponent<LTextMeshProUGUI>("homeDormNameText");
		m_dormitoryPixelImg = bind.GetComponent<LImage>("dormitoryPixelImg");
		m_imgRoleDailyTopicTip = bind.GetComponent<RectTransform>("imgRoleDailyTopicTip");
		m_buildingUpgradeBtn = bind.GetComponent<LButton>("buildingUpgradeBtn");
		m_buildingUpgradeBtn.onClick.AddListener(OnClickBuildingUpgradeBtn);
		m_editHomeDormNameBtn = bind.GetComponent<LButton>("editHomeDormNameBtn");
		m_editHomeDormNameBtn.onClick.AddListener(OnEditHomeDormNameBtnClick);
		m_heroPixelImgModule = AddModule<ModulePixelImg, GameObject>(this, bind.GetComponent<UIBinding>("heroPixelImgModule").gameObject);
		m_cellHomeDormitoryHeroPixelList = bind.GetComponent<LList>("cellHomeDormitoryHeroPixelList");
		LList cellHomeDormitoryHeroPixelList = m_cellHomeDormitoryHeroPixelList;
		cellHomeDormitoryHeroPixelList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(cellHomeDormitoryHeroPixelList.onAddHandler, new Action<GameObject, int, bool>(OnHeroPixelListAddCell));
		m_cellHomeDormitoryHeroPixelTableComponent = AddComponent<TableComponent<CellHomeDormitoryHeroPixel>>();
		m_homeBuildData = null;
		m_homeStore = StoreManager.GetStore<HomeStore>();
		m_homeModuleDorm = AzurWorld.HomeMgr.DormModule;
		m_homeDormStore = StoreManager.GetStore<HomeDormStore>();
		m_visitBtn = bind.GetComponent<LButton>("visitBtn");
		m_visitBtn.onClick.AddListener(OnClickVisitBtn);
		m_exitBtn = bind.GetComponent<LButton>("exitBtn");
		m_exitBtn.onClick.AddListener(OnClickExitBtn);
		m_exchangeInBtn = bind.GetComponent<LButton>("exchangeInBtn");
		m_exchangeInBtn.onClick.AddListener(OnClickExchangeInBtn);
		m_directInBtn = bind.GetComponent<LButton>("directInBtn");
		m_directInBtn.onClick.AddListener(OnClickDirectInBtn);
		m_checkInTipRectTrans = bind.GetComponent<RectTransform>("checkInTipRectTrans");
		m_styleBtn = bind.GetComponent<LButton>("styleBtn");
		m_styleBtn.onClick.AddListener(OnClickStyleBtn);
		m_styleBtnText = bind.GetComponent<LTextMeshProUGUI>("styleBtnText");
		EventAdapter<EPageHomeDormitoryEvent>.CreateInstance();
		EventAdapter<EPageHomeDormitoryEvent>.instance.Listen(EPageHomeDormitoryEvent.ClickCellHomeDormitoryHero, OnClickCellHomeDormitoryHero);
		EventAdapter<EPageHomeDormitoryEvent>.instance.Listen(EPageHomeDormitoryEvent.ClickCellHomeDormitoryHeroPixel, OnClickCellHomeDormitoryHeroPixel);
		EventAdapter<EHomeStoreEvent>.instance.Listen(EHomeStoreEvent.HomeBuildSync, OnHomeBuildSync);
		EventAdapter<EHomeDormStoreEvent>.instance.RegisterEvent(EHomeDormStoreEvent.HomeDormHeroBackGroundChange, OnHomeDormHeroBackGroundChange);
	}

	public override void OnClose()
	{
		EventAdapter<EPageHomeDormitoryEvent>.instance.Dispose();
		EventAdapter<EHomeStoreEvent>.instance.Cancel(EHomeStoreEvent.HomeBuildSync, OnHomeBuildSync);
		EventAdapter<EHomeDormStoreEvent>.instance.UnregisterEvent(EHomeDormStoreEvent.HomeDormHeroBackGroundChange, OnHomeDormHeroBackGroundChange);
		m_styleBtn.onClick.RemoveAllListeners();
		m_styleBtn = null;
		m_styleBtnText = null;
		m_checkInTipRectTrans = null;
		m_directInBtn.onClick.RemoveAllListeners();
		m_directInBtn = null;
		m_exchangeInBtn.onClick.RemoveAllListeners();
		m_exchangeInBtn = null;
		m_exitBtn.onClick.RemoveAllListeners();
		m_exitBtn = null;
		m_visitBtn.onClick.RemoveAllListeners();
		m_visitBtn = null;
		m_dormitoryHeroPixelEndImgPath = null;
		m_allHeroGuidList.Clear();
		m_allHeroGuidList = null;
		m_homeDormName = null;
		m_dormitoryPixelImgPath = null;
		m_homeDormStore = null;
		m_homeModuleDorm = null;
		m_homeStore = null;
		m_cellHomeDormitoryHeroPixelTableComponent?.Clear();
		m_cellHomeDormitoryHeroPixelTableComponent = null;
		if (m_cellHomeDormitoryHeroPixelList != null)
		{
			LList cellHomeDormitoryHeroPixelList = m_cellHomeDormitoryHeroPixelList;
			cellHomeDormitoryHeroPixelList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(cellHomeDormitoryHeroPixelList.onAddHandler, new Action<GameObject, int, bool>(OnHeroPixelListAddCell));
		}
		m_cellHomeDormitoryHeroPixelList = null;
		m_heroPixelImgModule.Stop();
		m_heroPixelImgModule = null;
		m_editHomeDormNameBtn.onClick.RemoveAllListeners();
		m_editHomeDormNameBtn = null;
		m_buildingUpgradeBtn.onClick.RemoveAllListeners();
		m_buildingUpgradeBtn = null;
		m_dormitoryPixelImg = null;
		m_homeDormNameText = null;
		m_buildingLevelText = null;
		m_cellHomeDormitoryHeroTableComponent?.Clear();
		m_cellHomeDormitoryHeroTableComponent = null;
		if (m_cellHomeDormitoryHeroGridView != null)
		{
			LGridView cellHomeDormitoryHeroGridView = m_cellHomeDormitoryHeroGridView;
			cellHomeDormitoryHeroGridView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(cellHomeDormitoryHeroGridView.cellOnUseDelegate, new CellOnUseDelegate(OnHeroGridViewAddCell));
		}
		m_cellHomeDormitoryHeroGridView = null;
		m_pageAnimation = null;
		m_navBinding = null;
		OnCloseCallback();
	}

	public override bool CheckCanFindTargetCellItem(int guideSerializeId, int guideParam)
	{
		if (guideSerializeId == 24)
		{
			return guideParam > 0;
		}
		return false;
	}

	public override GameObject FindTargetCellItem(int guideSerializeId, int guideParam)
	{
		if (!CheckCanFindTargetCellItem(guideSerializeId, guideParam) || m_cellHomeDormitoryHeroGridView == null || m_allHeroGuidList == null || m_cellHomeDormitoryHeroGridView.HasPendingCellUpdates)
		{
			return null;
		}
		int num = guideParam - 1;
		if (num >= m_allHeroGuidList.Count || num >= m_cellHomeDormitoryHeroGridView.totalCount)
		{
			return null;
		}
		LTableViewCell itemByIndex = m_cellHomeDormitoryHeroGridView.GetItemByIndex(num);
		if (itemByIndex == null)
		{
			m_cellHomeDormitoryHeroGridView.ScrollToCellImmediate(num);
			itemByIndex = m_cellHomeDormitoryHeroGridView.GetItemByIndex(num);
		}
		if (m_cellHomeDormitoryHeroGridView.HasPendingCellUpdates || itemByIndex == null || !itemByIndex.gameObject.activeInHierarchy)
		{
			return null;
		}
		return itemByIndex.gameObject;
	}

	public override void OnPreOpen()
	{
		if (options is LuaUIOptions luaUIOptions)
		{
			m_buildingGuid = (luaUIOptions?.table?.Get<uint>("buildingGuid")).GetValueOrDefault();
			m_homeBuildData = StoreManager.GetStore<HomeStore>().GetBuildData(m_buildingGuid);
			WorldMapBuildType worldMapBuildType = m_homeBuildData?.GetBuildType() ?? WorldMapBuildType.WmbtHouse;
			if (m_homeBuildData == null || worldMapBuildType != WorldMapBuildType.WmbtDorm)
			{
				UIManager.Close(name);
				return;
			}
		}
		if (options is PageHomeDormitoryUIOptions pageHomeDormitoryUIOptions)
		{
			m_buildingGuid = pageHomeDormitoryUIOptions.BuildingGuid;
			m_homeBuildData = StoreManager.GetStore<HomeStore>().GetBuildData(m_buildingGuid);
			WorldMapBuildType worldMapBuildType2 = m_homeBuildData?.GetBuildType() ?? WorldMapBuildType.WmbtHouse;
			if (m_homeBuildData == null || worldMapBuildType2 != WorldMapBuildType.WmbtDorm)
			{
				UIManager.Close(name);
				return;
			}
			m_selectHomeDormIndex = pageHomeDormitoryUIOptions.SelectHomeDormIndex;
		}
		RefreshData();
		RefreshView();
		m_navBinding = gameObject.GetComponent<UINavigationBinding>();
		if (m_navBinding != null)
		{
			m_navBinding.m_IsEnabledByDefault = false;
			DelayEnableNav(0.5f).Forget();
		}
	}

	private async UniTaskVoid DelayEnableNav(float delay)
	{
		await UniTask.Delay(TimeSpan.FromSeconds(delay), ignoreTimeScale: true);
		if (!(m_navBinding == null))
		{
			OnOpenAnimEnd();
		}
	}

	private void OnOpenAnimEnd()
	{
		if (m_navBinding != null)
		{
			m_navBinding.m_IsEnabledByDefault = true;
			m_navBinding.navigationEnabled = true;
		}
	}

	public void OnEsc()
	{
		if (!InputManager.IsEnableGamePad || !OnEscGamepad())
		{
			UIManager.Close(name);
		}
	}

	private bool OnEscGamepad()
	{
		if (m_navBinding != null && m_navBinding.currentAreaName == "heroArea")
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "dormitoryArea", isReplace: true);
			m_selectAllHeroListIndex = -1;
			m_selectInAllHeroListHeroGuid = 0uL;
			for (int i = 0; i < m_cellHomeDormitoryHeroGridView.totalCount; i++)
			{
				m_cellHomeDormitoryHeroTableComponent.TryGetCell(i, out var cell);
				cell?.SetSelect(isSelect: false);
			}
			RefreshBtnState();
			return true;
		}
		return false;
	}

	private void OnHomeBuildSync(EHomeStoreEvent eHomeStoreEvent, VarList varList)
	{
		object obj = varList.GetObject(0);
		if (obj == null || !(obj is List<uint> list))
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) == m_buildingGuid)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			RefreshData();
			RefreshView();
			OnEscGamepad();
		}
	}

	private void OnHomeDormHeroBackGroundChange(EHomeDormStoreEvent eHomeDormStoreEvent, VarList varList)
	{
		RefreshHeroDormSceneBtn();
	}

	private void OnClickCellHomeDormitoryHero(EPageHomeDormitoryEvent ePageHomeDormitoryEvent, VarList varList)
	{
		ulong num = varList.GetUlong(0);
		int selectAllHeroListIndex = varList.GetInt(1);
		if (num == m_selectInAllHeroListHeroGuid)
		{
			m_selectAllHeroListIndex = -1;
			m_selectInAllHeroListHeroGuid = 0uL;
		}
		else
		{
			m_selectAllHeroListIndex = selectAllHeroListIndex;
			m_selectInAllHeroListHeroGuid = num;
		}
		for (int i = 0; i < m_cellHomeDormitoryHeroGridView.totalCount; i++)
		{
			m_cellHomeDormitoryHeroTableComponent.TryGetCell(i, out var cell);
			cell?.SetSelect(cell.m_cellHomeDormitoryHeroBaseData.HeroGuid == m_selectInAllHeroListHeroGuid);
		}
		RefreshBtnState();
		m_pageAnimation.Stop();
		m_pageAnimation.Play("anim_homecenter_pet_change");
	}

	private void OnClickCellHomeDormitoryHeroPixel(EPageHomeDormitoryEvent ePageHomeDormitoryEvent, VarList varList)
	{
		m_selectHomeDormIndex = varList.GetInt(0);
		bool flag = varList.GetBool(1);
		m_selectInDormHeroGuid = (m_homeBuildData.HomeDormIndex2HeroGuid.ContainsKey((uint)m_selectHomeDormIndex) ? m_homeBuildData.HomeDormIndex2HeroGuid.get_Item((uint)m_selectHomeDormIndex) : 0);
		int num = m_selectHomeDormIndex - 1;
		for (int i = 0; i < m_cellHomeDormitoryHeroPixelList.totalCount; i++)
		{
			m_cellHomeDormitoryHeroPixelTableComponent.TryGetCell(i, out var cell);
			cell?.SetSelect(i == num);
		}
		RefreshDormHeroPixelImageModule();
		RefreshBtnState();
		RefreshHeroDormSceneBtn();
		if (flag)
		{
			m_pageAnimation.Stop();
			m_pageAnimation.Play("anim_homecenter_pet_change");
		}
	}

	private void OnClickBuildingUpgradeBtn()
	{
		if (TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)m_homeBuildData.buildId).nextLevel == 0)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("notice_herolevelup_levelmax"));
			return;
		}
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.Set("guid", m_buildingGuid);
		UIManager.Open("pageBuildingUpgrade", luaOptions);
	}

	private void OnClickVisitBtn()
	{
		int systemId = 53;
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(systemId))
		{
			AzurWorld.HomeMgr.DormModule.RequestEnterHomeDorm(m_buildingGuid, m_selectInDormHeroGuid, AzurWorld.HomeDormMgr.IsInDorm);
		}
	}

	private void OnClickExitBtn()
	{
		string heroDisplayName = GetHeroDisplayName(AzurWorld.playerMgr.myPlayerData.heroData.GetHero(m_selectInDormHeroGuid)?.configId ?? (-1));
		GameUtil.ShowCommonTip(new PageCommonTipParams
		{
			txtContent = string.Format(TDWordsTable.GetValue("ui_home_dorm_remove_character"), heroDisplayName),
			confirmCallback = () =>
			{
				m_homeDormStore.ReqHeroInOrOutHomeDormitory(m_buildingGuid, 0uL, m_selectInDormHeroGuid, (uint)m_selectHomeDormIndex, null);
			}
		});
	}

	private void OnClickDirectInBtn()
	{
		if (m_selectInAllHeroListHeroGuid == 0L || m_selectInDormHeroGuid != 0)
		{
			return;
		}
		if (m_homeBuildData.GetHeroIndex(m_selectInAllHeroListHeroGuid) != 0 && m_homeBuildData.GetHeroIndex(m_selectInAllHeroListHeroGuid) != m_selectHomeDormIndex)
		{
			string heroDisplayName = GetHeroDisplayName(AzurWorld.playerMgr.myPlayerData.heroData.GetHero(m_selectInAllHeroListHeroGuid)?.configId ?? (-1));
			GameUtil.ShowCommonTip(new PageCommonTipParams
			{
				txtContent = string.Format(TDWordsTable.GetValue("ui_home_dorm_change_room"), heroDisplayName),
				confirmCallback = () =>
				{
					m_homeDormStore.ReqHeroInOrOutHomeDormitory(m_buildingGuid, m_selectInAllHeroListHeroGuid, 0uL, (uint)m_selectHomeDormIndex, null);
				}
			});
		}
		else
		{
			m_homeDormStore.ReqHeroInOrOutHomeDormitory(m_buildingGuid, m_selectInAllHeroListHeroGuid, 0uL, (uint)m_selectHomeDormIndex, null);
		}
	}

	private void OnClickExchangeInBtn()
	{
		string heroDisplayName = GetHeroDisplayName(AzurWorld.playerMgr.myPlayerData.heroData.GetHero(m_selectInAllHeroListHeroGuid)?.configId ?? (-1));
		GameUtil.ShowCommonTip(new PageCommonTipParams
		{
			txtContent = string.Format(TDWordsTable.GetValue("ui_home_dorm_change_character"), heroDisplayName),
			confirmCallback = () =>
			{
				m_homeDormStore.ReqHeroInOrOutHomeDormitory(m_buildingGuid, m_selectInAllHeroListHeroGuid, m_selectInDormHeroGuid, (uint)m_selectHomeDormIndex, null);
			}
		});
	}

	private void OnClickStyleBtn()
	{
		int configId = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(m_selectInDormHeroGuid).configId;
		PageHomeDormitoryStyleSwitchUIOptions pageHomeDormitoryStyleSwitchUIOptions = ClassManager.Get<PageHomeDormitoryStyleSwitchUIOptions>();
		pageHomeDormitoryStyleSwitchUIOptions.buildGuid = m_buildingGuid;
		pageHomeDormitoryStyleSwitchUIOptions.heroGuid = m_selectInDormHeroGuid;
		pageHomeDormitoryStyleSwitchUIOptions.heroId = configId;
		UIManager.Open("PageHomeDormitoryStyleSwitch", pageHomeDormitoryStyleSwitchUIOptions);
	}

	private static string GetHeroDisplayName(int heroId)
	{
		if (heroId < 0 || !TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().HasKey(heroId))
		{
			return "No Config HeroName";
		}
		return TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroId, showErrorTips: false).name.value;
	}

	private void RefreshData()
	{
		Dictionary<ulong, HeroData> normalHero = AzurWorld.heroMgr.GetNormalHero();
		if (m_allHeroGuidList == null)
		{
			m_allHeroGuidList = new List<ulong>();
		}
		m_allHeroGuidList.Clear();
		foreach (KeyValuePair<ulong, HeroData> item in normalHero)
		{
			ulong key = item.Key;
			if (key != AzurWorld.heroMgr.GetDefaultHeroGuid() && TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetData(item.Value.configId).canEnterDorm)
			{
				m_allHeroGuidList.Add(key);
			}
		}
		m_allHeroGuidList.Sort(HeroListSort);
		LogAllHeroList();
		if (m_selectAllHeroListIndex > -1)
		{
			m_selectInAllHeroListHeroGuid = m_allHeroGuidList.get_Item(m_selectAllHeroListIndex);
		}
		uint buildId = m_homeBuildData.buildId;
		m_buildingLevel = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)buildId).level;
		m_curMaxDormCharactorNum = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)buildId).dormCharacterNum;
		m_homeDormName = m_homeBuildData.GetHomeDormName();
		m_dormitoryPixelImgPath = ((TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)buildId).dormPixelIconBig.Length != 0) ? TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)buildId).dormPixelIconBig[0] : null);
		if (m_homeDormName.IsNullOrEmpty())
		{
			int groupId = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)buildId).groupId;
			m_homeDormName = TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetData(groupId).name.value;
		}
		m_selectInDormHeroGuid = (m_homeBuildData.HomeDormIndex2HeroGuid.ContainsKey((uint)m_selectHomeDormIndex) ? m_homeBuildData.HomeDormIndex2HeroGuid.get_Item((uint)m_selectHomeDormIndex) : 0);
	}

	private void RefreshView()
	{
		m_cellHomeDormitoryHeroGridView.totalCount = m_allHeroGuidList.Count;
		m_cellHomeDormitoryHeroGridView.ReloadData();
		m_homeDormNameText.text = m_homeDormName;
		m_buildingLevelText.text = $"Lv.{m_buildingLevel}   |";
		m_dormitoryPixelImg.LoadSprite(m_dormitoryPixelImgPath, isAtlas: false);
		m_buildingUpgradeBtn.gameObject.TrySetActive(isActive: false);
		RefreshDormHeroPixelImageModule();
		m_cellHomeDormitoryHeroPixelList.totalCount = ((m_curMaxDormCharactorNum <= 3) ? m_curMaxDormCharactorNum : 3);
		m_cellHomeDormitoryHeroPixelList.ReloadData();
		RefreshBtnState();
		RefreshHeroDormSceneBtn();
		m_firstRefresh = false;
	}

	private int HeroListSort(ulong bGuid, ulong aGuid)
	{
		bool flag = m_homeBuildData.GetHomeDormHeroGuidList().Find((ulong x) => x == aGuid) != 0;
		bool value = m_homeBuildData.GetHomeDormHeroGuidList().Find((ulong x) => x == bGuid) != 0;
		int num = flag.CompareTo(value);
		if (num != 0)
		{
			return num;
		}
		bool flag2 = m_homeModuleDorm.CheckHeroIsStrollingInHome(aGuid);
		bool value2 = m_homeModuleDorm.CheckHeroIsStrollingInHome(bGuid);
		num = flag2.CompareTo(value2);
		if (num != 0)
		{
			return num;
		}
		if (flag2)
		{
			return 1;
		}
		return aGuid.CompareTo(bGuid);
	}

	private void OnHeroGridViewAddCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		CellHomeDormitoryHero cellHomeDormitoryHero = m_cellHomeDormitoryHeroTableComponent.Spawn(cell.gameObject, id);
		ulong heroGuid = ((id < m_allHeroGuidList.Count) ? m_allHeroGuidList.get_Item(id) : 0);
		CellHomeDormitoryHeroBaseData cellHomeDormitoryHeroBaseData = RefreshCellHomeDormitoryHeroBaseData(heroGuid, id);
		cellHomeDormitoryHero.RefreshData(cellHomeDormitoryHeroBaseData);
		cellHomeDormitoryHero.RefreshView();
	}

	private CellHomeDormitoryHeroBaseData RefreshCellHomeDormitoryHeroBaseData(ulong heroGuid, int index)
	{
		CellHomeDormitoryHeroBaseData cellHomeDormitoryHeroBaseData = default;
		cellHomeDormitoryHeroBaseData.HeroGuid = heroGuid;
		cellHomeDormitoryHeroBaseData.Index = index;
		int num = cellHomeDormitoryHeroBaseData.Index + 1;
		cellHomeDormitoryHeroBaseData.IsHasNextLine = num % 3 == 1;
		cellHomeDormitoryHeroBaseData.IsSelect = cellHomeDormitoryHeroBaseData.Index == m_selectAllHeroListIndex;
		if (cellHomeDormitoryHeroBaseData.HeroGuid == 0L)
		{
			return cellHomeDormitoryHeroBaseData;
		}
		HeroData hero = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(heroGuid);
		int num2 = hero?.configId ?? (-1);
		if (num2 < 0)
		{
			cellHomeDormitoryHeroBaseData.HeroName = "";
			cellHomeDormitoryHeroBaseData.HeroMImgPath = "";
		}
		else
		{
			TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(num2, showErrorTips: false);
			if (data.rowOffset == 0)
			{
				cellHomeDormitoryHeroBaseData.HeroName = "";
				cellHomeDormitoryHeroBaseData.HeroMImgPath = "";
			}
			else
			{
				cellHomeDormitoryHeroBaseData.HeroName = data.name.value;
				int usingClothingId = AzurWorld.heroMgr.GetUsingClothingId(heroGuid, num2);
				cellHomeDormitoryHeroBaseData.HeroMImgPath = GameUtil.GetAvatarTexturePath(usingClothingId, 1);
			}
		}
		cellHomeDormitoryHeroBaseData.IsInCurHomeDorm = m_homeBuildData.GetHomeDormHeroGuidList().Find((ulong x) => x == cellHomeDormitoryHeroBaseData.HeroGuid) != 0;
		cellHomeDormitoryHeroBaseData.IsInHomeDorm = m_homeStore.OnCheckPlayerIsInDorm(cellHomeDormitoryHeroBaseData.HeroGuid);
		cellHomeDormitoryHeroBaseData.IsHeroEntityInHome = m_homeModuleDorm.CheckHeroIsStrollingInHome(cellHomeDormitoryHeroBaseData.HeroGuid);
		cellHomeDormitoryHeroBaseData.HeroFavorabilityLevel = hero?.favorabilityLevel ?? 0;
		return cellHomeDormitoryHeroBaseData;
	}

	private void OnHeroPixelListAddCell(GameObject go, int index, bool isAnim)
	{
		CellHomeDormitoryHeroPixel cellHomeDormitoryHeroPixel = m_cellHomeDormitoryHeroPixelTableComponent.Spawn(go, index);
		int num = index + 1;
		ulong heroGuid = (m_homeBuildData.HomeDormIndex2HeroGuid.ContainsKey((uint)num) ? m_homeBuildData.HomeDormIndex2HeroGuid.get_Item((uint)num) : 0);
		CellHomeDormitoryHeroPixelBaseData cellHomeDormitoryHeroPixelBaseData = GetCellHomeDormitoryHeroPixelBaseData(heroGuid, num);
		cellHomeDormitoryHeroPixel.RefreshData(cellHomeDormitoryHeroPixelBaseData);
		cellHomeDormitoryHeroPixel.RefreshView();
	}

	private CellHomeDormitoryHeroPixelBaseData GetCellHomeDormitoryHeroPixelBaseData(ulong heroGuid, int homeDormIndex)
	{
		CellHomeDormitoryHeroPixelBaseData result = default;
		result.HeroGuid = heroGuid;
		result.HomeDormIndex = homeDormIndex;
		result.IsSelect = result.HomeDormIndex == m_selectHomeDormIndex;
		result.IsOnly = m_curMaxDormCharactorNum <= 1;
		if (result.HeroGuid == 0L)
		{
			return result;
		}
		int key = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(heroGuid)?.configId ?? 0;
		result.HeroPixelImgPath = TDBaseTable<TDHeroTable, TDHero, int>.GetData(key).heroPixelIdle[0] ?? null;
		return result;
	}

	private void OnEditHomeDormNameBtnClick()
	{
		if (StoreManager.GetStore<SystemUnlockStore>().GetSystemIsBanWithReason(1508, out var reason))
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(reason);
			return;
		}
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.Set("txtTitle", TDWordsTable.GetValue("ui_home_dorm_changename"));
		luaOptions.Set("placeHolder", TDWordsTable.GetValue("ui_modulePetBoxName_03"));
		luaOptions.Set("limit", 7);
		luaOptions.Set("textBoxType", 1);
		luaOptions.Set<string, Action<string>>("confirmCallback", OnEditHomeDormNameConfirmCallback);
		GameUtil.ShowNormalTextBox(luaOptions);
	}

	private void OnEditHomeDormNameConfirmCallback(string inputHomeDormName)
	{
		if (inputHomeDormName.Trim().Length == 0)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("ui_home_dorm_changename"));
			return;
		}
		if (inputHomeDormName.Replace(" ", "") != inputHomeDormName)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_pageFormationMain_02"));
			return;
		}
		CSHomeDormName cSHomeDormName = ProtoFactory.Get<CSHomeDormName>();
		cSHomeDormName.name = inputHomeDormName;
		cSHomeDormName.buildGuid = m_buildingGuid;
		NetManager.SendMessage(CSProtoIDType.CSProtoHomeDormChangeName, cSHomeDormName, ReqHomeDormChangeNameCallback);
	}

	private void ReqHomeDormChangeNameCallback(int errorCode, object rspData)
	{
		if (errorCode == 10008)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_idcard_4"));
		}
	}

	private void RefreshDormHeroPixelImageModule()
	{
		if (m_selectInDormHeroGuid == 0L)
		{
			m_dormitoryHeroPixelEndImgPath = "";
			m_heroPixelImgModule.Stop();
			m_heroPixelImgModule.gameObject.SetActive(value: false);
			m_imgRoleDailyTopicTip.gameObject.SetActive(value: false);
			return;
		}
		int num = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(m_selectInDormHeroGuid)?.configId ?? 0;
		string text = TDBaseTable<TDHeroTable, TDHero, int>.GetData(num).heroPixelIdle[0];
		if (!(m_dormitoryHeroPixelEndImgPath == text) || string.IsNullOrEmpty(m_dormitoryHeroPixelEndImgPath))
		{
			m_dormitoryHeroPixelEndImgPath = text;
			if (string.IsNullOrEmpty(m_dormitoryHeroPixelEndImgPath))
			{
				MJLog.LogError("heroId:{0} --> hero_table --> heroPixelIdle字段 为空", num);
				m_heroPixelImgModule.Stop();
				m_heroPixelImgModule.gameObject.SetActive(value: false);
			}
			else
			{
				m_heroPixelImgModule.gameObject.SetActive(value: true);
				m_heroPixelImgModule.Stop();
				m_heroPixelImgModule.SetEndImg(m_dormitoryHeroPixelEndImgPath);
				m_heroPixelImgModule.Play();
			}
			bool active = StoreManager.GetStore<HomeDormStore>().HomeRoleDailyTopicData.IsHaveDailyTopicOfRole(num);
			m_imgRoleDailyTopicTip.gameObject.SetActive(active);
		}
	}

	private void RefreshBtnState()
	{
		m_exitBtn.gameObject.SetActive(value: false);
		m_visitBtn.gameObject.SetActive(value: false);
		m_exchangeInBtn.gameObject.SetActive(value: false);
		m_directInBtn.gameObject.SetActive(value: false);
		m_checkInTipRectTrans.gameObject.SetActive(value: false);
		if (m_selectInAllHeroListHeroGuid != 0L)
		{
			if (m_selectInDormHeroGuid == 0L)
			{
				m_directInBtn.gameObject.SetActive(value: true);
			}
			else if (m_selectInDormHeroGuid != 0L && m_selectInDormHeroGuid != m_selectInAllHeroListHeroGuid)
			{
				m_exchangeInBtn.gameObject.SetActive(value: true);
			}
			else if (m_selectInDormHeroGuid != 0L && m_selectInDormHeroGuid == m_selectInAllHeroListHeroGuid)
			{
				m_visitBtn.gameObject.SetActive(value: true);
				m_exitBtn.gameObject.SetActive(value: true);
			}
		}
		else if (m_selectInDormHeroGuid != 0L)
		{
			m_visitBtn.gameObject.SetActive(value: true);
			m_exitBtn.gameObject.SetActive(value: true);
		}
		else
		{
			m_checkInTipRectTrans.gameObject.SetActive(value: true);
		}
	}

	private void RefreshHeroDormSceneBtn()
	{
		if (m_selectInDormHeroGuid == 0L)
		{
			m_styleBtn.gameObject.TrySetActive(isActive: false);
			return;
		}
		HomeDormHeroBackGroundData homeDormHeroBackGroundData = StoreManager.GetStore<HomeDormStore>().homeDormHeroBackGroundData;
		m_styleBtn.gameObject.TrySetActive(homeDormHeroBackGroundData.GetIsHeroHasExclusiveDormScene(m_selectInDormHeroGuid));
		TDHomeDormScene data = TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetData(AzurWorld.heroMgr.GetHero(m_selectInDormHeroGuid).configId);
		if (m_styleBtn.gameObject.activeSelf)
		{
			uint heroDormSceneItemId = homeDormHeroBackGroundData.GetHeroDormSceneItemId(m_selectInDormHeroGuid);
			string dormSceneNameByItemId = data.GetDormSceneNameByItemId(heroDormSceneItemId);
			m_styleBtnText.text = dormSceneNameByItemId;
		}
	}

	private void LogAllHeroList()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[建筑宿舍界面] 左侧所有英雄信息:\n");
		for (int i = 0; i < m_allHeroGuidList.Count; i++)
		{
			ulong num = m_allHeroGuidList.get_Item(i);
			int configId = AzurWorld.heroMgr.GetHero(num).configId;
			stringBuilder.Append($"index:{i} ===> 英雄guid:{num}, 英雄configId:{configId}\n");
		}
		MJLog.LogImportant(stringBuilder.ToString(), ELogModule.Home);
	}
}
