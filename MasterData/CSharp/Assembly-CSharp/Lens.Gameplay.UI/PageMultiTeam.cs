using System;
using System.Collections.Generic;
using System.Text;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageMultiTeam")]
public class PageMultiTeam : Page, IEscSystem, IUISystem
{
	private enum EMATCHTYPE
	{
		None,
		Time,
		Normal,
		Fight
	}

	private enum EPlayModuleEnum
	{
		None,
		ModuleCommonTop,
		ModuleMultiTeamReady,
		ModuleMultiTeam
	}

	private string C_Matchs = string.Empty;

	private int m_index;

	private HashSet<int> m_InviteSet = new HashSet<int>();

	private ulong m_SelfPlayerId;

	private TimerComponent m_TimerComponent;

	private int C_MAX_TIME_NUM = 180;

	private float m_StartMatchTime;

	private StringBuilder m_CountdownBuilder = new StringBuilder(15);

	private bool m_NeesRefershFormation;

	private int m_CurrentLevel;

	private int changeTargetWaitTimeCount;

	private int onSelect_PalyerId;

	private bool isTimeOver;

	private bool isReplied;

	private bool isInit;

	private bool isInitAudio = true;

	private bool isStartMatch;

	private bool isStartMemberMatch;

	private bool isStartLeaderMatch;

	private List<bool> m_slotState = new List<bool>();

	private List<bool> m_readyState = new List<bool>();

	private List<int> m_mainHeroId = new List<int>();

	private string TimeKey = "PageMutilTeamTimeKey";

	private Vector2[] m_PcDetailInfoPos = new Vector2[3]
	{
		new Vector2(-846f, -375f),
		new Vector2(424f, -375f),
		new Vector2(834f, -375f)
	};

	private Vector2[] m_MobileDetailInfoPos = new Vector2[3]
	{
		new Vector2(-1000f, -237f),
		new Vector2(14f, -237f),
		new Vector2(406f, -237f)
	};

	private List<MultiInfoIdData> m_MultiInfos = new List<MultiInfoIdData>();

	private uint m_surpriseEndTime;

	private readonly HashSet<string> m_MultiStatePageSet = new HashSet<string> { "pageMainCity", "pageEntrustChallenge", "pageEntrustTaskEntrance", "pageCommonTip" };

	private readonly Dictionary<int, string> m_PosToTimerNameMap = new Dictionary<int, string>
	{
		{ 0, "invite_timer_0" },
		{ 1, "invite_timer_1" },
		{ 2, "invite_timer_2" }
	};

	private ModuleCommonTop m_ModuleCommonTop = new ModuleCommonTop();

	private ModuleMultiTeam m_ModuleMultiTeam = new ModuleMultiTeam();

	private ModuleTeamReady m_ModuleTeamReady = new ModuleTeamReady();

	private ModuleCurrency m_moduleCurrency = new ModuleCurrency();

	private LTextMeshProUGUI m_TextTitle;

	private GameObject m_GoMatchTips;

	private LTextMeshProUGUI m_TextMatchTips;

	private LButton m_BtnFormation;

	private LButton m_BtnExit;

	private LButton m_BtnChat;

	private LButton m_BtnBg;

	private GameObject m_GoChance;

	private GameObject m_GoEnterRedDot;

	private LButton m_BtnInvite;

	private LButton m_BtnInvitedMembers;

	private GameObject m_GoTime;

	private GameObject m_GoNoraml;

	private GameObject m_GoFight;

	private GameObject m_GoBottom;

	private Animator m_AnimatorBG;

	private GameObject m_GoSurprise;

	private LTextMeshProUGUI m_TextSurprise;

	private LTextMeshProUGUI m_TextTitleSurprise;

	private RectTransform m_GoRedDotChat;

	private MultiTeamStore m_MultiTeamStore => StoreManager.GetStore<MultiTeamStore>();

	public void OnEsc()
	{
		OnExit();
	}

	public override void Created()
	{
		InitStaticModule();
		InitStaticUI();
		InputManager.AddKeyListener(EInputKeyType.EMultiChat, OnChatEnter);
		C_Matchs = TDWordsTable.GetValue("residual_code_pagemultiteam_01");
	}

