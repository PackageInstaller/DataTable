using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using MarchingBytes;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaBuildTeamUIController : UIControllerBase
{
	public enum TeamTab
	{
		None,
		MyTeam,
		SpareTeam,
		MyTeamPlus,
		ReinforceTeam,
		ReinforceTeamPlus
	}

	public enum HeroTab
	{
		None,
		MyHero,
		Mercenary
	}

	public enum HeroSortType
	{
		Power,
		Rarity,
		Level
	}

	public enum TeamType
	{
		Normal,
		NewPlus,
		OldWorld
	}

	public class PoolHeroUIData
	{
		public StaticActor sActor;

		public CharacterShowInfo showInfo;

		public TeamTab team;

		public bool IsSameCharacterId(StaticActor _1)
		{
			if (_1 == null || sActor == null)
			{
				return true;
			}
			return sActor._0024QeC() == _1._0024QeC();
		}
	}

	public class TeamHeroUIData
	{
		public StaticActor sActor;

		public HeroTab source;

		public IEnumerable<int> AllJoinThisGodDemonCharIds => sActor._0024geC();

		public int BeJoinedWhichGodDemonCharId(EquipSeparatorType _1)
		{
			return GameStaticVar.gamePlayer._0024PMD(_1, sActor._0024QeC());
		}
	}

	public Action<int, bool> EventOnCheckHeroDetails;

	public Action<TeamType> EventOnTeamTypeChange;

	private TeamTab m_currTeamTab;

	private HeroTab m_currHeroTab;

	private HeroSortType m_currSortType;

	private TeamType m_currTeamType;

	private List<PoolHeroUIData> m_myHeroFilterList = new List<PoolHeroUIData>();

	private List<PoolHeroUIData> m_mercenaryFilterList = new List<PoolHeroUIData>();

	private List<PoolHeroUIData> m_myHeroList = new List<PoolHeroUIData>();

	private List<PoolHeroUIData> m_mercenaryList = new List<PoolHeroUIData>();

	private List<PoolHeroUIData> m_reinforceHeroList = new List<PoolHeroUIData>();

	private List<PoolHeroUIData> m_reinforceHeroFilterList = new List<PoolHeroUIData>();

	public List<TeamHeroUIData> m_myTeamList = new List<TeamHeroUIData>();

	public List<TeamHeroUIData> m_spareTeamList = new List<TeamHeroUIData>();

	private List<TeamHeroUIData> m_reinforceTeamList = new List<TeamHeroUIData>();

	private List<PeakArenaBuildTeamItemUIController> m_teamItemList = new List<PeakArenaBuildTeamItemUIController>();

	private List<PeakArenaBuildTeamHeroUIController> m_heroItemList = new List<PeakArenaBuildTeamHeroUIController>();

	private Dictionary<int, bool> m_lastMyTeamDic = new Dictionary<int, bool>();

	private Dictionary<int, bool> m_lastSpareTeamDic = new Dictionary<int, bool>();

	private List<int>[] m_tempChooseTeamHeroes4NormalTeam = new List<int>[4]
	{
		new List<int>(),
		new List<int>(),
		new List<int>(),
		new List<int>()
	};

	private List<int>[] m_tempChooseTeamHeroes4PlusTeam = new List<int>[4]
	{
		new List<int>(),
		new List<int>(),
		new List<int>(),
		new List<int>()
	};

	public UTuple<bool, bool> TeamIsModify = new UTuple<bool, bool>(false, false);

	private Dictionary<int, CharFiltrateInfo> m_heroFiltrateDic;

	private List<Type> m_filtrateTypeList;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./Root/TopTitle/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Root/TopTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./Root/Left/LeftBG/TeamMemberGroup/NumberText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_teamNumTxt;

	[AutoBind("./Root/Left/TopToggle/MyTeamButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_myTeamTab;

	[AutoBind("./Root/Left/TopToggle/MyTeamButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_myTeamTabStateCtrl;

	[AutoBind("./Root/Left/TopToggle/PrepareTeamButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_spareTeamTab;

	[AutoBind("./Root/Left/TopToggle/PrepareTeamButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_spareTeamTabStateCtrl;

	[AutoBind("./Root/Left/TopToggle/ReinforceTeamButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_reinforceTeamTab;

	[AutoBind("./Root/Left/TopToggle/ReinforceTeamButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_reinforceTeamTabStateCtrl;

	[AutoBind("./Root/Left/HeroScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_teamScrollView;

	[AutoBind("./Root/Left/HeroScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObjectPool m_teamItemPool;

	[AutoBind("./Root/Left/Text", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_teamTipsObj;

	[AutoBind("./Root/Left/GuideHandRoot/IndicatorToRightUp", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buildTeamGuideHandObj;

	[AutoBind("./Root/Left/HeroScrollView/PatternImageGroup/Text", AutoBindAttribute.InitState.Inactive, false)]
	private Text m_teamTabTitleTxt;

	[AutoBind("./Root/Right/TopGroup/FilterButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_filterBtnState;

	[AutoBind("./Root/Right/TopGroup/FilterButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_filterBtn;

	[AutoBind("./Root/Right/ReplaceBuildButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_replaceBuildButton;

	[AutoBind("./Root/Right/SaveFormationButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_saveBtn;

	[AutoBind("./Root/Right/SaveFormationButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_saveBtnStateCtrl;

	[AutoBind("./Root/Right/HeroToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_heroTab;

	[AutoBind("./Root/Right/HeroToggle/ActivteHeroButton/InfoGroup/IconBGImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_heroTabFrontNumTxt;

	[AutoBind("./Root/Right/RightBG/InactivateHeroButton/InfoGroup/IconBGImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_heroTabBackNumTxt;

	[AutoBind("./Root/Right/HeroToggle", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_heroTabStateCtrl;

	[AutoBind("./Root/Right/MercenaryToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_mercenaryTab;

	[AutoBind("./Root/Right/MercenaryToggle", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mercenaryTabStateCtrl;

	[AutoBind("./Root/Right/MercenaryToggle/ActivteMercenaryButton/InfoGroup/IconBGImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_mercenaryTabFrontNumTxt;

	[AutoBind("./Root/Right/RightBG/InactivateMercenaryButton/InfoGroup/IconBGImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_mercenaryTabBackNumTxt;

	[AutoBind("./Root/Right/RightBG/InactivateMercenaryButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mercenaryTabBack;

	[AutoBind("./Root/Right/HeroScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopScrollRect m_heroScrollView;

	[AutoBind("./Root/Right/HeroScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_heroItemPool;

	[AutoBind("./Root/Right/None", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_emptyTxtGo;

	[AutoBind("./Root/NewButtonGroup/NormalButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_normalModeBtn;

	[AutoBind("./Root/NewButtonGroup/NormalButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_normalModeBtnState;

	[AutoBind("./Root/NewButtonGroup/NewButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_newPlusModeBtn;

	[AutoBind("./Root/NewButtonGroup/NewButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_newPlusModeBtnState;

	[AutoBind("./Root/NewButtonGroup/OldWorldButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_oldWorldModeBtn;

	[AutoBind("./Root/NewButtonGroup/OldWorldButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_oldWorldModeBtnState;

	public GameObject m_heroPrefabObj;

	private ProjectUPlayerContext playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public TeamTab currTeamTab => m_currTeamTab;

	public HeroTab currHeroTab => m_currHeroTab;

	public HeroSortType currSortType => m_currSortType;

	public TeamType currTeamType => m_currTeamType;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_filterBtn", OnFilterBtnClick);
		SetButtonClickListener("m_saveBtn", OnSaveBtnClick);
		SetButtonClickListener("m_myTeamTab", OnMyTeamTabClick);
		SetButtonClickListener("m_spareTeamTab", OnSpareTeamTabClick);
		SetButtonClickListener("m_heroTab", OnHeroTabClick);
		SetButtonClickListener("m_mercenaryTab", OnMercenaryTabClick);
		SetButtonClickListener("m_normalModeBtn", OnNormalModeBtnClick);
		SetButtonClickListener("m_newPlusModeBtn", OnNewPlusModeBtnClick);
		SetButtonClickListener("m_oldWorldModeBtn", OnOldWorldModeBtnClick);
		SetButtonClickListener("m_reinforceTeamTab", OnReinforceBtnClick);
		m_teamItemPool.Init(OnTeamItemCreate);
		GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>(ConstDefine.m_characterItemResPath);
		m_heroPrefabObj = GameObjectInstanteUtil.Instantiate(gameObject, m_heroScrollView.viewport);
		m_heroPrefabObj.SetActiveSafely(_1: false);
		PoolInfo poolInfoByName = m_heroItemPool.GetPoolInfoByName(m_heroScrollView.prefabPoolName);
		poolInfoByName.prefab.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<PeakArenaBuildTeamHeroUIController>(poolInfoByName.prefab);
		m_heroItemPool.EventOnPoolObjectCreated += OnHeroItemCreated;
		m_heroItemPool.CreatePools();
		m_heroFiltrateDic = new Dictionary<int, CharFiltrateInfo>
		{
			[0] = new CharFiltrateInfo(),
			[1] = new CharFiltrateInfo(),
			[2] = new CharFiltrateInfo()
		};
	}

	protected void OnHeroItemCreated(string _1, GameObject _1)
	{
		PeakArenaBuildTeamHeroUIController component = _1.gameObject.GetComponent<PeakArenaBuildTeamHeroUIController>();
		component.Init(m_heroPrefabObj);
		component.EventOnHeroClick = OnHeroItemClick;
		component.EventOnHeroCheckClick = OnHeroCheckClick;
		component.EventOnUIItemNeedFill = OnHeroItemFill;
		component.FuncOnCheckCanThisHeroJoinCurrentTeam = OnCheckCanThisHeroJoinCurrentTeam;
		m_heroItemList.Add(component);
	}

	protected void OnHeroItemFill(UIControllerBase _1)
	{
		PeakArenaBuildTeamHeroUIController peakArenaBuildTeamHeroUIController = _1 as PeakArenaBuildTeamHeroUIController;
		if (peakArenaBuildTeamHeroUIController == null)
		{
			return;
		}
		if (m_currHeroTab == HeroTab.MyHero)
		{
			if (IsReinforceTab(m_currTeamTab))
			{
				if (peakArenaBuildTeamHeroUIController.ItemIndex < m_reinforceHeroFilterList.Count)
				{
					peakArenaBuildTeamHeroUIController.UpdateView(m_reinforceHeroFilterList.get_Item(peakArenaBuildTeamHeroUIController.ItemIndex), m_currHeroTab, m_currTeamTab);
				}
			}
			else if (peakArenaBuildTeamHeroUIController.ItemIndex < m_myHeroFilterList.Count)
			{
				peakArenaBuildTeamHeroUIController.UpdateView(m_myHeroFilterList.get_Item(peakArenaBuildTeamHeroUIController.ItemIndex), m_currHeroTab, m_currTeamTab);
			}
		}
		else if (m_currHeroTab == HeroTab.Mercenary && peakArenaBuildTeamHeroUIController.ItemIndex < m_mercenaryFilterList.Count)
		{
			peakArenaBuildTeamHeroUIController.UpdateView(m_mercenaryFilterList.get_Item(peakArenaBuildTeamHeroUIController.ItemIndex), m_currHeroTab, m_currTeamTab);
		}
	}

	public override void Clear()
	{
		base.Clear();
		Dispose();
	}

	public void Dispose()
	{
		m_myHeroList.Clear();
		m_mercenaryList.Clear();
		m_myTeamList.Clear();
		m_spareTeamList.Clear();
		m_myHeroFilterList.Clear();
		m_mercenaryFilterList.Clear();
		m_reinforceHeroList.Clear();
		m_reinforceHeroFilterList.Clear();
		m_tempChooseTeamHeroes4NormalTeam.ForEach((List<int> list) =>
		{
			list.Clear();
		});
		m_tempChooseTeamHeroes4PlusTeam.ForEach((List<int> list) =>
		{
			list.Clear();
		});
	}

	public UIProcess GetUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(UIIntentCustom _1, UTuple<bool, bool> _1, bool _1 = false, bool _1 = false)
	{
		TeamIsModify = _1;
		if (_1)
		{
			foreach (KeyValuePair<int, CharFiltrateInfo> item in m_heroFiltrateDic)
			{
				item.Value.ClearValue();
			}
		}
		if (!_1)
		{
			ParseIntent(_1);
		}
		if (m_currTeamType == TeamType.Normal)
		{
			UpdateData();
		}
		else if (m_currTeamType == TeamType.NewPlus)
		{
			UpdatePlusData();
		}
		else if (m_currTeamType == TeamType.OldWorld)
		{
			UpdateOldWorldData();
		}
		RefreshSaveBtn();
		RefreshTeamTab();
		RefreshTeamListView();
		RefreshHeroTab();
		RefreshHeroListView();
		CheckShowGuideSpareTeam();
		TryShowGodDemonLinkAffect();
		if (_1 && ((m_currTeamType == TeamType.Normal && m_myTeamList.Count > 0 && m_myTeamList.Count < PeakArenaDefine.TeamHeroNum) || (m_currTeamType == TeamType.NewPlus && m_myTeamList.Count > 0 && m_myTeamList.Count < PeakArenaDefine.TeamPlusHeroNum) || (m_currTeamType == TeamType.OldWorld && m_myTeamList.Count > 0 && m_myTeamList.Count < PeakArenaDefine.TeamOldWorldHeroNum)))
		{
			MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_MercenaryHasUpdate));
		}
	}

	public void RefreshSort()
	{
		SortHeroPool();
		RefreshTeamListView(_1: false);
		RefreshHeroListView(_1: false);
	}

	public void RefreshOnMercenaryUpdate()
	{
		UpdateData();
		RefreshSaveBtn();
		RefreshTeamTab();
		RefreshTeamListView();
		RefreshHeroTab();
		RefreshHeroListView();
	}

	public void RefreshConflictState(HashSet<int> _1)
	{
		foreach (PeakArenaBuildTeamHeroUIController heroItem in m_heroItemList)
		{
			if (_1.Contains(heroItem.CharId) && heroItem.m_actorCtrl != null && heroItem.m_actorCtrl.gameObject.activeSelf)
			{
				heroItem.m_actorCtrl.ShowConflictState();
			}
		}
	}

	public void SaveTempChooseTeamHeroes()
	{
		if (m_currTeamType == TeamType.Normal)
		{
			GetChooseTeamHeroData(out m_tempChooseTeamHeroes4NormalTeam[0], out m_tempChooseTeamHeroes4NormalTeam[1], out m_tempChooseTeamHeroes4NormalTeam[2], out m_tempChooseTeamHeroes4NormalTeam[3]);
		}
		else if (m_currTeamType == TeamType.NewPlus || m_currTeamType == TeamType.OldWorld)
		{
			GetChooseTeamHeroData(out m_tempChooseTeamHeroes4PlusTeam[0], out m_tempChooseTeamHeroes4PlusTeam[1], out m_tempChooseTeamHeroes4PlusTeam[2], out m_tempChooseTeamHeroes4PlusTeam[3]);
		}
	}

	public bool IsReinforceTab(TeamTab _1)
	{
		if (_1 != TeamTab.ReinforceTeam)
		{
			return _1 == TeamTab.ReinforceTeamPlus;
		}
		return true;
	}

	private void OnTeamItemCreate(GameObjectPool.PoolObjHolder _1)
	{
		PeakArenaBuildTeamItemUIController peakArenaBuildTeamItemUIController = GameObjectUtility.AddControllerToGameObject<PeakArenaBuildTeamItemUIController>(_1.obj);
		peakArenaBuildTeamItemUIController.EventOnClick = OnTeamItemClick;
		peakArenaBuildTeamItemUIController.EventOnDelete = OnTeamItemDelete;
		_1.AddComponent(peakArenaBuildTeamItemUIController);
	}

	private void OnHeroItemCreate(GameObjectPool.PoolObjHolder _1)
	{
		PeakArenaBuildTeamHeroUIController peakArenaBuildTeamHeroUIController = GameObjectUtility.AddControllerToGameObject<PeakArenaBuildTeamHeroUIController>(_1.obj);
		peakArenaBuildTeamHeroUIController.EventOnHeroClick = OnHeroItemClick;
		peakArenaBuildTeamHeroUIController.EventOnHeroCheckClick = OnHeroCheckClick;
		peakArenaBuildTeamHeroUIController.FuncOnCheckCanThisHeroJoinCurrentTeam = OnCheckCanThisHeroJoinCurrentTeam;
		_1.AddComponent(peakArenaBuildTeamHeroUIController);
	}

	private void OnTeamItemClick(PeakArenaBuildTeamItemUIController _1)
	{
		if (!(_1 == null) && _1.CharId != 0 && EventOnCheckHeroDetails != null)
		{
			EventOnCheckHeroDetails(_1.CharId, _1.Data.source == HeroTab.Mercenary);
		}
	}

	private void OnTeamItemDelete(int _1)
	{
		HeroLeaveTeam(_1);
	}

	private bool OnCheckCanThisHeroJoinCurrentTeam(int _1)
	{
		if ((m_currTeamTab != TeamTab.SpareTeam || m_currHeroTab != HeroTab.Mercenary) && !IsThisHeroForbidden(m_currHeroTab, _1) && !CheckTeamHasThisHero(TeamTab.MyTeam, _1))
		{
			return !CheckTeamHasThisHero(TeamTab.SpareTeam, _1);
		}
		return false;
	}

	private void HeroLeaveTeam(int _1)
	{
		if (HeroLeaveTeam(_1, m_currTeamTab))
		{
			RefreshSaveBtn();
			RefreshTeamListView(_1: false);
			RefreshHeroListView(false, true);
			UpdateTeamModifyState();
		}
	}

	private void OnHeroItemClick(PeakArenaBuildTeamHeroUIController _1)
	{
		if (_1.Data == null)
		{
			return;
		}
		if (_1.Data.team == m_currTeamTab)
		{
			HeroLeaveTeam(_1.CharId);
		}
		else if (_1.Data.team == TeamTab.None)
		{
			if (IsTeamFull(m_currTeamTab))
			{
				TipWindowUITask.ShowTipWindow(IsReinforceTab(m_currTeamTab) ? StringTableId.StringTableId_ReinforceTips8 : StringTableId.StringTableId_TeamIsFull);
				return;
			}
			if (IsReinforceTab(m_currTeamTab))
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.CharId);
				foreach (TeamHeroUIData reinforceTeam in m_reinforceTeamList)
				{
					if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(reinforceTeam.sActor._0024QeC()).Career == configDataCharacterInfo.Career)
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ReinforceTips9);
						return;
					}
				}
				if (m_currTeamType == TeamType.Normal)
				{
					if (CheckTeamHasThisHero(TeamTab.MyTeam, _1.CharId))
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ReinforceTips10);
						return;
					}
					if (CheckTeamHasThisHero(TeamTab.SpareTeam, _1.CharId))
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ReinforceTips11);
						return;
					}
				}
				if (m_currTeamType == TeamType.NewPlus && CheckTeamHasThisHero(TeamTab.MyTeamPlus, _1.CharId))
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ReinforceTips10);
					return;
				}
			}
			if ((m_currTeamTab == TeamTab.MyTeam || m_currTeamTab == TeamTab.MyTeamPlus) && CheckTeamHasThisHero(TeamTab.ReinforceTeam, _1.CharId))
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ReinforceTips12);
				return;
			}
			if (m_currTeamTab == TeamTab.SpareTeam)
			{
				if (m_currHeroTab == HeroTab.Mercenary)
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_StringTable_SpareTeamCanntHaveMercenary);
					return;
				}
				if (CheckTeamHasThisHero(TeamTab.ReinforceTeam, _1.CharId))
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ReinforceTips12);
					return;
				}
			}
			if (IsThisHeroForbidden(m_currHeroTab, _1.CharId))
			{
				TipWindowUITask.ShowTipWindow("");
			}
			else if (m_currHeroTab == HeroTab.Mercenary && IsTeamMercenaryReachMaxNum())
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_MercenaryMaxNum), PeakArenaDefine.MercenaryMaxNum));
			}
			else if (CheckTeamHasThisHero(m_currTeamTab, _1.CharId))
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_AlreadyHasSameHero);
			}
			else if ((m_currTeamTab == TeamTab.MyTeam && CheckTeamHasThisHero(TeamTab.SpareTeam, _1.CharId)) || (m_currTeamTab == TeamTab.SpareTeam && CheckTeamHasThisHero(TeamTab.MyTeam, _1.CharId)))
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_StringTable_MyTeamAndSpareTeamCanntHasSameHero);
			}
			else if (HeroJoinTeam(_1.CharId, m_currHeroTab, m_currTeamTab))
			{
				RefreshSaveBtn();
				RefreshTeamListView(_1: false);
				RefreshHeroListView(false, true);
				if (_1.HeroTabSource == HeroTab.MyHero && !IsReinforceTab(m_currTeamTab))
				{
					TryShowGodDemonTip(_1.CharId);
				}
				UpdateTeamModifyState();
			}
		}
		else if (_1.Data.team == TeamTab.MyTeam || _1.Data.team == TeamTab.MyTeamPlus)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_AlreadyInMyTeam);
		}
		else if (_1.Data.team == TeamTab.SpareTeam)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_AlreadyInSpareTeam);
		}
		else if (IsReinforceTab(_1.Data.team))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ReinforceTips12);
		}
	}

	private void UpdateTeamModifyState()
	{
		if (currTeamType == TeamType.Normal)
		{
			TeamIsModify = new UTuple<bool, bool>(_1: true, TeamIsModify.Item2);
		}
		else if (currTeamType == TeamType.NewPlus)
		{
			TeamIsModify = new UTuple<bool, bool>(TeamIsModify.Item1, _1: true);
		}
		else if (currTeamType == TeamType.OldWorld)
		{
			TeamIsModify = new UTuple<bool, bool>(TeamIsModify.Item1, _1: true);
		}
	}

	private void TryShowGodDemonTip(int _1)
	{
		EquipSeparatorType currentEquipSeparatorType = GetCurrentEquipSeparatorType();
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024QMD(currentEquipSeparatorType, _1);
		if (staticActor == null)
		{
			return;
		}
		if (staticActor._0024zDC())
		{
			HashSet<int> joinedCharIds = new HashSet<int>(staticActor._0024geC());
			if (joinedCharIds.Count > 0)
			{
				string[] array = (from teamHeroUIData in m_myTeamList.Concat(m_spareTeamList)
					where joinedCharIds.Contains(teamHeroUIData.sActor._0024QeC())
					select teamHeroUIData.sActor._0024mGd().Name).ToArray();
				if (array.Length != 0)
				{
					TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_PeakArenaBuildTeamShenMoTip2.GetString(), string.Join(" ", array), staticActor._0024mGd().Name), TipWindowUITask.TipType.Loop);
				}
			}
		}
		else
		{
			int prevLinkToChar = GameStaticVar.gamePlayer._0024PMD(currentEquipSeparatorType, _1);
			if (prevLinkToChar > 0 && m_myTeamList.Concat(m_spareTeamList).ToList().FindIndex((TeamHeroUIData teamHeroUIData) => teamHeroUIData.sActor._0024QeC() == prevLinkToChar) >= 0)
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(prevLinkToChar);
				TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_PeakArenaBuildTeamShenMoTip1.GetString(), staticActor._0024mGd().Name, configDataCharacterInfo.Name), TipWindowUITask.TipType.Loop);
			}
		}
	}

	private void OnHeroCheckClick(PeakArenaBuildTeamHeroUIController _1)
	{
		if (EventOnCheckHeroDetails != null)
		{
			EventOnCheckHeroDetails(_1.CharId, m_currHeroTab == HeroTab.Mercenary);
		}
	}

	private void OnSaveBtnClick(UIControllerBase _1)
	{
		if (!CanSave(_1: true))
		{
			return;
		}
		Dictionary<int, UTuple<List<int>, List<int>>> godDemonLinkChars = GetGodDemonLinkChars();
		if (godDemonLinkChars.Count > 0)
		{
			PeakArenaBuildTeamConfirmGodDemonTipUITask.StartUITask(godDemonLinkChars).ActionOnConfirm = (bool flag) =>
			{
				if (!flag)
				{
					IEnumerable<int> first = godDemonLinkChars.Values.SelectMany((UTuple<List<int>, List<int>> uTuple) => uTuple.Item1);
					IEnumerable<int> second = godDemonLinkChars.Values.SelectMany((UTuple<List<int>, List<int>> uTuple) => uTuple.Item2);
					HashSet<int> hashSet = new HashSet<int>(first.Concat(second));
					RefreshConflictState(hashSet);
				}
				else
				{
					SendBuildTeamReq();
				}
			};
		}
		else
		{
			SendBuildTeamReq();
		}
	}

	private void SendBuildTeamReq()
	{
		GetChooseTeamHeroData(out var , out var _2, out var _3, out var _4);
		_4.Clear();
		foreach (TeamHeroUIData reinforceTeam in m_reinforceTeamList)
		{
			_4.Add(reinforceTeam.sActor._0024ICC().First());
		}
		BattleType battleType;
		if (m_currTeamType != TeamType.Normal)
		{
			battleType = ((m_currTeamType != TeamType.NewPlus) ? BattleType.BattleType_PeakArenaOldWorld : BattleType.BattleType_PeakArenaPlus);
		}
		else
		{
			battleType = BattleType.BattleType_PeakArena;
		}
		new PeakArenaBuildTeamReqNetTask(, _2, _3, _4, battleType).Send((PeakArenaBuildTeamReqNetTask peakArenaBuildTeamReqNetTask) =>
		{
			if (peakArenaBuildTeamReqNetTask.Result == 0)
			{
				m_lastMyTeamDic.Clear();
				m_lastSpareTeamDic.Clear();
				for (int i = 0; i < m_myTeamList.Count; i++)
				{
					int key = m_myTeamList.get_Item(i).sActor._0024QeC();
					bool value = m_myTeamList.get_Item(i).source == HeroTab.Mercenary;
					m_lastMyTeamDic.set_Item(key, value);
				}
				for (int j = 0; j < m_spareTeamList.Count; j++)
				{
					int key2 = m_spareTeamList.get_Item(j).sActor._0024QeC();
					bool value2 = m_spareTeamList.get_Item(j).source == HeroTab.Mercenary;
					m_lastSpareTeamDic.set_Item(key2, value2);
				}
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SaveSuccess);
				RefreshSaveBtn();
			}
		});
	}

	private void GetChooseTeamHeroData(out List<int> _1, out List<int> _1, out List<int> _1, out List<int> _1)
	{
		_1 = new List<int>();
		_1 = new List<int>();
		_1 = new List<int>();
		_1 = new List<int>();
		for (int i = 0; i < m_myTeamList.Count; i++)
		{
			int item = m_myTeamList.get_Item(i).sActor._0024QeC();
			if (m_myTeamList.get_Item(i).source == HeroTab.Mercenary)
			{
				_1.Add(item);
			}
			else
			{
				_1.Add(item);
			}
		}
		for (int j = 0; j < m_spareTeamList.Count; j++)
		{
			int item2 = m_spareTeamList.get_Item(j).sActor._0024QeC();
			if (m_spareTeamList.get_Item(j).source != HeroTab.Mercenary)
			{
				_1.Add(item2);
			}
		}
		for (int k = 0; k < m_reinforceTeamList.Count; k++)
		{
			int item3 = m_reinforceTeamList.get_Item(k).sActor._0024QeC();
			_1.Add(item3);
		}
	}

	private Dictionary<int, UTuple<List<int>, List<int>>> GetGodDemonLinkChars()
	{
		Dictionary<int, UTuple<List<int>, List<int>>> dictionary = new Dictionary<int, UTuple<List<int>, List<int>>>();
		EquipSeparatorType currentEquipSeparatorType = GetCurrentEquipSeparatorType();
		Dictionary<int, List<int>> dictionary2 = new Dictionary<int, List<int>>();
		foreach (TeamHeroUIData item in m_myTeamList.Concat(m_spareTeamList))
		{
			if (item.BeJoinedWhichGodDemonCharId(currentEquipSeparatorType) > 0 && item.source == HeroTab.MyHero)
			{
				if (!dictionary2.ContainsKey(item.BeJoinedWhichGodDemonCharId(currentEquipSeparatorType)))
				{
					dictionary2.set_Item(item.BeJoinedWhichGodDemonCharId(currentEquipSeparatorType), new List<int>());
				}
				dictionary2.get_Item(item.BeJoinedWhichGodDemonCharId(currentEquipSeparatorType)).Add(item.sActor._0024QeC());
			}
		}
		HashSet<int> hashSet = new HashSet<int>(from teamHeroUIData in m_myTeamList.Concat(m_spareTeamList)
			select teamHeroUIData.sActor._0024QeC());
		foreach (KeyValuePair<int, List<int>> item2 in dictionary2)
		{
			if (!hashSet.Contains(item2.Key))
			{
				continue;
			}
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024QMD(currentEquipSeparatorType, item2.Key);
			if (staticActor == null)
			{
				continue;
			}
			ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = staticActor._0024ZDC();
			if (configDataCharacterBaseGodDemonInfo == null)
			{
				continue;
			}
			if (!dictionary.ContainsKey(item2.Key))
			{
				dictionary.set_Item(item2.Key, new UTuple<List<int>, List<int>>(new List<int>(), new List<int>()));
			}
			foreach (int attackLinkSlotId in configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds)
			{
				int num = staticActor._0024AeC(_1: true, attackLinkSlotId);
				dictionary.get_Item(item2.Key).Item1.Add(num * ((!item2.Value.Contains(num)) ? 1 : (-1)));
			}
			foreach (int defendLinkSlotId in configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds)
			{
				int num2 = staticActor._0024AeC(_1: false, defendLinkSlotId);
				dictionary.get_Item(item2.Key).Item2.Add(num2 * ((!item2.Value.Contains(num2)) ? 1 : (-1)));
			}
		}
		return dictionary;
	}

	private void OnMyTeamTabClick(UIControllerBase _1)
	{
		if (m_currTeamTab != TeamTab.MyTeam && m_currTeamTab != TeamTab.MyTeamPlus)
		{
			m_currTeamTab = ((m_currTeamType == TeamType.Normal) ? TeamTab.MyTeam : TeamTab.MyTeamPlus);
			m_mercenaryTab.SetActiveSafely(_1: true);
			m_mercenaryTabBack.SetActiveSafely(_1: true);
			RefreshTeamTab();
			RefreshTeamListView();
			RefreshHeroListView();
		}
	}

	private void OnSpareTeamTabClick(UIControllerBase _1)
	{
		if (m_currTeamTab != TeamTab.SpareTeam)
		{
			m_currTeamTab = TeamTab.SpareTeam;
			m_mercenaryTab.SetActiveSafely(_1: true);
			m_mercenaryTabBack.SetActiveSafely(_1: true);
			RefreshTeamTab();
			RefreshTeamListView();
			RefreshHeroListView();
			PeakArenaUtils.SetFlagGuideToSpareTeam();
			m_buildTeamGuideHandObj.SetActiveSafely(_1: false);
		}
	}

	private void OnReinforceBtnClick(UIControllerBase _1)
	{
		if (!GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_ReInforceSystem, out var _))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_ReInforceSystem);
			return;
		}
		TeamTab teamTab = ((m_currTeamType == TeamType.Normal) ? TeamTab.ReinforceTeam : TeamTab.ReinforceTeamPlus);
		if (teamTab != m_currTeamTab)
		{
			m_currTeamTab = teamTab;
			if (m_currHeroTab == HeroTab.Mercenary)
			{
				m_currHeroTab = HeroTab.MyHero;
				RefreshHeroTab();
			}
			m_mercenaryTab.SetActiveSafely(_1: false);
			m_mercenaryTabBack.SetActiveSafely(_1: false);
			RefreshTeamTab();
			RefreshTeamListView();
			RefreshHeroListView();
		}
	}

	private void OnHeroTabClick(UIControllerBase _1)
	{
		if (m_currHeroTab != HeroTab.MyHero)
		{
			m_currHeroTab = HeroTab.MyHero;
			RefreshHeroTab();
			RefreshHeroListView();
		}
	}

	private void OnMercenaryTabClick(UIControllerBase _1)
	{
		if (m_currHeroTab != HeroTab.Mercenary)
		{
			m_currHeroTab = HeroTab.Mercenary;
			RefreshHeroTab();
			RefreshHeroListView();
		}
	}

	private void OnNormalModeBtnClick(UIControllerBase _1)
	{
		SaveTempChooseTeamHeroes();
		RequestUpdateTeamTypeTab(TeamType.Normal);
	}

	private void OnNewPlusModeBtnClick(UIControllerBase _1)
	{
		SaveTempChooseTeamHeroes();
		RequestUpdateTeamTypeTab(TeamType.NewPlus);
	}

	private void OnOldWorldModeBtnClick(UIControllerBase _1)
	{
		SaveTempChooseTeamHeroes();
		RequestUpdateTeamTypeTab(TeamType.OldWorld);
	}

	private void UpdateTeamTypeTabState(TeamType _1)
	{
		m_reinforceTeamTab.SetActiveSafely(_1 != TeamType.OldWorld);
		m_normalModeBtnState.SetToUIStateExtra((_1 == TeamType.Normal) ? "Click" : "NoClick");
		if (PeakArenaUtils.IsOldWorldFuncOpen(false, true))
		{
			m_oldWorldModeBtnState.SetToUIStateExtra((_1 == TeamType.OldWorld) ? "Click" : "NoClick");
			m_newPlusModeBtnState.SetActiveSafely(_1: false);
		}
		else
		{
			m_oldWorldModeBtnState.SetActiveSafely(_1: false);
			m_newPlusModeBtnState.SetToUIStateExtra((_1 == TeamType.NewPlus) ? "Click" : "NoClick");
		}
		if (_1 == TeamType.NewPlus || _1 == TeamType.OldWorld)
		{
			m_mercenaryTab.SetActiveSafely(_1: false);
			m_mercenaryTabBack.SetActiveSafely(_1: false);
			m_spareTeamTab.SetActiveSafely(_1: false);
		}
	}

	private void RequestUpdateTeamTypeTab(TeamType _1)
	{
		if (m_currTeamType != _1)
		{
			if (EventOnTeamTypeChange != null)
			{
				EventOnTeamTypeChange(_1);
			}
			else
			{
				UpdateTeamTypeTab(_1);
			}
		}
	}

	public void UpdateTeamTypeTab(TeamType _1)
	{
		if (m_currTeamType != _1)
		{
			UpdateTeamTypeTabState(_1);
			switch (_1)
			{
			case TeamType.Normal:
				m_currTeamType = TeamType.Normal;
				m_mercenaryTab.SetActiveSafely(_1: true);
				m_mercenaryTabBack.SetActiveSafely(_1: true);
				m_spareTeamTab.SetActiveSafely(_1: true);
				m_currHeroTab = HeroTab.MyHero;
				m_currTeamTab = TeamTab.MyTeam;
				RefreshView(null, TeamIsModify, _1: true);
				break;
			case TeamType.NewPlus:
				m_currTeamType = TeamType.NewPlus;
				m_currHeroTab = HeroTab.MyHero;
				RefreshHeroTab();
				m_mercenaryTab.SetActiveSafely(_1: false);
				m_mercenaryTabBack.SetActiveSafely(_1: false);
				m_currTeamTab = TeamTab.MyTeamPlus;
				RefreshTeamTab();
				m_spareTeamTab.SetActiveSafely(_1: false);
				UpdatePlusData();
				RefreshTeamListView();
				RefreshHeroListView();
				RefreshSaveBtn();
				break;
			case TeamType.OldWorld:
				m_currTeamType = TeamType.OldWorld;
				m_currHeroTab = HeroTab.MyHero;
				RefreshHeroTab();
				m_mercenaryTab.SetActiveSafely(_1: false);
				m_mercenaryTabBack.SetActiveSafely(_1: false);
				m_currTeamTab = TeamTab.MyTeamPlus;
				RefreshTeamTab();
				m_spareTeamTab.SetActiveSafely(_1: false);
				UpdateOldWorldData();
				RefreshTeamListView();
				RefreshHeroListView();
				RefreshSaveBtn();
				break;
			}
		}
	}

	private void RefreshSaveBtn()
	{
		m_saveBtnStateCtrl.SetToUIStateExtra(CanSave() ? "Normal" : "Grey", true, false);
	}

	public void RefreshTeamTab()
	{
		m_myTeamTabStateCtrl.SetToUIStateExtra((m_currTeamTab == TeamTab.MyTeam || m_currTeamTab == TeamTab.MyTeamPlus) ? "Activate" : "Inactivate", true, false);
		m_spareTeamTabStateCtrl.SetToUIStateExtra((m_currTeamTab == TeamTab.SpareTeam) ? "Activate" : "Inactivate", true, false);
		m_reinforceTeamTabStateCtrl.SetToUIStateExtra((m_currTeamTab == TeamTab.ReinforceTeam || m_currTeamTab == TeamTab.ReinforceTeamPlus) ? "Activate" : "Inactivate", true, false);
		m_teamTipsObj.SetActiveSafely(m_currTeamTab == TeamTab.SpareTeam);
		UpdateTeamTypeTabState(m_currTeamType);
	}

	private void RefreshTeamListView(bool _1 = true)
	{
		if (m_currTeamTab == TeamTab.MyTeam)
		{
			if (m_myTeamList.Count >= PeakArenaDefine.TeamHeroNum)
			{
				m_teamNumTxt.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_TeamNumFormatForOk), m_myTeamList.Count, PeakArenaDefine.TeamHeroNum);
			}
			else
			{
				m_teamNumTxt.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_TeamNumFormatForNotOk), m_myTeamList.Count, PeakArenaDefine.TeamHeroNum);
			}
			Text heroTabBackNumTxt = m_heroTabBackNumTxt;
			string text = (m_heroTabFrontNumTxt.text = GetTeamNum(TeamTab.MyTeam, HeroTab.MyHero).ToString());
			heroTabBackNumTxt.text = text;
			Text mercenaryTabBackNumTxt = m_mercenaryTabBackNumTxt;
			text = (m_mercenaryTabFrontNumTxt.text = GetTeamNum(TeamTab.MyTeam, HeroTab.Mercenary).ToString());
			mercenaryTabBackNumTxt.text = text;
			if (m_teamItemList.Count != PeakArenaDefine.TeamHeroNum)
			{
				m_teamItemList.Clear();
				m_teamItemPool.ReleaseAll();
				for (int i = 0; i < PeakArenaDefine.TeamHeroNum; i++)
				{
					PeakArenaBuildTeamItemUIController peakArenaBuildTeamItemUIController = m_teamItemPool.FetchComponent<PeakArenaBuildTeamItemUIController>();
					if (!(peakArenaBuildTeamItemUIController == null))
					{
						peakArenaBuildTeamItemUIController.UpdateView(i, (i < m_myTeamList.Count) ? m_myTeamList.get_Item(i) : null, m_currTeamTab, GetCurrentEquipSeparatorType());
						m_teamItemList.Add(peakArenaBuildTeamItemUIController);
					}
				}
			}
			else
			{
				for (int j = 0; j < PeakArenaDefine.TeamHeroNum; j++)
				{
					m_teamItemList.get_Item(j).UpdateView(j, (j < m_myTeamList.Count) ? m_myTeamList.get_Item(j) : null, m_currTeamTab, GetCurrentEquipSeparatorType());
				}
			}
		}
		else if (m_currTeamTab == TeamTab.SpareTeam)
		{
			m_teamNumTxt.text = $"{m_spareTeamList.Count}/{PeakArenaDefine.SpareHeroNum}";
			Text heroTabBackNumTxt2 = m_heroTabBackNumTxt;
			string text = (m_heroTabFrontNumTxt.text = GetTeamNum(TeamTab.SpareTeam, HeroTab.MyHero).ToString());
			heroTabBackNumTxt2.text = text;
			Text mercenaryTabBackNumTxt2 = m_mercenaryTabBackNumTxt;
			text = (m_mercenaryTabFrontNumTxt.text = GetTeamNum(TeamTab.SpareTeam, HeroTab.Mercenary).ToString());
			mercenaryTabBackNumTxt2.text = text;
			if (m_teamItemList.Count != PeakArenaDefine.SpareHeroNum)
			{
				m_teamItemList.Clear();
				m_teamItemPool.ReleaseAll();
				for (int k = 0; k < PeakArenaDefine.SpareHeroNum; k++)
				{
					PeakArenaBuildTeamItemUIController peakArenaBuildTeamItemUIController2 = m_teamItemPool.FetchComponent<PeakArenaBuildTeamItemUIController>();
					if (!(peakArenaBuildTeamItemUIController2 == null))
					{
						peakArenaBuildTeamItemUIController2.UpdateView(k, (k < m_spareTeamList.Count) ? m_spareTeamList.get_Item(k) : null, m_currTeamTab, GetCurrentEquipSeparatorType());
						m_teamItemList.Add(peakArenaBuildTeamItemUIController2);
					}
				}
			}
			else
			{
				for (int l = 0; l < PeakArenaDefine.SpareHeroNum; l++)
				{
					m_teamItemList.get_Item(l).UpdateView(l, (l < m_spareTeamList.Count) ? m_spareTeamList.get_Item(l) : null, m_currTeamTab, GetCurrentEquipSeparatorType());
				}
			}
		}
		else if (m_currTeamTab == TeamTab.MyTeamPlus)
		{
			int num = ((m_currTeamType == TeamType.OldWorld) ? PeakArenaDefine.TeamOldWorldHeroNum : PeakArenaDefine.TeamPlusHeroNum);
			if (m_myTeamList.Count >= num)
			{
				m_teamNumTxt.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_TeamNumFormatForOk), m_myTeamList.Count, num);
			}
			else
			{
				m_teamNumTxt.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_TeamNumFormatForNotOk), m_myTeamList.Count, num);
			}
			Text heroTabBackNumTxt3 = m_heroTabBackNumTxt;
			string text = (m_heroTabFrontNumTxt.text = GetTeamNum(TeamTab.MyTeamPlus, HeroTab.MyHero).ToString());
			heroTabBackNumTxt3.text = text;
			Text mercenaryTabBackNumTxt3 = m_mercenaryTabBackNumTxt;
			text = (m_mercenaryTabFrontNumTxt.text = GetTeamNum(TeamTab.MyTeamPlus, HeroTab.Mercenary).ToString());
			mercenaryTabBackNumTxt3.text = text;
			if (m_teamItemList.Count != num)
			{
				m_teamItemList.Clear();
				m_teamItemPool.ReleaseAll();
				for (int m = 0; m < num; m++)
				{
					PeakArenaBuildTeamItemUIController peakArenaBuildTeamItemUIController3 = m_teamItemPool.FetchComponent<PeakArenaBuildTeamItemUIController>();
					if (!(peakArenaBuildTeamItemUIController3 == null))
					{
						peakArenaBuildTeamItemUIController3.UpdateView(m, (m < m_myTeamList.Count) ? m_myTeamList.get_Item(m) : null, m_currTeamTab, GetCurrentEquipSeparatorType());
						m_teamItemList.Add(peakArenaBuildTeamItemUIController3);
					}
				}
			}
			else
			{
				for (int n = 0; n < num; n++)
				{
					m_teamItemList.get_Item(n).UpdateView(n, (n < m_myTeamList.Count) ? m_myTeamList.get_Item(n) : null, m_currTeamTab, GetCurrentEquipSeparatorType());
				}
			}
		}
		else if (IsReinforceTab(m_currTeamTab))
		{
			if (m_reinforceTeamList.Count >= ConstDefine.ReinforceHeroNum)
			{
				m_teamNumTxt.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_TeamNumFormatForOk), m_reinforceTeamList.Count, ConstDefine.ReinforceHeroNum);
			}
			else
			{
				m_teamNumTxt.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_TeamNumFormatForNotOk), m_reinforceTeamList.Count, ConstDefine.ReinforceHeroNum);
			}
			Text heroTabBackNumTxt4 = m_heroTabBackNumTxt;
			string text = (m_heroTabFrontNumTxt.text = GetTeamNum(m_currTeamTab, HeroTab.MyHero).ToString());
			heroTabBackNumTxt4.text = text;
			Text mercenaryTabBackNumTxt4 = m_mercenaryTabBackNumTxt;
			text = (m_mercenaryTabFrontNumTxt.text = GetTeamNum(TeamTab.MyTeam, HeroTab.Mercenary).ToString());
			mercenaryTabBackNumTxt4.text = text;
			if (m_teamItemList.Count != ConstDefine.ReinforceHeroNum)
			{
				m_teamItemList.Clear();
				m_teamItemPool.ReleaseAll();
				for (int num2 = 0; num2 < ConstDefine.ReinforceHeroNum; num2++)
				{
					PeakArenaBuildTeamItemUIController peakArenaBuildTeamItemUIController4 = m_teamItemPool.FetchComponent<PeakArenaBuildTeamItemUIController>();
					if (!(peakArenaBuildTeamItemUIController4 == null))
					{
						peakArenaBuildTeamItemUIController4.UpdateView(num2, (num2 < m_reinforceTeamList.Count) ? m_reinforceTeamList.get_Item(num2) : null, m_currTeamTab, GetCurrentEquipSeparatorType());
						m_teamItemList.Add(peakArenaBuildTeamItemUIController4);
					}
				}
			}
			else
			{
				for (int num3 = 0; num3 < ConstDefine.ReinforceHeroNum; num3++)
				{
					m_teamItemList.get_Item(num3).UpdateView(num3, (num3 < m_reinforceTeamList.Count) ? m_reinforceTeamList.get_Item(num3) : null, m_currTeamTab, GetCurrentEquipSeparatorType());
				}
			}
		}
		if (_1)
		{
			m_teamScrollView.verticalNormalizedPosition = 1f;
		}
	}

	private void TryShowGodDemonLinkAffect()
	{
		Dictionary<int, UTuple<List<int>, List<int>>> godDemonLinkChars = GetGodDemonLinkChars();
		if (godDemonLinkChars != null && godDemonLinkChars.Count > 0)
		{
			TryShowGodDemonTip(godDemonLinkChars.FirstOrDefault().Key);
		}
	}

	private void RefreshHeroTab()
	{
		m_heroTabStateCtrl.SetToUIStateExtra((m_currHeroTab == HeroTab.MyHero) ? "Activate" : "Inactivate", true, false);
		m_mercenaryTabStateCtrl.SetToUIStateExtra((m_currHeroTab == HeroTab.Mercenary) ? "Activate" : "Inactivate", true, false);
	}

	private void RefreshHeroListView(bool _1 = true, bool _1 = false)
	{
		if (_1)
		{
			for (int i = 0; i < m_heroItemList.Count; i++)
			{
				m_heroItemList.get_Item(i).UpdateUIState();
			}
			return;
		}
		if (m_currHeroTab == HeroTab.MyHero)
		{
			if (IsReinforceTab(m_currTeamTab))
			{
				m_heroScrollView.totalCount = m_reinforceHeroFilterList.Count;
			}
			else
			{
				m_heroScrollView.totalCount = m_myHeroFilterList.Count;
			}
		}
		else if (m_currHeroTab == HeroTab.Mercenary)
		{
			m_heroScrollView.totalCount = m_mercenaryFilterList.Count;
		}
		m_heroScrollView.RefillCells((!_1) ? m_heroScrollView.StartItemIndex : 0, _1);
		m_emptyTxtGo.SetActiveSafely(m_heroScrollView.totalCount == 0);
		m_teamTabTitleTxt.SetActiveSafely(currTeamType == TeamType.OldWorld);
	}

	private void CheckShowGuideSpareTeam()
	{
		if (PeakArenaUtils.IsShowGuideToSpareTeam())
		{
			if (m_currTeamTab == TeamTab.SpareTeam)
			{
				PeakArenaUtils.SetFlagGuideToSpareTeam();
				m_buildTeamGuideHandObj.SetActiveSafely(_1: false);
			}
			else
			{
				m_buildTeamGuideHandObj.SetActiveSafely(_1: true);
			}
		}
		else
		{
			m_buildTeamGuideHandObj.SetActiveSafely(_1: false);
		}
	}

	private void ParseIntent(UIIntentCustom _1)
	{
		m_currTeamTab = TeamTab.MyTeam;
		m_currSortType = HeroSortType.Power;
		m_currHeroTab = HeroTab.MyHero;
		m_currTeamType = TeamType.Normal;
		if (_1.TryGetParam("TeamTab", out var _2) && (TeamTab)_2 != TeamTab.None)
		{
			m_currTeamTab = (TeamTab)_2;
		}
		if (_1.TryGetParam("HeroTab", out _2) && (HeroTab)_2 != HeroTab.None)
		{
			m_currHeroTab = (HeroTab)_2;
		}
		if (_1.TryGetParam("SortType", out _2))
		{
			m_currSortType = (HeroSortType)_2;
		}
		if (_1.TryGetParam("TeamType", out _2))
		{
			m_currTeamType = (TeamType)_2;
		}
	}

	private EquipSeparatorType GetCurrentEquipSeparatorType()
	{
		return PeakArenaUtils.GetPeakArenaEquipSeparatorType(m_currTeamType == TeamType.OldWorld);
	}

	private void UpdateData()
	{
		int key = 0;
		CharFiltrateInfo charFiltrateInfo = m_heroFiltrateDic.get_Item(key);
		m_filterBtnState.SetToUIStateExtra(charFiltrateInfo.HasValue() ? "Orange" : "Blue", true);
		m_myHeroList.Clear();
		m_myHeroFilterList.Clear();
		m_reinforceHeroList.Clear();
		m_reinforceHeroFilterList.Clear();
		foreach (StaticActor value in Singleton<EquipSeparatorDataManager>.Instance.GetAllActors().Values)
		{
			if (value != null)
			{
				PoolHeroUIData poolHeroUIData = new PoolHeroUIData();
				poolHeroUIData.sActor = value;
				poolHeroUIData.showInfo = new CharacterShowInfo(value, _1: true);
				poolHeroUIData.team = TeamTab.None;
				if (PeakArenaUtils.CheckBoxExclusive(value._0024QeC(), 0))
				{
					m_myHeroList.Add(poolHeroUIData);
				}
				if (value._0024ICC().Any() && PeakArenaUtils.CheckBoxExclusive(0, value._0024ICC().First()))
				{
					m_reinforceHeroList.Add(poolHeroUIData);
				}
			}
		}
		m_mercenaryList.Clear();
		m_mercenaryFilterList.Clear();
		foreach (PeakArenaSelectedPublicBoxCharacterInfo item in playerContext.GamePlayer._0024WTd())
		{
			if (item != null && item.CharInstance != null && playerContext.GamePlayer._0024hUD(item.CharInstance.m_charId) is StaticActor staticActor && PeakArenaUtils.CheckBoxExclusive(staticActor._0024QeC(), 0))
			{
				PoolHeroUIData poolHeroUIData2 = new PoolHeroUIData();
				poolHeroUIData2.sActor = staticActor;
				poolHeroUIData2.showInfo = new CharacterShowInfo(staticActor, _1: true);
				poolHeroUIData2.team = TeamTab.None;
				m_mercenaryList.Add(poolHeroUIData2);
			}
		}
		SortHeroPool();
		UpdateFilterListData(m_myHeroList, m_myHeroFilterList, charFiltrateInfo);
		UpdateFilterListData(m_mercenaryList, m_mercenaryFilterList, charFiltrateInfo);
		UpdateFilterListData(m_reinforceHeroList, m_reinforceHeroFilterList, charFiltrateInfo);
		m_myTeamList.Clear();
		m_spareTeamList.Clear();
		m_lastMyTeamDic.Clear();
		m_lastSpareTeamDic.Clear();
		m_reinforceTeamList.Clear();
		List<int> _2;
		List<int> _3;
		List<int> _4;
		List<int>  = (_2 = (_3 = (_4 = null)));
		if (!TeamIsModify.Item1)
		{
			playerContext.GamePlayer._0024EUD(out , out _2, out _3, out _4);
		}
		FillTeam(, m_tempChooseTeamHeroes4NormalTeam[0], HeroTab.MyHero, TeamTab.MyTeam, m_lastMyTeamDic);
		FillTeam(_2, m_tempChooseTeamHeroes4NormalTeam[1], HeroTab.Mercenary, TeamTab.MyTeam, m_lastMyTeamDic);
		FillTeam(_3, m_tempChooseTeamHeroes4NormalTeam[2], HeroTab.MyHero, TeamTab.SpareTeam, m_lastSpareTeamDic);
		FillTeam(_4, m_tempChooseTeamHeroes4NormalTeam[3], HeroTab.MyHero, TeamTab.ReinforceTeam, null);
	}

	private void UpdatePlusData()
	{
		m_myHeroList.Clear();
		m_mercenaryList.Clear();
		m_myHeroFilterList.Clear();
		m_mercenaryFilterList.Clear();
		m_reinforceHeroList.Clear();
		m_reinforceHeroFilterList.Clear();
		int key = 1;
		CharFiltrateInfo charFiltrateInfo = m_heroFiltrateDic.get_Item(key);
		m_filterBtnState.SetToUIStateExtra(charFiltrateInfo.HasValue() ? "Orange" : "Blue", true);
		foreach (StaticActor value in Singleton<EquipSeparatorDataManager>.Instance.GetAllActors().Values)
		{
			if (value != null)
			{
				PoolHeroUIData poolHeroUIData = new PoolHeroUIData();
				poolHeroUIData.sActor = value;
				poolHeroUIData.showInfo = new CharacterShowInfo(value, _1: true);
				poolHeroUIData.team = TeamTab.None;
				if (PeakArenaUtils.CheckBoxExclusive(value._0024QeC(), 0))
				{
					m_myHeroList.Add(poolHeroUIData);
				}
				if (value._0024ICC().Any() && PeakArenaUtils.CheckBoxExclusive(0, value._0024ICC().First()))
				{
					m_reinforceHeroList.Add(poolHeroUIData);
				}
			}
		}
		SortHeroPool();
		UpdateFilterListData(m_myHeroList, m_myHeroFilterList, charFiltrateInfo);
		UpdateFilterListData(m_reinforceHeroList, m_reinforceHeroFilterList, charFiltrateInfo);
		m_spareTeamList.Clear();
		m_lastSpareTeamDic.Clear();
		m_myTeamList.Clear();
		m_lastMyTeamDic.Clear();
		m_reinforceTeamList.Clear();
		List<int>  = null;
		List<int> _2 = null;
		if (!TeamIsModify.Item2)
		{
			playerContext.GamePlayer._0024fUD(out , out _2);
		}
		FillTeam(, m_tempChooseTeamHeroes4PlusTeam[0], HeroTab.MyHero, TeamTab.MyTeamPlus, m_lastMyTeamDic);
		FillTeam(_2, m_tempChooseTeamHeroes4PlusTeam[3], HeroTab.MyHero, TeamTab.ReinforceTeamPlus, null);
	}

	private void UpdateOldWorldData()
	{
		m_myHeroList.Clear();
		m_mercenaryList.Clear();
		m_myHeroFilterList.Clear();
		m_mercenaryFilterList.Clear();
		m_reinforceHeroList.Clear();
		m_reinforceHeroFilterList.Clear();
		int key = 2;
		CharFiltrateInfo charFiltrateInfo = m_heroFiltrateDic.get_Item(key);
		m_filterBtnState.SetToUIStateExtra(charFiltrateInfo.HasValue() ? "Orange" : "Blue", true);
		ConfigDataPeakArenaOldWorldSeasonInfo configDataPeakArenaOldWorldSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaOldWorldSeasonInfo(PeakArenaDataUtils.GetPeakArenaCurrentSeasonId());
		List<int> list = ((configDataPeakArenaOldWorldSeasonInfo != null) ? configDataPeakArenaOldWorldSeasonInfo.SupportCharIds : new List<int>());
		foreach (StaticActor value in Singleton<EquipSeparatorDataManager>.Instance.GetAllActors().Values)
		{
			if (value != null && list.Contains(value._0024QeC()) && PeakArenaUtils.CheckBoxExclusive(value._0024QeC(), 0))
			{
				PoolHeroUIData poolHeroUIData = new PoolHeroUIData();
				poolHeroUIData.sActor = value;
				poolHeroUIData.showInfo = new CharacterShowInfo(value, _1: true);
				poolHeroUIData.team = TeamTab.None;
				m_myHeroList.Add(poolHeroUIData);
			}
		}
		SortHeroPool();
		UpdateFilterListData(m_myHeroList, m_myHeroFilterList, charFiltrateInfo);
		m_spareTeamList.Clear();
		m_lastSpareTeamDic.Clear();
		m_reinforceTeamList.Clear();
		m_myTeamList.Clear();
		m_lastMyTeamDic.Clear();
		List<int>  = null;
		if (!TeamIsModify.Item2)
		{
			playerContext.GamePlayer._0024FUD(out );
		}
		FillTeam(, m_tempChooseTeamHeroes4PlusTeam[0], HeroTab.MyHero, TeamTab.MyTeamPlus, m_lastMyTeamDic);
	}

	private void FillTeam(List<int> _1, List<int> _1, HeroTab _1, TeamTab _1, Dictionary<int, bool> _1)
	{
		bool flag = false;
		if (_1.IsNullOrEmpty())
		{
			_1 = _1;
			flag = true;
		}
		if (_1.IsNullOrEmpty())
		{
			return;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			int num = _1.get_Item(i);
			if (IsReinforceTab(_1) && !flag)
			{
				num = ReinforceHelper._0024hvb(num);
			}
			if (_1 != null)
			{
				if (_1.ContainsKey(num))
				{
					Debug.LogErrorFormat($"PeakArenaBuildTeam. teamTab {_1} will contains same hero:{0}", num);
					continue;
				}
				if (!flag)
				{
					_1.set_Item(num, false);
				}
			}
			HeroJoinTeam(num, _1, _1);
		}
	}

	private void UpdateFilterListData(List<PoolHeroUIData> _1, List<PoolHeroUIData> _1, CharFiltrateInfo _1)
	{
		foreach (PoolHeroUIData item in _1)
		{
			if (_1.FiltrateChar(item.sActor))
			{
				_1.Add(item);
			}
		}
	}

	private bool HeroJoinTeam(int _1, HeroTab _1, TeamTab _1)
	{
		if (_1 == 0)
		{
			return false;
		}
		PoolHeroUIData poolHeroUIData = FindHero(_1, _1);
		if (poolHeroUIData == null || poolHeroUIData.sActor == null)
		{
			return false;
		}
		List<TeamHeroUIData> list = null;
		if (_1 == TeamTab.MyTeam || _1 == TeamTab.MyTeamPlus)
		{
			list = m_myTeamList;
		}
		if (_1 == TeamTab.SpareTeam)
		{
			list = m_spareTeamList;
		}
		if (IsReinforceTab(_1))
		{
			list = m_reinforceTeamList;
		}
		if (list == null)
		{
			return false;
		}
		TeamHeroUIData teamHeroUIData = new TeamHeroUIData();
		teamHeroUIData.sActor = poolHeroUIData.sActor;
		teamHeroUIData.source = _1;
		poolHeroUIData.team = _1;
		list.Add(teamHeroUIData);
		return true;
	}

	private bool HeroLeaveTeam(int _1, TeamTab _1)
	{
		if (_1 == 0)
		{
			return false;
		}
		List<TeamHeroUIData> list = null;
		switch (_1)
		{
		case TeamTab.MyTeam:
		case TeamTab.MyTeamPlus:
			list = m_myTeamList;
			break;
		case TeamTab.SpareTeam:
			list = m_spareTeamList;
			break;
		case TeamTab.ReinforceTeam:
		case TeamTab.ReinforceTeamPlus:
			list = m_reinforceTeamList;
			break;
		}
		if (list.IsNullOrEmpty())
		{
			return true;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).sActor != null && list.get_Item(i).sActor._0024QeC() == _1)
			{
				PoolHeroUIData poolHeroUIData = FindHero(list.get_Item(i).source, _1);
				list.RemoveAt(i);
				if (poolHeroUIData != null)
				{
					poolHeroUIData.team = TeamTab.None;
				}
				return true;
			}
		}
		return false;
	}

	private void SortHeroPool()
	{
		switch (m_currSortType)
		{
		case HeroSortType.Power:
			m_myHeroList.Sort(HeroCompare);
			m_mercenaryList.Sort(SortByPower);
			break;
		case HeroSortType.Rarity:
			m_myHeroList.Sort(HeroCompare);
			m_mercenaryList.Sort(SortByRarity);
			break;
		case HeroSortType.Level:
			m_myHeroList.Sort(HeroCompare);
			m_mercenaryList.Sort(SortByLevel);
			break;
		}
	}

	private int HeroCompare(PoolHeroUIData _1, PoolHeroUIData _1)
	{
		int num = Mathf.Clamp(_1.sActor._0024fbC() - _1.sActor._0024fbC(), -1, 1);
		int num2 = Mathf.Clamp(_1.sActor._0024FbC() - _1.sActor._0024FbC(), -1, 1);
		int num3 = (int)_1.sActor._0024IbC();
		if (CharacterUtil.IsURLCollectionChr(_1.sActor._0024QeC()))
		{
			num3++;
		}
		int num4 = (int)_1.sActor._0024IbC();
		if (CharacterUtil.IsURLCollectionChr(_1.sActor._0024QeC()))
		{
			num4++;
		}
		int num5 = Mathf.Clamp(num3 - num4, -1, 1);
		int num6 = Mathf.Clamp(_1.sActor._0024GfC() - _1.sActor._0024GfC(), -1, 1);
		int num7 = Mathf.Clamp(_1.sActor._0024QeC() - _1.sActor._0024QeC(), -1, 1);
		int num8 = Mathf.Clamp(_1.sActor._0024gbC() - _1.sActor._0024gbC(), -1, 1);
		int num9 = Mathf.Clamp(_1.sActor._0024ibC() - _1.sActor._0024ibC(), -1, 1);
		int num10 = Mathf.Clamp(((_1.sActor._0024PGD() != StaticActorSourceFromType.ESKongFu) ? 1 : 0) - ((_1.sActor._0024PGD() != StaticActorSourceFromType.ESKongFu) ? 1 : 0), -1, 1) << 20;
		num = ((m_currSortType == HeroSortType.Level) ? (num << 19) : (num << 7));
		num2 <<= 6;
		num5 = ((m_currSortType == HeroSortType.Rarity) ? (num5 << 19) : (num5 << 5));
		num8 <<= 4;
		num9 <<= 3;
		num6 = ((m_currSortType == HeroSortType.Power) ? (num6 << 19) : (num6 << 2));
		num7 <<= 1;
		return Mathf.Clamp(num10 + num + num2 + num5 + num8 + num9 + num6 + num7, -1, 1);
	}

	private int SortByPower(PoolHeroUIData _1, PoolHeroUIData _1)
	{
		if (_1.sActor == null)
		{
			return -1;
		}
		if (_1.sActor == null)
		{
			return 1;
		}
		int num = _1.sActor._0024GfC() - _1.sActor._0024GfC();
		if (num != 0)
		{
			return num;
		}
		return _1.sActor._0024QeC() - _1.sActor._0024QeC();
	}

	private int SortByRarity(PoolHeroUIData _1, PoolHeroUIData _1)
	{
		if (_1.sActor == null)
		{
			return -1;
		}
		if (_1.sActor == null)
		{
			return 1;
		}
		int num = (int)_1.sActor._0024IbC();
		if (CharacterUtil.IsURLCollectionChr(_1.sActor._0024QeC()))
		{
			num++;
		}
		int num2 = (int)_1.sActor._0024IbC();
		if (CharacterUtil.IsURLCollectionChr(_1.sActor._0024QeC()))
		{
			num2++;
		}
		int num3 = num - num2;
		if (num3 != 0)
		{
			return num3;
		}
		return _1.sActor._0024QeC() - _1.sActor._0024QeC();
	}

	private int SortByLevel(PoolHeroUIData _1, PoolHeroUIData _1)
	{
		if (_1.sActor == null)
		{
			return -1;
		}
		if (_1.sActor == null)
		{
			return 1;
		}
		int num = _1.sActor._0024fbC() - _1.sActor._0024fbC();
		if (num != 0)
		{
			return num;
		}
		return _1.sActor._0024QeC() - _1.sActor._0024QeC();
	}

	private string GetSortTypeName(HeroSortType _1)
	{
		return _1 switch
		{
			HeroSortType.Power => ConfigDataUtils._0024KGb(StringTableId.StringTableId_HeroSortByPower), 
			HeroSortType.Rarity => ConfigDataUtils._0024KGb(StringTableId.StringTableId_HeroSortByRarity), 
			HeroSortType.Level => ConfigDataUtils._0024KGb(StringTableId.StringTableId_HeroSortByLevel), 
			_ => string.Empty, 
		};
	}

	private int GetTeamNum(TeamTab _1, HeroTab _1)
	{
		int num = 0;
		switch (_1)
		{
		case TeamTab.MyTeam:
		case TeamTab.MyTeamPlus:
		{
			for (int j = 0; j < m_myTeamList.Count; j++)
			{
				if (m_myTeamList.get_Item(j).source == _1)
				{
					num++;
				}
			}
			return num;
		}
		case TeamTab.SpareTeam:
		{
			for (int i = 0; i < m_spareTeamList.Count; i++)
			{
				if (m_spareTeamList.get_Item(i).source == _1)
				{
					num++;
				}
			}
			return num;
		}
		default:
			if (IsReinforceTab(_1))
			{
				return m_reinforceTeamList.Count;
			}
			return 0;
		}
	}

	private int GetTeamMercenaryNum()
	{
		return GetTeamNum(TeamTab.MyTeam, HeroTab.Mercenary) + GetTeamNum(TeamTab.SpareTeam, HeroTab.Mercenary);
	}

	private bool CheckTeamHasThisHero(TeamTab _1, int _1)
	{
		switch (_1)
		{
		case TeamTab.MyTeam:
		case TeamTab.MyTeamPlus:
			return m_myTeamList.Exists((TeamHeroUIData teamHeroUIData) => teamHeroUIData.sActor != null && teamHeroUIData.sActor._0024QeC() == _1);
		case TeamTab.SpareTeam:
			return m_spareTeamList.Exists((TeamHeroUIData teamHeroUIData) => teamHeroUIData.sActor != null && teamHeroUIData.sActor._0024QeC() == _1);
		default:
			if (IsReinforceTab(_1))
			{
				return m_reinforceTeamList.Exists((TeamHeroUIData teamHeroUIData) => teamHeroUIData.sActor != null && teamHeroUIData.sActor._0024QeC() == _1);
			}
			return false;
		}
	}

	private PoolHeroUIData FindHero(HeroTab _1, int _1)
	{
		return _1 switch
		{
			HeroTab.MyHero => m_myHeroList.Find((PoolHeroUIData poolHeroUIData) => poolHeroUIData.sActor != null && poolHeroUIData.sActor._0024QeC() == _1), 
			HeroTab.Mercenary => m_mercenaryList.Find((PoolHeroUIData poolHeroUIData) => poolHeroUIData.sActor != null && poolHeroUIData.sActor._0024QeC() == _1), 
			_ => null, 
		};
	}

	private bool IsTeamFull(TeamTab _1)
	{
		switch (_1)
		{
		case TeamTab.MyTeam:
			return m_myTeamList.Count >= PeakArenaDefine.TeamHeroNum;
		case TeamTab.MyTeamPlus:
			return m_myTeamList.Count >= ((m_currTeamType == TeamType.OldWorld) ? PeakArenaDefine.TeamOldWorldHeroNum : PeakArenaDefine.TeamPlusHeroNum);
		case TeamTab.SpareTeam:
			return m_spareTeamList.Count >= PeakArenaDefine.SpareHeroNum;
		case TeamTab.ReinforceTeam:
		case TeamTab.ReinforceTeamPlus:
			return m_reinforceTeamList.Count >= ConstDefine.ReinforceHeroNum;
		default:
			return false;
		}
	}

	private bool IsTeamContainsMercenary(TeamTab _1)
	{
		switch (_1)
		{
		case TeamTab.MyTeam:
		{
			for (int j = 0; j < m_myTeamList.Count; j++)
			{
				if (m_myTeamList.get_Item(j).source == HeroTab.Mercenary)
				{
					return true;
				}
			}
			break;
		}
		case TeamTab.SpareTeam:
		{
			for (int i = 0; i < m_spareTeamList.Count; i++)
			{
				if (m_spareTeamList.get_Item(i).source == HeroTab.Mercenary)
				{
					return true;
				}
			}
			break;
		}
		}
		return false;
	}

	private bool IsTeamMercenaryReachMaxNum()
	{
		return GetTeamMercenaryNum() >= PeakArenaDefine.MercenaryMaxNum;
	}

	private bool IsThisHeroForbidden(HeroTab _1, int _1)
	{
		if (_1 == HeroTab.Mercenary)
		{
			return IsDuringKnockoutStageAndIamCompetitor();
		}
		return false;
	}

	private bool IsDuringKnockoutStageAndIamCompetitor()
	{
		return false;
	}

	private bool CanSave(bool _1 = false)
	{
		if (m_currTeamType == TeamType.Normal && m_myTeamList.Count != PeakArenaDefine.TeamHeroNum)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CanntSaveForNotFull);
			}
			return false;
		}
		if (m_currTeamType == TeamType.NewPlus && m_myTeamList.Count != PeakArenaDefine.TeamPlusHeroNum)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CanntSaveForNotFull);
			}
			return false;
		}
		if (m_currTeamType == TeamType.OldWorld && m_myTeamList.Count != PeakArenaDefine.TeamOldWorldHeroNum)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CanntSaveForNotFull);
			}
			return false;
		}
		if (IsTeamContainsMercenary(TeamTab.SpareTeam))
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_StringTable_SpareTeamCanntHaveMercenary);
			}
			return false;
		}
		if (IsDuringKnockoutStageAndIamCompetitor() && (IsTeamContainsMercenary(TeamTab.MyTeam) || IsTeamContainsMercenary(TeamTab.SpareTeam)))
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow("");
			}
			return false;
		}
		if (GetTeamMercenaryNum() > PeakArenaDefine.MercenaryMaxNum)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_MercenaryMaxNum), PeakArenaDefine.MercenaryMaxNum));
			}
			return false;
		}
		for (int i = 0; i < m_spareTeamList.Count; i++)
		{
			int num = ((m_spareTeamList.get_Item(i).sActor != null) ? m_spareTeamList.get_Item(i).sActor._0024QeC() : 0);
			if (CheckTeamHasThisHero(TeamTab.MyTeam, num))
			{
				if (_1)
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_StringTable_MyTeamAndSpareTeamCanntHasSameHero);
				}
				return false;
			}
		}
		if (m_myTeamList.Count != m_lastMyTeamDic.Count || m_spareTeamList.Count != m_lastSpareTeamDic.Count)
		{
			return true;
		}
		for (int j = 0; j < m_myTeamList.Count; j++)
		{
			int key = ((m_myTeamList.get_Item(j).sActor != null) ? m_myTeamList.get_Item(j).sActor._0024QeC() : 0);
			bool flag = m_myTeamList.get_Item(j).source == HeroTab.Mercenary;
			if (!m_lastMyTeamDic.TryGetValue(key, out var value) || flag != value)
			{
				return true;
			}
		}
		for (int k = 0; k < m_spareTeamList.Count; k++)
		{
			int key2 = ((m_spareTeamList.get_Item(k).sActor != null) ? m_spareTeamList.get_Item(k).sActor._0024QeC() : 0);
			bool flag2 = m_spareTeamList.get_Item(k).source == HeroTab.Mercenary;
			if (!m_lastSpareTeamDic.TryGetValue(key2, out var value2) || flag2 != value2)
			{
				return true;
			}
		}
		PeakArenaPlayerInfo peakArenaPlayerInfo = GameStaticVar.gamePlayer._0024cAD();
		List<int> list = ((m_currTeamType == TeamType.Normal) ? peakArenaPlayerInfo.SelectedReInforceIds : peakArenaPlayerInfo.SelectedReInforceIdsOfPlus);
		if (m_reinforceTeamList.Count != list.Count)
		{
			return true;
		}
		for (int l = 0; l < list.Count; l++)
		{
			if (list.get_Item(l) != m_reinforceTeamList.get_Item(l).sActor._0024ICC().First())
			{
				return true;
			}
		}
		return false;
	}

	private void OnFilterBtnClick(UIControllerBase _1)
	{
		OnFilterClick(m_currTeamType);
	}

	private void OnFilterClick(TeamType _1)
	{
		SaveTempChooseTeamHeroes();
		if (m_filtrateTypeList == null)
		{
			m_filtrateTypeList = new List<Type>
			{
				typeof(Rarity),
				typeof(ActorSign),
				typeof(CareerType),
				typeof(BasicCultivateCharFiltrateType),
				typeof(DivineWeaponCharFiltrateType),
				typeof(InnerForceCharFiltrateType),
				typeof(ArcaneSkillCharFiltrateType),
				typeof(OtherCharFiltrateType)
			};
		}
		CharFiltrateInfo charFiltrateInfo = m_heroFiltrateDic.get_Item((int)_1);
		CharacterFiltrateUITask.StartUITask(null, charFiltrateInfo, m_filtrateTypeList, OnFilterBack);
	}

	private void OnFilterBack()
	{
		if (m_currTeamType == TeamType.Normal)
		{
			UpdateData();
		}
		else if (m_currTeamType == TeamType.NewPlus)
		{
			UpdatePlusData();
		}
		else if (m_currTeamType == TeamType.OldWorld)
		{
			UpdateOldWorldData();
		}
		RefreshHeroListView();
	}
}
