using System.Collections.Generic;
using Assets.Scripts.Gameplay.UI.Page;
using Assets.Scripts.Gameplay.UI.Page.TeamMatch;
using Assets.Scripts.Gameplay.UI.Page.TeamMatch.Material;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using UnityEngine.Rendering.Azur.Quality;

namespace Lens.Gameplay.UI;

public class ModuleTeamMatchMaterial : UIModule
{
	protected const string LIST_HERO = "list_hero";

	protected const string BTN_START_FIGHT = "btn_startFight";

	protected const string TXT_TEAM_NAME = "txt_teamName";

	protected const string BTN_READY = "btn_ready";

	protected const string BTN_START = "btn_start";

	protected const string BTN_START_RANDOM = "btn_startRandom";

	protected const string BTN_EXIT_TEAM = "btn_exitTeam";

	protected const string GB_RANDOMING = "gb_randoming";

	protected const string BTN_CANCEL_RANDOM = "btn_cancelRandom";

	protected const string TXT_RANDOM_TIME = "txt_randomTime";

	protected const string GO_READYING = "go_readying";

	protected const string TXT_READY_TIME = "txt_readyTime";

	protected const string GB_ENTERING = "gb_entering";

	protected const string TEXT_ENTER_TIME = "text_enterTime";

	protected const string GB_CREATE_TEAMING = "gb_createTeaming";

	protected const string BTN_CREATE_TEAM = "btn_createTeam";

	protected const string GB_RANDOM_SUCESS = "gb_randomSucess";

	protected const string GB_RANDOM_PROGRESS = "gb_randomProgress";

	protected const string GB_CREATE_TEAM_SUCESS_TIP = "gb_createTeamSucessTip";

	protected const string GB_START_TIP = "gb_startTip";

	protected const string GB_EXIT_TEAM_TIP = "gb_exitTeamTip";

	protected const string TXT_MSG_TIP = "txt_msgTip";

	protected const string BTN_URGE = "btn_urge";

	protected const string BTN_CANCELREADY = "btn_cancelready";

	protected const string BTN_SETTING = "btn_setting";

	protected const string GB_LOADING = "gb_loading";

	protected const string BTN_RECRUIT = "btn_recruit";

	protected const string BTN_CHAT = "btn_chat";

	protected const string GB_ENTER_LOCKING = "gb_enterLocking ";

	protected LTextMeshProUGUIBinderWrap<string> m_txtMsgTip;

	private TeamMatchStore m_store;

	private TeamMatchMain<TeamMatchMaterialItem, TeamMatchMaterialItemSet> m_TeamMatchMain;

	private LList m_heroList;

	private RenderTextureList rdComp;

	private RectTransform gb_createTeamSucessTip;

	private RectTransform gb_startTip;

	private RectTransform gb_exitTeamTip;

	private List<Transform> randomHideList = new List<Transform>();

	private float m_savedRenderScale = -1f;