	public override void Destroy()
	{
		base.Destroy();
		ClearStaticModule();
		ClearStaticUI();
		InputManager.RemoveKeyListener(EInputKeyType.EMultiChat, OnChatEnter);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (options is PageMultiData pageMultiData)
		{
			m_CurrentLevel = pageMultiData.LevelId;
		}
		AudioManager.Play("Play_SFX_System_UI_PamiAdventure_Team_Open");
		m_SelfPlayerId = LuaShitManager.L_PlayerStore.DoFunc<ulong>("getPlayerId");
		m_MultiTeamStore.ChangePlayerState(EMultiTeamPlayerState.InTeam);
		m_TimerComponent = AddComponent<TimerComponent>();
		EventAdapter<EMultiTeamEvents>.instance?.Listen(EMultiTeamEvents.MultiTeamMemberUpdate, UpdateTeam);
		EventAdapter<EMultiTeamEvents>.instance?.Listen(EMultiTeamEvents.MultiTeamNeedReady, UpdateNeedReady);
		EventAdapter<EMultiTeamEvents>.instance?.Listen(EMultiTeamEvents.MultiTeamUIStateChange, UpdateUIState);
		EventAdapter<EMultiTeamEvents>.instance?.Listen(EMultiTeamEvents.MultiTeamIsReady, UpdateReadyState);
		EventAdapter<EMultiTeamEvents>.instance?.Listen(EMultiTeamEvents.MultiTeamIsMatching, UpdateMatching);
		EventAdapter<EMultiTeamEvents>.instance?.Listen(EMultiTeamEvents.MultiTeamLeaderChange, ChangeLeader);
		EventAdapter<EMultiTeamEvents>.instance?.Listen(EMultiTeamEvents.MultiInviteFriend, InviteFriend);
		EventAdapter<EMultiTeamEvents>.instance?.Listen(EMultiTeamEvents.MultiTeamChangeTarget, ChangeTarget);
		EventAdapter<EMultiTeamEvents>.instance?.Listen(EMultiTeamEvents.MultiEnterRedDot, RefreshRedDot);
		LuaShitManager.ReddotManager.DoAction("registerReddot", m_GoRedDotChat, "Chat");
		m_ModuleMultiTeam.AddInviteCallback(OnClickInvite);
		m_ModuleMultiTeam.AddClickCallback(OpenPlayerDetail);
		m_BtnExit?.onClick.AddListener(OnExit);
		m_BtnFormation?.onClick.AddListener(OnFormation);
		m_BtnChat?.onClick.AddListener(OnChat);
		m_BtnInvite?.onClick.AddListener(OnClickChangeInvite);
		m_BtnInvitedMembers?.onClick.AddListener(OnInviteMembers);
		m_BtnBg?.onClick.AddListener(OnClosePlayerDetailInfo);
		InputManager.AddKeyListener(EInputKeyType.EMainTalking, OnChatShortKey);
		NewOrResetTimer(TimeKey, OnUpdateMatchTips, 0.1f, -1);
		if (m_MultiTeamStore.GetIsMatchingState())
		{
			RefreshMatchUI(EMATCHTYPE.Time);
		}
		else
		{
			bool isLeader = false;
			if (m_MultiTeamStore.TryGetTeamDatByPlayerId((int)m_SelfPlayerId, out var data))
			{
				isLeader = data.IsLeader;
			}
			UpdateMatchTips(isLeader);
		}
		m_surpriseEndTime = m_MultiTeamStore.GetEndTime();
		if (m_surpriseEndTime == 0)
		{
			m_MultiTeamStore.m_MultiLimitEntrust.TryGetEntrustEndTime(m_MultiTeamStore.GetCurrentLevelId(), out m_surpriseEndTime);
		}
		RefreshTitle();
		RefreshTeamInfo();
		RefreshMatchView();
		RefreshChange();
		m_MultiTeamStore.GetSelfTeamData(out var _);
		GameObject goBottom = m_GoBottom;
		if ((object)goBottom != null)
		{
			ProxyManager proxyCenter = AzurWorld.proxyCenter;
			goBottom.SetActive(proxyCenter == null || proxyCenter.curProxy?.proxyType != EWorldType.MultiDungeon);
		}
		AzurWorld.IntegrateMgr.TopBarModule.SetResourceVisible(isShow: true);
	}

	public override void OnShow()
	{
		base.OnShow();
		if (!isInit)
		{
			RefreshTeamSlotAnimState();
		}
	}

	public override void OnClose()
	{
		EventAdapter<EMultiTeamEvents>.instance?.Cancel(EMultiTeamEvents.MultiTeamMemberUpdate, UpdateTeam);
		EventAdapter<EMultiTeamEvents>.instance?.Cancel(EMultiTeamEvents.MultiTeamNeedReady, UpdateNeedReady);
		EventAdapter<EMultiTeamEvents>.instance?.Cancel(EMultiTeamEvents.MultiTeamUIStateChange, UpdateUIState);
		EventAdapter<EMultiTeamEvents>.instance?.Cancel(EMultiTeamEvents.MultiTeamIsReady, UpdateReadyState);
		EventAdapter<EMultiTeamEvents>.instance?.Cancel(EMultiTeamEvents.MultiTeamIsMatching, UpdateMatching);
		EventAdapter<EMultiTeamEvents>.instance?.Cancel(EMultiTeamEvents.MultiTeamLeaderChange, ChangeLeader);
		EventAdapter<EMultiTeamEvents>.instance?.Cancel(EMultiTeamEvents.MultiInviteFriend, InviteFriend);
		EventAdapter<EMultiTeamEvents>.instance?.Cancel(EMultiTeamEvents.MultiTeamChangeTarget, ChangeTarget);
		EventAdapter<EMultiTeamEvents>.instance?.Cancel(EMultiTeamEvents.MultiEnterRedDot, RefreshRedDot);
		LuaShitManager.ReddotManager.DoAction("unregisterReddot", m_GoRedDotChat, "Chat");
		InputManager.RemoveKeyListener(EInputKeyType.EMainTalking, OnChatShortKey);
		CloseSurpriseTimer();
		ClearTimer();
		m_MultiTeamStore.ClosePlayerState(EMultiTeamPlayerState.InTeam);
		m_BtnExit?.onClick.RemoveAllListeners();
		m_BtnFormation?.onClick.RemoveAllListeners();
		m_BtnChat?.onClick.RemoveAllListeners();
		m_BtnInvite?.onClick.RemoveAllListeners();
		m_BtnInvitedMembers?.onClick.RemoveAllListeners();
		m_BtnBg?.onClick.RemoveAllListeners();
		foreach (KeyValuePair<int, string> item in m_PosToTimerNameMap)
		{
			if (m_MultiTeamStore.m_MultiTeamTimer.IsTimerRunning(item.Value))
			{
				m_MultiTeamStore.m_MultiTeamTimer.RemoveCallback(item.Value);
			}
		}
		if (m_MultiTeamStore.TryGetTeamDatByPlayerId((int)m_SelfPlayerId, out var data) && data.IsReady && !data.IsLeader)
		{
			m_MultiTeamStore.ReqChangeReady((int)m_SelfPlayerId, ready: false);
		}
		if (m_NeesRefershFormation)
		{
			AzurWorld.playerMgr?.myPlayerUnitAdapter?.ResumePlayerUnit(null, isForce: true, isSyncLoad: true);
		}
		base.OnClose();
	}

