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

public class PVPLobbyBuildTeamUIController : UIControllerBase
{
	public Action<int, bool> EventOnCheckHeroDetails;

	private PeakArenaBuildTeamUIController.TeamTab m_currTeamTab;

	private PeakArenaBuildTeamUIController.HeroSortType m_currSortType;

	private PeakArenaBuildTeamUIController.TeamType m_currTeamType;

	private bool m_closeOtherTeam;

	private List<PeakArenaBuildTeamUIController.PoolHeroUIData> m_myHeroFilterList = new List<PeakArenaBuildTeamUIController.PoolHeroUIData>();

	private List<PeakArenaBuildTeamUIController.PoolHeroUIData> m_myHeroList = new List<PeakArenaBuildTeamUIController.PoolHeroUIData>();

	private List<PeakArenaBuildTeamUIController.PoolHeroUIData> m_reinforceFilterList = new List<PeakArenaBuildTeamUIController.PoolHeroUIData>();

	private List<PeakArenaBuildTeamUIController.PoolHeroUIData> m_reinforceList = new List<PeakArenaBuildTeamUIController.PoolHeroUIData>();

	public List<PeakArenaBuildTeamUIController.TeamHeroUIData> m_myTeamList = new List<PeakArenaBuildTeamUIController.TeamHeroUIData>();

	private List<PeakArenaBuildTeamUIController.TeamHeroUIData> m_reinforceTeamList = new List<PeakArenaBuildTeamUIController.TeamHeroUIData>();

	private List<PVPLobbyBuildTeamItemUIController> m_teamItemList = new List<PVPLobbyBuildTeamItemUIController>();

	private List<PVPLobbyBuildTeamHeroUIController> m_heroItemList = new List<PVPLobbyBuildTeamHeroUIController>();

	private List<int>[] m_tempChooseTeamHeroes4NormalTeam;

	private List<int>[] m_tempChooseTeamHeroes4PlusTeam;

	private List<int> m_tempList = new List<int>();

	private HashSet<int> m_tempHashSet = new HashSet<int>();

	private bool m_useSaveData;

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

