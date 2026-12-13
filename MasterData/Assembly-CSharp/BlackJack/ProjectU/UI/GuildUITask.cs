using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.Guild.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using BlackJack.UtilityTools;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GuildUITask(string _1) : UITask(typeof(GuildUITask).Name)
{
	private static readonly string m_keyMemeberInfo = "MemberInfo";

	private static readonly string m_keyCurShowType = "CurShowType";

	private static readonly string m_keyExpeditBossInfo = "ExpeditBossInfo";

	private static readonly string m_keySetUIState = "m_keySetUIState";

	private static readonly string m_keySearchKey = "SearchKey";

	private GuildHaveGuildUIController m_guildInfoCtrl;

	private GuildNoGuildUIController m_guildListCtrl;

	private List<GuildSummaryInfo> m_guildRecommondList = new List<GuildSummaryInfo>();

	private List<GuildSummaryInfo> m_guildSearchList;

	private GuildPipelineMask m_curShowType;

	private GuildPipelineMask m_lastShowType;

	private GuildUIUtil.MemberListSortType m_curSortType;

	private bool m_bGetGuildList = true;

	private bool m_isPlayingCloseUIProcess;

	private readonly LayerDesc[] m_layerDescs = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "GuildUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionBattlePrefab_ABS/UnionBattleTiandiManiUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "GuildNoGuildUIController",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionPrefab_ABS/UnionTiandiPavilionPanelPrefab01.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_ctrlDescs = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_ctrlName = "GuildHaveGuildUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuildHaveGuildUIController"),
			m_attachLayerName = "GuildUILayer",
			m_attachPath = "./"
		},
		new UIControllerDesc
		{
			m_ctrlName = "GuildNoGuildUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuildNoGuildUIController"),
			m_attachLayerName = "GuildNoGuildUIController",
			m_attachPath = "./"
		}
	};

	private GuildApplyListUIController m_guildApplyCtrl;

	private List<GuildMomentInfo> m_guildMomentList = new List<GuildMomentInfo>();

	private GuildDynamicUIController m_guildDynamicCtrl;

	private GuildExpeditBGUIController m_guildExpeditBGCtrl;

	private GuildExpeditUIControllerNew m_guildExpeditCtrl;

	private GuildExpeditSelectActorUIController m_guildExpeditSelectCtrl;

	private GuildRecruitUIController m_recruitCtrl;

	private GuildBattleGradeTipUIController m_battleGradeTipCtrl;

	private GuildBattleStageRemindUIController m_battleStageRemindCtrl;

	private DateTime m_lastCheckTime = DateTime.MinValue;

	private List<GuildSimpleInfo> m_inviteList;

	private GuildInviteUIController m_inviteCtrl;

	private GuildMeDescUIController m_guildMeDescCtrl;

	private readonly string m_meDescPrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionPrefab_ABS/UnionMeInfoPrefab.prefab";

	private GuildMemoryUIController m_guildMemoryCtrl;

	private readonly string m_memoryPrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionPrefab_ABS/UnionMemorabiliaPanel.prefab";

	private GuildMisssionUIController m_guildMissionCtrl;

	private int m_recommendPage;

	private GuildManifestoUIController m_manifestoCtrl;

	private GuildStoreUIController m_guildStoreCtrl;

	protected override LayerDesc[] LayerDescArray => m_layerDescs;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrlDescs;

	private GuildApplyListUIController guildApplyCtrl
	{
		get
		{
			if (null == m_guildApplyCtrl)
			{
				GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionPrefab_ABS/UnionApplyPanel.prefab"), MainLayer.transform);
				m_guildApplyCtrl = GameObjectUtility.AddControllerToGameObject<GuildApplyListUIController>(gameObject);
				m_guildApplyCtrl.EventOnCloseBtnClick += OnClosApplyTask;
				m_guildApplyCtrl.EventOnChangeAutoClick += OnChangeAutoJoinCb;
				m_guildApplyCtrl.EventOnApproveClick += OnApproveCb;
				m_guildApplyCtrl.EventOnApproveAllClick += OnApproveAllCb;
				m_guildApplyCtrl.EventOnRefuseClick += OnRefuseCb;
				m_guildApplyCtrl.EventOnRefuseAllClick += OnRefuseAllCb;
			}
			return m_guildApplyCtrl;
		}
	}

	private GuildDynamicUIController guildDynamicCtrl
	{
		get
		{
			if (null == m_guildDynamicCtrl)
			{
				m_guildDynamicCtrl = m_guildInfoCtrl.m_dynamicPanel.gameObject.AddComponent<GuildDynamicUIController>();
				m_guildDynamicCtrl.Initlize(typeof(GuildDynamicUIController).Name, _1: true);
				m_guildDynamicCtrl.EventOnItemMomentClick += OnDynamicItemClick;
				m_guildDynamicCtrl.EventOnItemHeadClick += OnGuildMemeberClick;
			}
			return m_guildDynamicCtrl;
		}
	}

	private GuildExpeditBGUIController guildExpeditBGCtrl
	{
		get
		{
			if (null == m_guildExpeditBGCtrl)
			{
				GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionPrefab_ABS/UnionExpeditBGPrefab.prefab"), MainLayer.transform);
				m_guildExpeditBGCtrl = GameObjectUtility.AddControllerToGameObject<GuildExpeditBGUIController>(gameObject);
				m_guildExpeditBGCtrl.EventOnCloseBtnClick += OnClosExpeditBGTask;
				m_guildExpeditBGCtrl.EventOnItemBtnClick += OnExpeditItemClick;
				m_guildExpeditBGCtrl.EventOnExplainBtnClick += OnExplainExpedit;
			}
			return m_guildExpeditBGCtrl;
		}
	}

	private GuildExpeditUIControllerNew guildExpeditCtrl
	{
		get
		{
			if (null == m_guildExpeditCtrl)
			{
				GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionPrefab_ABS/UnionExpeditionPrefabNEW.prefab"), MainLayer.transform);
				m_guildExpeditCtrl = GameObjectUtility.AddControllerToGameObject<GuildExpeditUIControllerNew>(gameObject);
				m_guildExpeditCtrl.EventOnCloseBtnClick += OnCloseExpeditTask;
				m_guildExpeditCtrl.EventOnGetBossRewardClick += OnGetReward;
				m_guildExpeditCtrl.EventOnTeamBtnClick += OnExpeditTeamBtnClick;
				m_guildExpeditCtrl.EventOnExplainBtnClick += OnExplainExpedit;
				m_guildExpeditCtrl.EventOnItemClick += OnGuildMemeberClick;
				if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && projectUPlayerContext.GamePlayer._0024HSd() != null)
				{
					projectUPlayerContext.EventOnGuildMemberExpeditionNtf += OnGuildMemberExpeditionNtf;
				}
			}
			return m_guildExpeditCtrl;
		}
	}

	private GuildExpeditSelectActorUIController guildSelectActorCtrl
	{
		get
		{
			if (null == m_guildExpeditSelectCtrl)
			{
				GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionPrefab_ABS/UnionEnterArenaPrefab.prefab"), MainLayer.transform);
				m_guildExpeditSelectCtrl = GameObjectUtility.AddControllerToGameObject<GuildExpeditSelectActorUIController>(gameObject);
				m_guildExpeditSelectCtrl.EventOnCloseBtnClick += OnCloseExpeditSelectActorTask;
				m_guildExpeditSelectCtrl.EventOnStartExpedit += OnGuildStartExpedit;
			}
			return m_guildExpeditSelectCtrl;
		}
	}

	private GuildRecruitUIController recruitCtrl
	{
		get
		{
			if (null == m_recruitCtrl)
			{
				GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionPrefab_ABS/UnionMessageBoxUIPrefab.prefab"), MainLayer.transform);
				m_recruitCtrl = GameObjectUtility.AddControllerToGameObject<GuildRecruitUIController>(gameObject);
			}
			return m_recruitCtrl;
		}
	}

	private GuildBattleGradeTipUIController battleGradeTipCtrl
	{
		get
		{
			if (null == m_battleGradeTipCtrl)
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionPrefab_ABS/UnionBattleGradeTipPrefab.prefab"));
				gameObject.name = gameObject.name.Replace("(Clone)", "");
				gameObject.transform.SetParent(MainLayer.transform, worldPositionStays: false);
				m_battleGradeTipCtrl = GameObjectUtility.AddControllerToGameObject<GuildBattleGradeTipUIController>(gameObject);
			}
			return m_battleGradeTipCtrl;
		}
	}

	private GuildBattleStageRemindUIController battleStageRemindCtrl
	{
		get
		{
			if (null == m_battleStageRemindCtrl)
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionPrefab_ABS/UnionBattleRemindPrefab.prefab"));
				gameObject.name = gameObject.name.Replace("(Clone)", "");
				gameObject.transform.SetParent(MainLayer.transform, worldPositionStays: false);
				m_battleStageRemindCtrl = GameObjectUtility.AddControllerToGameObject<GuildBattleStageRemindUIController>(gameObject);
				m_battleStageRemindCtrl.SetButtonClickListener("m_gotoBtn", OnBattleStageRemindGoToBtnClick);
				m_battleStageRemindCtrl.SetButtonClickListener("m_cancelBtn", OnBattleStageRemindCloseBtnClick);
			}
			return m_battleStageRemindCtrl;
		}
	}

	private GuildInviteUIController inviteCtrl
	{
		get
		{
			if (null == m_inviteCtrl)
			{
				GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionPrefab_ABS/UnionInviteInfoPanel.prefab"), m_guildListCtrl.transform);
				m_inviteCtrl = GameObjectUtility.AddControllerToGameObject<GuildInviteUIController>(gameObject);
				m_inviteCtrl.EventOnAgree += OnAgree;
				m_inviteCtrl.EventOnRefuse += OnRefuse;
				m_inviteCtrl.EventOnClose += OnCloseBtnClick;
			}
			return m_inviteCtrl;
		}
	}

	private GuildMeDescUIController GuildMeDescCtrl
	{
		get
		{
			if (null == m_guildMeDescCtrl)
			{
				GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(m_meDescPrefabPath), MainLayer.transform);
				m_guildMeDescCtrl = GameObjectUtility.AddControllerToGameObject<GuildMeDescUIController>(gameObject);
				m_guildMeDescCtrl.EventOnLeave += OnQuitBtnClick;
				m_guildMeDescCtrl.EventOnClose += OnClosMeDetailPage;
			}
			return m_guildMeDescCtrl;
		}
	}

	private GuildMemoryUIController guildMemoryCtrl
	{
		get
		{
			if (null == m_guildMemoryCtrl)
			{
				GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(m_memoryPrefabPath), MainLayer.transform);
				m_guildMemoryCtrl = GameObjectUtility.AddControllerToGameObject<GuildMemoryUIController>(gameObject);
				m_guildMemoryCtrl.EventOnCloseBtnClick += OnCloseMemoryTask;
			}
			return m_guildMemoryCtrl;
		}
	}

	private GuildMisssionUIController guildMissionCtrl
	{
		get
		{
			if (null == m_guildMissionCtrl)
			{
				GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionPrefab_ABS/UnionTiandiMissionUIPrefab.prefab"), MainLayer.transform);
				m_guildMissionCtrl = GameObjectUtility.AddControllerToGameObject<GuildMisssionUIController>(gameObject);
				m_guildMissionCtrl.EventOnCloseBtnClick += OnCloseGuildTask;
				m_guildMissionCtrl.EventOnGetRewardBtnClick += MissionCompletedConfirmReq;
				m_guildMissionCtrl.SetBelongUITask(this);
			}
			return m_guildMissionCtrl;
		}
	}

	private GuildManifestoUIController manifestoCtrl
	{
		get
		{
			if (null == m_manifestoCtrl)
			{
				GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionPrefab_ABS/UnionManifestoPrefab.prefab"), m_guildListCtrl.transform);
				m_manifestoCtrl = GameObjectUtility.AddControllerToGameObject<GuildManifestoUIController>(gameObject);
			}
			return m_manifestoCtrl;
		}
	}

	private GuildStoreUIController guildStoreCtrl
	{
		get
		{
			if (null == m_guildStoreCtrl)
			{
				GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionPrefab_ABS/UnionTiandiStoreUIPrefab.prefab"), MainLayer.transform);
				m_guildStoreCtrl = GameObjectUtility.AddControllerToGameObject<GuildStoreUIController>(gameObject);
				m_guildStoreCtrl.EventOnCloseBtnClick += OnCloseStoreTask;
				m_guildStoreCtrl.EventOnItemClick += OnItemClick;
			}
			return m_guildStoreCtrl;
		}
	}

	public static bool CanOpenGuildPage(GuildPipelineMask _1 = GuildPipelineMask.UpdateLayer, bool _1 = true)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Guild, _1))
		{
			return false;
		}
		int _2 = 0;
		if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_Guild, out _2))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Guild);
			}
			return false;
		}
		return true;
	}

	public static GuildUITask StartTask(GuildPipelineMask _1 = GuildPipelineMask.UpdateLayer, UIIntent _1 = null, Action _1 = null, string _1 = "")
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Guild))
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(GuildUITask).Name);
		uIIntentReturnable.SetParam(m_keyCurShowType, _1);
		if (_1 == GuildPipelineMask.ShowListSearch)
		{
			uIIntentReturnable.SetParam(m_keySearchKey, _1);
			UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, null, _1: true, null, _1);
			return null;
		}
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as GuildUITask;
	}

	public static void RefreshGuildTask(GuildPipelineMask _1 = GuildPipelineMask.UpdateLayer)
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(GuildUITask).Name) is GuildUITask { State: TaskState.Running } guildUITask)
		{
			guildUITask.WaitAckAndUpdatePipelineMask(_1);
			guildUITask.OnNewIntent(guildUITask.CurrentIntent, null);
		}
	}

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		UIIntentCustom obj = _1 as UIIntentCustom;
		GuildPipelineMask structParam = obj.GetStructParam<GuildPipelineMask>(m_keyCurShowType);
		string classParam = obj.GetClassParam<string>(m_keySearchKey);
		if (structParam == GuildPipelineMask.ShowListSearch)
		{
			UpdateSearchListWithCallback(classParam, GuildSearchMode.Id, delegate
			{
				if (_1 != null)
				{
					_1(obj: true);
				}
			});
		}
		else if (_1 != null)
		{
			_1(obj: true);
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		m_currPipeLineCtx = GetPipeLineCtx();
		InitPipeLine(_1);
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLine(_1);
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		m_currPipeLineCtx.SetUpdateMask(4);
		m_currPipeLineCtx.AddUpdateMask((int)m_curShowType);
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnNewIntent(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_guildInfoCtrl = m_uiCtrlArray[0] as GuildHaveGuildUIController;
		m_guildListCtrl = m_uiCtrlArray[1] as GuildNoGuildUIController;
		InitNoGuildUIController();
		InitHaveGuildUIController();
	}

	protected override void UpdateView()
	{
		if (m_isPlayingCloseUIProcess)
		{
			return;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		bool flag = projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null && projectUPlayerContext.GamePlayer._0024YSD();
		if (projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null)
		{
			projectUPlayerContext.GamePlayer._0024HSd();
		}
		_ = m_currIntent;
		if (m_currPipeLineCtx.IsNeedUpdate(0))
		{
			if (flag && MainLayer.State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(MainLayer);
			}
			else if (!flag && MainLayer.State == SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PopLayer(MainLayer);
			}
			if (flag && m_layerArray[1].State == SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PopLayer(m_layerArray[1]);
			}
			else if (!flag && m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(m_layerArray[1]);
			}
			string text = "GuildUITask";
			if (flag && !Singleton<UICameraManager>.Instance._0024WPb(text))
			{
				Singleton<UICameraManager>.Instance._0024VPb(text);
			}
			else if (!flag && Singleton<UICameraManager>.Instance._0024WPb(text))
			{
				Singleton<UICameraManager>.Instance._0024wPb(text);
			}
		}
		if (UpdateOtherMasks())
		{
			WaitAckAndUpdatePipelineMask(GuildPipelineMask.UpdateLayer);
			UpdateOtherMasks();
		}
	}

	private bool UpdateOtherMasks()
	{
		Array values = Enum.GetValues(typeof(GuildPipelineMask));
		bool flag = false;
		bool flag2 = false;
		foreach (int item in values)
		{
			GuildPipelineMask guildPipelineMask = (GuildPipelineMask)item;
			if (!m_currPipeLineCtx.IsNeedUpdate(item) || guildPipelineMask == GuildPipelineMask.UpdateLayer)
			{
				continue;
			}
			flag |= !CanUpdateMask(guildPipelineMask);
			Debug.Log("Guild UpdateOtherMasks type=" + guildPipelineMask.ToString() + " canUpdate=" + CanUpdateMask(guildPipelineMask));
			if (!CanUpdateMask(guildPipelineMask))
			{
				continue;
			}
			flag2 = true;
			m_lastShowType = m_curShowType;
			m_curShowType = guildPipelineMask;
			if (m_currIntent is UIIntentCustom uIIntentCustom)
			{
				uIIntentCustom.SetParam(m_keyCurShowType, m_curShowType);
			}
			switch (guildPipelineMask)
			{
			case GuildPipelineMask.ShowListRecommond:
				if (m_bGetGuildList)
				{
					UpdateRecommondList();
				}
				ShowRecommondList();
				break;
			case GuildPipelineMask.ShowListSearch:
				ShowSearchList((m_guildSearchList != null) ? m_guildSearchList : m_guildRecommondList);
				break;
			case GuildPipelineMask.ShowListCreate:
				ShowCreateGuildPage();
				break;
			case GuildPipelineMask.ShowGuildInfo:
				ShowGuildDetailInfo();
				break;
			case GuildPipelineMask.ShowGuildDynamic:
				GuildNetworkUtil.UpdateGuildInfo(GuildDataSectionId.MomentDS, (bool flag3) =>
				{
					if (flag3)
					{
						ShowGuildDynamic(GuildPipelineMask.ShowGuildDynamic);
					}
				});
				m_guildInfoCtrl.ShowGuildDynamic();
				break;
			case GuildPipelineMask.ShowGuildMissionTask:
				GuildNetworkUtil.UpdateGuildInfo(GuildDataSectionId.MissionDS, (bool flag3) =>
				{
					if (flag3)
					{
						ShowGuildTask(GuildPipelineMask.ShowGuildMissionTask);
					}
				});
				break;
			case GuildPipelineMask.ShowGuildStore:
				OnStoreBtnClick();
				break;
			case GuildPipelineMask.ShowGuildMeDesc:
				GuildMeDescCtrl.ShowInfo();
				break;
			case GuildPipelineMask.ShowGuildApplyList:
				ShowGuildApplyList();
				break;
			case GuildPipelineMask.ShowGuildMemory:
				GuildNetworkUtil.UpdateGuildInfo(null, delegate
				{
					ShowGuildMemory();
				});
				break;
			case GuildPipelineMask.ShowGuildExpeditBG:
			case GuildPipelineMask.ShowGuildExpedit:
			case GuildPipelineMask.ShowGuildExpeditSelectActor:
				ShowGuildExpedit(guildPipelineMask);
				break;
			}
		}
		if (flag)
		{
			return !flag2;
		}
		return false;
	}

	protected override void OnPause()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildKickOutNtf -= OnGuildKickOutNtf;
			projectUPlayerContext.EventOnGuildDisbandNtf -= OnGuildDisbandNtf;
			projectUPlayerContext.EventOnGuildJointNtf -= OnGuildJoinNtf;
		}
		base.OnPause();
		m_isPlayingCloseUIProcess = false;
	}

	protected override void OnStop()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildMemberExpeditionNtf -= OnGuildMemberExpeditionNtf;
			projectUPlayerContext.EventOnGuildKickOutNtf -= OnGuildKickOutNtf;
			projectUPlayerContext.EventOnGuildDisbandNtf -= OnGuildDisbandNtf;
			projectUPlayerContext.EventOnGuildJointNtf -= OnGuildJoinNtf;
		}
		base.OnStop();
	}

	private void InitPipeLine(UIIntent _1)
	{
		GuildPipelineMask guildPipelineMask = ((_1 is UIIntentCustom uIIntentCustom) ? uIIntentCustom.GetStructParam<GuildPipelineMask>(m_keyCurShowType) : GuildPipelineMask.UpdateLayer);
		m_curSortType = GuildUIUtil.MemberListSortType.Normal;
		m_curShowType = (m_lastShowType = GuildPipelineMask.UpdateLayer);
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildKickOutNtf += OnGuildKickOutNtf;
			projectUPlayerContext.EventOnGuildDisbandNtf += OnGuildDisbandNtf;
			projectUPlayerContext.EventOnGuildJointNtf += OnGuildJoinNtf;
		}
		ClearMomentList();
		WaitAckAndUpdatePipelineMask(guildPipelineMask);
	}

	public void WaitAckAndUpdatePipelineMask(GuildPipelineMask _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && projectUPlayerContext.GamePlayer._0024YSD())
		{
			GuildNetworkUtil.UpdateGuildInfo(null, delegate
			{
				UpdatePipeLineMask(GuildPipelineMask.ShowGuildInfo);
				UpdatePipeLineMask(_1);
				StartUpdatePipeLine();
			});
			if (_1 != GuildPipelineMask.ShowGuildInfo && _1 != GuildPipelineMask.UpdateLayer)
			{
				return;
			}
			GuildBattleMainUIUtil.SendGetGuildBattleInfoReq((bool flag) =>
			{
				if (flag)
				{
					UpdatePipeLineMask(GuildPipelineMask.ShowGuildInfo);
					UpdatePipeLineMask(_1);
					StartUpdatePipeLine();
				}
			});
		}
		else
		{
			ClearMomentList();
			UpdatePipeLineMask(_1);
		}
	}

	private void UpdatePipeLineMask(GuildPipelineMask _1)
	{
		bool flag = CanUpdateMask(_1);
		bool num = (_1 != GuildPipelineMask.UpdateLayer && _1 != GuildPipelineMask.UpdateLayer) & flag;
		m_currPipeLineCtx.AddUpdateMask(0);
		if (!num)
		{
			m_currPipeLineCtx.AddUpdateMask(4);
			m_currPipeLineCtx.AddUpdateMask(1);
		}
		else
		{
			m_currPipeLineCtx.AddUpdateMask((int)_1);
		}
		m_bGetGuildList = true;
	}

	public bool CanUpdateMask(GuildPipelineMask _1)
	{
		bool flag = GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && projectUPlayerContext.GamePlayer._0024YSD();
		if ((uint)(_1 - 1) <= 2u)
		{
			return !flag;
		}
		return flag;
	}

	private void OnGuildInfoToggleChange(GuildPipelineMask _1)
	{
		m_currPipeLineCtx.SetUpdateMask((int)_1);
		StartUpdatePipeLine();
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		Debug.Log("Guild OnCloseBtnClick 1 ");
		bool flag = GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && projectUPlayerContext.GamePlayer._0024YSD();
		if (!CanUpdateMask(m_curShowType))
		{
			OnCloseBtnClickImp();
		}
		else if (flag)
		{
			m_isPlayingCloseUIProcess = true;
			PlayUIProcess(m_guildInfoCtrl.CreateUIProcess(), _1: true, delegate
			{
				OnCloseBtnClickImp();
			});
		}
		else
		{
			m_isPlayingCloseUIProcess = true;
			PlayUIProcess(m_guildListCtrl.CreateUIProcess(), _1: true, delegate
			{
				OnCloseBtnClickImp();
			});
		}
	}

	private void OnCloseBtnClickImp()
	{
		Stop();
		ReturnPrevUITask();
	}

	private void OnExplainBtnClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Guild);
	}

	private void OnChangeGuildNameClick(UIControllerBase _1)
	{
		GuildChangeNameTask.StartTask(m_currIntent);
	}

	private void CloseHaveGuildUI()
	{
		Debug.Log("Guild CloseHaveGuildUI can success?");
		if (m_curShowType != GuildPipelineMask.ShowGuildInfo)
		{
			m_guildInfoCtrl.Close();
		}
	}

	private void OnApplyBtnClick()
	{
		OnGuildInfoToggleChange(GuildPipelineMask.ShowGuildApplyList);
	}

	private void OnClosApplyTask()
	{
		m_guildApplyCtrl.Close();
		m_currPipeLineCtx.SetUpdateMask(4);
		StartUpdatePipeLine();
	}

	private void ShowGuildApplyList()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IGuild guild = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024HSd() : null);
		if (guild == null)
		{
			return;
		}
		IEnumerable<string> enumerable = guild._0024Gxc();
		if (enumerable != null && enumerable.Count() > 0)
		{
			GuildNetworkUtil.GetUserSummaryList(enumerable, (bool flag, List<UserSummary> list) =>
			{
				guildApplyCtrl.Show(guild, list);
			});
		}
		else
		{
			guildApplyCtrl.Show(guild, null);
		}
	}

	private void OnApproveCb(UserSummary _1)
	{
		if (_1 == null)
		{
			return;
		}
		GuildApproveReqNetTask guildApproveReqNetTask = new GuildApproveReqNetTask(_1.UserId);
		guildApproveReqNetTask.EventOnStop += (Task task) =>
		{
			GuildApproveReqNetTask guildApproveReqNetTask2 = task as GuildApproveReqNetTask;
			if (guildApproveReqNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(guildApproveReqNetTask2.Result);
			}
			ShowGuildApplyList();
		};
		guildApproveReqNetTask.Start();
	}

	private void OnRefuseCb(UserSummary _1)
	{
		if (_1 == null)
		{
			return;
		}
		GuildRefuseReqNetTask guildRefuseReqNetTask = new GuildRefuseReqNetTask(_1.UserId);
		guildRefuseReqNetTask.EventOnStop += (Task task) =>
		{
			GuildRefuseReqNetTask guildRefuseReqNetTask2 = task as GuildRefuseReqNetTask;
			if (guildRefuseReqNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(guildRefuseReqNetTask2.Result);
			}
			ShowGuildApplyList();
		};
		guildRefuseReqNetTask.Start();
	}

	private void OnApproveAllCb()
	{
		GuildApproveAllReqNetTask guildApproveAllReqNetTask = new GuildApproveAllReqNetTask();
		guildApproveAllReqNetTask.EventOnStop += (Task task) =>
		{
			GuildApproveAllReqNetTask guildApproveAllReqNetTask2 = task as GuildApproveAllReqNetTask;
			if (guildApproveAllReqNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(guildApproveAllReqNetTask2.Result);
			}
			ShowGuildApplyList();
		};
		guildApproveAllReqNetTask.Start();
	}

	private void OnRefuseAllCb()
	{
		GuildRefuseAllReqNetTask guildRefuseAllReqNetTask = new GuildRefuseAllReqNetTask();
		guildRefuseAllReqNetTask.EventOnStop += (Task task) =>
		{
			GuildRefuseAllReqNetTask guildRefuseAllReqNetTask2 = task as GuildRefuseAllReqNetTask;
			if (guildRefuseAllReqNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(guildRefuseAllReqNetTask2.Result);
			}
			ShowGuildApplyList();
		};
		guildRefuseAllReqNetTask.Start();
	}

	private void OnGuildDynamicClick()
	{
		ShowDynamicImp(_1: true);
	}

	private void ShowGuildDynamic(GuildPipelineMask _1)
	{
		if (m_curShowType != _1 || !(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024HSd() == null)
		{
			return;
		}
		GuildUIRedPoint.UpdateDynamic();
		bool setStateInPipelineContext = GetSetStateInPipelineContext();
		IEnumerable<GuildMomentInfo> enumerable = projectUPlayerContext.GamePlayer._0024HSd()._0024dXc();
		RemoveNoGuildMemberDynamic();
		foreach (GuildMomentInfo item in enumerable)
		{
			if (item != null && ((!string.IsNullOrEmpty(item.UserId) && GuildUIUtil.GetGuildMemeberInfoByUserId(item.UserId) != null) || item.MomentType == GuildMomentType.SystemLog) && (item.MomentType != GuildMomentType.ArenaBattleShared || (item as MomentOfSharedArenaBattle).ReportInfo.BattleReportVersion == ConfigDataLoader.Instance.GetConfigDataVersionInfo(3).Value) && (item.MomentType != GuildMomentType.PeakArenaBattleShared || (item as MomentOfSharedPeakArenaBattle).ReportInfo.BattleReportVersion == ConfigDataLoader.Instance.GetConfigDataVersionInfo(3).Value) && (item.MomentType != GuildMomentType.CommonBattleReportShared || (item as MomentOfSharedBattleReportCommon).ReportInfo.BattleReportVersion == ConfigDataLoader.Instance.GetConfigDataVersionInfo(3).Value))
			{
				int clientIndex = GetClientIndex(item);
				if (clientIndex >= 0)
				{
					m_guildMomentList.set_Item(clientIndex, item);
				}
				else
				{
					m_guildMomentList.Add(item);
				}
			}
		}
		m_guildMomentList.Sort(SortGuildFunction);
		guildDynamicCtrl.ShowDynamic(m_guildMomentList, enumerable, setStateInPipelineContext);
	}

	private int SortGuildFunction(GuildMomentInfo _1, GuildMomentInfo _1)
	{
		if (_1 == _1 || _1.SendTime == _1.SendTime)
		{
			return 0;
		}
		if (!(_1.SendTime < _1.SendTime))
		{
			return 1;
		}
		return -1;
	}

	private int GetClientIndex(GuildMomentInfo _1)
	{
		if (_1 == null)
		{
			return -1;
		}
		if (m_guildMomentList.Contains(_1))
		{
			return m_guildMomentList.IndexOf(_1);
		}
		for (int i = 0; i < m_guildMomentList.Count; i++)
		{
			if (m_guildMomentList.get_Item(i).Seq == _1.Seq)
			{
				return i;
			}
		}
		return -1;
	}

	private void ClearMomentList()
	{
		m_guildMomentList.Clear();
	}

	private void RemoveNoGuildMemberDynamic()
	{
		for (int num = m_guildMomentList.Count - 1; num >= 0; num--)
		{
			GuildMomentInfo guildMomentInfo = m_guildMomentList.get_Item(num);
			bool flag = guildMomentInfo == null;
			string text = ((guildMomentInfo != null) ? guildMomentInfo.UserId : string.Empty);
			if (flag | (guildMomentInfo != null && guildMomentInfo.MomentType != GuildMomentType.SystemLog && (string.IsNullOrEmpty(text) || GuildUIUtil.GetGuildMemeberInfoByUserId(text) == null)))
			{
				m_guildMomentList.RemoveAt(num);
			}
		}
	}

	private void OnDynamicItemClick(GuildMomentInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		switch (_1.MomentType)
		{
		case GuildMomentType.ArenaBattleShared:
			if (ArenaHelper._0024GDb())
			{
				MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildArenaBattleShared), () =>
				{
					SendBattleMsg(_1);
				}, null);
			}
			break;
		case GuildMomentType.CommonBattleReportShared:
			MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildArenaBattleShared), () =>
			{
				SendCommonBattleMsg(_1);
			}, null);
			break;
		case GuildMomentType.AssistDelegateMission:
			SendSpeedMsg(_1);
			break;
		case GuildMomentType.CooperateDelegateMission:
			SendAssistMsg(_1);
			break;
		case GuildMomentType.PeakArenaBattleShared:
			PlaybackPeakArenaBattle(_1);
			break;
		case GuildMomentType.SystemLog:
			break;
		}
	}

	private void SendBattleMsg(GuildMomentInfo _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (!(_1 is MomentOfSharedArenaBattle momentOfSharedArenaBattle) || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		ArenaBattleReportPlayBackDataReqNetTask arenaBattleReportPlayBackDataReqNetTask = new ArenaBattleReportPlayBackDataReqNetTask(momentOfSharedArenaBattle.ReportInfo.InstanceId);
		arenaBattleReportPlayBackDataReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is ArenaBattleReportPlayBackDataReqNetTask arenaBattleReportPlayBackDataReqNetTask2))
			{
				Debug.LogError("ArenaBattleReportPlayBackDataReqNetTask == null");
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildNetworkTypeError));
			}
			else if (arenaBattleReportPlayBackDataReqNetTask2.IsNetworkError)
			{
				Debug.LogError("ArenaBattleReportPlayBackDataReqNetTask.IsNetworkError");
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024lGb(arenaBattleReportPlayBackDataReqNetTask2.Result));
			}
			else if (arenaBattleReportPlayBackDataReqNetTask2.Result == 0)
			{
				ArenaHelper._0024dDb(arenaBattleReportPlayBackDataReqNetTask2.Report, _1: false);
			}
		};
		arenaBattleReportPlayBackDataReqNetTask.Start();
	}

	private void SendCommonBattleMsg(GuildMomentInfo _1)
	{
		if (_1 is MomentOfSharedBattleReportCommon momentOfSharedBattleReportCommon && (momentOfSharedBattleReportCommon.ReportInfo.BattleType == BattleType.BattleType_SelfBuildSect || momentOfSharedBattleReportCommon.ReportInfo.BattleType == BattleType.BattleType_SouShenPVPFast))
		{
			PeakArenaUtils.PlayBackReport(momentOfSharedBattleReportCommon.ReportInfo, PeakArenaBattleReportPlaybackSource.Guild);
		}
	}

	private void SendAssistMsg(GuildMomentInfo _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (!(_1 is MomentOfCooperateDelegateMission momentOfCooperateDelegateMission) || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		if (momentOfCooperateDelegateMission.UserId == projectUPlayerContext.GamePlayer._0024PeD())
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024lGb(6145));
			return;
		}
		int _2 = 0;
		if (!GuildUIUtil.TryGetAssistActorId(momentOfCooperateDelegateMission.DelegateMissionId, out var _3, out _2))
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024lGb(_2));
			return;
		}
		GuildAssistCooperateDelegateMissionNetWork guildAssistCooperateDelegateMissionNetWork = new GuildAssistCooperateDelegateMissionNetWork(momentOfCooperateDelegateMission.Seq, momentOfCooperateDelegateMission.DelegateMissionId, _3);
		guildAssistCooperateDelegateMissionNetWork.EventOnStop += (Task task) =>
		{
			if (!(task is GuildAssistCooperateDelegateMissionNetWork guildAssistCooperateDelegateMissionNetWork2))
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildNetworkTypeError));
			}
			else
			{
				if (guildAssistCooperateDelegateMissionNetWork2.Result == 0)
				{
					if (guildAssistCooperateDelegateMissionNetWork2.m_rewards != null && guildAssistCooperateDelegateMissionNetWork2.m_rewards.Count > 0)
					{
						ShowRewardUITask.StartUITask(guildAssistCooperateDelegateMissionNetWork2.m_rewards);
					}
				}
				else
				{
					TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024lGb(guildAssistCooperateDelegateMissionNetWork2.Result));
				}
				ShowDynamicImp(_1: false);
			}
		};
		guildAssistCooperateDelegateMissionNetWork.Start();
	}

	private void SendSpeedMsg(GuildMomentInfo _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (!(_1 is MomentOfAssistDelegateMission momentOfAssistDelegateMission) || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		if (momentOfAssistDelegateMission.UserId == projectUPlayerContext.GamePlayer._0024PeD())
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024lGb(6138));
			return;
		}
		GuildAssistSharedDelegateMissionNetWork guildAssistSharedDelegateMissionNetWork = new GuildAssistSharedDelegateMissionNetWork(_1.Seq);
		guildAssistSharedDelegateMissionNetWork.EventOnStop += (Task task) =>
		{
			if (!(task is GuildAssistSharedDelegateMissionNetWork guildAssistSharedDelegateMissionNetWork2))
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildNetworkTypeError));
			}
			else
			{
				if (guildAssistSharedDelegateMissionNetWork2.Result != 0)
				{
					TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024lGb(guildAssistSharedDelegateMissionNetWork2.Result));
				}
				else
				{
					int addReputation = guildAssistSharedDelegateMissionNetWork2.AddReputation;
					if (addReputation > 0)
					{
						CommonUITask.Instance.ShowReputationGet(addReputation);
						TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildDelegateSpeedSuccess), addReputation));
					}
					else
					{
						ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(34);
						TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_CannotGetCurrecy), (configDataItemInfo != null) ? ConfigDataUtils._0024kGb(configDataItemInfo.ItemNameStrKey) : ""));
					}
				}
				ShowDynamicImp(_1: false);
			}
		};
		guildAssistSharedDelegateMissionNetWork.Start();
	}

	public static void SendOneAssistMsg(Action _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		int _2 = 0;
		List<UTuple<ulong, int, int>> list = new List<UTuple<ulong, int, int>>();
		List<ulong> shareMissions = new List<ulong>();
		foreach (GuildMomentInfo item in projectUPlayerContext.GamePlayer._0024HSd()._0024dXc())
		{
			if (item == null)
			{
				continue;
			}
			if (item.MomentType == GuildMomentType.CooperateDelegateMission && item.UserId != projectUPlayerContext.GamePlayer._0024PeD())
			{
				MomentOfCooperateDelegateMission momentOfCooperateDelegateMission = item as MomentOfCooperateDelegateMission;
				if (GuildUIUtil.TryGetAssistActorId(momentOfCooperateDelegateMission.DelegateMissionId, out var _3, out _2))
				{
					list.Add(new UTuple<ulong, int, int>(momentOfCooperateDelegateMission.Seq, momentOfCooperateDelegateMission.DelegateMissionId, _3));
				}
			}
			if (item.MomentType == GuildMomentType.AssistDelegateMission && item.UserId != projectUPlayerContext.GamePlayer._0024PeD())
			{
				shareMissions.Add(item.Seq);
			}
		}
		if (list.Count < 1 && shareMissions.Count < 1)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GuildOneClickAssistNoAssist);
			return;
		}
		GuildAssistOneClickNetWork guildAssistOneClickNetWork = new GuildAssistOneClickNetWork(list, shareMissions);
		guildAssistOneClickNetWork.EventOnStop += (Task task) =>
		{
			GuildAssistOneClickNetWork guildAssistOneClickNetWork2 = task as GuildAssistOneClickNetWork;
			if (guildAssistOneClickNetWork2.Result != 0)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024lGb(guildAssistOneClickNetWork2.Result));
			}
			else
			{
				if (guildAssistOneClickNetWork2.m_rewards != null && guildAssistOneClickNetWork2.m_rewards.Count > 0)
				{
					ShowRewardUITask.StartUITask(BagItemHelper._0024NKB(guildAssistOneClickNetWork2.m_rewards));
				}
				if (guildAssistOneClickNetWork2.m_addReputation > 0)
				{
					CommonUITask.Instance.ShowReputationGet(guildAssistOneClickNetWork2.m_addReputation);
					TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildDelegateSpeedSuccess), guildAssistOneClickNetWork2.m_addReputation));
				}
				else if (shareMissions.Count > 0 && GuildUIRedPoint.IsReputationGotMax())
				{
					ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(34);
					TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_CannotGetCurrecy), (configDataItemInfo != null) ? ConfigDataUtils._0024kGb(configDataItemInfo.ItemNameStrKey) : ""));
				}
				if (_1 != null)
				{
					_1();
				}
			}
			GuildNetworkUtil.UpdateGuildInfo(GuildDataSectionId.MomentDS, delegate
			{
				if (_1 != null)
				{
					_1();
				}
			});
		};
		guildAssistOneClickNetWork.Start();
	}

	private void PlaybackPeakArenaBattle(GuildMomentInfo _1)
	{
		if (_1 is MomentOfSharedPeakArenaBattle momentOfSharedPeakArenaBattle)
		{
			PeakArenaUtils.PlayBackReport(momentOfSharedPeakArenaBattle.ReportInfo.InstanceId, PeakArenaBattleReportPlaybackSource.Guild);
		}
	}

	private void ShowDynamicImp(bool _1)
	{
		SetSetStatePipelineContext(_1);
		OnGuildInfoToggleChange(GuildPipelineMask.ShowGuildDynamic);
	}

	private void OnExpeditBtnClick()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024HSd() == null || projectUPlayerContext.GamePlayer._0024HSd()._0024vwc() == null)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildExpeditWillStartHint));
			GuildUIRedPoint.UpdateExpedit();
		}
		else
		{
			Debug.Log("Guild ExpeditBtnClick");
			OnGuildInfoToggleChange(GuildPipelineMask.ShowGuildExpeditBG);
		}
	}

	private void ShowGuildExpedit(GuildPipelineMask _1)
	{
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		IGuild guild = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024HSd() : null);
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = guild?._0024vwc();
		if (iLBGuildExpeditionActivityBase == null)
		{
			Debug.Log("Guild Expedition Activity is null return to Guild Detail Info");
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildExpeditWillStartHint));
			ShowGuildDetailInfo();
			return;
		}
		Debug.Log("Guild Show Expedit type = " + _1);
		switch (_1)
		{
		case GuildPipelineMask.ShowGuildExpeditBG:
			guildExpeditBGCtrl.UpdateExpeditionInfo(guild);
			CloseHaveGuildUI();
			break;
		case GuildPipelineMask.ShowGuildExpedit:
		{
			ConfigDataGuildExpeditionBossInfo configDataGuildExpeditionBossInfo = uIIntentCustom?.GetClassParam<ConfigDataGuildExpeditionBossInfo>(m_keyExpeditBossInfo);
			guildExpeditCtrl.UpdateBossInfo(configDataGuildExpeditionBossInfo);
			CloseHaveGuildUI();
			break;
		}
		case GuildPipelineMask.ShowGuildExpeditSelectActor:
		{
			ConfigDataGuildExpeditionBossInfo configDataGuildExpeditionBossInfo = uIIntentCustom?.GetClassParam<ConfigDataGuildExpeditionBossInfo>(m_keyExpeditBossInfo);
			guildSelectActorCtrl.UpdateInfo(configDataGuildExpeditionBossInfo);
			break;
		}
		}
	}

	private void OnClosExpeditBGTask()
	{
		m_guildExpeditBGCtrl.Close();
		m_currPipeLineCtx.SetUpdateMask(4);
		StartUpdatePipeLine();
	}

	private void OnExplainExpedit()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_GuildExpedition);
	}

	private void OnCloseExpeditTask()
	{
		m_guildExpeditCtrl.Close();
		m_currPipeLineCtx.SetUpdateMask(12);
		StartUpdatePipeLine();
	}

	private void OnGetReward(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		IGuild guild = projectUPlayerContext.GamePlayer._0024HSd();
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = guild?._0024vwc();
		ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase?._0024Ewc(_1);
		int _2 = 0;
		if (iLBExpeditionBossBase == null || iLBGuildExpeditionActivityBase == null || guild == null)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildExpeditBossIsNull));
			return;
		}
		if (!guild._0024Swc(projectUPlayerContext.GamePlayer._0024PeD(), iLBGuildExpeditionActivityBase._0024Owc(), _1, out _2))
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024lGb(_2));
			return;
		}
		GuildExpedtionGetRewardNetWork guildExpedtionGetRewardNetWork = new GuildExpedtionGetRewardNetWork(iLBGuildExpeditionActivityBase._0024Owc(), _1);
		guildExpedtionGetRewardNetWork.EventOnStop += (Task task) =>
		{
			if (!(task is GuildExpedtionGetRewardNetWork guildExpedtionGetRewardNetWork2))
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildNetworkTypeError));
			}
			else if (guildExpedtionGetRewardNetWork2.Result != 0)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024lGb(guildExpedtionGetRewardNetWork2.Result));
			}
			else
			{
				guildExpeditCtrl.ShowRewardPanel(guildExpedtionGetRewardNetWork2.m_rewards);
			}
		};
		guildExpedtionGetRewardNetWork.Start();
	}

	private void OnExpeditItemClick(ConfigDataGuildExpeditionBossInfo _1)
	{
		GuildExpeditBossState guildExpeditBossState = ((_1 != null) ? GuildUIUtilExpedit.GetExpeditBossState(_1.ID) : GuildExpeditBossState.unlock);
		bool num = guildExpeditBossState == GuildExpeditBossState.fighting || guildExpeditBossState == GuildExpeditBossState.rewarding || guildExpeditBossState == GuildExpeditBossState.lastRewarding || guildExpeditBossState == GuildExpeditBossState.waitFight;
		string text = ((guildExpeditBossState == GuildExpeditBossState.unlock) ? ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildExpeditLockHint) : ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildExpeditFightedHint));
		text = ((guildExpeditBossState == GuildExpeditBossState.nextFight) ? ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildExpeditCantFight) : text);
		if (!num)
		{
			TipWindowUITask.ShowTipWindow(text);
			return;
		}
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam(m_keyExpeditBossInfo, _1);
		}
		m_currPipeLineCtx.SetUpdateMask(13);
		StartUpdatePipeLine();
		m_guildExpeditBGCtrl.Close();
	}

	private void OnExpeditTeamBtnClick(ConfigDataGuildExpeditionBossInfo _1)
	{
		guildExpeditCtrl.Close();
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam(m_keyExpeditBossInfo, _1);
		}
		m_currPipeLineCtx.SetUpdateMask(14);
		StartUpdatePipeLine();
		AudioPlayUtility.PlaySoundIndependently("UI_BangHui_To_fight_Click");
	}

	private void OnCloseExpeditSelectActorTask()
	{
		m_guildExpeditSelectCtrl.Close();
		OnExpeditItemClick(m_guildExpeditSelectCtrl.BossInfo);
	}

	private void OnGuildStartExpedit(ConfigDataGuildExpeditionBossInfo _1, List<int> _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (_1 == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || _1 == null || projectUPlayerContext.GamePlayer._0024HSd() == null || projectUPlayerContext.GamePlayer._0024HSd()._0024vwc() == null)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildNetworkTypeError));
			return;
		}
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = projectUPlayerContext.GamePlayer._0024HSd()._0024vwc();
		int _2 = 0;
		if (!projectUPlayerContext.GamePlayer._0024DtD(_1.ID, _1, out _2))
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024lGb(_2));
			return;
		}
		GuildStartExpeditNetWork guildStartExpeditNetWork = new GuildStartExpeditNetWork(iLBGuildExpeditionActivityBase._0024Owc(), _1.ID, _1);
		guildStartExpeditNetWork.EventOnStop += StartExpeditResult;
		guildStartExpeditNetWork.Start();
		AudioPlayUtility.PlaySoundIndependently("UI_BangHui_To_fight_Click");
	}

	private void StartExpeditResult(Task _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024HSd() == null || projectUPlayerContext.GamePlayer._0024HSd()._0024vwc() == null)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildNetworkTypeError));
			return;
		}
		if (!(_1 is GuildStartExpeditNetWork guildStartExpeditNetWork))
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildNetworkTypeError));
			return;
		}
		if (guildStartExpeditNetWork.Result != 0)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024lGb(guildStartExpeditNetWork.Result));
			return;
		}
		guildSelectActorCtrl.Close();
		ConfigDataGuildExpeditionBossInfo configDataGuildExpeditionBossInfo = ConfigDataLoader.Instance.GetConfigDataGuildExpeditionBossInfo(guildStartExpeditNetWork.BossId);
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam(m_keyExpeditBossInfo, configDataGuildExpeditionBossInfo);
		}
		m_currPipeLineCtx.SetUpdateMask(13);
		StartUpdatePipeLine();
	}

	private void OnGuildMemberExpeditionNtf(string _1)
	{
		if (m_curShowType == GuildPipelineMask.ShowGuildExpedit)
		{
			m_currPipeLineCtx.SetUpdateMask(13);
			StartUpdatePipeLine();
		}
	}

	private void InitHaveGuildUIController()
	{
		m_guildInfoCtrl.SetButtonClickListener("m_blackBGButton", OnCloseBtnClick);
		m_guildInfoCtrl.SetButtonClickListener("m_backButton", OnCloseBtnClick);
		m_guildInfoCtrl.SetButtonClickListener("m_explainButton", OnExplainBtnClick);
		m_guildInfoCtrl.SetButtonClickListener("m_changeBtn", OnChangeGuildNameClick);
		m_guildInfoCtrl.SetButtonClickListener("m_unionBattleBtn", OnUnionBattleBtnClick);
		m_guildInfoCtrl.SetButtonClickListener("m_researchBtn", OnResearchBattleBtnClick);
		m_guildInfoCtrl.SetButtonClickListener("m_speedUpBtn", OnSpeedUpBtnClick);
		m_guildInfoCtrl.SetButtonClickListener("m_mainButton", delegate
		{
			QuickEnterUITask.SetBelongUITask(this);
		});
		m_guildInfoCtrl.SetButtonClickListener("m_guildBattleGradeTipBtn", OnBattleGradeTipBtnClick);
		m_guildInfoCtrl.EventOnItemClick += OnGuildMemeberClick;
		m_guildInfoCtrl.EventOnChangeAnnounceClick += OnChangeAnnounceBtnClick;
		m_guildInfoCtrl.EventOnMissionBtnClick += OnMissionBtnClick;
		m_guildInfoCtrl.EventOnExpeditBtnClick += OnExpeditBtnClick;
		m_guildInfoCtrl.EventOnStoreBtnClick += OnStoreBtnClick;
		m_guildInfoCtrl.EventOnRankBtnClick += OnRankBtnClick;
		m_guildInfoCtrl.EventOnApplyBtnClick += OnApplyBtnClick;
		m_guildInfoCtrl.EventOnRecruitBtnClick += OnRecruitBtnClick;
		m_guildInfoCtrl.EventOnGuildMemoryBtnClick += OnGuildMemoryBtnClick;
		m_guildInfoCtrl.EventOnGuildDynamicClick += OnGuildDynamicClick;
		m_guildInfoCtrl.EventOnGuildListClick += OnGuildListClick;
	}

	private void OnGuildListClick()
	{
		OnGuildInfoToggleChange(GuildPipelineMask.ShowGuildInfo);
	}

	private void ShowGuildDetailInfo()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		m_guildInfoCtrl.PlayShowState(m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine);
		m_guildInfoCtrl.ShowGuildInfo((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024HSd() : null, GuildUIUtil.GetSortGuildMemberList(m_curSortType), m_lastShowType != m_curShowType);
		GuildUIRedPoint.UpdateRedPoint();
		CheckAndShowBattleStageRemind();
	}

	private void OnChangeAnnounceBtnClick(string _1)
	{
		GuildChangeAnnounceNetTask guildChangeAnnounceNetTask = new GuildChangeAnnounceNetTask(_1);
		guildChangeAnnounceNetTask.EventOnStop += (Task task) =>
		{
			GuildChangeAnnounceNetTask guildChangeAnnounceNetTask2 = task as GuildChangeAnnounceNetTask;
			if (guildChangeAnnounceNetTask2.Result == 0)
			{
				m_currPipeLineCtx.SetUpdateMask(new int[1]);
				m_currPipeLineCtx.AddUpdateMask(4);
				StartUpdatePipeLine();
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildChangeAnnouceHint));
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(guildChangeAnnounceNetTask2.Result);
			}
		};
		guildChangeAnnounceNetTask.Start();
	}

	private void OnChangeAutoJoinCb(bool _1)
	{
		GuildSettingModifyNetTask guildSettingModifyNetTask = new GuildSettingModifyNetTask(_1);
		guildSettingModifyNetTask.EventOnStop += (Task task) =>
		{
			GuildSettingModifyNetTask guildSettingModifyNetTask2 = task as GuildSettingModifyNetTask;
			if (guildSettingModifyNetTask2.Result == 0)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildChangeAutoJoinHint));
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(guildSettingModifyNetTask2.Result);
			}
		};
		guildSettingModifyNetTask.Start();
	}

	private void OnGuildMemeberClick(GuildMemberInfo _1)
	{
		string text = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024PeD() : "");
		if (_1 == null || _1.Summary == null || _1.Summary.UserId == text)
		{
			m_currPipeLineCtx.SetUpdateMask(8);
			StartUpdatePipeLine();
		}
		else
		{
			GuildPlayerSimpleInfoUITask.ShowPlayerInfoPanel(_1.Summary, Vector3.zero, PostionType.Left, m_currIntent);
		}
	}

	private void OnGuildKickOutNtf()
	{
		TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildBeKickoutHint));
		WaitAckAndUpdatePipelineMask(GuildPipelineMask.UpdateLayer);
		StartUpdatePipeLine();
	}

	private void OnGuildDisbandNtf()
	{
		TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildDisbandNtf));
		WaitAckAndUpdatePipelineMask(GuildPipelineMask.UpdateLayer);
		StartUpdatePipeLine();
	}

	private void OnRecruitBtnClick()
	{
		IGuild guild = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024HSd() : null);
		if (guild != null)
		{
			int num = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildRecruitMaxNum) - guild._0024MWc();
			recruitCtrl.Show(num, OnRecruitOkBtnClick);
		}
	}

	private void OnUnionBattleBtnClick(UIControllerBase _1)
	{
		GuildBattleMainUITask.StartTaskAndClosePrev(m_currIntent);
	}

	private void OnSpeedUpBtnClick(UIControllerBase _1)
	{
		SendOneAssistMsg(() =>
		{
			ShowDynamicImp(_1: false);
		});
	}

	private void OnResearchBattleBtnClick(UIControllerBase _1)
	{
		if (GuildBattleMainUIUtil.IsGuildResearchValid())
		{
			GuildResearchUITask.StartTaskAndClosePrev(m_currIntent);
			Pause();
		}
	}

	private void OnRecruitOkBtnClick()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IGuild guild = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024HSd() : null);
		if (guild == null)
		{
			return;
		}
		int  = 0;
		if (!guild._0024LWc(projectUPlayerContext.GamePlayer._0024PeD(), out ))
		{
			CommonUtility.ShowErrorCodeStringInfo();
			return;
		}
		GuildRecruitNetWork guildRecruitNetWork = new GuildRecruitNetWork();
		guildRecruitNetWork.EventOnStop += (Task task) =>
		{
			GuildRecruitNetWork guildRecruitNetWork2 = task as GuildRecruitNetWork;
			if (guildRecruitNetWork2.Result == 0)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GuildInviteSuccess);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(guildRecruitNetWork2.Result);
			}
		};
		guildRecruitNetWork.Start();
	}

	private void OnBattleGradeTipBtnClick(UIControllerBase _1)
	{
		battleGradeTipCtrl.Show();
	}

	private void CheckAndShowBattleStageRemind()
	{
		if (GuildBattleMainUIUtil.isBattle() || GuildBattleMainUIUtil.isDeploy())
		{
			int severSeasonId = GuildBattleMainUIUtil.GetSeverSeasonId();
			GuildBattleStage stage = GuildBattleMainUIUtil.GetStage();
			int lastGuildBattleStageRemindSeasonId = GuildBattleMainUIUtil.GetLastGuildBattleStageRemindSeasonId();
			int lastGuildBattleStageRemindStage = GuildBattleMainUIUtil.GetLastGuildBattleStageRemindStage();
			if (severSeasonId != lastGuildBattleStageRemindSeasonId || stage != (GuildBattleStage)lastGuildBattleStageRemindStage)
			{
				GuildBattleMainUIUtil.UpdateLastGuildBattleStageRemindSeasonId(severSeasonId);
				GuildBattleMainUIUtil.UpdateLastGuildBattleStageRemindStage((int)stage);
				battleStageRemindCtrl.Show();
			}
		}
	}

	private void OnBattleStageRemindGoToBtnClick(UIControllerBase _1)
	{
		CloseShowBattleStageRemind(() =>
		{
			OnUnionBattleBtnClick(null);
		});
	}

	private void OnBattleStageRemindCloseBtnClick(UIControllerBase _1)
	{
		CloseShowBattleStageRemind();
	}

	private void CloseShowBattleStageRemind(Action _1 = null)
	{
		UIProcess uIProcess = battleStageRemindCtrl.CreateUIProcess();
		PlayUIProcess(uIProcess, _1: true, (UIProcess uIProcess2, bool flag) =>
		{
			if (flag)
			{
				UnityEngine.Object.Destroy(battleStageRemindCtrl.gameObject);
				m_battleStageRemindCtrl = null;
				if (_1 != null)
				{
					_1();
				}
			}
		});
	}

	private void OnInviteBtnClick()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		if ((projectUPlayerContext.GetCurrServerTime() - m_lastCheckTime).TotalSeconds < 3.0)
		{
			inviteCtrl.Show(m_inviteList, _1: true);
			return;
		}
		m_lastCheckTime = projectUPlayerContext.GetCurrServerTime();
		GuildGetGuildSimpleInfoNetWork guildGetGuildSimpleInfoNetWork = new GuildGetGuildSimpleInfoNetWork(from guildInviteInfo in projectUPlayerContext.GamePlayer._0024HtD()
			select guildInviteInfo.GuildId);
		guildGetGuildSimpleInfoNetWork.EventOnStop += OnGetGuildSimpleInfoAck;
		guildGetGuildSimpleInfoNetWork.Start();
	}

	private void OnCloseBtnClick()
	{
		inviteCtrl.Close();
		m_currPipeLineCtx.SetUpdateMask(new int[1]);
		m_currPipeLineCtx.AddUpdateMask((int)m_curShowType);
		StartUpdatePipeLine();
	}

	private void OnRefuse(GuildSimpleInfo _1)
	{
		if (m_inviteList != null && _1 != null)
		{
			new GuildSendInviteDeclineNetWork(_1.GuildId).Start();
			m_inviteList.Remove(_1);
			inviteCtrl.Show(m_inviteList, _1: false);
		}
	}

	private void OnAgree(GuildSimpleInfo _1)
	{
		if (m_inviteList != null && _1 != null)
		{
			GuildSendInviteAcceptNetWork guildSendInviteAcceptNetWork = new GuildSendInviteAcceptNetWork(_1.GuildId);
			guildSendInviteAcceptNetWork.EventOnStop += OnAgreeAck;
			guildSendInviteAcceptNetWork.Start();
			m_inviteList.Remove(_1);
		}
	}

	private void OnAgreeAck(Task _1)
	{
		if (_1 is GuildSendInviteAcceptNetWork guildSendInviteAcceptNetWork)
		{
			if (guildSendInviteAcceptNetWork.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(guildSendInviteAcceptNetWork.Result);
			}
			if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && !projectUPlayerContext.GamePlayer._0024YSD())
			{
				inviteCtrl.Show(m_inviteList, _1: false);
			}
			else
			{
				inviteCtrl.Close(_1: true);
			}
		}
	}

	private void OnGetGuildSimpleInfoAck(Task _1)
	{
		if (_1 is GuildGetGuildSimpleInfoNetWork guildGetGuildSimpleInfoNetWork)
		{
			if (guildGetGuildSimpleInfoNetWork.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(guildGetGuildSimpleInfoNetWork.Result);
			}
			m_inviteList = guildGetGuildSimpleInfoNetWork.m_guildInfos;
			inviteCtrl.Show(m_inviteList, _1: true);
		}
	}

	private void OnClosMeDetailPage()
	{
		m_guildMeDescCtrl.CloseView();
		m_currPipeLineCtx.SetUpdateMask(4);
		StartUpdatePipeLine();
	}

	private void OnQuitBtnClick()
	{
		GuildMemberInfo myGuildMemberInfo = GuildUIUtil.GetMyGuildMemberInfo();
		if (myGuildMemberInfo == null || myGuildMemberInfo.Title == GuildTitle.Chairman)
		{
			MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildDisband), DisbandGuildImp, null);
		}
		else
		{
			MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildQuitForSure) + ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildQuitCDHint), QuitGuildImp, null);
		}
	}

	private void QuitGuildImp()
	{
		GuildQuitGuildNetTask guildQuitGuildNetTask = new GuildQuitGuildNetTask();
		guildQuitGuildNetTask.EventOnStop += (Task task) =>
		{
			GuildQuitGuildNetTask guildQuitGuildNetTask2 = task as GuildQuitGuildNetTask;
			if (guildQuitGuildNetTask2.Result == 0)
			{
				GuildMeDescCtrl.CloseView();
				WaitAckAndUpdatePipelineMask(GuildPipelineMask.UpdateLayer);
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(guildQuitGuildNetTask2.Result);
			}
		};
		guildQuitGuildNetTask.Start();
	}

	private void DisbandGuildImp()
	{
		GuildDisbandGuildNetTask guildDisbandGuildNetTask = new GuildDisbandGuildNetTask();
		guildDisbandGuildNetTask.EventOnStop += (Task task) =>
		{
			GuildDisbandGuildNetTask guildDisbandGuildNetTask2 = task as GuildDisbandGuildNetTask;
			if (guildDisbandGuildNetTask2.Result == 0)
			{
				GuildMeDescCtrl.CloseView();
				WaitAckAndUpdatePipelineMask(GuildPipelineMask.UpdateLayer);
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(guildDisbandGuildNetTask2.Result);
			}
		};
		guildDisbandGuildNetTask.Start();
	}

	private void OnGuildMemoryBtnClick()
	{
		Debug.Log("Guild GuildMemoryBtnClick");
		OnGuildInfoToggleChange(GuildPipelineMask.ShowGuildMemory);
	}

	private void ShowGuildMemory()
	{
		if (m_curShowType == GuildPipelineMask.ShowGuildMemory)
		{
			IGuild guild = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024HSd() : null);
			guildMemoryCtrl.ShowInfo(guild);
		}
	}

	private void OnCloseMemoryTask()
	{
		guildMemoryCtrl.Close();
		m_currPipeLineCtx.SetUpdateMask((int)m_lastShowType);
		StartUpdatePipeLine();
	}

	private void OnMissionBtnClick()
	{
		Debug.Log("Guild GuildMissionBtnClick");
		SetSetStatePipelineContext(_1: true);
		OnGuildInfoToggleChange(GuildPipelineMask.ShowGuildMissionTask);
	}

	private void ShowGuildTask(GuildPipelineMask _1)
	{
		if (m_curShowType == _1 && GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && projectUPlayerContext.GamePlayer._0024HSd() != null)
		{
			bool setStateInPipelineContext = GetSetStateInPipelineContext();
			guildMissionCtrl.ShowTaskInfo(projectUPlayerContext.GamePlayer._0024HSd()._0024Txc(), setStateInPipelineContext, delegate
			{
				CloseHaveGuildUI();
			});
		}
	}

	private void OnCloseGuildTask()
	{
		guildMissionCtrl.Close();
		m_currPipeLineCtx.SetUpdateMask(4);
		StartUpdatePipeLine();
	}

	private void MissionCompletedConfirmReq(int _1)
	{
		GetGuildMissionGetRewardNetWork getGuildMissionGetRewardNetWork = new GetGuildMissionGetRewardNetWork(_1);
		getGuildMissionGetRewardNetWork.EventOnStop += OnMissionCompletedConfirmAck;
		getGuildMissionGetRewardNetWork.Start();
	}

	private void OnMissionCompletedConfirmAck(Task _1)
	{
		if (!(_1 is GetGuildMissionGetRewardNetWork getGuildMissionGetRewardNetWork))
		{
			Debug.LogError("GetGuildMissionGetRewardNetWork == null");
		}
		else if (getGuildMissionGetRewardNetWork.IsNetworkError)
		{
			Debug.LogError("GetGuildMissionGetRewardNetWork.IsNetworkError");
		}
		else if (getGuildMissionGetRewardNetWork.Result == 0)
		{
			SetSetStatePipelineContext(_1: false);
			OnGuildInfoToggleChange(GuildPipelineMask.ShowGuildMissionTask);
			if (getGuildMissionGetRewardNetWork.RewardBagItems != null && getGuildMissionGetRewardNetWork.RewardBagItems.Count > 0)
			{
				ShowRewardUITask.StartUITask(getGuildMissionGetRewardNetWork.RewardBagItems);
			}
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(getGuildMissionGetRewardNetWork.Result);
		}
	}

	private void SetSetStatePipelineContext(bool _1)
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam(m_keySetUIState, _1);
		}
	}

	private bool GetSetStateInPipelineContext(bool _1 = true)
	{
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		bool result = _1;
		if (uIIntentCustom != null && uIIntentCustom.TryGetParam(m_keySetUIState, out var _))
		{
			result = uIIntentCustom.GetStructParam<bool>(m_keySetUIState);
		}
		return result;
	}

	private void InitNoGuildUIController()
	{
		m_guildListCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
		m_guildListCtrl.SetButtonClickListener("m_closeBtnJoin", OnCloseBtnClick);
		m_guildListCtrl.EventOnCreateGuild += OnCreateGuild;
		m_guildListCtrl.EventOnSearchList += UpdateSearchList;
		m_guildListCtrl.EventOnChangeRecommondList += UpdateRecommondList;
		m_guildListCtrl.EventOnApplyGuild += OnApplyGuild;
		m_guildListCtrl.EventOnChangePage += OnGuildInfoToggleChange;
		m_guildListCtrl.EventOnTempBlockBtnClick += OnTempBlockBtnClick;
		m_guildListCtrl.EventOnGuildManifesto += OnGuildManifesto;
		m_guildListCtrl.EventOnShowInviteList += OnInviteBtnClick;
	}

	private void UpdateRecommondList()
	{
		GuildRandomListReqNetTask guildRandomListReqNetTask = new GuildRandomListReqNetTask(m_recommendPage++);
		guildRandomListReqNetTask.EventOnStop += (Task task) =>
		{
			GuildRandomListReqNetTask guildRandomListReqNetTask2 = task as GuildRandomListReqNetTask;
			if (guildRandomListReqNetTask2.Result == 0)
			{
				m_bGetGuildList = false;
				m_guildRecommondList.Clear();
				m_guildRecommondList.AddRange(guildRandomListReqNetTask2.guildList);
				OnGuildInfoToggleChange(GuildPipelineMask.ShowListRecommond);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(guildRandomListReqNetTask2.Result);
			}
		};
		guildRandomListReqNetTask.Start();
	}

	private void ShowRecommondList()
	{
		if (m_curShowType == GuildPipelineMask.ShowListRecommond)
		{
			m_guildListCtrl.PlayShowState(m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine);
			m_guildListCtrl.ShowRecommondList(m_guildRecommondList);
		}
	}

	private void UpdateSearchList(string _1)
	{
		UpdateSearchListWithCallback(_1, GuildSearchMode.Name, delegate
		{
			OnGuildInfoToggleChange(GuildPipelineMask.ShowListSearch);
		});
	}

	private void UpdateSearchListWithCallback(string _1, GuildSearchMode _1, Action<string, bool> _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			m_guildSearchList = null;
			if (_1 != null)
			{
				_1(_1, arg2: false);
			}
			return;
		}
		GuildSearchReqNetTask guildSearchReqNetTask = new GuildSearchReqNetTask(_1, _1);
		guildSearchReqNetTask.EventOnStop += (Task task) =>
		{
			GuildSearchReqNetTask guildSearchReqNetTask2 = task as GuildSearchReqNetTask;
			if (guildSearchReqNetTask2.Result == 0)
			{
				m_guildSearchList = guildSearchReqNetTask2.searchResultList;
				if (_1 != null)
				{
					_1(_1, arg2: true);
				}
			}
			else
			{
				m_guildSearchList = null;
				CommonUtility.ShowErrorCodeStringInfo(guildSearchReqNetTask2.Result);
				if (_1 != null)
				{
					_1(_1, arg2: false);
				}
			}
		};
		guildSearchReqNetTask.Start();
	}

	private void ShowSearchList(List<GuildSummaryInfo> _1)
	{
		if (m_curShowType == GuildPipelineMask.ShowListSearch || m_curShowType == GuildPipelineMask.ShowListRecommond)
		{
			m_guildListCtrl.PlayShowState(m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine);
			if (_1 == null || _1.Count < 1)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildSearchNoGuild));
			}
			m_guildListCtrl.ShowRecommondList(_1);
		}
	}

	private void ShowCreateGuildPage()
	{
		if (m_curShowType == GuildPipelineMask.ShowListCreate)
		{
			m_guildListCtrl.ShowCreateGuildPage();
		}
	}

	private void OnCreateGuild(string _1, string _1, bool _1)
	{
		if (string.IsNullOrEmpty(string.IsNullOrEmpty(_1) ? _1 : _1.Trim()))
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildSearchGuildNameNull));
			return;
		}
		int _2 = 0;
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		if (!projectUPlayerContext.GamePlayer._0024btD(out _2))
		{
			if (_2 == 6170)
			{
				GotoStore();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
			}
			return;
		}
		GuildCreateReqNetTask guildCreateReqNetTask = new GuildCreateReqNetTask(_1, _1, _1);
		guildCreateReqNetTask.EventOnStop += (Task task) =>
		{
			GuildCreateReqNetTask guildCreateReqNetTask2 = task as GuildCreateReqNetTask;
			if (guildCreateReqNetTask2.Result == 0)
			{
				m_currPipeLineCtx.SetUpdateMask(new int[1]);
				m_currPipeLineCtx.AddUpdateMask(4);
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(guildCreateReqNetTask2.Result);
			}
		};
		guildCreateReqNetTask.Start();
	}

	private void GotoStore()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ItemOnCreateGuild);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataConfigableConstInt);
		MessageBox.Show(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_BuyAsk), (configDataItemInfo != null) ? ConfigDataUtils._0024kGb(configDataItemInfo.ItemNameStrKey) : "？？？"), () =>
		{
			int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ItemOnCreateGuildStoreId);
			int configDataConfigableConstInt3 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ItemOnCreateGuildStoreGoodId);
			WindowJump.JumpToStore((StoreId)configDataConfigableConstInt2, configDataConfigableConstInt3, m_currIntent);
		}, null);
	}

	private void OnApplyGuild(GuildSummaryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.IsMemberFlowFrequently)
		{
			MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildJoinHint), () =>
			{
				OnApplyGuildImp(_1);
			}, null);
		}
		else
		{
			OnApplyGuildImp(_1);
		}
	}

	private void OnGuildManifesto(GuildSummaryInfo _1)
	{
		if (_1 != null)
		{
			manifestoCtrl.ShowStateCtrl(_1.Announcement);
		}
	}

	private void OnApplyGuildImp(GuildSummaryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		GuildApplyGuildNetTask guildApplyGuildNetTask = new GuildApplyGuildNetTask(_1);
		guildApplyGuildNetTask.EventOnStop += (Task task) =>
		{
			GuildApplyGuildNetTask guildApplyGuildNetTask2 = task as GuildApplyGuildNetTask;
			if (guildApplyGuildNetTask2.Result == 0)
			{
				WaitAckAndUpdatePipelineMask(GuildPipelineMask.ShowGuildInfo);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(guildApplyGuildNetTask2.Result);
			}
		};
		guildApplyGuildNetTask.Start();
	}

	private void OnTempBlockBtnClick()
	{
		OnChangeAnnounceBtnClick("");
	}

	private void OnGuildJoinNtf()
	{
		WaitAckAndUpdatePipelineMask(GuildPipelineMask.ShowGuildInfo);
	}

	private void OnStoreBtnClick()
	{
		Debug.Log("Guild StoreBtnClick");
		WindowJump.JumpToStore(StoreId.StoreId_OldWorldClassic, 0, m_currIntent);
	}

	private void OnRankBtnClick()
	{
		Debug.Log("Guild RankBtnClick");
		GuildBattleRankUITask.StartUITask(m_currIntent, null, delegate
		{
			Pause();
		});
	}

	private void OnCloseStoreTask()
	{
		guildStoreCtrl.Close();
		m_currPipeLineCtx.SetUpdateMask(4);
		StartUpdatePipeLine();
	}

	private void OnItemClick(FixedStoreItem _1)
	{
		StoreUIBuyTask.StartBuyTask(10, _1, OnBuyItemAck);
	}

	private void OnBuyItemAck(bool _1)
	{
		SetSetStatePipelineContext(_1: false);
		m_currPipeLineCtx.SetUpdateMask(7);
		StartUpdatePipeLine();
	}
}