	private void RefreshTitle()
	{
		int currentLevelId = m_MultiTeamStore.GetCurrentLevelId();
		LangString title = TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetData(LuaShitManager.L_MultiDungeonStore.DoFunc<int, int>("getLevelIdByDungeonId", currentLevelId)).name;
		SetTitle(title);
	}

	private void RefreshTeamInfo()
	{
		bool flag = m_MultiTeamStore.TryGetTeamMaxNum(EMultiTeamType.MultiBattle, out var maxNum);
		if (m_MultiTeamStore.GetSelfTeamData(out var data))
		{
			if (m_ModuleMultiTeam.GetMainControlHeroID(data.TeamPos) != data.MainHeroPos)
			{
				m_NeesRefershFormation = true;
			}
			else
			{
				m_NeesRefershFormation = false;
			}
		}
		if (flag)
		{
			for (int i = 0; i < maxNum; i++)
			{
				RefreshSingleTeamInfo(i);
			}
		}
	}

	private void RefreshTeamSlotAnimState()
	{
		if (!m_MultiTeamStore.TryGetTeamMaxNum(EMultiTeamType.MultiBattle, out var maxNum))
		{
			return;
		}
		for (int i = 0; i < maxNum; i++)
		{
			if (m_MultiTeamStore.TryGetTeamData(i, out var _))
			{
				m_ModuleMultiTeam.PlaySlotAnimation(i, "init_filled");
			}
			else
			{
				m_ModuleMultiTeam.PlaySlotAnimation(i, "init_empty");
			}
		}
	}

	private void PlaySlotOutAnimation()
	{
		if (m_MultiTeamStore.TryGetTeamMaxNum(EMultiTeamType.MultiBattle, out var maxNum))
		{
			for (int i = 0; i < maxNum; i++)
			{
				m_ModuleMultiTeam.PlaySlotAnimation(i, "out");
			}
		}
	}

	private void RefreshSingleTeamInfo(int teamPos)
	{
		bool flag = m_MultiTeamStore.TryGetTeamData(teamPos, out var teamData);
		bool flag2 = RefreshSlotAnimation(teamPos);
		if (flag)
		{
			if (flag2)
			{
				m_TimerComponent.AddTimerOnce("RefreshHead", (float deltaTime) =>
				{
					m_ModuleMultiTeam.RefreshSinglePlayer(teamPos, teamData);
					m_ModuleMultiTeam.RefreshInviteFriend(teamPos, isInvite: false);
				}, 0.2f);
			}
			else
			{
				m_ModuleMultiTeam.RefreshSinglePlayer(teamPos, teamData);
				m_ModuleMultiTeam.RefreshInviteFriend(teamPos, isInvite: false);
			}
			return;
		}
		m_ModuleMultiTeam.RefreshSingleEmptyPlayer(teamPos);
		if (m_MultiTeamStore.m_MultiTeamTimer.IsTimerRunning(m_PosToTimerNameMap.get_Item(teamPos)))
		{
			m_ModuleMultiTeam.RefreshInviteFriend(teamPos, isInvite: true);
			m_MultiTeamStore.m_MultiTeamTimer.StartExistTimer(m_PosToTimerNameMap.get_Item(teamPos), null, () =>
			{
				m_ModuleMultiTeam.RefreshInviteFriend(teamPos, isInvite: false);
			}, immediateExecute: true);
		}
		else
		{
			m_ModuleMultiTeam.RefreshInviteFriend(teamPos, isInvite: false);
		}
	}

	private bool RefreshSlotAnimation(int teamPos)
	{
		bool flag = m_MultiTeamStore.TryGetTeamData(teamPos, out var data);
		if (m_MultiTeamStore.TryGetTeamMaxNum(EMultiTeamType.MultiBattle, out var maxNum))
		{
			if (isInit && teamPos >= 0 && teamPos < maxNum)
			{
				if (m_slotState.get_Item(teamPos) && !flag)
				{
					m_ModuleMultiTeam.PlaySlotAnimation(teamPos, "quit");
				}
				else if (!m_slotState.get_Item(teamPos) & flag)
				{
					m_ModuleMultiTeam.PlaySlotAnimation(teamPos, "join");
				}
				m_slotState.set_Item(teamPos, flag);
				if (data == null)
				{
					m_mainHeroId.set_Item(teamPos, 0);
					m_readyState.set_Item(teamPos, false);
				}
				else
				{
					if (m_mainHeroId.get_Item(teamPos) != 0 && m_mainHeroId.get_Item(teamPos) != data.MainHeroPos)
					{
						m_ModuleMultiTeam.PlaySlotAnimation(teamPos, "change_hero");
						m_mainHeroId.set_Item(teamPos, data.MainHeroPos);
						return true;
					}
					m_mainHeroId.set_Item(teamPos, data.MainHeroPos);
				}
			}
			else
			{
				m_slotState.Add(flag);
				if (flag)
				{
					m_readyState.Add(data.IsLeader || data.IsReady);
					if (data == null)
					{
						m_mainHeroId.Add(0);
					}
					else
					{
						m_mainHeroId.Add(data.MainHeroPos);
					}
				}
				else
				{
					m_readyState.Add(item: false);
					m_mainHeroId.Add(0);
				}
				if (m_slotState.Count == maxNum && m_readyState.Count == maxNum && m_mainHeroId.Count == maxNum)
				{
					isInit = true;
				}
			}
		}
		return false;
	}

