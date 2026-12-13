using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Guild.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GuildBuildTeamUITask(string _1) : UITask(typeof(GuildBuildTeamUITask).Name)
{
	public class GuildBuildTeamHeroUIData
	{
		public StaticActor sActor;

		public int teamIndex;

		public bool isCold;

		public GuildBuildHeroPoolItemUIController controller;
	}

	public enum HeroSortDirType
	{
		Up,
		Down,
		End
	}

	private enum ETaskPiplineState
	{
		RefreshTeam,
		RefreshPool,
		End
	}

	private int m_maxTeamNum;

	private int m_maxHeroNum;

	private int m_currTeamIndex = 1;

	private int m_currHeroId;

	private List<GuildBuildTeamHeroUIData> m_poolHerosSortedList = new List<GuildBuildTeamHeroUIData>();

	private Dictionary<int, GuildBuildTeamHeroUIData> m_poolHerosList = new Dictionary<int, GuildBuildTeamHeroUIData>();

	private List<ConfigDataBattleAssistInfo> m_currBattleAssistList = new List<ConfigDataBattleAssistInfo>();

	private List<ConfigDataBattleAssistInfo> m_currBattleAssistNotActivityList = new List<ConfigDataBattleAssistInfo>();

	private List<List<GuildBuildTeamHeroUIData>> m_teamsHeroLists = new List<List<GuildBuildTeamHeroUIData>>();

	private List<GuildBuildTeamHeroUIData> m_currTeamHeroList = new List<GuildBuildTeamHeroUIData>();

	private List<GuildBuildTeamHeroUIData> m_dataNeedUpdate = new List<GuildBuildTeamHeroUIData>();

	private CharacterSortType m_currentSortType = CharacterSortType.Power;

	private HeroSortDirType m_currentSortDirType = HeroSortDirType.Down;

	private GuildBuildTeamMainUIController m_mainUIController;

	private PeakArenaHeroDetailsUIController m_detailUIController;

	private CharacterSelectSkillUIController m_characterSelectSkillUICtrl;

	private LayerDesc[] m_layerDescArray = new LayerDesc[3]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "UnionBattleTeamEditUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionBattlePrefab_ABS/UnionBattleTeamEditUIPrefab.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "UnionBattleBuildTeamHeroDetailsUILayer",
			m_layerResPath = ConstDefine.m_peakArenaHeroDetailsResPath
		},
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "UnionBattleCharacterSkillSelect",
			m_layerResPath = ConstDefine.m_selectSkillResPath
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[3]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "UnionBattleTeamEditUILayer",
			m_attachPath = "./",
			m_ctrlName = "GuildBuildTeamMainUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuildBuildTeamMainUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "UnionBattleBuildTeamHeroDetailsUILayer",
			m_attachPath = "./",
			m_ctrlName = "PeakArenaHeroDetailsUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PeakArenaHeroDetailsUIController")
		},
		new UIControllerDesc
		{
			m_ctrlName = "CharacterSelectSkillUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterSelectSkillUIController"),
			m_attachLayerName = "UnionBattleCharacterSkillSelect"
		}
	};

	private const string CParamSelectIndex = "selectIndex";

	private const string CParamPageType = "pageType";

	private ProjectUPlayerContext playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	private IGuild Guild
	{
		get
		{
			if (playerContext != null && playerContext.GamePlayer != null && playerContext.GamePlayer._0024HSd() != null)
			{
				return playerContext.GamePlayer._0024HSd();
			}
			MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildBeKickoutHint), () =>
			{
				OnCloseButtonClick(null);
			});
			return null;
		}
	}

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static GuildBuildTeamUITask StartTask(UIIntent _1, int _1 = 0)
	{
		if (!GuildBattleMainUIUtil.IsGuildBattleValid())
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(GuildBuildTeamUITask).Name);
		if (_1 >= 0)
		{
			uIIntentReturnable.SetParam("selectIndex", _1);
		}
		return UIManager.Instance.StartUITask(uIIntentReturnable, true) as GuildBuildTeamUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1);
		return base.OnStart(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1);
		return base.OnNewIntent(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1);
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (Guild != null)
		{
			m_maxHeroNum = Guild._0024wWc();
			m_maxTeamNum = Guild._0024VWc();
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_currentSortDirType = HeroSortDirType.Down;
			m_currentSortType = CharacterSortType.Power;
			UpdateHeroPoolData();
		}
		if (IsNeedUpdateState(ETaskPiplineState.RefreshPool))
		{
			SortHeroPool();
		}
		UpdateTeamHeroData();
		UpdateTeamIndex();
		m_currTeamHeroList = m_teamsHeroLists.get_Item(m_currTeamIndex);
		UpdateAssistInfo(m_currTeamHeroList);
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		foreach (IStaticActor item in GameStaticVar.gamePlayer._0024AhD())
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(item._0024QeC());
			if (configDataCharacterInfo != null)
			{
				CollectSprite(m_assets, configDataCharacterInfo.GetCharacterCircleHeadIconPath(configDataCharacterInfo.CharacterShowId));
			}
		}
		return m_assets;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		for (int i = 0; i < m_layerArray.Length; i++)
		{
			UIUtility.SetLayerProperty(m_layerArray[i], 100);
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AddUIEventListener();
	}

	protected override void ClearAllContextAndRes()
	{
		RemoveUIEventListener();
		base.ClearAllContextAndRes();
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		AddLogicEventListener();
	}

	protected override void UnregisterPlayerContextEvents()
	{
		RemoveLogicEventListener();
		base.UnregisterPlayerContextEvents();
	}

	protected override void UpdateView()
	{
		m_mainUIController.RefreshInfo(m_maxTeamNum, m_maxHeroNum);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainUIController.CreateShowPanelState(_1: true));
			m_mainUIController.InitSideButtonSelected(m_currTeamIndex);
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume || IsNeedUpdateState(ETaskPiplineState.RefreshPool))
		{
			m_mainUIController.RefreshHeroPoolSortState(m_currentSortType, m_currentSortDirType, m_poolHerosSortedList);
		}
		UpdateHeroController();
		m_mainUIController.RefreshTeamList(m_currTeamHeroList);
		m_mainUIController.RefreshBattleAssist(m_currBattleAssistList, m_currBattleAssistNotActivityList);
		m_mainUIController.RefreshTeamToggles();
		if (m_currHeroId != 0)
		{
			OnTeamHeroItemCheckItemClick(m_currHeroId);
			m_currHeroId = 0;
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnBattleAssistDetailMaseClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainUIController.OpenOrCloseBattleAssistDetailTip(_1: false), _1: true, delegate
		{
			m_mainUIController.m_assistDetailUICtrl.ShowOrHideAssistDetailPanel(false, false);
		});
	}

	private void OnBattleAssistItemClick(GuildBuildTeamBattleAssistItemUIController _1)
	{
		if (!(_1 != null) || _1.m_assistInfo == null)
		{
			return;
		}
		PlayUIProcess(m_mainUIController.OpenOrCloseBattleAssistDetailTip(_1: true), _1: true, delegate
		{
			m_mainUIController.m_assistDetailUICtrl.ShowOrHideAssistDetailPanel(true, false);
			List<int> list = new List<int>();
			foreach (GuildBuildTeamHeroUIData currTeamHero in m_currTeamHeroList)
			{
				list.Add(currTeamHero.sActor._0024QeC());
			}
			m_mainUIController.m_assistDetailUICtrl.UpdateInfo(_1.m_assistInfo.ID, _1: false, list);
		});
	}

	private void OnLevelButtonClick(UIControllerBase _1)
	{
		m_currentSortType = (CharacterSortType)((int)(m_currentSortType + 1) % 6);
		UpdateState(ETaskPiplineState.RefreshPool);
		StartUpdatePipeLine();
	}

	private void OnSortButtonClick(UIControllerBase _1)
	{
		m_currentSortDirType = (HeroSortDirType)((int)(m_currentSortDirType + 1) % 2);
		UpdateState(ETaskPiplineState.RefreshPool);
		StartUpdatePipeLine();
	}

	private void OnAutoButtonClick(UIControllerBase _1)
	{
		if (m_teamsHeroLists.get_Item(m_currTeamIndex).Count == m_maxHeroNum)
		{
			return;
		}
		if (Guild.GetExpeditionTeam(m_currTeamIndex) != null && Guild.GetExpeditionTeam(m_currTeamIndex).ColdState)
		{
			CommonUtility.ShowErrorCodeStringInfo(8104);
			return;
		}
		int count = m_teamsHeroLists.get_Item(m_currTeamIndex).Count;
		int num = m_maxHeroNum - count;
		int num2 = 0;
		List<int> list = new List<int>();
		List<GuildBuildTeamHeroUIData> currDatas = new List<GuildBuildTeamHeroUIData>();
		foreach (GuildBuildTeamHeroUIData item in m_teamsHeroLists.get_Item(m_currTeamIndex))
		{
			list.Add(item.sActor._0024QeC());
			currDatas.Add(item);
		}
		List<GuildBuildTeamHeroUIData> list2 = new List<GuildBuildTeamHeroUIData>(m_poolHerosSortedList);
		list2.Sort(SortByPower);
		foreach (GuildBuildTeamHeroUIData item2 in list2)
		{
			if (num2 < num)
			{
				if (item2.teamIndex < 0)
				{
					currDatas.Add(item2);
					list.Add(item2.sActor._0024QeC());
					num2++;
				}
				continue;
			}
			break;
		}
		GuildBuildTeamSaveNetTask guildBuildTeamSaveNetTask = new GuildBuildTeamSaveNetTask(m_currTeamIndex, list);
		guildBuildTeamSaveNetTask.EventOnStop += (Task task) =>
		{
			GuildBuildTeamSaveNetTask guildBuildTeamSaveNetTask2 = task as GuildBuildTeamSaveNetTask;
			if (guildBuildTeamSaveNetTask2 != null && guildBuildTeamSaveNetTask2.Result == 0)
			{
				foreach (GuildBuildTeamHeroUIData item3 in currDatas)
				{
					item3.teamIndex = m_currTeamIndex;
					if (!m_dataNeedUpdate.Contains(item3))
					{
						m_dataNeedUpdate.Add(item3);
					}
				}
				UpdateState(ETaskPiplineState.RefreshTeam);
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(guildBuildTeamSaveNetTask2.Result);
			}
		};
		guildBuildTeamSaveNetTask.Start();
	}

	private void OnClearButtonClick(UIControllerBase _1)
	{
		if (m_teamsHeroLists.get_Item(m_currTeamIndex).Count == 0)
		{
			return;
		}
		if (Guild.GetExpeditionTeam(m_currTeamIndex) != null && Guild.GetExpeditionTeam(m_currTeamIndex).ColdState)
		{
			CommonUtility.ShowErrorCodeStringInfo(8104);
			return;
		}
		GuildBuildTeamSaveNetTask guildBuildTeamSaveNetTask = new GuildBuildTeamSaveNetTask(m_currTeamIndex, new List<int>());
		guildBuildTeamSaveNetTask.EventOnStop += (Task task) =>
		{
			GuildBuildTeamSaveNetTask guildBuildTeamSaveNetTask2 = task as GuildBuildTeamSaveNetTask;
			if (guildBuildTeamSaveNetTask2 != null && guildBuildTeamSaveNetTask2.Result == 0)
			{
				foreach (GuildBuildTeamHeroUIData item in m_teamsHeroLists.get_Item(m_currTeamIndex))
				{
					item.teamIndex = -1;
					if (!m_dataNeedUpdate.Contains(item))
					{
						m_dataNeedUpdate.Add(item);
					}
				}
				m_teamsHeroLists.get_Item(m_currTeamIndex).Clear();
				UpdateState(ETaskPiplineState.RefreshTeam);
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(guildBuildTeamSaveNetTask2.Result);
			}
		};
		guildBuildTeamSaveNetTask.Start();
	}

	private void OnCloseButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainUIController.CreateShowPanelState(_1: false), _1: true, delegate
		{
			Pause();
			if (m_currIntent is UIIntentReturnable { PrevTaskIntent: not null } uIIntentReturnable && uIIntentReturnable.PrevTaskIntent.TargetTaskName == GuildBattleAttackUITask.TaskName)
			{
				GuildBattleAttackUITask.ReturnToUITask(uIIntentReturnable.PrevTaskIntent);
			}
			else
			{
				ReturnPrevUITask();
			}
		});
	}

	private void OnSideToggleItemClick(GuildBuildSideToggleButtonUIController _1)
	{
		if (_1.Index < 0 && _1.Index >= m_maxTeamNum)
		{
			CommonUtility.ShowErrorCodeStringInfo(8105);
		}
		else if (Guild.GetExpeditionTeam(_1.Index) != null && Guild.GetExpeditionTeam(_1.Index).ColdState)
		{
			CommonUtility.ShowErrorCodeStringInfo(8104);
		}
		else if (_1 != null && _1.Index != m_currTeamIndex)
		{
			m_mainUIController.RefreshSideButtonUnSelected(m_currTeamIndex);
			m_currTeamIndex = _1.Index;
			m_mainUIController.RefreshSideButtonSelected(m_currTeamIndex);
			OnBattleAssistDetailMaseClick(_1);
		}
		StartUpdatePipeLine();
	}

	private void OnHeroPoolItemClick(GuildBuildHeroPoolItemUIController _1)
	{
		GuildBuildTeamHeroUIData data = _1.m_data;
		if (data.isCold)
		{
			CommonUtility.ShowErrorCodeStringInfo(8104);
		}
		else if (data.teamIndex == m_currTeamIndex)
		{
			TeamRemoveHero(m_currTeamIndex, data);
		}
		else
		{
			if (m_currTeamHeroList.Count >= m_maxHeroNum)
			{
				return;
			}
			if (data.teamIndex >= 0)
			{
				MessageBox.Show(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildBuildTeamSwitchTip), ConfigDataUtils._0024kGb(data.sActor._0024mGd().NameStrKey), UIUtility.GetComplexChineseNumber(data.teamIndex + 1)), () =>
				{
					TeamSwitchHero(data.teamIndex, m_currTeamIndex, data);
				}, () =>
				{
				});
			}
			else
			{
				TeamAddHero(m_currTeamIndex, data);
			}
		}
	}

	private void OnTeamHeroItemAddItemClick(GuildBuildTeamHeroItemUIController _1)
	{
	}

	private void OnTeamHeroItemHeroItemClick(GuildBuildTeamHeroItemUIController _1)
	{
		TeamRemoveHero(m_currTeamIndex, _1.m_data);
	}

	private void OnTeamHeroItemLockItemClick(GuildBuildTeamHeroItemUIController _1)
	{
		CommonUtility.ShowErrorCodeStringInfo(8102);
	}

	private void OnTeamHeroItemCheckItemClick(GuildBuildTeamHeroItemUIController _1)
	{
		OnTeamHeroItemCheckItemClick(_1.m_data.sActor._0024QeC());
	}

	private void OnTeamHeroItemCheckItemClick(int _1)
	{
		if (_1 != 0)
		{
			Debug.Log("查看角色详情： " + _1);
			List<int> list = null;
			if (GodDemonUIUtil.IsGodDemon(_1))
			{
				list = GetCurrTeamForumlationIds();
			}
			SceneManager.Instance.PushLayer(m_layerArray[1]);
			m_detailUIController.RefreshView(_1, _1: false, CharacterDetailDataType.Normal, list);
			PlayUIProcess(m_detailUIController.GetUIProcess(_1: true));
		}
	}

	private void OnHeroDetailsCloseBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_detailUIController.GetUIProcess(_1: false), _1: true, delegate
		{
			SceneManager.Instance.PopLayer(m_layerArray[1]);
		});
	}

	private void OnEventHeroDetailsChangeSkill(int _1, bool _1)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ChangeSkillInUI) && _1 != 0 && m_playerContext.GamePlayer._0024ahD(_1) is StaticActor staticActor)
		{
			SceneManager.Instance.PushLayer(m_layerArray[2]);
			m_characterSelectSkillUICtrl.UpdateCharacterView(new CharacterShowInfo(staticActor, _1: true));
		}
	}

	private void OnEventCloseCharacterSelectSkill()
	{
		SceneManager.Instance.PopLayer(m_layerArray[2]);
	}

	private void OnEventCharacterSkillSelect(int _1, int _1, bool _1, bool _1, string _1)
	{
		m_detailUIController.RefreshOnPropertyChanged();
		if (m_playerContext.GamePlayer._0024ahD(_1) is StaticActor staticActor)
		{
			m_characterSelectSkillUICtrl.UpdateCharacterView(new CharacterShowInfo(staticActor, _1: true));
		}
	}

	private void OnEventHeroDetailsChangeWeapon(int _1, bool _1)
	{
		if (_1 != 0 && GameStaticVar.gamePlayer._0024ahD(_1) is StaticActor staticActor)
		{
			(m_currIntent as UIIntentCustom).SetParam("pageType", staticActor._0024QeC());
			SceneManager.Instance.PopLayer(m_layerArray[1]);
			Pause();
			SoulInsertUITask.StartTask(staticActor._0024fid(), 0, m_currIntent, false);
		}
	}

	private void OnEventHeroDetailsChangeEquipment(int _1, bool _1)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EquipEnhance) && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EquipEnhantment) && _1 != 0)
		{
			StaticActor staticActor = m_playerContext.GamePlayer._0024ahD(_1) as StaticActor;
			CharacterEquipInfo characterEquipInfo = staticActor?._0024bhd(CharacterEquipType.CharacterEquipType_Cuirass);
			if (characterEquipInfo != null)
			{
				(m_currIntent as UIIntentCustom).SetParam("pageType", staticActor._0024QeC());
				SceneManager.Instance.PopLayer(m_layerArray[1]);
				Pause();
				CharacterEquipForgeUITask.StartTask(_1, characterEquipInfo, m_currIntent, CharacterEquipForgeUITask.ForgePanelMode.Enchante, false);
			}
		}
	}

	private void InitDataFromUIIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_currTeamIndex = uIIntentCustom.GetStructParam<int>("selectIndex");
			m_currHeroId = uIIntentCustom.GetStructParam<int>("pageType");
		}
	}

	private void AddUIEventListener()
	{
		m_mainUIController = m_uiCtrlArray[0] as GuildBuildTeamMainUIController;
		if ((bool)m_mainUIController)
		{
			m_mainUIController.SetButtonClickListener("m_autoButtonEx", OnAutoButtonClick);
			m_mainUIController.SetButtonClickListener("m_clearButtonEx", OnClearButtonClick);
			m_mainUIController.SetButtonClickListener("m_closeButtonEx", OnCloseButtonClick);
			m_mainUIController.SetButtonClickListener("m_blackImageButtonEx", OnCloseButtonClick);
			m_mainUIController.SetButtonClickListener("m_levelButtonEx", OnLevelButtonClick);
			m_mainUIController.SetButtonClickListener("m_sortButtonEx", OnSortButtonClick);
			m_mainUIController.SetButtonClickListener("m_battleAssistDetailMaskButtonEx", OnBattleAssistDetailMaseClick);
			m_mainUIController.RegisterActions();
			m_mainUIController.EventOnTeamHeroItemAddItemClick = OnTeamHeroItemAddItemClick;
			m_mainUIController.EventOnTeamHeroItemHeroItemClick = OnTeamHeroItemHeroItemClick;
			m_mainUIController.EventOnTeamHeroItemLockItemClick = OnTeamHeroItemLockItemClick;
			m_mainUIController.EventOnTeamHeroItemCheckItemClick = OnTeamHeroItemCheckItemClick;
			m_mainUIController.EventOnSideToggleItemClick = OnSideToggleItemClick;
			m_mainUIController.EventOnHeroPoolItemClick = OnHeroPoolItemClick;
			m_mainUIController.EventOnBattleAssistItemClick = OnBattleAssistItemClick;
		}
		m_detailUIController = m_uiCtrlArray[1] as PeakArenaHeroDetailsUIController;
		if ((bool)m_detailUIController)
		{
			m_detailUIController.SetButtonClickListener("m_closeBtn", OnHeroDetailsCloseBtnClick);
			m_detailUIController.EventOnSkillChangeClick = OnEventHeroDetailsChangeSkill;
			m_detailUIController.EventOnWeaponChangeClick = OnEventHeroDetailsChangeWeapon;
			m_detailUIController.EventOnEquipmentChangeClick = OnEventHeroDetailsChangeEquipment;
			m_detailUIController.EventOnHunLianSlotClick = OnHunLianClickCb;
		}
		m_characterSelectSkillUICtrl = m_uiCtrlArray[2] as CharacterSelectSkillUIController;
		if ((bool)m_characterSelectSkillUICtrl)
		{
			m_characterSelectSkillUICtrl.EventOnClose += OnEventCloseCharacterSelectSkill;
			m_characterSelectSkillUICtrl.EventOnHeroSkillsSelect += OnEventCharacterSkillSelect;
		}
	}

	private void RemoveUIEventListener()
	{
		m_mainUIController = m_uiCtrlArray[0] as GuildBuildTeamMainUIController;
		if ((bool)m_mainUIController)
		{
			m_mainUIController.SetButtonClickListener("m_autoButtonEx", null);
			m_mainUIController.SetButtonClickListener("m_clearButtonEx", null);
			m_mainUIController.SetButtonClickListener("m_closeButtonEx", null);
			m_mainUIController.SetButtonClickListener("m_levelButtonEx", null);
			m_mainUIController.SetButtonClickListener("m_sortButtonEx", null);
			m_mainUIController.SetButtonClickListener("m_battleAssistDetailMaskButtonEx", null);
			m_mainUIController.EventOnTeamHeroItemAddItemClick = null;
			m_mainUIController.EventOnTeamHeroItemHeroItemClick = null;
			m_mainUIController.EventOnTeamHeroItemLockItemClick = null;
			m_mainUIController.EventOnSideToggleItemClick = null;
			m_mainUIController.EventOnHeroPoolItemClick = null;
			m_mainUIController.RemoveActions();
		}
	}

	private void AddLogicEventListener()
	{
	}

	private void RemoveLogicEventListener()
	{
	}

	private void UpdateTeamIndex()
	{
		if (m_currTeamIndex < 0 || m_currTeamIndex >= m_maxTeamNum)
		{
			m_currTeamIndex = 0;
		}
	}

	private void UpdateAssistInfo(List<GuildBuildTeamHeroUIData> _1)
	{
		m_currBattleAssistList.Clear();
		m_currBattleAssistNotActivityList.Clear();
		List<int> list = new List<int>();
		foreach (GuildBuildTeamHeroUIData item in _1)
		{
			if (item.sActor._0024aFC())
			{
				list.Add(FormationHelper.GetBattleAssistId(item.sActor));
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		List<CharAssistUint> list2 = new List<CharAssistUint>();
		foreach (GuildBuildTeamHeroUIData item2 in _1)
		{
			list2.Add(new CharAssistUint
			{
				m_charId = item2.sActor._0024QeC()
			});
		}
		foreach (int item3 in list)
		{
			if (BattleAssistHelper._0024wDb(item3, new List<CharAssistUint>(list2), out var _))
			{
				m_currBattleAssistList.Add(ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(item3));
			}
			else
			{
				m_currBattleAssistNotActivityList.Add(ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(item3));
			}
		}
	}

	private void UpdateHeroPoolData()
	{
		m_teamsHeroLists.Clear();
		for (int i = 0; i < m_maxTeamNum; i++)
		{
			m_teamsHeroLists.Add(new List<GuildBuildTeamHeroUIData>());
		}
		m_poolHerosSortedList.Clear();
		m_poolHerosList.Clear();
		if (playerContext == null)
		{
			return;
		}
		foreach (IStaticActor item in playerContext.GamePlayer._0024AhD())
		{
			if (item is StaticActor staticActor)
			{
				GuildBuildTeamHeroUIData guildBuildTeamHeroUIData = new GuildBuildTeamHeroUIData();
				guildBuildTeamHeroUIData.sActor = staticActor;
				guildBuildTeamHeroUIData.teamIndex = -1;
				m_poolHerosSortedList.Add(guildBuildTeamHeroUIData);
				m_poolHerosList.set_Item(staticActor._0024QeC(), guildBuildTeamHeroUIData);
			}
		}
		SortHeroPool();
	}

	private void UpdateTeamHeroData()
	{
		foreach (List<GuildBuildTeamHeroUIData> teamsHeroList in m_teamsHeroLists)
		{
			foreach (GuildBuildTeamHeroUIData item in teamsHeroList)
			{
				item.teamIndex = -1;
				item.isCold = false;
				if (!m_dataNeedUpdate.Contains(item))
				{
					m_dataNeedUpdate.Add(item);
				}
			}
			teamsHeroList.Clear();
		}
		for (int i = 0; i < m_maxTeamNum; i++)
		{
			GuildExpeditionTeamInfo expeditionTeam = Guild.GetExpeditionTeam(i);
			if (expeditionTeam == null)
			{
				continue;
			}
			foreach (int charId in expeditionTeam.CharIds)
			{
				if (m_poolHerosList.get_Item(charId) != null)
				{
					m_poolHerosList.get_Item(charId).isCold = expeditionTeam.ColdState;
					m_poolHerosList.get_Item(charId).teamIndex = i;
					m_teamsHeroLists.get_Item(i).Add(m_poolHerosList.get_Item(charId));
					if (!m_dataNeedUpdate.Contains(m_poolHerosList.get_Item(charId)))
					{
						m_dataNeedUpdate.Add(m_poolHerosList.get_Item(charId));
					}
				}
				else
				{
					Debug.LogError("GuildBuildTeam cant find char in pool");
				}
			}
		}
	}

	private void TeamAddHero(int _1, GuildBuildTeamHeroUIData _1)
	{
		DoTeamAddHero(_1, _1);
	}

	private void DoTeamAddHero(int _1, GuildBuildTeamHeroUIData _1)
	{
		if (_1 < 0 || _1 >= m_maxTeamNum || m_teamsHeroLists.get_Item(_1).Count >= m_maxHeroNum || _1.isCold)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (GuildBuildTeamHeroUIData item in m_teamsHeroLists.get_Item(_1))
		{
			list.Add(item.sActor._0024QeC());
		}
		list.Add(_1.sActor._0024QeC());
		GuildBuildTeamSaveNetTask guildBuildTeamSaveNetTask = new GuildBuildTeamSaveNetTask(_1, list);
		guildBuildTeamSaveNetTask.EventOnStop += (Task task) =>
		{
			GuildBuildTeamSaveNetTask guildBuildTeamSaveNetTask2 = task as GuildBuildTeamSaveNetTask;
			if (guildBuildTeamSaveNetTask2 != null && guildBuildTeamSaveNetTask2.Result == 0)
			{
				_1.teamIndex = _1;
				if (!m_dataNeedUpdate.Contains(_1))
				{
					m_dataNeedUpdate.Add(_1);
				}
				GodDemonUIUtil.ShowFormationTips(_1.sActor, GetCurrTeamForumlationIds(), (int num) => m_currTeamHeroList.Find((GuildBuildTeamHeroUIData guildBuildTeamHeroUIData) => guildBuildTeamHeroUIData.sActor._0024QeC() == num)?.sActor);
				UpdateState(ETaskPiplineState.RefreshTeam);
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(guildBuildTeamSaveNetTask2.Result);
			}
		};
		guildBuildTeamSaveNetTask.Start();
	}

	private void TeamRemoveHero(int _1, GuildBuildTeamHeroUIData _1)
	{
		if (_1 < 0 || _1 >= m_maxTeamNum || m_teamsHeroLists.get_Item(_1).Count <= 0 || _1.isCold)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (GuildBuildTeamHeroUIData item in m_teamsHeroLists.get_Item(_1))
		{
			list.Add(item.sActor._0024QeC());
		}
		list.Remove(_1.sActor._0024QeC());
		GuildBuildTeamSaveNetTask guildBuildTeamSaveNetTask = new GuildBuildTeamSaveNetTask(_1, list);
		guildBuildTeamSaveNetTask.EventOnStop += (Task task) =>
		{
			GuildBuildTeamSaveNetTask guildBuildTeamSaveNetTask2 = task as GuildBuildTeamSaveNetTask;
			if (guildBuildTeamSaveNetTask2 != null && guildBuildTeamSaveNetTask2.Result == 0)
			{
				_1.teamIndex = -1;
				if (!m_dataNeedUpdate.Contains(_1))
				{
					m_dataNeedUpdate.Add(_1);
				}
				UpdateState(ETaskPiplineState.RefreshTeam);
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(guildBuildTeamSaveNetTask2.Result);
			}
		};
		guildBuildTeamSaveNetTask.Start();
	}

	private void TeamSwitchHero(int _1, int _1, GuildBuildTeamHeroUIData _1)
	{
		if (_1.isCold || _1 < 0 || _1 >= m_maxTeamNum || !m_teamsHeroLists.get_Item(_1).Contains(_1) || _1 < 0 || _1 >= m_maxTeamNum || m_teamsHeroLists.get_Item(_1).Contains(_1))
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (GuildBuildTeamHeroUIData item in m_teamsHeroLists.get_Item(_1))
		{
			list.Add(item.sActor._0024QeC());
		}
		list.Remove(_1.sActor._0024QeC());
		GuildBuildTeamSaveNetTask guildBuildTeamSaveNetTask = new GuildBuildTeamSaveNetTask(_1, list);
		guildBuildTeamSaveNetTask.EventOnStop += (Task task) =>
		{
			GuildBuildTeamSaveNetTask guildBuildTeamSaveNetTask2 = task as GuildBuildTeamSaveNetTask;
			if (guildBuildTeamSaveNetTask2 != null && guildBuildTeamSaveNetTask2.Result == 0)
			{
				_1.teamIndex = -1;
				if (!m_dataNeedUpdate.Contains(_1))
				{
					m_dataNeedUpdate.Add(_1);
				}
				TeamAddHero(_1, _1);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(guildBuildTeamSaveNetTask2.Result);
			}
		};
		guildBuildTeamSaveNetTask.Start();
	}

	private void UpdateHeroController()
	{
		if (m_dataNeedUpdate.Count > 0)
		{
			foreach (GuildBuildTeamHeroUIData item in m_dataNeedUpdate)
			{
				if (item.controller != null)
				{
					item.controller.UpdateView(item.controller.m_itemIndex, item);
				}
			}
		}
		m_dataNeedUpdate.Clear();
	}

	private void UpdateState(ETaskPiplineState _1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)_1);
	}

	private bool IsNeedUpdateState(ETaskPiplineState _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	private void SortHeroPool()
	{
		switch (m_currentSortType)
		{
		case CharacterSortType.Power:
			m_poolHerosSortedList.Sort(SortByPower);
			break;
		case CharacterSortType.Rarity:
			m_poolHerosSortedList.Sort(SortByRarity);
			break;
		case CharacterSortType.Lv:
			m_poolHerosSortedList.Sort(SortByLevel);
			break;
		case CharacterSortType.Professsion:
			m_poolHerosSortedList.Sort(SortByProfession);
			break;
		case CharacterSortType.Property:
			m_poolHerosSortedList.Sort(SortByProperty);
			break;
		case CharacterSortType.StarLv:
			m_poolHerosSortedList.Sort(SortByStarLv);
			break;
		}
		if (m_currentSortDirType == HeroSortDirType.Up)
		{
			m_poolHerosSortedList.Reverse();
		}
	}

	private void OnHunLianClickCb(int _1, int _1)
	{
		if (!(GameStaticVar.gamePlayer._0024ahD(_1) is StaticActor staticActor))
		{
			Debug.LogError("GuildBuildTeam HunLianClick charId=" + _1);
			return;
		}
		(m_currIntent as UIIntentCustom).SetParam("pageType", _1);
		List<int> currTeamForumlationIds = GetCurrTeamForumlationIds();
		GodDemonChangeJoinUITask.StartTask(staticActor, m_currIntent, new GodDemonChangeJoinIntentData(_1, EquipSeparatorType.EquipSeparatorType_Unknow, CharacterDetailDataType.Normal, null, null, currTeamForumlationIds, 100), (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private int SortByPower(GuildBuildTeamHeroUIData _1, GuildBuildTeamHeroUIData _1)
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

	private int SortByRarity(GuildBuildTeamHeroUIData _1, GuildBuildTeamHeroUIData _1)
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

	private int SortByLevel(GuildBuildTeamHeroUIData _1, GuildBuildTeamHeroUIData _1)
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

	private int SortByStarLv(GuildBuildTeamHeroUIData _1, GuildBuildTeamHeroUIData _1)
	{
		if (_1.sActor == null)
		{
			return -1;
		}
		if (_1.sActor == null)
		{
			return 1;
		}
		int num = _1.sActor._0024FbC() - _1.sActor._0024FbC();
		if (num != 0)
		{
			return num;
		}
		return _1.sActor._0024QeC() - _1.sActor._0024QeC();
	}

	private int SortByProfession(GuildBuildTeamHeroUIData _1, GuildBuildTeamHeroUIData _1)
	{
		if (_1.sActor == null)
		{
			return -1;
		}
		if (_1.sActor == null)
		{
			return 1;
		}
		int num = CharacterUtil.GetProessionSort(_1.sActor._0024mGd().Career) - CharacterUtil.GetProessionSort(_1.sActor._0024mGd().Career);
		if (num != 0)
		{
			return num;
		}
		return _1.sActor._0024QeC() - _1.sActor._0024QeC();
	}

	private int SortByProperty(GuildBuildTeamHeroUIData _1, GuildBuildTeamHeroUIData _1)
	{
		if (_1.sActor == null)
		{
			return -1;
		}
		if (_1.sActor == null)
		{
			return 1;
		}
		int num = CharacterUtil.GetPropertySort(_1.sActor._0024mGd().ActorSign) - CharacterUtil.GetPropertySort(_1.sActor._0024mGd().ActorSign);
		if (num != 0)
		{
			return num;
		}
		return _1.sActor._0024QeC() - _1.sActor._0024QeC();
	}

	private List<int> GetCurrTeamForumlationIds()
	{
		List<int> list = new List<int>();
		foreach (GuildBuildTeamHeroUIData currTeamHero in m_currTeamHeroList)
		{
			list.Add(currTeamHero.sActor._0024QeC());
		}
		return list;
	}
}