	[AutoBind("./Root/Left/TopToggle/ReinforceTeamButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_reinforceTeamTab;

	[AutoBind("./Root/Left/TopToggle/ReinforceTeamButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_reinforceTeamTabStateCtrl;

	[AutoBind("./Root/Left/TopToggle/PrepareTeamButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_spareTeamTab;

	[AutoBind("./Root/Left/TopToggle/PrepareTeamButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_spareTeamTabStateCtrl;

	[AutoBind("./Root/Left/HeroScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_teamScrollView;

	[AutoBind("./Root/Left/HeroScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObjectPool m_teamItemPool;

	[AutoBind("./Root/Left/Text", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_teamTipsObj;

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

	public GameObject m_heroPrefabObj;

	private ProjectUPlayerContext playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	private ConfigDataPVPLobbyBattleModeInfo CurrBattleModeCnf
	{
		get
		{
			if (m_currTeamType == PeakArenaBuildTeamUIController.TeamType.NewPlus)
			{
				return PVPLobbyBuildTeamUtils.PlusModeCnf();
			}
			return PVPLobbyBuildTeamUtils.BanPickModeCnf();
		}
	}

	private ConfigDataPVPLobbyBattleTeamInfo CurrBattleTeamCnf => PVPLobbyBuildTeamUtils.GetTeamCnf(CurrBattleModeCnf.BattleTeamId);

	public PeakArenaBuildTeamUIController.TeamTab currTeamTab => m_currTeamTab;

	public PeakArenaBuildTeamUIController.HeroSortType currSortType => m_currSortType;

	public PeakArenaBuildTeamUIController.TeamType currTeamType => m_currTeamType;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_filterBtn", OnFilterBtnClick);
		SetButtonClickListener("m_saveBtn", OnSaveBtnClick);
		SetButtonClickListener("m_normalModeBtn", OnNormalModeBtnClick);
		SetButtonClickListener("m_newPlusModeBtn", OnNewPlusModeBtnClick);
		SetButtonClickListener("m_myTeamTab", OnMyTeamTabClick);
		SetButtonClickListener("m_reinforceTeamTab", OnReinforceTabBtnClick);
		m_teamItemPool.Init(OnTeamItemCreate);
		GameObject p = ResourceManager.Instance.LoadAssetSync<GameObject>(ConstDefine.m_characterItemResPath);
		m_heroPrefabObj = GameObjectInstanteUtil.Instantiate(p, m_heroScrollView.viewport);
		m_heroPrefabObj.SetActiveSafely(p2: false);
		PoolInfo poolInfoByName = m_heroItemPool.GetPoolInfoByName(m_heroScrollView.prefabPoolName);
		poolInfoByName.prefab.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<PVPLobbyBuildTeamHeroUIController>(poolInfoByName.prefab);
		m_heroItemPool.EventOnPoolObjectCreated += OnHeroItemCreated;
		m_heroItemPool.CreatePools();
		m_heroFiltrateDic = new Dictionary<int, CharFiltrateInfo>();
		m_heroFiltrateDic.set_Item(0, new CharFiltrateInfo());
		m_heroFiltrateDic.set_Item(1, new CharFiltrateInfo());
		m_tempChooseTeamHeroes4NormalTeam = new List<int>[2]
		{
			new List<int>(),
			new List<int>()
		};
		m_tempChooseTeamHeroes4PlusTeam = new List<int>[2]
		{
			new List<int>(),
			new List<int>()
		};
	}

	protected void OnHeroItemCreated(string p1, GameObject p2)
	{
		PVPLobbyBuildTeamHeroUIController component = p2.gameObject.GetComponent<PVPLobbyBuildTeamHeroUIController>();
		component.Init(m_heroPrefabObj);
		component.EventOnHeroClick = OnHeroItemClick;
		component.EventOnHeroCheckClick = OnHeroCheckClick;
		component.EventOnUIItemNeedFill = OnHeroItemFill;
		component.FuncOnCheckCanThisHeroJoinCurrentTeam = OnCheckCanThisHeroJoinCurrentTeam;
		m_heroItemList.Add(component);
	}

	protected void OnHeroItemFill(UIControllerBase p1)
	{
		PVPLobbyBuildTeamHeroUIController pVPLobbyBuildTeamHeroUIController = p1 as PVPLobbyBuildTeamHeroUIController;
		if (!(pVPLobbyBuildTeamHeroUIController == null))
		{
			List<PeakArenaBuildTeamUIController.PoolHeroUIData> list = (IsReinforceTab(m_currTeamTab) ? m_reinforceFilterList : m_myHeroFilterList);
			if (pVPLobbyBuildTeamHeroUIController.ItemIndex < list.Count)
			{
				pVPLobbyBuildTeamHeroUIController.UpdateView(list.get_Item(pVPLobbyBuildTeamHeroUIController.ItemIndex), PeakArenaBuildTeamUIController.HeroTab.MyHero, m_currTeamTab);
				pVPLobbyBuildTeamHeroUIController.UpdateForbidden(!IsReinforceTab(m_currTeamTab));
			}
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
		m_myTeamList.Clear();
		m_myHeroFilterList.Clear();
		m_tempChooseTeamHeroes4NormalTeam.ForEach((List<int> p1) =>
		{
			p1.Clear();
		});
		m_tempChooseTeamHeroes4PlusTeam.ForEach((List<int> p1) =>
		{
			p1.Clear();
		});
	}

	public UIProcess GetUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(UIIntentCustom p1, bool p2 = false, bool p3 = false, bool p4 = false, bool p5 = true)
	{
		m_useSaveData = p4;
		if (p3)
		{
			foreach (KeyValuePair<int, CharFiltrateInfo> item in m_heroFiltrateDic)
			{
				item.Value.ClearValue();
			}
		}
		GSPVPLobbyInfo gSPVPLobbyInfo = GameStaticVar.gamePlayer._0024vDe();
		if (!m_useSaveData && gSPVPLobbyInfo != null)
		{
			if (m_tempChooseTeamHeroes4NormalTeam[0].IsNullOrEmpty())
			{
				int iD = PVPLobbyBuildTeamUtils.GetTeamCnf(PVPLobbyBuildTeamUtils.BanPickModeCnf().BattleTeamId).ID;
				List<int> collection = gSPVPLobbyInfo._0024VKb(iD);
				m_tempChooseTeamHeroes4NormalTeam[0].AddRange(collection);
			}
			if (m_tempChooseTeamHeroes4NormalTeam[1].IsNullOrEmpty())
			{
				int iD2 = PVPLobbyBuildTeamUtils.GetTeamCnf(PVPLobbyBuildTeamUtils.BanPickModeCnf().BattleTeamId).ID;
				foreach (int item2 in gSPVPLobbyInfo._0024wKb(iD2))
				{
					m_tempChooseTeamHeroes4NormalTeam[1].Add(ReinforceHelper._0024tVb(item2));
				}
			}
			if (m_tempChooseTeamHeroes4PlusTeam[0].IsNullOrEmpty())
			{
				int iD3 = PVPLobbyBuildTeamUtils.GetTeamCnf(PVPLobbyBuildTeamUtils.PlusModeCnf().BattleTeamId).ID;
				List<int> collection2 = gSPVPLobbyInfo._0024VKb(iD3);
				m_tempChooseTeamHeroes4PlusTeam[0].AddRange(collection2);
			}
			if (m_tempChooseTeamHeroes4PlusTeam[1].IsNullOrEmpty())
			{
				int iD4 = PVPLobbyBuildTeamUtils.GetTeamCnf(PVPLobbyBuildTeamUtils.PlusModeCnf().BattleTeamId).ID;
				foreach (int item3 in gSPVPLobbyInfo._0024wKb(iD4))
				{
					m_tempChooseTeamHeroes4PlusTeam[1].Add(ReinforceHelper._0024tVb(item3));
				}
			}
		}
		if (!p2)
		{
			ParseIntent(p1);
		}
		if (m_currTeamType == PeakArenaBuildTeamUIController.TeamType.Normal)
		{
			UpdateData();
		}
		else if (m_currTeamType == PeakArenaBuildTeamUIController.TeamType.NewPlus)
		{
			UpdatePlusData();
		}
		RefreshSaveBtn();
		RefreshTeamTab();
		RefreshTeamListView(p5);
		RefreshHeroTab();
		RefreshHeroListView(p5);
		TryShowGodDemonLinkAffect();
	}

	private void UpdateListView()
	{
		RefreshTeamListView(p1: false);
		RefreshHeroListView(p1: false);
		RefreshSaveBtn();
	}

	public void RefreshSort()
	{
		SortHeroPool();
		RefreshTeamListView(p1: false);
		RefreshHeroListView(p1: false);
	}

	public void RefreshConflictState(HashSet<int> p1)
	{
		foreach (PVPLobbyBuildTeamHeroUIController heroItem in m_heroItemList)
		{
			if (p1.Contains(heroItem.CharId) && heroItem.m_actorCtrl != null && heroItem.m_actorCtrl.gameObject.activeSelf)
			{
				heroItem.m_actorCtrl.ShowConflictState();
			}
		}
	}

	public void SaveTempChooseTeamHeroes()
	{
		if (m_currTeamType == PeakArenaBuildTeamUIController.TeamType.Normal)
		{
			m_tempChooseTeamHeroes4NormalTeam[0].Clear();
			m_tempChooseTeamHeroes4NormalTeam[0].AddRange(GetChooseTeamHeroIds());
			m_tempChooseTeamHeroes4NormalTeam[1].Clear();
			m_tempChooseTeamHeroes4NormalTeam[1].AddRange(GetChooseTeamHeroIds(PeakArenaBuildTeamUIController.TeamTab.ReinforceTeam));
		}
		else if (m_currTeamType == PeakArenaBuildTeamUIController.TeamType.NewPlus)
		{
			m_tempChooseTeamHeroes4PlusTeam[0].Clear();
			m_tempChooseTeamHeroes4PlusTeam[0].AddRange(GetChooseTeamHeroIds());
			m_tempChooseTeamHeroes4PlusTeam[1].Clear();
			m_tempChooseTeamHeroes4PlusTeam[1].AddRange(GetChooseTeamHeroIds(PeakArenaBuildTeamUIController.TeamTab.ReinforceTeamPlus));
		}
	}

	private void OnTeamItemCreate(GameObjectPool.PoolObjHolder p1)
	{
		PVPLobbyBuildTeamItemUIController pVPLobbyBuildTeamItemUIController = GameObjectUtility.AddControllerToGameObject<PVPLobbyBuildTeamItemUIController>(p1.obj);
		pVPLobbyBuildTeamItemUIController.EventOnClick = OnTeamItemClick;
		pVPLobbyBuildTeamItemUIController.EventOnDelete = OnTeamItemDelete;
		p1.AddComponent(pVPLobbyBuildTeamItemUIController);
	}

	private void OnTeamItemClick(PeakArenaBuildTeamItemUIController p1)
	{
		if (!(p1 == null) && p1.CharId != 0 && EventOnCheckHeroDetails != null)
		{
			EventOnCheckHeroDetails(p1.CharId, arg2: false);
		}
	}

	private void OnTeamItemDelete(int p1)
	{
		HeroLeaveTeam(p1);
	}

	private bool OnCheckCanThisHeroJoinCurrentTeam(int p1)
	{
		return !CheckTeamHasThisHero(m_currTeamTab, p1);
	}

	private void HeroLeaveTeam(int p1)
	{
		if (IsHeroLeaveTeam(p1))
		{
			RefreshSaveBtn();
			RefreshTeamListView(p1: false);
			RefreshHeroListView(p1: false, p2: true);
		}
	}

	private void OnHeroItemClick(PeakArenaBuildTeamHeroUIController p1)
	{
		if (p1.Data == null)
		{
			return;
		}
		if (p1.Data.team == m_currTeamTab)
		{
			HeroLeaveTeam(p1.CharId);
		}
		else if (p1.Data.team == PeakArenaBuildTeamUIController.TeamTab.None)
		{
			if (PVPLobbyBuildTeamUtils.IsForbiddenChar(p1.CharId) && !IsReinforceTab(m_currTeamTab))
			{
				return;
			}
			if (IsTeamFull(m_currTeamTab))
			{
				TipWindowUITask.ShowTipWindow(IsReinforceTab(m_currTeamTab) ? StringTableId.StringTableId_ReinforceTips8 : StringTableId.StringTableId_TeamIsFull);
			}
			else
			{
				if (!CheckCharCanJoinTeamByTab(p1))
				{
					return;
				}
				if (CheckTeamHasThisHero(m_currTeamTab, p1.CharId))
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_AlreadyHasSameHero);
				}
				else if (HeroJoinTeam(p1.CharId, m_currTeamTab))
				{
					RefreshSaveBtn();
					RefreshTeamListView(p1: false);
					RefreshHeroListView(p1: false, p2: true);
					if (p1.HeroTabSource == PeakArenaBuildTeamUIController.HeroTab.MyHero && !IsReinforceTab(m_currTeamTab))
					{
						TryShowGodDemonTip(p1.CharId);
					}
				}
			}
		}
		else if (p1.Data.team == PeakArenaBuildTeamUIController.TeamTab.MyTeam || p1.Data.team == PeakArenaBuildTeamUIController.TeamTab.MyTeamPlus)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_AlreadyInMyTeam);
		}
		else if (IsReinforceTab(p1.Data.team))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ReinforceTips12);
		}
	}

	private bool CheckCharCanJoinTeamByTab(PeakArenaBuildTeamHeroUIController p1)
	{
		switch (m_currTeamTab)
		{
		case PeakArenaBuildTeamUIController.TeamTab.ReinforceTeam:
		case PeakArenaBuildTeamUIController.TeamTab.ReinforceTeamPlus:
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.CharId);
			foreach (PeakArenaBuildTeamUIController.TeamHeroUIData reinforceTeam in m_reinforceTeamList)
			{
				if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(reinforceTeam.sActor._0024IJC()).Career == configDataCharacterInfo.Career)
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ReinforceTips9);
					return false;
				}
			}
			if (m_currTeamType == PeakArenaBuildTeamUIController.TeamType.Normal && CheckTeamHasThisHero(PeakArenaBuildTeamUIController.TeamTab.MyTeam, p1.CharId))
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ReinforceTips10);
				return false;
			}
			if (m_currTeamType == PeakArenaBuildTeamUIController.TeamType.NewPlus && CheckTeamHasThisHero(PeakArenaBuildTeamUIController.TeamTab.MyTeamPlus, p1.CharId))
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ReinforceTips10);
				return false;
			}
			break;
		}
		case PeakArenaBuildTeamUIController.TeamTab.MyTeam:
		case PeakArenaBuildTeamUIController.TeamTab.MyTeamPlus:
			if (CheckTeamHasThisHero(PeakArenaBuildTeamUIController.TeamTab.ReinforceTeam, p1.CharId))
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ReinforceTips12);
				return false;
			}
			break;
		}
		return true;
	}

	private void TryShowGodDemonTip(int p1)
	{
		EquipSeparatorType p2 = PVPLobbyBuildTeamUtils.ESType();
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024ItD(p2, p1);
		if (staticActor == null)
		{
			return;
		}
		if (staticActor._0024QjC())
		{
			IEnumerable<int> joinedCharIds = staticActor._0024XjC();
			if (joinedCharIds.Count() > 0)
			{
				string[] array = (from p3 in GetChooseTeamHeroIds()
					where joinedCharIds.Contains(p3)
					select ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p3).Name).ToArray();
				if (array.Length != 0)
				{
					TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_PeakArenaBuildTeamShenMoTip2.GetString(), string.Join(" ", array), staticActor._0024Qmd().Name), TipWindowUITask.TipType.Loop);
				}
			}
		}
		else
		{
			int num = GameStaticVar.gamePlayer._0024HtD(p2, p1);
			if (num > 0 && GetChooseTeamHeroIds().IndexOf(num) >= 0)
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
				TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_PeakArenaBuildTeamShenMoTip1.GetString(), staticActor._0024Qmd().Name, configDataCharacterInfo.Name), TipWindowUITask.TipType.Loop);
			}
		}
	}

	private void OnHeroCheckClick(PeakArenaBuildTeamHeroUIController p1)
	{
		if (EventOnCheckHeroDetails != null)
		{
			EventOnCheckHeroDetails(p1.CharId, arg2: false);
		}
	}

	private void OnSaveBtnClick(UIControllerBase p1)
	{
		if (!CanSave(p1: true))
		{
			UpdateListView();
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
					HashSet<int> p2 = new HashSet<int>(first.Concat(second));
					RefreshConflictState(p2);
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
		List<int> list = new List<int>();
		foreach (PeakArenaBuildTeamUIController.TeamHeroUIData reinforceTeam in m_reinforceTeamList)
		{
			list.Add(reinforceTeam.sActor._0024aiC().First());
		}
		new PVPLobbyTeamBoxSetNetTask(CurrBattleTeamCnf.ID, GetChooseTeamHeroIds(), list).Send((PVPLobbyTeamBoxSetNetTask p1) =>
		{
			if (p1.Result == 0)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SaveSuccess);
				RefreshSaveBtn();
			}
			else
			{
				UpdateListView();
			}
		});
	}

	private List<int> GetChooseTeamHeroIds(PeakArenaBuildTeamUIController.TeamTab p1 = PeakArenaBuildTeamUIController.TeamTab.MyTeam)
	{
		m_tempHashSet.Clear();
		m_tempList.Clear();
		List<PeakArenaBuildTeamUIController.TeamHeroUIData> list = null;
		switch (p1)
		{
		case PeakArenaBuildTeamUIController.TeamTab.MyTeam:
			list = m_myTeamList;
			break;
		case PeakArenaBuildTeamUIController.TeamTab.ReinforceTeam:
		case PeakArenaBuildTeamUIController.TeamTab.ReinforceTeamPlus:
			list = m_reinforceTeamList;
			break;
		}
		if (list == null)
		{
			return m_tempList;
		}
		for (int i = 0; i < list.Count; i++)
		{
			int item = list.get_Item(i).sActor._0024IJC();
			m_tempHashSet.Add(item);
		}
		m_tempList.AddRange(m_tempHashSet);
		return m_tempList;
	}

	private Dictionary<int, UTuple<List<int>, List<int>>> GetGodDemonLinkChars()
	{
		EquipSeparatorType p = PVPLobbyBuildTeamUtils.ESType();
		Dictionary<int, UTuple<List<int>, List<int>>> dictionary = new Dictionary<int, UTuple<List<int>, List<int>>>();
		Dictionary<int, List<int>> dictionary2 = new Dictionary<int, List<int>>();
		foreach (PeakArenaBuildTeamUIController.TeamHeroUIData myTeam in m_myTeamList)
		{
			if (myTeam.BeJoinedWhichGodDemonCharId(p) > 0 && myTeam.source == PeakArenaBuildTeamUIController.HeroTab.MyHero)
			{
				if (!dictionary2.ContainsKey(myTeam.BeJoinedWhichGodDemonCharId(p)))
				{
					dictionary2.set_Item(myTeam.BeJoinedWhichGodDemonCharId(p), new List<int>());
				}
				dictionary2.get_Item(myTeam.BeJoinedWhichGodDemonCharId(p)).Add(myTeam.sActor._0024IJC());
			}
		}
		List<int> chooseTeamHeroIds = GetChooseTeamHeroIds();
		foreach (KeyValuePair<int, List<int>> item in dictionary2)
		{
			if (!chooseTeamHeroIds.Contains(item.Key))
			{
				continue;
			}
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024ItD(p, item.Key);
			if (staticActor == null)
			{
				continue;
			}
			ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = staticActor._0024rjC();
			if (configDataCharacterBaseGodDemonInfo == null)
			{
				continue;
			}
			if (!dictionary.ContainsKey(item.Key))
			{
				dictionary.set_Item(item.Key, new UTuple<List<int>, List<int>>(new List<int>(), new List<int>()));
			}
			foreach (int attackLinkSlotId in configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds)
			{
				int num = staticActor._0024sjC(p1: true, attackLinkSlotId);
				dictionary.get_Item(item.Key).Item1.Add(num * ((!item.Value.Contains(num)) ? 1 : (-1)));
			}
			foreach (int defendLinkSlotId in configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds)
			{
				int num2 = staticActor._0024sjC(p1: false, defendLinkSlotId);
				dictionary.get_Item(item.Key).Item2.Add(num2 * ((!item.Value.Contains(num2)) ? 1 : (-1)));
			}
		}
		return dictionary;
	}

	private void OnNormalModeBtnClick(UIControllerBase p1)
	{
		SaveTempChooseTeamHeroes();
		UpdateTeamTypeTab(PeakArenaBuildTeamUIController.TeamType.Normal);
	}

	private void OnNewPlusModeBtnClick(UIControllerBase p1)
	{
		SaveTempChooseTeamHeroes();
		UpdateTeamTypeTab(PeakArenaBuildTeamUIController.TeamType.NewPlus);
	}

	private void OnMyTeamTabClick(UIControllerBase p1)
	{
		PeakArenaBuildTeamUIController.TeamTab teamTab = ((m_currTeamType == PeakArenaBuildTeamUIController.TeamType.Normal) ? PeakArenaBuildTeamUIController.TeamTab.MyTeam : PeakArenaBuildTeamUIController.TeamTab.MyTeamPlus);
		if (teamTab != m_currTeamTab)
		{
			m_currTeamTab = teamTab;
			RefreshTeamTab();
			RefreshTeamListView();
			RefreshHeroListView();
		}
	}

	private void OnReinforceTabBtnClick(UIControllerBase p1)
	{
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_ReInforceSystem, out var _))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_ReInforceSystem);
			return;
		}
		PeakArenaBuildTeamUIController.TeamTab teamTab = ((m_currTeamType == PeakArenaBuildTeamUIController.TeamType.Normal) ? PeakArenaBuildTeamUIController.TeamTab.ReinforceTeam : PeakArenaBuildTeamUIController.TeamTab.ReinforceTeamPlus);
		if (teamTab != m_currTeamTab)
		{
			m_currTeamTab = teamTab;
			RefreshTeamTab();
			RefreshTeamListView();
			RefreshHeroListView();
		}
	}

	private void UpdateTeamTypeTabState(PeakArenaBuildTeamUIController.TeamType p1)
	{
		if (m_closeOtherTeam)
		{
			if (p1 == PeakArenaBuildTeamUIController.TeamType.Normal)
			{
				m_normalModeBtnState.SetToUIStateExtra("Click");
				m_newPlusModeBtnState.SetActiveSafely(p2: false);
			}
			else
			{
				m_newPlusModeBtnState.SetToUIStateExtra("Click");
				m_normalModeBtnState.SetActiveSafely(p2: false);
			}
		}
		else
		{
			m_normalModeBtnState.SetToUIStateExtra((p1 == PeakArenaBuildTeamUIController.TeamType.Normal) ? "Click" : "NoClick");
			m_newPlusModeBtnState.SetToUIStateExtra((p1 == PeakArenaBuildTeamUIController.TeamType.NewPlus) ? "Click" : "NoClick");
		}
		if (p1 == PeakArenaBuildTeamUIController.TeamType.NewPlus)
		{
			m_mercenaryTab.SetActiveSafely(p2: false);
			m_mercenaryTabBack.SetActiveSafely(p2: false);
			m_spareTeamTab.SetActiveSafely(p2: false);
		}
	}

	private void UpdateTeamTypeTab(PeakArenaBuildTeamUIController.TeamType p1)
	{
		if (m_currTeamType != p1)
		{
			UpdateTeamTypeTabState(p1);
			switch (p1)
			{
			case PeakArenaBuildTeamUIController.TeamType.Normal:
				m_currTeamType = PeakArenaBuildTeamUIController.TeamType.Normal;
				m_mercenaryTab.SetActiveSafely(p2: true);
				m_mercenaryTabBack.SetActiveSafely(p2: true);
				m_spareTeamTab.SetActiveSafely(p2: true);
				m_currTeamTab = PeakArenaBuildTeamUIController.TeamTab.MyTeam;
				RefreshView(null, p2: true, p3: false, m_useSaveData);
				break;
			case PeakArenaBuildTeamUIController.TeamType.NewPlus:
				m_currTeamType = PeakArenaBuildTeamUIController.TeamType.NewPlus;
				RefreshHeroTab();
				m_mercenaryTab.SetActiveSafely(p2: false);
				m_mercenaryTabBack.SetActiveSafely(p2: false);
				m_currTeamTab = PeakArenaBuildTeamUIController.TeamTab.MyTeamPlus;
				RefreshTeamTab();
				m_spareTeamTab.SetActiveSafely(p2: false);
				UpdatePlusData();
				RefreshTeamListView();
				RefreshHeroListView();
				RefreshSaveBtn();
				break;
			}
		}
	}

	private void UpdateTeamTab()
	{
	}

	private void RefreshSaveBtn()
	{
		bool flag = CanSave();
		m_saveBtnStateCtrl.SetToUIStateExtra(flag ? "Normal" : "Grey", p2: true, p3: false);
	}

	public void RefreshTeamTab()
	{
		m_myTeamTabStateCtrl.SetToUIStateExtra((m_currTeamTab == PeakArenaBuildTeamUIController.TeamTab.MyTeam || m_currTeamTab == PeakArenaBuildTeamUIController.TeamTab.MyTeamPlus) ? "Activate" : "Inactivate", p2: true, p3: false);
		m_spareTeamTabStateCtrl.SetActiveSafely(p2: false);
		m_reinforceTeamTabStateCtrl.SetToUIStateExtra((m_currTeamTab == PeakArenaBuildTeamUIController.TeamTab.ReinforceTeam || m_currTeamTab == PeakArenaBuildTeamUIController.TeamTab.ReinforceTeamPlus) ? "Activate" : "Inactivate", p2: true, p3: false);
		m_teamTipsObj.SetActiveSafely(p2: false);
		UpdateTeamTypeTabState(m_currTeamType);
	}

	private void RefreshTeamListView(bool p1 = true)
	{
		EquipSeparatorType p2 = PVPLobbyBuildTeamUtils.ESType();
		bool flag = IsReinforceTab(m_currTeamTab);
		int num = (flag ? ConstDefine.ReinforceHeroNum : CurrBattleTeamCnf.MaxTeamMember);
		int teamNum = GetTeamNum(m_currTeamTab);
		if (teamNum >= num)
		{
			m_teamNumTxt.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_TeamNumFormatForOk), teamNum, num);
		}
		else
		{
			m_teamNumTxt.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_TeamNumFormatForNotOk), teamNum, num);
		}
		Text heroTabBackNumTxt = m_heroTabBackNumTxt;
		string text = (m_heroTabFrontNumTxt.text = teamNum.ToString());
		heroTabBackNumTxt.text = text;
		List<PeakArenaBuildTeamUIController.TeamHeroUIData> list = (flag ? m_reinforceTeamList : m_myTeamList);
		if (m_teamItemList.Count != num)
		{
			m_teamItemList.Clear();
			m_teamItemPool.ReleaseAll();
			for (int i = 0; i < num; i++)
			{
				PVPLobbyBuildTeamItemUIController pVPLobbyBuildTeamItemUIController = m_teamItemPool.FetchComponent<PVPLobbyBuildTeamItemUIController>();
				if (!(pVPLobbyBuildTeamItemUIController == null))
				{
					pVPLobbyBuildTeamItemUIController.UpdateView(i, (i < teamNum) ? list.get_Item(i) : null, m_currTeamTab, p2);
					pVPLobbyBuildTeamItemUIController.UpdateForbidden(!IsReinforceTab(m_currTeamTab));
					m_teamItemList.Add(pVPLobbyBuildTeamItemUIController);
				}
			}
		}
		else
		{
			for (int j = 0; j < num; j++)
			{
				m_teamItemList.get_Item(j).UpdateView(j, (j < teamNum) ? list.get_Item(j) : null, m_currTeamTab, p2);
				m_teamItemList.get_Item(j).UpdateForbidden(!IsReinforceTab(m_currTeamTab));
			}
		}
		if (p1)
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
		m_heroTabStateCtrl.SetToUIStateExtra("Activate", p2: true, p3: false);
	}

	private void RefreshHeroListView(bool p1 = true, bool p2 = false)
	{
		if (p2)
		{
			for (int i = 0; i < m_heroItemList.Count; i++)
			{
				m_heroItemList.get_Item(i).UpdateUIState();
				m_heroItemList.get_Item(i).UpdateForbidden(!IsReinforceTab(m_currTeamTab));
			}
		}
		else
		{
			m_heroScrollView.totalCount = ((m_currTeamTab == PeakArenaBuildTeamUIController.TeamTab.MyTeam || m_currTeamTab == PeakArenaBuildTeamUIController.TeamTab.MyTeamPlus) ? m_myHeroFilterList.Count : m_reinforceFilterList.Count);
			m_heroScrollView.RefillCells((!p1) ? m_heroScrollView.StartItemIndex : 0, p1);
			m_emptyTxtGo.SetActiveSafely(m_heroScrollView.totalCount == 0);
		}
	}

	private void ParseIntent(UIIntentCustom p1)
	{
		m_currTeamTab = PeakArenaBuildTeamUIController.TeamTab.MyTeam;
		m_currSortType = PeakArenaBuildTeamUIController.HeroSortType.Power;
		m_currTeamType = PeakArenaBuildTeamUIController.TeamType.Normal;
		m_closeOtherTeam = false;
		if (p1.TryGetParam("TeamTab", out var p2) && (PeakArenaBuildTeamUIController.TeamTab)p2 != PeakArenaBuildTeamUIController.TeamTab.None)
		{
			m_currTeamTab = (PeakArenaBuildTeamUIController.TeamTab)p2;
		}
		if (p1.TryGetParam("SortType", out p2))
		{
			m_currSortType = (PeakArenaBuildTeamUIController.HeroSortType)p2;
		}
		if (p1.TryGetParam("TeamType", out p2))
		{
			m_currTeamType = (PeakArenaBuildTeamUIController.TeamType)p2;
		}
		if (p1.TryGetParam("CloseOther", out p2))
		{
			m_closeOtherTeam = (bool)p2;
		}
	}

	private void UpdateData()
	{
		int key = 0;
		CharFiltrateInfo charFiltrateInfo = m_heroFiltrateDic.get_Item(key);
		m_filterBtnState.SetToUIStateExtra(charFiltrateInfo.HasValue() ? "Orange" : "Blue", p2: true);
		m_myHeroList.Clear();
		m_myHeroFilterList.Clear();
		m_reinforceList.Clear();
		m_reinforceFilterList.Clear();
		foreach (StaticActor value in Singleton<EquipSeparatorDataManager>.Instance.GetAllActors().Values)
		{
			if (value != null)
			{
				PeakArenaBuildTeamUIController.PoolHeroUIData poolHeroUIData = new PeakArenaBuildTeamUIController.PoolHeroUIData();
				poolHeroUIData.sActor = value;
				poolHeroUIData.showInfo = new CharacterShowInfo(value, p2: true);
				poolHeroUIData.team = PeakArenaBuildTeamUIController.TeamTab.None;
				if (PeakArenaUtils.CheckBoxExclusive(value._0024IJC(), 0))
				{
					m_myHeroList.Add(poolHeroUIData);
				}
				if (value._0024aiC().Any() && PeakArenaUtils.CheckBoxExclusive(0, value._0024aiC().First()))
				{
					m_reinforceList.Add(poolHeroUIData);
				}
			}
		}
		SortHeroPool();
		UpdateFilterListData(m_myHeroList, m_myHeroFilterList, charFiltrateInfo);
		UpdateFilterListData(m_reinforceList, m_reinforceFilterList, charFiltrateInfo);
		m_myTeamList.Clear();
		m_reinforceTeamList.Clear();
		List<int> p = null;
		List<int> p2 = null;
		if (!m_useSaveData)
		{
			GSPVPLobbyInfo gSPVPLobbyInfo = GameStaticVar.gamePlayer._0024vDe();
			p = gSPVPLobbyInfo._0024VKb(CurrBattleTeamCnf.ID);
			p2 = gSPVPLobbyInfo._0024wKb(CurrBattleTeamCnf.ID);
		}
		FillTeam(p, m_tempChooseTeamHeroes4NormalTeam[0], PeakArenaBuildTeamUIController.TeamTab.MyTeam);
		FillTeam(p2, m_tempChooseTeamHeroes4NormalTeam[1], PeakArenaBuildTeamUIController.TeamTab.ReinforceTeam);
	}

	private void UpdatePlusData()
	{
		m_myHeroList.Clear();
		m_myHeroFilterList.Clear();
		m_reinforceList.Clear();
		m_reinforceFilterList.Clear();
		int key = 1;
		CharFiltrateInfo charFiltrateInfo = m_heroFiltrateDic.get_Item(key);
		m_filterBtnState.SetToUIStateExtra(charFiltrateInfo.HasValue() ? "Orange" : "Blue", p2: true);
		foreach (StaticActor value in Singleton<EquipSeparatorDataManager>.Instance.GetAllActors().Values)
		{
			if (value != null)
			{
				PeakArenaBuildTeamUIController.PoolHeroUIData poolHeroUIData = new PeakArenaBuildTeamUIController.PoolHeroUIData();
				poolHeroUIData.sActor = value;
				poolHeroUIData.showInfo = new CharacterShowInfo(value, p2: true);
				poolHeroUIData.team = PeakArenaBuildTeamUIController.TeamTab.None;
				if (PeakArenaUtils.CheckBoxExclusive(value._0024IJC(), 0))
				{
					m_myHeroList.Add(poolHeroUIData);
				}
				if (value._0024aiC().Any() && PeakArenaUtils.CheckBoxExclusive(0, value._0024aiC().First()))
				{
					m_reinforceList.Add(poolHeroUIData);
				}
			}
		}
		SortHeroPool();
		UpdateFilterListData(m_myHeroList, m_myHeroFilterList, charFiltrateInfo);
		UpdateFilterListData(m_reinforceList, m_reinforceFilterList, charFiltrateInfo);
		m_myTeamList.Clear();
		m_reinforceTeamList.Clear();
		List<int> p = null;
		List<int> p2 = null;
		if (!m_useSaveData)
		{
			GSPVPLobbyInfo gSPVPLobbyInfo = GameStaticVar.gamePlayer._0024vDe();
			p = gSPVPLobbyInfo._0024VKb(CurrBattleTeamCnf.ID);
			p2 = gSPVPLobbyInfo._0024wKb(CurrBattleTeamCnf.ID);
		}
		FillTeam(p, m_tempChooseTeamHeroes4PlusTeam[0], PeakArenaBuildTeamUIController.TeamTab.MyTeamPlus);
		FillTeam(p2, m_tempChooseTeamHeroes4PlusTeam[1], PeakArenaBuildTeamUIController.TeamTab.ReinforceTeamPlus);
	}

	private void FillTeam(List<int> p1, List<int> p2, PeakArenaBuildTeamUIController.TeamTab p3)
	{
		bool flag = false;
		if (p1.IsNullOrEmpty())
		{
			p1 = p2;
			flag = true;
		}
		if (p1.IsNullOrEmpty())
		{
			return;
		}
		for (int i = 0; i < p1.Count; i++)
		{
			int p4 = p1.get_Item(i);
			if (!flag && IsReinforceTab(p3))
			{
				p4 = ReinforceHelper._0024tVb(p4);
			}
			HeroJoinTeam(p4, p3);
		}
	}

	private void UpdateFilterListData(List<PeakArenaBuildTeamUIController.PoolHeroUIData> p1, List<PeakArenaBuildTeamUIController.PoolHeroUIData> p2, CharFiltrateInfo p3)
	{
		foreach (PeakArenaBuildTeamUIController.PoolHeroUIData item in p1)
		{
			if (p3.FiltrateChar(item.sActor))
			{
				p2.Add(item);
			}
		}
	}

	private bool HeroJoinTeam(int p1, PeakArenaBuildTeamUIController.TeamTab p2)
	{
		if (p1 == 0)
		{
			return false;
		}
		PeakArenaBuildTeamUIController.PoolHeroUIData poolHeroUIData = FindHero(p1);
		if (poolHeroUIData == null || poolHeroUIData.sActor == null)
		{
			return false;
		}
		List<PeakArenaBuildTeamUIController.TeamHeroUIData> list = null;
		switch (p2)
		{
		case PeakArenaBuildTeamUIController.TeamTab.MyTeam:
		case PeakArenaBuildTeamUIController.TeamTab.MyTeamPlus:
			list = m_myTeamList;
			break;
		case PeakArenaBuildTeamUIController.TeamTab.ReinforceTeam:
		case PeakArenaBuildTeamUIController.TeamTab.ReinforceTeamPlus:
			list = m_reinforceTeamList;
			break;
		}
		if (list != null)
		{
			PeakArenaBuildTeamUIController.TeamHeroUIData teamHeroUIData = new PeakArenaBuildTeamUIController.TeamHeroUIData();
			teamHeroUIData.sActor = poolHeroUIData.sActor;
			teamHeroUIData.source = PeakArenaBuildTeamUIController.HeroTab.MyHero;
			poolHeroUIData.team = p2;
			list.Add(teamHeroUIData);
			return true;
		}
		return false;
	}

	private bool IsHeroLeaveTeam(int p1)
	{
		if (p1 == 0)
		{
			return false;
		}
		List<PeakArenaBuildTeamUIController.TeamHeroUIData> list = null;
		switch (m_currTeamTab)
		{
		case PeakArenaBuildTeamUIController.TeamTab.MyTeam:
		case PeakArenaBuildTeamUIController.TeamTab.MyTeamPlus:
			list = m_myTeamList;
			break;
		case PeakArenaBuildTeamUIController.TeamTab.ReinforceTeam:
		case PeakArenaBuildTeamUIController.TeamTab.ReinforceTeamPlus:
			list = m_reinforceTeamList;
			break;
		}
		if (list.IsNullOrEmpty())
		{
			return true;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).sActor != null && list.get_Item(i).sActor._0024IJC() == p1)
			{
				PeakArenaBuildTeamUIController.PoolHeroUIData poolHeroUIData = FindHero(p1);
				list.RemoveAt(i);
				if (poolHeroUIData != null)
				{
					poolHeroUIData.team = PeakArenaBuildTeamUIController.TeamTab.None;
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
		case PeakArenaBuildTeamUIController.HeroSortType.Power:
			m_myHeroList.Sort(HeroCompare);
			break;
		case PeakArenaBuildTeamUIController.HeroSortType.Rarity:
			m_myHeroList.Sort(HeroCompare);
			break;
		case PeakArenaBuildTeamUIController.HeroSortType.Level:
			m_myHeroList.Sort(HeroCompare);
			break;
		}
	}

	private int HeroCompare(PeakArenaBuildTeamUIController.PoolHeroUIData p1, PeakArenaBuildTeamUIController.PoolHeroUIData p2)
	{
		int num = Mathf.Clamp(p2.sActor._0024WgC() - p1.sActor._0024WgC(), -1, 1);
		int num2 = Mathf.Clamp(p2.sActor._0024xgC() - p1.sActor._0024xgC(), -1, 1);
		int num3 = (int)p2.sActor._0024aGC();
		if (CharacterUtil.IsURLCollectionChr(p2.sActor._0024IJC()))
		{
			num3++;
		}
		int num4 = (int)p1.sActor._0024aGC();
		if (CharacterUtil.IsURLCollectionChr(p1.sActor._0024IJC()))
		{
			num4++;
		}
		int num5 = Mathf.Clamp(num3 - num4, -1, 1);
		int num6 = Mathf.Clamp(p2.sActor._0024AKC() - p1.sActor._0024AKC(), -1, 1);
		int num7 = Mathf.Clamp(p2.sActor._0024IJC() - p1.sActor._0024IJC(), -1, 1);
		int num8 = Mathf.Clamp(p2.sActor._0024XgC() - p1.sActor._0024XgC(), -1, 1);
		int num9 = Mathf.Clamp(p2.sActor._0024ZgC() - p1.sActor._0024ZgC(), -1, 1);
		int num10 = Mathf.Clamp(((p1.sActor._0024qMD() != StaticActorSourceFromType.ESKongFu) ? 1 : 0) - ((p2.sActor._0024qMD() != StaticActorSourceFromType.ESKongFu) ? 1 : 0), -1, 1) << 20;
		num = ((m_currSortType == PeakArenaBuildTeamUIController.HeroSortType.Level) ? (num << 19) : (num << 7));
		num2 <<= 6;
		num5 = ((m_currSortType == PeakArenaBuildTeamUIController.HeroSortType.Rarity) ? (num5 << 19) : (num5 << 5));
		num8 <<= 4;
		num9 <<= 3;
		num6 = ((m_currSortType == PeakArenaBuildTeamUIController.HeroSortType.Power) ? (num6 << 19) : (num6 << 2));
		num7 <<= 1;
		return Mathf.Clamp(num10 + num + num2 + num5 + num8 + num9 + num6 + num7, -1, 1);
	}

	private int GetTeamNum(PeakArenaBuildTeamUIController.TeamTab p1)
	{
		switch (p1)
		{
		case PeakArenaBuildTeamUIController.TeamTab.MyTeam:
		case PeakArenaBuildTeamUIController.TeamTab.MyTeamPlus:
			return m_myTeamList.Count;
		case PeakArenaBuildTeamUIController.TeamTab.ReinforceTeam:
		case PeakArenaBuildTeamUIController.TeamTab.ReinforceTeamPlus:
			return m_reinforceTeamList.Count;
		default:
			return 0;
		}
	}

	private bool CheckTeamHasThisHero(PeakArenaBuildTeamUIController.TeamTab p1, int p2)
	{
		switch (p1)
		{
		case PeakArenaBuildTeamUIController.TeamTab.MyTeam:
		case PeakArenaBuildTeamUIController.TeamTab.MyTeamPlus:
			return m_myTeamList.Exists((PeakArenaBuildTeamUIController.TeamHeroUIData teamHeroUIData) => teamHeroUIData.sActor != null && teamHeroUIData.sActor._0024IJC() == p2);
		case PeakArenaBuildTeamUIController.TeamTab.ReinforceTeam:
		case PeakArenaBuildTeamUIController.TeamTab.ReinforceTeamPlus:
			return m_reinforceTeamList.Exists((PeakArenaBuildTeamUIController.TeamHeroUIData teamHeroUIData) => teamHeroUIData.sActor != null && teamHeroUIData.sActor._0024IJC() == p2);
		default:
			return false;
		}
	}

	private PeakArenaBuildTeamUIController.PoolHeroUIData FindHero(int p1)
	{
		switch (m_currTeamTab)
		{
		case PeakArenaBuildTeamUIController.TeamTab.MyTeam:
		case PeakArenaBuildTeamUIController.TeamTab.MyTeamPlus:
			return m_myHeroList.Find((PeakArenaBuildTeamUIController.PoolHeroUIData poolHeroUIData) => poolHeroUIData.sActor != null && poolHeroUIData.sActor._0024IJC() == p1);
		case PeakArenaBuildTeamUIController.TeamTab.ReinforceTeam:
		case PeakArenaBuildTeamUIController.TeamTab.ReinforceTeamPlus:
			return m_reinforceList.Find((PeakArenaBuildTeamUIController.PoolHeroUIData poolHeroUIData) => poolHeroUIData.sActor != null && poolHeroUIData.sActor._0024IJC() == p1);
		default:
			return null;
		}
	}

	private bool IsTeamFull(PeakArenaBuildTeamUIController.TeamTab p1)
	{
		switch (m_currTeamTab)
		{
		case PeakArenaBuildTeamUIController.TeamTab.MyTeam:
		case PeakArenaBuildTeamUIController.TeamTab.MyTeamPlus:
			return m_myTeamList.Count >= CurrBattleTeamCnf.MaxTeamMember;
		case PeakArenaBuildTeamUIController.TeamTab.ReinforceTeam:
		case PeakArenaBuildTeamUIController.TeamTab.ReinforceTeamPlus:
			return m_reinforceTeamList.Count >= ConstDefine.ReinforceHeroNum;
		default:
			return false;
		}
	}

	private bool CanSave(bool p1 = false)
	{
		if (!PVPLobbyUtils.IsFuncOpen(p1))
		{
			return false;
		}
		List<int> chooseTeamHeroIds = GetChooseTeamHeroIds();
		if (chooseTeamHeroIds.Count != CurrBattleTeamCnf.MaxTeamMember)
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CanntSaveForNotFull);
			}
			return false;
		}
		GSPVPLobbyInfo gSPVPLobbyInfo = GameStaticVar.gamePlayer._0024vDe();
		List<int> list = gSPVPLobbyInfo._0024VKb(CurrBattleTeamCnf.ID);
		int num = list?.Count ?? 0;
		int num2 = chooseTeamHeroIds?.Count ?? 0;
		bool flag = num != num2;
		if (!flag)
		{
			bool flag2 = true;
			foreach (int item in chooseTeamHeroIds)
			{
				flag2 &= list.Contains(item);
				if (!flag2)
				{
					flag = true;
					break;
				}
			}
		}
		List<int> list2 = new List<int>();
		if (!flag)
		{
			List<int> list3 = gSPVPLobbyInfo._0024wKb(CurrBattleTeamCnf.ID);
			flag = m_reinforceTeamList.Count != list3.Count;
			if (!flag)
			{
				for (int i = 0; i < list3.Count; i++)
				{
					int num3 = m_reinforceTeamList.get_Item(i).sActor._0024aiC().First();
					list2.Add(num3);
					if (list3.get_Item(i) != num3)
					{
						flag = true;
						break;
					}
				}
			}
		}
		bool flag3 = GameStaticVar.gamePlayer._0024VDe(CurrBattleTeamCnf.ID, chooseTeamHeroIds, list2, out var p2);
		if (!p1)
		{
			return flag & flag3;
		}
		if (!flag3)
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
			return false;
		}
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SaveSuccess);
		return true;
	}

	private void OnFilterBtnClick(UIControllerBase p1)
	{
		OnFilterClick(m_currTeamType);
	}

	private void OnFilterClick(PeakArenaBuildTeamUIController.TeamType p1)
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
		CharFiltrateInfo p2 = m_heroFiltrateDic.get_Item((int)p1);
		CharacterFiltrateUITask.StartUITask(null, p2, m_filtrateTypeList, OnFilterBack);
	}

	private void OnFilterBack()
	{
		m_useSaveData = true;
		if (m_currTeamType == PeakArenaBuildTeamUIController.TeamType.Normal)
		{
			UpdateData();
		}
		else
		{
			UpdatePlusData();
		}
		RefreshHeroListView();
		m_useSaveData = false;
	}

	public bool IsReinforceTab(PeakArenaBuildTeamUIController.TeamTab p1)
	{
		if (p1 != PeakArenaBuildTeamUIController.TeamTab.ReinforceTeam)
		{
			return p1 == PeakArenaBuildTeamUIController.TeamTab.ReinforceTeamPlus;
		}
		return true;
	}
}