	private void RefreshMatchView()
	{
		bool selfTeamData = m_MultiTeamStore.GetSelfTeamData(out var data);
		int teamCount = m_MultiTeamStore.GetTeamCount();
		int readyCount = m_MultiTeamStore.GetReadyCount();
		if (selfTeamData)
		{
			m_ModuleTeamReady.InitData(EMultiTeamType.MultiBattle, data.IsLeader, teamCount, readyCount, m_MultiTeamStore.GetIsMatchingState(), data.IsReady);
			m_ModuleTeamReady.ChangeRdy(data.IsReady || data.IsLeader);
		}
	}

	public void RefreshChange()
	{
		int currentLevelId = m_MultiTeamStore.GetCurrentLevelId();
		TDDungeonCrisiscrusade data = TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetData(LuaShitManager.L_MultiDungeonStore.DoFunc<int, int>("getLevelIdByDungeonId", currentLevelId));
		bool selfTeamData = m_MultiTeamStore.GetSelfTeamData(out var data2);
		SetChanceVisible(((data.difftype == 2) & selfTeamData) && data2.IsLeader);
		SetSurpriseVisible(data.difftype == 2);
		if (data.difftype == 2)
		{
			m_surpriseEndTime = m_MultiTeamStore.GetEndTime();
			if (m_surpriseEndTime == 0)
			{
				m_MultiTeamStore.m_MultiLimitEntrust.TryGetEntrustEndTime(m_MultiTeamStore.GetCurrentLevelId(), out m_surpriseEndTime);
			}
			InitSurpriseTimer();
			SetTitleSurpriseText(data.name);
		}
		bool enterRedDot = m_MultiTeamStore.GetEnterRedDot();
		RefreshEnterRedDot(enterRedDot);
	}

	private void OnUpdateMatchTips(float time)
	{
		if (m_MultiTeamStore.GetIsMatchingState())
		{
			RefreshMatchTips(m_MultiTeamStore.GetPlayTimeLenSec());
		}
	}

	private void RefreshMatchTips(float time)
	{
		RepeatRefreshMatchTips(time);
	}

	private void CloseMatchTips()
	{
		m_TimerComponent.RemoveTimer("RefreshMatchTips");
	}

	private void RefreshMatchUI(EMATCHTYPE type)
	{
		bool flag = false;
		bool flag2 = false;
		if (m_MultiTeamStore.TryGetTeamDatByPlayerId((int)m_SelfPlayerId, out var data))
		{
			flag = data.IsReady;
			flag2 = data.IsLeader;
		}
		switch (type)
		{
		case EMATCHTYPE.Time:
			if (!isStartMatch && !isInitAudio)
			{
				AudioManager.Play("Play_SFX_System_UI_PamiAdventure_Match");
			}
			isStartMatch = true;
			m_AnimatorBG.SetInteger("Status", 1);
			m_AnimatorBG.Play("time");
			m_GoTime?.SetActive(value: true);
			m_GoNoraml?.SetActive(value: false);
			m_GoFight?.SetActive(value: false);
			break;
		case EMATCHTYPE.Normal:
			if (isStartMatch && !isInitAudio)
			{
				AudioManager.Play("Stop_SFX_System_UI_PamiAdventure_Match");
			}
			isStartMatch = false;
			if (!flag | flag2)
			{
				m_AnimatorBG.SetInteger("Status", 0);
				m_AnimatorBG.Play("normal");
				m_GoTime?.SetActive(value: false);
				m_GoNoraml?.SetActive(value: true);
				m_GoFight?.SetActive(value: false);
			}
			break;
		case EMATCHTYPE.Fight:
			m_AnimatorBG.SetInteger("Status", 2);
			m_AnimatorBG.Play("fight");
			m_GoTime?.SetActive(value: false);
			m_GoNoraml?.SetActive(value: false);
			m_GoFight?.SetActive(value: true);
			break;
		}
		isInitAudio = false;
	}