	private int m_savedSuperResIndex = -1;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtMsgTip = new LTextMeshProUGUIBinderWrap<string>("txt_msgTip", bind);
	}

	public override void Created()
	{
		m_heroList = bind.Get<RectTransform>("list_hero").GetComponent<LList>();
		rdComp = gameObject.GetComponent<RenderTextureList>();
		gb_exitTeamTip = bind.Get<RectTransform>("gb_exitTeamTip");
		gb_createTeamSucessTip = bind.Get<RectTransform>("gb_createTeamSucessTip");
		gb_startTip = bind.Get<RectTransform>("gb_startTip");
	}

	public override void OnPreOpen()
	{
		ApplyMallRenderScale();
		base.OnPreOpen();
	}

	public override void OnClose()
	{
		RestoreMallRenderScale();
		m_TeamMatchMain.Destroy();
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.RandomStateUpdate, OnRandomStateUpdate);
	}

	private void InitUI()
	{
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.RandomStateUpdate, OnRandomStateUpdate);
		LButton component = bind.Get<RectTransform>("btn_ready").GetComponent<LButton>();
		LButton component2 = bind.Get<RectTransform>("btn_start").GetComponent<LButton>();
		LButton component3 = bind.Get<RectTransform>("btn_startRandom").GetComponent<LButton>();
		LButton component4 = bind.Get<RectTransform>("btn_cancelRandom").GetComponent<LButton>();
		RectTransform gbRandoming = bind.Get<RectTransform>("gb_randoming");
		RectTransform gbCreateTeaming = bind.Get<RectTransform>("gb_createTeaming");
		LButton component5 = bind.Get<RectTransform>("btn_createTeam").GetComponent<LButton>();
		LTextMeshProUGUI component6 = bind.Get<RectTransform>("txt_readyTime").GetComponent<LTextMeshProUGUI>();
		RectTransform goReadying = bind.Get<RectTransform>("go_readying");
		LButton component7 = bind.Get<RectTransform>("btn_cancelready").GetComponent<LButton>();
		LButton component8 = bind.Get<RectTransform>("btn_setting").GetComponent<LButton>();
		LButton component9 = bind.Get<RectTransform>("btn_recruit").GetComponent<LButton>();
		LButton component10 = bind.Get<RectTransform>("btn_chat").GetComponent<LButton>();
		RectTransform gbEnterLocking = bind.Get<RectTransform>("gb_enterLocking ");
		LButton component11 = bind.Get<RectTransform>("btn_exitTeam").GetComponent<LButton>();
		LTextMeshProUGUI component12 = bind.Get<RectTransform>("txt_randomTime").GetComponent<LTextMeshProUGUI>();
		LTextMeshProUGUI component13 = bind.Get<RectTransform>("text_enterTime").GetComponent<LTextMeshProUGUI>();
		RectTransform gbEntering = bind.Get<RectTransform>("gb_entering");
		RectTransform gbRandomSucess = bind.Get<RectTransform>("gb_randomSucess");
		RectTransform gbRandomProgress = bind.Get<RectTransform>("gb_randomProgress");
		LButton component14 = bind.Get<RectTransform>("btn_urge").GetComponent<LButton>();
		ModuleMultipleSlider gbLoad = AddModule<ModuleMultipleSlider, GameObject>(this, bind.Get<RectTransform>("gb_loading").gameObject);
		randomHideList.Add(component8.transform);
		randomHideList.Add(component9.transform);
		randomHideList.Add(component10.transform);
		m_TeamMatchMain = new TeamMatchMain<TeamMatchMaterialItem, TeamMatchMaterialItemSet>(this, m_heroList);
		m_TeamMatchMain.gb_createTeamSucessTip = gb_createTeamSucessTip;
		m_TeamMatchMain.gb_exitTeamTip = gb_exitTeamTip;
		m_TeamMatchMain.gb_startTip = gb_startTip;
		m_TeamMatchMain.m_txtMsgTip = m_txtMsgTip;
		TeamMatchRandomBeh teamMatchRandomBeh = new TeamMatchRandomBeh(m_store.Beh);
		teamMatchRandomBeh.InitUI(component4, component3, gbRandoming, component12, gbRandomSucess, gbRandomProgress);
		TeamMatchNoneBeh teamMatchNoneBeh = new TeamMatchNoneBeh(m_store.Beh);
		teamMatchNoneBeh.InitUI(gbCreateTeaming, component5, component3, component11, component8, component9, component10);
		teamMatchNoneBeh.SetRandomBeh(teamMatchRandomBeh);
		TeamMatchCreateTeamBeh teamMatchCreateTeamBeh = new TeamMatchCreateTeamBeh(m_store.Beh);
		teamMatchCreateTeamBeh.InitUI(gbCreateTeaming, component2, component3, component11, component14, component8, component9, component10);
		teamMatchCreateTeamBeh.SetRandomBeh(teamMatchRandomBeh);
		TeamMatchReadyBeh teamMatchReadyBeh = new TeamMatchReadyBeh(m_store.Beh);
		teamMatchReadyBeh.InitUI(component, goReadying, component6, component7);
		TeamMatchEnterBeh teamMatchEnterBeh = new TeamMatchEnterBeh(m_store.Beh);
		teamMatchEnterBeh.InitUI(gbEntering, component13, gbEnterLocking);
		TeamMatchLoadBeh teamMatchLoadBeh = new TeamMatchLoadBeh(m_store.Beh);
		teamMatchLoadBeh.InitUI(gbLoad);
		m_TeamMatchMain.AddBeh(teamMatchNoneBeh);
		m_TeamMatchMain.AddBeh(teamMatchCreateTeamBeh);
		m_TeamMatchMain.AddBeh(teamMatchRandomBeh);
		m_TeamMatchMain.AddBeh(teamMatchReadyBeh);
		m_TeamMatchMain.AddBeh(teamMatchEnterBeh);
		m_TeamMatchMain.AddBeh(teamMatchLoadBeh);
		m_TeamMatchMain.AddScene(rdComp);
		m_TeamMatchMain.Start();
	}

	public void Init(int systemId, CampaignType campType, object pram = null)
	{
		RefreshDungeon(systemId, campType);
		if (m_TeamMatchMain == null)
		{
			InitUI();
		}
	}

	private void RefreshDungeon(int systemId, CampaignType campType)
	{
		m_store = StoreManager.GetStore<TeamMatchStore>();
		m_store.Beh.InitDungeon(systemId, campType);
		if (m_TeamMatchMain != null)
		{
			m_TeamMatchMain.DoNextBeh(m_store.Beh.CurBehType);
			m_heroList.totalCount = m_store.Beh.SlotList.Count;
			m_heroList.ReloadData(isReload: true);
		}
	}

	private void OnRandomStateUpdate(TeamMatchEvents eventEnum, VarList param)
	{
		foreach (Transform randomHide in randomHideList)
		{
			bool flag = !param.GetBool(0) || m_store.Beh.IsCreateSTeamed();
			randomHide.transform.localScale = (flag ? Vector3.one : Vector3.zero);
		}
	}

	private void OnSlotClick(TeamMatchMaterialItem item)
	{
	}

	public bool CanShowChangeLevel()
	{
		if (!m_store.Beh.IsCreateSTeamed())
		{
			return true;
		}
		if (m_store.Beh.MyIsLeader() && (m_TeamMatchMain.CurBehType == ModuleBehType.None || m_TeamMatchMain.CurBehType == ModuleBehType.CreateTeam))
		{
			return true;
		}
		return false;
	}

	public override void OnShow()
	{
		ApplyMallRenderScale();
		base.OnShow();
	}

	public override void OnHide()
	{
		RestoreMallRenderScale();
		base.OnHide();
	}

	private void ApplyMallRenderScale()
	{
		if (m_savedRenderScale >= 0f)
		{
			return;
		}
		float renderScale = UniversalRenderPipeline.renderScale;
		if (!Mathf.Approximately(renderScale, 1f))
		{
			m_savedRenderScale = renderScale;
			QualityAgent<AzurCommonSettings> azur = AzurQualityIDs.Azur;
			m_savedSuperResIndex = azur?.Data.SuperResolutionRatio.Index ?? (-1);
			if (azur != null)
			{
				azur.Data.RenderScale.SetValue(1f);
			}
			else
			{
				UniversalRenderPipeline.renderScale = 1f;
			}
		}
	}

	private void RestoreMallRenderScale()
	{
		if (m_savedRenderScale < 0f)
		{
			return;
		}
		float savedRenderScale = m_savedRenderScale;
		int savedSuperResIndex = m_savedSuperResIndex;
		m_savedRenderScale = -1f;
		m_savedSuperResIndex = -1;
		QualityAgent<AzurCommonSettings> azur = AzurQualityIDs.Azur;
		if (azur != null)
		{
			azur.Data.RenderScale.SetValue(savedRenderScale);
			if (savedSuperResIndex >= 0)
			{
				azur.Data.SuperResolutionRatio.SetIndexWithoutNotify(savedSuperResIndex);
			}
		}
		else
		{
			UniversalRenderPipeline.renderScale = savedRenderScale;
		}
	}
}
