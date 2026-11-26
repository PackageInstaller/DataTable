using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModulePlayerReady : UIModule
{
	protected const string SELECT_TAB = "selectTab";

	protected const string ACTIVE_ROOT = "active_root";

	protected const string TOGGLE_READY = "toggle_ready";

	protected const string TEXT_CHANGE_FORMATION = "text_changeFormation";

	protected const string TEXT_CHANGE_MAP = "text_changeMap";

	protected const string TEXT_CHANGE_MODE = "text_changeMode";

	protected LTabGroupBinderWrapInt m_selectTab;

	protected GameObjectBinderWrapBool m_activeRoot;

	protected LToggleBinderWrapBool m_toggleReady;

	protected LTextMeshProUGUIBinderWrap<string> m_textChangeFormation;

	protected LTextMeshProUGUIBinderWrap<string> m_textChangeMap;

	protected LTextMeshProUGUIBinderWrap<string> m_textChangeMode;

	protected const string READY_ANIMATION = "readyAnimation";

	protected const string PET_EDIT_ANIMATION = "petEditAnimation";

	protected const string MAP_EDIT_ANIMATION = "mapEditAnimation";

	protected const string HERO_EDIT_ANIMATION = "heroEditAnimation";

	protected Animation m_readyAnimation;

	protected Animation m_petEditAnimation;

	protected Animation m_mapEditAnimation;

	protected Animation m_heroEditAnimation;

	private const float STATE_IN_DELAY = 0.12f;

	private const string STATE_IN_TIMER = "playerReadyStateIn";

	private const string SFX_READY_OUT_YOU = "Play_SFX_System_QiboBattle_18_BattleReady_Out_You";

	private const string SFX_READY_OUT_OPPONENT = "Play_SFX_System_QiboBattle_17_BattleReady_Out_Opponent";

	private const string SFX_READY_IN_YOU = "Play_SFX_System_QiboBattle_16_BattleReady_In_You";

	private const string SFX_READY_IN_OPPONENT = "Play_SFX_System_QiboBattle_15_BattleReady_In_Opponent";

	private const string SFX_EDITOR_READY_IN_OPPONENT = "Play_SFX_System_QiboBattle_19_EditorReady_In_Opponent";

	private int m_playerId;

	private bool m_isPlayerSelf;

	private bool m_deferStateSync;

	private bool m_stateInitialized;

	private PetDuelPlayerState? m_tabId;

	private PetDuelPlayerState? m_curState;

	private TimerComponent m_timerComponent;

	public override void BindComponent()
	{
		base.BindComponent();
		m_readyAnimation = bind.GetComponent<Animation>("readyAnimation");
		m_petEditAnimation = bind.GetComponent<Animation>("petEditAnimation");
		m_mapEditAnimation = bind.GetComponent<Animation>("mapEditAnimation");
		m_heroEditAnimation = bind.GetComponent<Animation>("heroEditAnimation");
		m_selectTab = new LTabGroupBinderWrapInt("selectTab", bind);
		m_activeRoot = new GameObjectBinderWrapBool("active_root", bind);
		m_toggleReady = new LToggleBinderWrapBool("toggle_ready", bind);
		m_textChangeFormation = new LTextMeshProUGUIBinderWrap<string>("text_changeFormation", bind);
		m_textChangeMap = new LTextMeshProUGUIBinderWrap<string>("text_changeMap", bind);
		m_textChangeMode = new LTextMeshProUGUIBinderWrap<string>("text_changeMode", bind);
	}

	public override void Created()
	{
		m_activeRoot.Value = false;
	}

	public void InitModule(PetDuelPlayerState state, int playerId, bool deferStateSync = false)
	{
		m_playerId = playerId;
		m_deferStateSync = deferStateSync;
		m_isPlayerSelf = playerId == (int)AzurWorld.playerMgr.myPlayerId;
		m_stateInitialized = true;
		if (m_isPlayerSelf && m_deferStateSync)
		{
			KiboDuelArenaLuaWrapper.ReqChangeUIStatus(m_playerId, 0);
		}
		m_activeRoot.Value = true;
		m_textChangeFormation.Value = TDWordsTable.GetValue("ui_kiboDuel_21");
		m_textChangeMap.Value = TDWordsTable.GetValue("ui_kiboDuel_23");
		m_textChangeMode.Value = TDWordsTable.GetValue("ui_kiboDuel_21");
		SetPlayerState(state);
	}

	public void SyncPlayerState()
	{
		if (m_stateInitialized && m_isPlayerSelf && m_tabId.HasValue)
		{
			m_deferStateSync = false;
			KiboDuelArenaLuaWrapper.ReqChangeUIStatus(m_playerId, (int)m_tabId.Value);
		}
	}

	public void SetReady(bool isReady)
	{
		m_toggleReady.Value = isReady;
	}

	public void SetPlayerState(PetDuelPlayerState state)
	{
		if (!m_stateInitialized || m_tabId == state)
		{
			return;
		}
		PetDuelPlayerState? tabId = m_tabId;
		m_tabId = state;
		m_timerComponent?.RemoveTimer("playerReadyStateIn");
		if (m_isPlayerSelf)
		{
			if (state == PetDuelPlayerState.Ready && tabId.HasValue)
			{
				KiboDuelArenaLuaWrapper.ReqTeamV2Prepare(isCancel: false);
			}
			else if (tabId == PetDuelPlayerState.Ready)
			{
				KiboDuelArenaLuaWrapper.ReqTeamV2Prepare(isCancel: true);
			}
			if (!m_deferStateSync)
			{
				SyncPlayerState();
			}
		}
		m_activeRoot.Value = state != PetDuelPlayerState.None;
		if (state == PetDuelPlayerState.None)
		{
			m_curState = null;
		}
		else if (m_curState == state)
		{
			StateIn(state);
		}
		else if (m_curState.HasValue)
		{
			switch (m_curState.Value)
			{
			case PetDuelPlayerState.Ready:
				m_readyAnimation.Play("anim_toggle_ready_on_out");
				break;
			case PetDuelPlayerState.UnReady:
				m_readyAnimation.Play("anim_toggle_ready_off_out");
				break;
			case PetDuelPlayerState.Formation:
				m_petEditAnimation.Play("anim_state_changeFormation_out");
				break;
			case PetDuelPlayerState.MapEdit:
				m_mapEditAnimation.Play("anim_state_changeMap_out");
				break;
			case PetDuelPlayerState.ModeEdit:
				m_heroEditAnimation.Play("anim_state_changeMode_out");
				break;
			}
			if (m_timerComponent == null)
			{
				m_timerComponent = AddComponent<TimerComponent>();
			}
			m_timerComponent.AddTimerOnce("playerReadyStateIn", OnStateInTimer, 0.12f);
		}
		else
		{
			StateIn(state);
		}
	}

	public override void OnClose()
	{
		m_stateInitialized = false;
		m_timerComponent?.ClearTimer();
		m_tabId = null;
		m_curState = null;
		m_deferStateSync = false;
		m_isPlayerSelf = false;
		m_activeRoot.Value = false;
		base.OnClose();
	}

	private void OnStateInTimer(float deltaTime)
	{
		if (m_stateInitialized && m_tabId.HasValue)
		{
			StateIn(m_tabId.Value);
		}
	}

	private void StateIn(PetDuelPlayerState state)
	{
		SetStateTab(state);
		m_curState = state;
		switch (state)
		{
		case PetDuelPlayerState.Ready:
			m_readyAnimation.Play("anim_toggle_ready_on_in");
			break;
		case PetDuelPlayerState.UnReady:
			m_readyAnimation.Play("anim_toggle_ready_off_in");
			break;
		case PetDuelPlayerState.Formation:
			m_petEditAnimation.Play("anim_state_changeFormation_in");
			break;
		case PetDuelPlayerState.MapEdit:
			m_mapEditAnimation.Play("anim_state_changeMap_in");
			break;
		case PetDuelPlayerState.ModeEdit:
			m_heroEditAnimation.Play("anim_state_changeMode_in");
			break;
		}
	}

	private void SetStateTab(PetDuelPlayerState state)
	{
		switch (state)
		{
		case PetDuelPlayerState.UnReady:
			m_selectTab.Value = 1;
			if (m_curState == PetDuelPlayerState.Ready)
			{
				if (m_isPlayerSelf)
				{
					GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_18_BattleReady_Out_You");
				}
				else
				{
					GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_17_BattleReady_Out_Opponent");
				}
			}
			break;
		case PetDuelPlayerState.Ready:
			m_selectTab.Value = (int)state;
			if (m_curState == PetDuelPlayerState.UnReady)
			{
				if (m_isPlayerSelf)
				{
					GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_16_BattleReady_In_You");
				}
				else
				{
					GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_15_BattleReady_In_Opponent");
				}
			}
			break;
		default:
			if (!m_isPlayerSelf)
			{
				GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_19_EditorReady_In_Opponent");
			}
			m_selectTab.Value = (int)state;
			break;
		}
	}
}