	private void ChangeTarget(EMultiTeamEvents id, VarList varList)
	{
		int t = varList.GetInt(0);
		if (varList.GetBool(1) && (int)m_SelfPlayerId != m_MultiTeamStore.GetTeamLeaderPlayerId())
		{
			isReplied = false;
			isTimeOver = false;
			int teamLeaderPlayerId = m_MultiTeamStore.GetTeamLeaderPlayerId();
			string arg = "";
			if (m_MultiTeamStore.TryGetTeamDatByPlayerId(teamLeaderPlayerId, out var data))
			{
				arg = data.PlayerName;
			}
			string value = TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetData(LuaShitManager.L_MultiDungeonStore.DoFunc<int, int>("getLevelIdByDungeonId", t)).name.value;
			changeTargetWaitTimeCount = 15;
			m_TimerComponent.AddTimer("timer", OnGetChangeTargetTimer, 1f);
			PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
			string value2 = TDWordsTable.GetValue("residual_code_pagemultiteam_02");
			string txtContent = TDWordsTable.Get("notice_multiplayer_changemisson", arg, value);
			pageCommonTipParams.txtTitle = value2;
			pageCommonTipParams.txtContent = txtContent;
			pageCommonTipParams.confirmCallback = OnAcceptChangeTarget;
			pageCommonTipParams.cancelCallback = OnRefuseChangeTarget;
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
	}

	private void RefreshRedDot(EMultiTeamEvents id, VarList varList)
	{
		bool redDot = varList.GetBool(0);
		RefreshEnterRedDot(redDot);
	}

	private void OnAcceptChangeTarget()
	{
		if (isTimeOver)
		{
			string value = TDWordsTable.GetValue("residual_code_pagemultiteam_04");
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
		}
		else
		{
			m_MultiTeamStore.ReqAcceptLevelChange((int)m_SelfPlayerId, accept: true);
			isReplied = true;
		}
	}

	private void OnRefuseChangeTarget()
	{
		if (isTimeOver)
		{
			string value = TDWordsTable.GetValue("residual_code_pagemultiteam_04");
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
		}
		else
		{
			m_MultiTeamStore.ReqAcceptLevelChange((int)m_SelfPlayerId, accept: false);
			isReplied = true;
		}
	}

	private void OnGetChangeTargetTimer(float deltaTime)
	{
		changeTargetWaitTimeCount--;
		if (isReplied)
		{
			m_TimerComponent.RemoveTimer("timer");
		}
		if (changeTargetWaitTimeCount <= 0)
		{
			m_TimerComponent.RemoveTimer("timer");
			m_MultiTeamStore.ReqAcceptLevelChange((int)m_SelfPlayerId, accept: false);
			isTimeOver = true;
		}
	}

	private void closeConfirm()
	{
		if (m_MultiTeamStore.GetSelfTeamData(out var data))
		{
			if (data.IsReady && !data.IsLeader)
			{
				PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
				string value = TDWordsTable.GetValue("residual_code_pagemultiteam_06");
				pageCommonTipParams.txtContent = value;
				pageCommonTipParams.confirmCallback = () =>
				{
					closePage();
				};
				GameUtil.ShowCommonTip(pageCommonTipParams);
			}
			else
			{
				closePage();
			}
		}
		else
		{
			closePage();
		}
	}

	private void closePage()
	{
		m_TimerComponent.AddTimerOnce("closeWait", closeCB, 0.1f);
		PlaySlotOutAnimation();
		m_AnimatorBG.SetBool("Out", value: true);
	}

	private void InitSurpriseTimer()
	{
		SetSecondsTime();
		m_TimerComponent.AddTimer("Surprise", TimerCb, 1f);
	}

	private void CloseSurpriseTimer()
	{
		m_TimerComponent.RemoveTimer("Surprise");
	}

	private void TimerCb(float deltaTime)
	{
		SetSecondsTime();
	}

	private void SetSecondsTime()
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds((double)m_surpriseEndTime - TimeUtility.NowServer);
		string surpriseText = $"({timeSpan.Hours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2})";
		SetSurpriseText(surpriseText);
	}

	private void closeCB(float deltaTime)
	{
		UIManager.Close("pageMultiTeam");
	}

	private void RepeatRefreshMatchTips(float time)
	{
		string matchTips = string.Format(C_Matchs, time);
		SetMatchTips(matchTips);
		m_StartMatchTime--;
	}

	private void OnClickInvite(int pos)
	{
		OnClosePlayerDetailInfo();
		if (AzurWorld.proxyCenter.curProxy.proxyType != EWorldType.MultiDungeon)
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.table.Set("pos", pos);
			luaOptions.table.Set("type", 1);
			UIManager.Open("pageMultiCoopInviteTip", luaOptions);
		}
	}

	private void OpenPlayerDetail(int playerId)
	{
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.MultiDungeon)
		{
			OnClosePlayerDetailInfo();
		}
		else if (AzurWorld.playerMgr.myPlayerData.mainControlType == EPlayerMainControlType.KiBoTransform)
		{
			WorldAdapter.ShowFlyMsg("notice_transform_02", isWordsKey: true);
			OnClosePlayerDetailInfo();
		}
		else if (playerId == (int)m_SelfPlayerId)
		{
			OnClosePlayerDetailInfo();
			if (!m_MultiTeamStore.TryGetTeamDatByPlayerId((int)m_SelfPlayerId, out var data))
			{
				return;
			}
			if (data.IsReady && !data.IsLeader)
			{
				PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
				pageCommonTipParams.txtContent = TDWordsTable.GetValue("residual_code_pagemultiteam_12");
				pageCommonTipParams.confirmCallback = () =>
				{
					m_MultiTeamStore.ReqChangeReady((int)m_SelfPlayerId, ready: false);
				};
				GameUtil.ShowCommonTip(pageCommonTipParams);
			}
			else
			{
				UIManager.Open("pageQuickFormation");
			}
		}
		else if (!UIManager.IsPageShowed("pagePlayerDetailInfo") || onSelect_PalyerId != playerId)
		{
			int playDetailInfoPos = m_ModuleMultiTeam.GetPlayDetailInfoPos(playerId);
			Vector2 zero = Vector2.zero;
			zero = ((!AppConfigManager.IsPcPlatformForUI) ? m_MobileDetailInfoPos[playDetailInfoPos] : m_PcDetailInfoPos[playDetailInfoPos]);
			AzurWorld.FriendManager.ViewPlayerInfo(new ViewPlayerInfoParam
			{
				playerId = (uint)playerId,
				teamType = EFriendTeamType.MultiPlayer,
				pos = zero,
				onSelectCallback = SetOnSelectId
			});
		}
		else
		{
			OnClosePlayerDetailInfo();
		}
	}

	private void UpdateTeam(EMultiTeamEvents id, VarList varList)
	{
		RefreshTeamInfo();
		bool isLeader = false;
		if (m_MultiTeamStore.TryGetTeamDatByPlayerId((int)m_SelfPlayerId, out var data))
		{
			isLeader = data.IsLeader;
		}
		UpdateMatchTips(isLeader);
		RefreshMatchView();
		UpdateInviteTimer();
		RefreshTitle();
		RefreshChange();
	}

	private void UpdateInviteTimer()
	{
		if (!m_MultiTeamStore.TryGetTeamMaxNum(EMultiTeamType.MultiBattle, out var maxNum))
		{
			return;
		}
		for (int i = 0; i < maxNum; i++)
		{
			if (m_MultiTeamStore.TryGetTeamData(i, out var _) && m_PosToTimerNameMap.TryGetValue(i, out var value) && m_MultiTeamStore.m_MultiTeamTimer.IsTimerRunning(value))
			{
				m_MultiTeamStore.m_MultiTeamTimer.ClearTimer(value, immediateExecute: true);
			}
		}
	}

	private void UpdateUIState(EMultiTeamEvents id, VarList varList)
	{
		if (varList == null)
		{
			return;
		}
		int playerId = varList.GetInt(0);
		if (m_MultiTeamStore.TryGetTeamDatByPlayerId(playerId, out var data))
		{
			if (m_readyState.get_Item(data.TeamPos) && !data.IsReady && !data.IsLeader)
			{
				m_ModuleMultiTeam.PlaySlotAnimation(data.TeamPos, "unready");
				AudioManager.Play("Play_SFX_System_UI_PamiAdventure_Team_Ready_Cancel");
			}
			else if (!m_readyState.get_Item(data.TeamPos) && (data.IsReady || data.IsLeader))
			{
				m_ModuleMultiTeam.PlaySlotAnimation(data.TeamPos, "ready");
				AudioManager.Play("Play_SFX_System_UI_PamiAdventure_Team_Ready");
			}
			m_readyState.set_Item(data.TeamPos, data.IsReady || data.IsLeader);
			m_ModuleMultiTeam.RefreshSingleUIState(data.TeamPos, data.IsReady, data.PlayerState, data.IsLeader);
		}
	}

	private void UpdateReadyState(EMultiTeamEvents id, VarList varList)
	{
		varList.GetInt(0);
		UpdateUIState(id, varList);
		bool isLeader = false;
		if (m_MultiTeamStore.TryGetTeamDatByPlayerId((int)m_SelfPlayerId, out var data))
		{
			isLeader = data.IsLeader;
		}
		UpdateMatchTips(isLeader);
		RefreshMatchView();
	}

	private void UpdateNeedReady(EMultiTeamEvents id, VarList varList)
	{
		RefreshMatchView();
	}

	private void UpdateMatching(EMultiTeamEvents id, VarList varList)
	{
		varList.GetBool(0);
		bool isLeader = false;
		if (m_MultiTeamStore.TryGetTeamDatByPlayerId((int)m_SelfPlayerId, out var data))
		{
			isLeader = data.IsLeader;
		}
		UpdateMatchTips(isLeader);
		RefreshMatchView();
	}

	private void UpdateMatchTips(bool isLeader)
	{
		if (isLeader)
		{
			UpdateLeaderTips();
		}
		else
		{
			UpdateMemberTips();
		}
	}

	private void UpdateMemberTips()
	{
		int teamCount = m_MultiTeamStore.GetTeamCount();
		int readyCount = m_MultiTeamStore.GetReadyCount();
		if (m_MultiTeamStore.GetIsMatchingState())
		{
			RefreshMatchUI(EMATCHTYPE.Time);
		}
		else if (readyCount == teamCount)
		{
			string value = TDWordsTable.GetValue("residual_code_pagemultiteam_07");
			SetMatchTips(value);
			if (!isStartMemberMatch)
			{
				isStartMemberMatch = true;
				AudioManager.Play("Play_SFX_System_UI_PamiAdventure_Team_AllReady");
			}
			RefreshMatchUI(EMATCHTYPE.Fight);
		}
		else
		{
			string value2 = TDWordsTable.GetValue("residual_code_pagemultiteam_08");
			SetMatchTips(value2);
			isStartMemberMatch = false;
			RefreshMatchUI(EMATCHTYPE.Normal);
		}
	}

	private void UpdateLeaderTips()
	{
		int teamCount = m_MultiTeamStore.GetTeamCount();
		int readyCount = m_MultiTeamStore.GetReadyCount();
		if (m_MultiTeamStore.GetIsMatchingState())
		{
			RefreshMatchUI(EMATCHTYPE.Time);
		}
		else if (readyCount == teamCount && teamCount != 1)
		{
			string value = TDWordsTable.GetValue("residual_code_pagemultiteam_09");
			SetMatchTips(value);
			if (!isStartLeaderMatch)
			{
				isStartLeaderMatch = true;
				AudioManager.Play("Play_SFX_System_UI_PamiAdventure_Team_AllReady");
			}
			RefreshMatchUI(EMATCHTYPE.Fight);
		}
		else if (teamCount == 1)
		{
			isStartLeaderMatch = false;
			RefreshMatchUI(EMATCHTYPE.Normal);
			string value2 = TDWordsTable.GetValue("residual_code_pagemultiteam_10");
			SetMatchTips(value2);
		}
		else
		{
			isStartLeaderMatch = false;
			RefreshMatchUI(EMATCHTYPE.Normal);
			string value3 = TDWordsTable.GetValue("residual_code_pagemultiteam_11");
			SetMatchTips(value3);
		}
	}

	private void ChangeLeader(EMultiTeamEvents id, VarList varList)
	{
		RefreshMatchView();
	}

	private void InviteFriend(EMultiTeamEvents id, VarList varList)
	{
		int teamPos = varList.GetInt(0);
		if (teamPos >= 0 && teamPos < m_PosToTimerNameMap.Count)
		{
			m_ModuleMultiTeam.RefreshInviteFriend(teamPos, isInvite: true);
			m_MultiTeamStore.m_MultiTeamTimer.StartTimer(m_PosToTimerNameMap.get_Item(teamPos), 30, null, () =>
			{
				m_ModuleMultiTeam.RefreshInviteFriend(teamPos, isInvite: false);
			}, 1);
		}
	}

	private void OnExit()
	{
		OnClosePlayerDetailInfo();
		closeConfirm();
	}

	private void OnFormation()
	{
		OnClosePlayerDetailInfo();
		if (AzurWorld.playerMgr.myPlayerData.mainControlType == EPlayerMainControlType.KiBoTransform)
		{
			WorldAdapter.ShowFlyMsg("notice_transform_02", isWordsKey: true);
		}
		else
		{
			if (!m_MultiTeamStore.TryGetTeamDatByPlayerId((int)m_SelfPlayerId, out var data))
			{
				return;
			}
			if (data.IsReady && !data.IsLeader)
			{
				PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
				pageCommonTipParams.txtContent = TDWordsTable.GetValue("residual_code_pagemultiteam_12");
				pageCommonTipParams.confirmCallback = () =>
				{
					m_MultiTeamStore.ReqChangeReady((int)m_SelfPlayerId, ready: false);
				};
				GameUtil.ShowCommonTip(pageCommonTipParams);
			}
			else
			{
				UIManager.Open("pageQuickFormation");
			}
		}
	}

	private void OnChatShortKey(bool isPress)
	{
		if (isPress)
		{
			OnChat();
		}
	}

	private void OnChat()
	{
		OnClosePlayerDetailInfo();
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.table.Set("type", 1);
		luaOptions.table.Set("sub_type", 3);
		if (UIManager.IsPageShowed("pageChat"))
		{
			UIManager.Close("pageChat");
		}
		UIManager.Open("pageChat", luaOptions);
	}

	private void OnClickChangeInvite()
	{
		OnClosePlayerDetailInfo();
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.table.Set("type", 1);
		luaOptions.table.Set("sub_type", 1);
		UIManager.Open("pageChat", luaOptions);
		int currentTeamId = AzurWorld.MultiTeamMgr.GetCurrentTeamId();
		string playerName = string.Empty;
		if (AzurWorld.MultiTeamMgr.TryGetSelfDataByPlayerId(EMultiTeamType.MultiBattle, out var data))
		{
			playerName = data.PlayerName;
		}
		AzurWorld.MultiTeamMgr.ReqPushTeamWorld(m_MultiTeamStore.GetCurrentLevelId(), currentTeamId, playerName, EMultiTeamType.MultiBattle);
	}

	private void OnInviteMembers()
	{
		OnClosePlayerDetailInfo();
		m_MultiTeamStore.SetEnterRedDot(redDot: false);
		UIManager.Open("pageMultiApprove");
	}

	private void OnChatEnter(bool isPress)
	{
		if (isPress)
		{
			OnChat();
		}
	}

	private void OnClosePlayerDetailInfo()
	{
		if (UIManager.IsPageShowed("pagePlayerDetailInfo"))
		{
			UIManager.Close("pagePlayerDetailInfo");
		}
	}

	private void SetOnSelectId(int id)
	{
		onSelect_PalyerId = id;
	}

	private void OnClickTeamUrge()
	{
		if (m_MultiTeamStore.GetReadyCount() == 3)
		{
			m_MultiTeamStore.ReqTeamUrge();
		}
	}

	private void InitStaticModule()
	{
		m_ModuleCommonTop = UIEntityRegistry.CreateAndAddEntity<ModuleCommonTop, GameObject>(bind.GetComponent<RectTransform>("moduleCommonTop")?.gameObject, this);
		m_ModuleMultiTeam = UIEntityRegistry.CreateAndAddEntity<ModuleMultiTeam, GameObject>(bind.GetComponent<RectTransform>("ModuleMultiTeam")?.gameObject, this);
		m_ModuleTeamReady = UIEntityRegistry.CreateAndAddEntity<ModuleTeamReady, GameObject>(bind.GetComponent<RectTransform>("ModuleMultiTeamReady")?.gameObject, this);
		m_moduleCurrency = UIEntityRegistry.CreateAndAddEntity<ModuleCurrency, GameObject>(bind.GetComponent<RectTransform>("moduleCurrency")?.gameObject, this);
		if (m_moduleCurrency == null)
		{
			MJLog.LogError("多人组队，组队界面，货币模块初始化失败！");
		}
		if (m_ModuleCommonTop == null)
		{
			MJLog.LogError("多人组队，组队界面，通用返回模块初始化失败！");
		}
		if (m_ModuleMultiTeam == null)
		{
			MJLog.LogError("多人组队，组队界面，多人组队显示模块初始化失败！");
		}
		if (m_ModuleTeamReady == null)
		{
			MJLog.LogError("多人组队，组队界面，多人匹配按钮模块初始化失败！");
		}
	}

	private void ClearStaticModule()
	{
		UIEntityRegistry.ReleaseAndRemoveEntity(m_ModuleCommonTop);
		m_ModuleCommonTop?.Destroy();
		UIEntityRegistry.ReleaseAndRemoveEntity(m_ModuleMultiTeam);
		m_ModuleMultiTeam?.Destroy();
		UIEntityRegistry.ReleaseAndRemoveEntity(m_ModuleTeamReady);
		m_ModuleTeamReady?.Destroy();
		UIEntityRegistry.ReleaseAndRemoveEntity(m_moduleCurrency);
		m_moduleCurrency?.Destroy();
	}

	private void InitStaticUI()
	{
		m_TextTitle = bind.GetComponent<LTextMeshProUGUI>("txt_name");
		m_GoMatchTips = bind.GetComponent<RectTransform>("go_match")?.gameObject;
		m_TextMatchTips = bind.GetComponent<LTextMeshProUGUI>("txt_match");
		m_BtnFormation = bind.GetComponent<LButton>("btn_formation");
		m_BtnExit = bind.GetComponent<LButton>("btn_exit");
		m_BtnChat = bind.GetComponent<LButton>("btn_chat");
		m_GoChance = bind.GetComponent<RectTransform>("go_chance")?.gameObject;
		m_GoEnterRedDot = bind.GetComponent<RectTransform>("go_enter_red_dot")?.gameObject;
		m_BtnInvite = bind.GetComponent<LButton>("btn_invite_chance");
		m_BtnInvitedMembers = bind.GetComponent<LButton>("btn_invite_member");
		m_GoTime = bind.GetComponent<RectTransform>("go_time")?.gameObject;
		m_GoNoraml = bind.GetComponent<RectTransform>("go_normal")?.gameObject;
		m_GoFight = bind.GetComponent<RectTransform>("go_fight")?.gameObject;
		m_GoBottom = bind.GetComponent<RectTransform>("bottom")?.gameObject;
		m_AnimatorBG = bind.GetComponent<Animator>("animator_BG");
		m_GoSurprise = bind.GetComponent<RectTransform>("go_surprise")?.gameObject;
		m_TextSurprise = bind.GetComponent<LTextMeshProUGUI>("txt_surprise");
		m_TextTitleSurprise = bind.GetComponent<LTextMeshProUGUI>("txt_title_surprise");
		m_BtnBg = bind.GetComponent<LButton>("btn_bg");
		m_GoRedDotChat = bind.GetComponent<RectTransform>("reddotSmall_Chat");
		if (m_GoRedDotChat == null)
		{
			MJLog.LogError("多人组队，组队界面，reddotSmall_Chat 初始化失败！");
		}
		if (m_TextTitleSurprise == null)
		{
			MJLog.LogError("多人组队，组队界面，txt_title_surprise 初始化失败！");
		}
		if (m_TextSurprise == null)
		{
			MJLog.LogError("多人组队，组队界面，txt_surprise 初始化失败！");
		}
		if (m_GoSurprise == null)
		{
			MJLog.LogError("多人组队，组队界面，go_surprise 初始化失败！");
		}
		if (m_AnimatorBG == null)
		{
			MJLog.LogError("多人组队，组队界面，animator_BG 初始化失败");
		}
		if (m_GoBottom == null)
		{
			MJLog.LogError("多人组队，组队界面，bottom 初始化失败");
		}
		if (m_GoTime == null)
		{
			MJLog.LogError("多人组队，组队界面，UI组件go_time 初始化失败！");
		}
		if (m_GoFight == null)
		{
			MJLog.LogError("多人组队，组队界面，UI组件go_fight 初始化失败！");
		}
		if (m_GoNoraml == null)
		{
			MJLog.LogError("多人组队，组队界面，UI组件go_normal 初始化失败！");
		}
		if (m_GoChance == null)
		{
			MJLog.LogError("多人组队，组队界面，UI组件go_chance 初始化失败！");
		}
		if (m_BtnInvite == null)
		{
			MJLog.LogError("多人组队，组队界面，UI组件btn_invite_chance 初始化失败！");
		}
		if (m_BtnInvitedMembers == null)
		{
			MJLog.LogError("多人组队，组队界面，UI组件btn_invite_member 初始化失败！");
		}
		if (m_BtnChat == null)
		{
			MJLog.LogError("多人组队，组队界面，UI组件btn_chat 初始化失败！");
		}
		if (m_BtnFormation == null)
		{
			MJLog.LogError("多人组队，组队界面，UI组件btn_formation 初始化失败！");
		}
		if (m_BtnExit == null)
		{
			MJLog.LogError("多人组队，组队界面，UI组件btn_exit 初始化失败！");
		}
		if (m_TextTitle == null)
		{
			MJLog.LogError("多人组队，组队界面，UI组件txt_name 初始化失败！");
		}
		if (m_GoMatchTips == null)
		{
			MJLog.LogError("多人组队，组队界面，UI组件go_matchTips 初始化失败！");
		}
		if (m_TextMatchTips == null)
		{
			MJLog.LogError("多人组队，组队界面，UI组件txt_matchTips 初始化失败！");
		}
		if (m_GoEnterRedDot == null)
		{
			MJLog.LogError("多人组队，组队界面，UI组件go_enter_red_dot 初始化失败！");
		}
	}

	private void ClearStaticUI()
	{
		m_TextTitle = null;
	}

	private void SetTitle(LangString title)
	{
		if (m_TextTitle != null)
		{
			m_TextTitle.SetLangString(title);
		}
	}

	private void SetMatchTips(string tips)
	{
		if (m_TextMatchTips != null)
		{
			m_TextMatchTips.text = tips;
		}
	}

	private void SetChanceVisible(bool show)
	{
		if (m_GoChance != null)
		{
			m_GoChance.SetActive(show);
		}
	}

	private void SetTitleSurpriseText(LangString text)
	{
		if (m_TextTitleSurprise != null)
		{
			m_TextTitleSurprise.SetLangString(text);
		}
	}

	private void SetSurpriseText(string text)
	{
		if (m_TextSurprise != null)
		{
			m_TextSurprise.text = text;
		}
	}

	private void SetSurpriseVisible(bool show)
	{
		if (m_GoSurprise != null)
		{
			m_GoSurprise.SetActive(show);
		}
	}

	private void RefreshEnterRedDot(bool redDot)
	{
		m_GoEnterRedDot?.SetActive(redDot);
	}
}
