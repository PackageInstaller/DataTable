using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("PageMultiTeamState")]
public class PageMultiTeamState : Page, ICheckable
{
	private enum ENumberState
	{
		None,
		Common,
		Matching,
		InviteReady,
		AcceptReady
	}

	private readonly HashSet<string> m_pageShowMap = new HashSet<string> { "pageMainCity", "pageEntrustChallenge", "pageEntrustTaskEntrance" };

	private LTextMeshProUGUI m_TxtTips;

	private LButton m_BtnCancel;

	private LButton m_BtnConfirm;

	private Animation m_AnimState;

	private CellMultiMatchHead m_CellHead_01;

	private CellMultiMatchHead m_CellHead_02;

	private CellMultiMatchHead m_CellHead_03;

	private List<CellMultiMatchHead> m_CellMultiMatchHeads = new List<CellMultiMatchHead>();

	private ENumberState m_NumberState = ENumberState.Common;

	private ulong m_SelfPlayerId;

	private TimerComponent m_Timer;

	private int count;

	private int changeTargetWaitTimeCount;

	private bool isTimeOver;

	private bool isReplied;

	private const int C_MATCHTIME = 180;

	private const int C_READYTIME = 30;

	private const string C_MATCH = "up_mathch";

	private const string C_READY = "up_ready";

	private const string TimeKey = "PageMultiTeamStateTimeKey";

	private string C_READY_TIPS = string.Empty;

	private string C_MATCH_TIPS = string.Empty;

	private List<bool> m_readyState = new List<bool>();

	private bool isInit;

	private static string s_CachedMatchTips = string.Empty;

	private readonly HashSet<string> m_MultiStatePageSet = new HashSet<string> { "pageMainCity", "pageEntrustChallenge", "pageEntrustTaskEntrance", "pageCommonTip" };

	private MultiTeamStore m_MultiTeamStore => StoreManager.GetStore<MultiTeamStore>();

	public override void Created()
	{
		InitStaticUI();
		InitStaticModule();
		m_BtnCancel.onClick.AddListener(OnClickCancel);
		m_BtnConfirm.onClick.AddListener(OnClickConfirm);
		m_SelfPlayerId = LuaShitManager.L_PlayerStore.DoFunc<ulong>("getPlayerId");
		m_NumberState = ENumberState.Common;
		RefreshHeroList();
		m_Timer = AddComponent<TimerComponent>();
		EventAdapter<EMultiTeamEvents>.instance?.Listen(EMultiTeamEvents.MultiTeamMemberUpdate, UpdateTeam);
		EventAdapter<EMultiTeamEvents>.instance?.Listen(EMultiTeamEvents.MultiTeamTopUIState, UpdateUIState);
		EventAdapter<EMultiTeamEvents>.instance?.Listen(EMultiTeamEvents.MultiTeamChangeTarget, ChangeTarget);
		EventAdapter<EMultiTeamEvents>.instance?.Listen(EMultiTeamEvents.MultiTeamIsReady, updateReadyState);
		EventAdapter<EMultiTeamEvents>.instance?.Listen(EMultiTeamEvents.MultiOnlineChange, UpdateOnlineState);
		EventAdapter<EMultiTeamEvents>.instance?.Listen(EMultiTeamEvents.MultiTest, Test);
		C_READY_TIPS = TDWordsTable.GetValue("residual_code_pagemultiteamstate_01");
		C_MATCH_TIPS = TDWordsTable.GetValue("residual_code_pagemultiteam_01");
	}

	public override void Destroy()
	{
		m_BtnCancel?.onClick.RemoveAllListeners();
		m_BtnConfirm?.onClick.RemoveAllListeners();
		ClearStaticUI();
		ClearStaticModule();
		EventAdapter<EMultiTeamEvents>.instance?.Cancel(EMultiTeamEvents.MultiTeamMemberUpdate, UpdateTeam);
		EventAdapter<EMultiTeamEvents>.instance?.Cancel(EMultiTeamEvents.MultiTeamTopUIState, UpdateUIState);
		EventAdapter<EMultiTeamEvents>.instance?.Cancel(EMultiTeamEvents.MultiTeamChangeTarget, ChangeTarget);
		EventAdapter<EMultiTeamEvents>.instance?.Cancel(EMultiTeamEvents.MultiTeamIsReady, updateReadyState);
		EventAdapter<EMultiTeamEvents>.instance?.Cancel(EMultiTeamEvents.MultiOnlineChange, UpdateOnlineState);
		EventAdapter<EMultiTeamEvents>.instance?.Cancel(EMultiTeamEvents.MultiTest, Test);
		base.Destroy();
	}

	public override void OnPreOpen()
	{
		EMultiTeamUIState state = EMultiTeamUIState.Common;
		if (m_MultiTeamStore.GetCurrentMultiTeamType() == EMultiTeamType.MultiBattle)
		{
			state = m_MultiTeamStore.m_MultiTeamMatchState.GetCurrentUIState();
		}
		RefreshState(state);
		AudioManager.Play("Play_SFX_System_HUD_PamiAdventure_Team_Invitation");
		for (int i = 0; i < m_CellMultiMatchHeads.Count; i++)
		{
			if (m_MultiTeamStore.TryGetTeamData(i, out var data))
			{
				m_CellMultiMatchHeads.get_Item(i).RefreshOfflineWithOutAnima(data.IsOnLine);
				m_CellMultiMatchHeads.get_Item(i).SetVxVisable(isVisible: false);
			}
		}
		SetTips(s_CachedMatchTips);
		NewOrResetTimer("PageMultiTeamStateTimeKey", OnUpdateMatchTimeTips, 0.1f, -1);
	}

	public override void OnClose()
	{
		m_MultiTeamStore.m_MultiTeamTimer.RemoveEventTimer(MultiTeamConst.C_READY, ONewReadyTimer);
		OnCloseCallback();
	}

	public static void UpdateMatchTips(string Tips)
	{
		s_CachedMatchTips = Tips;
		UIManager.GetPage<PageMultiTeamState>("PageMultiTeamState")?.SetTips(Tips);
	}

	private void InitStaticUI()
	{
		m_TxtTips = bind.GetComponent<LTextMeshProUGUI>("txt_tips");
		m_BtnCancel = bind.GetComponent<LButton>("btn_cancel");
		m_BtnConfirm = bind.GetComponent<LButton>("btn_accept");
		m_AnimState = bind.GetComponent<Animation>("anim_state");
		if (m_TxtTips == null)
		{
			MJLog.LogError("PageMultiTeamState: txt_tips is null");
		}
		if (m_BtnCancel == null)
		{
			MJLog.LogError("PageMultiTeamState: btn_cancel is null");
		}
		if (m_BtnConfirm == null)
		{
			MJLog.LogError("PageMultiTeamState: btn_confirm is null");
		}
	}

	private void ClearStaticUI()
	{
		m_TxtTips = null;
		m_BtnCancel = null;
		m_BtnConfirm = null;
	}

	private void InitStaticModule()
	{
		m_CellHead_01 = UIEntityRegistry.CreateAndAddEntity<CellMultiMatchHead, GameObject>(bind.GetComponent<RectTransform>("CellMultiMatchHead_01")?.gameObject, this);
		m_CellHead_02 = UIEntityRegistry.CreateAndAddEntity<CellMultiMatchHead, GameObject>(bind.GetComponent<RectTransform>("CellMultiMatchHead_02")?.gameObject, this);
		m_CellHead_03 = UIEntityRegistry.CreateAndAddEntity<CellMultiMatchHead, GameObject>(bind.GetComponent<RectTransform>("CellMultiMatchHead_03")?.gameObject, this);
		if (m_CellHead_01 == null)
		{
			MJLog.LogError("PageMultiTeamState: CellMultiMatchHead_01 is null");
		}
		if (m_CellHead_02 == null)
		{
			MJLog.LogError("PageMultiTeamState: CellMultiMatchHead_02 is null");
		}
		if (m_CellHead_03 == null)
		{
			MJLog.LogError("PageMultiTeamState: CellMultiMatchHead_03 is null");
		}
		m_CellMultiMatchHeads.Add(m_CellHead_01);
		m_CellMultiMatchHeads.Add(m_CellHead_02);
		m_CellMultiMatchHeads.Add(m_CellHead_03);
	}

	private void ClearStaticModule()
	{
		foreach (CellMultiMatchHead cellMultiMatchHead in m_CellMultiMatchHeads)
		{
			UIEntityRegistry.ReleaseAndRemoveEntity(cellMultiMatchHead);
			cellMultiMatchHead?.Destroy();
		}
		m_CellMultiMatchHeads.Clear();
	}

	private void OnUpdateMatchTimeTips(float time)
	{
		if (m_MultiTeamStore.GetIsMatchingState())
		{
			SetTips(string.Format(C_MATCH_TIPS, m_MultiTeamStore.GetPlayTimeLenSec()));
		}
	}

	private void RefreshHeroList()
	{
		for (int i = 0; i < m_CellMultiMatchHeads.Count; i++)
		{
			if (m_MultiTeamStore.TryGetTeamData(i, out var data))
			{
				int showHeroId = GetShowHeroId(data);
				int clothingId = (data.TryGetHeroById(data.MainHeroPos, out var data2) ? data2.ClothingId : data.MainHeroPos);
				m_CellMultiMatchHeads.get_Item(i).SetHeroState((ulong)data.PlayerId, showHeroId, clothingId, data.IsReady, data.IsLeader, data.IsOnLine);
				m_CellMultiMatchHeads.get_Item(i).SetOnline(data.IsOnLine);
				EMultiTeamUIState currentUIState = m_MultiTeamStore.m_MultiTeamMatchState.GetCurrentUIState();
				if (currentUIState == EMultiTeamUIState.Common || currentUIState == EMultiTeamUIState.Matching)
				{
					m_CellMultiMatchHeads.get_Item(i).SetPlayerWaitVisible(isVisible: false);
				}
				m_CellMultiMatchHeads.get_Item(i).RefreshOffline(data.IsOnLine);
			}
			else
			{
				m_CellMultiMatchHeads.get_Item(i).SetEmpty();
			}
			m_CellMultiMatchHeads.get_Item(i).SetAction(ClickAction);
			RefreshHeroSlotAnimation(i);
		}
	}

	private int GetShowHeroId(MultTeamNumData teamData)
	{
		EMultiTeamType teamType = AzurWorld.MultiTeamMgr.GetTeamType();
		int result = teamData.MainHeroPos;
		switch (teamType)
		{
		case EMultiTeamType.MultiBattle:
			result = teamData.MainHeroPos;
			break;
		case EMultiTeamType.MultiNest:
		{
			MultiNestExternalData multiTeamExternalData = AzurWorld.MultiTeamMgr.GetMultiTeamExternalData<MultiNestExternalData>();
			if (multiTeamExternalData != null)
			{
				NestCoopPetDuelData data = ClassManager.Get<NestCoopPetDuelData>();
				if (multiTeamExternalData.TryGetPetDuelData((ulong)teamData.PlayerId, ref data))
				{
					result = data.HeroId;
				}
			}
			break;
		}
		}
		return result;
	}

	private void RefreshHeroSlotAnimation(int teamPos)
	{
		bool flag = m_MultiTeamStore.TryGetTeamData(teamPos, out var data);
		if (!m_MultiTeamStore.TryGetTeamMaxNum(EMultiTeamType.MultiBattle, out var maxNum))
		{
			return;
		}
		if ((isInit && teamPos >= 0 && teamPos < maxNum) & flag)
		{
			if (m_readyState.get_Item(teamPos) && !data.IsReady)
			{
				m_CellMultiMatchHeads.get_Item(teamPos).StopHeadAnimation("anim_multiteam_state_accept");
				m_CellMultiMatchHeads.get_Item(teamPos).PlayHeadAnimation("anim_multiteam_state_cancel");
			}
			else if (!m_readyState.get_Item(teamPos) && data.IsReady && !data.IsLeader)
			{
				m_CellMultiMatchHeads.get_Item(teamPos).PlayHeadAnimation("anim_multiteam_state_accept");
			}
			m_readyState.set_Item(teamPos, data.IsReady);
		}
		else
		{
			if (flag)
			{
				m_readyState.Add(data.IsReady);
			}
			else
			{
				m_readyState.Add(item: false);
			}
			if (m_readyState.Count == maxNum)
			{
				isInit = true;
			}
		}
	}

	private void ClickAction()
	{
		if (m_MultiTeamStore.GetCurrentMultiTeamType() == EMultiTeamType.MultiBattle)
		{
			if (m_MultiTeamStore.CheckTeamPageOpenCond() && !UIManager.IsPageShowed("pageMultiTeam"))
			{
				UIManager.Open<PageMultiTeam>();
			}
		}
		else if (m_MultiTeamStore.GetCurrentMultiTeamType() == EMultiTeamType.MultiNest)
		{
			m_MultiTeamStore.CheckTeamMemberReadyCond();
		}
	}

	private void SetTipOrder(bool isReady)
	{
		if (isReady)
		{
			m_MultiTeamStore.m_MultiTeamTimer.AddEventTimer(MultiTeamConst.C_READY, ONewReadyTimer);
			m_MultiTeamStore.m_MultiTeamTimer.TryGetCurrentTime(MultiTeamConst.C_READY, out var time);
			SetTipVisible(visible: true);
			ONewReadyTimer(time);
		}
		else
		{
			m_MultiTeamStore.m_MultiTeamTimer.RemoveEventTimer(MultiTeamConst.C_READY, ONewReadyTimer);
			m_MultiTeamStore.m_MultiTeamTimer.TryGetCurrentTime(MultiTeamConst.C_MATCH, out var time2);
			SetTipVisible(visible: true);
			ONewMatchTimer(time2);
		}
	}

	private void RefreshState(EMultiTeamUIState state)
	{
		switch (state)
		{
		case EMultiTeamUIState.Common:
			SetCancelVisible(visible: false);
			SetConfirmVisible(visible: false);
			SetTipVisible(visible: false);
			SetPlayerReadyVisible(visible: false);
			SetEmptyInviteVisible(visible: false);
			m_Timer?.RemoveTimer("timer");
			break;
		case EMultiTeamUIState.Matching:
			SetTipVisible(visible: true);
			SetCancelVisible(visible: false);
			SetConfirmVisible(visible: false);
			SetPlayerReadyVisible(visible: false);
			SetEmptyInviteVisible(visible: true);
			SetTipOrder(isReady: false);
			break;
		case EMultiTeamUIState.LeaderStartReady:
			SetTipVisible(visible: false);
			SetCancelVisible(visible: false);
			SetConfirmVisible(visible: false);
			SetPlayerReadyVisible(visible: true);
			SetEmptyInviteVisible(visible: false);
			break;
		case EMultiTeamUIState.TeamAcceptReady:
			SetTipVisible(visible: true);
			SetCancelVisible(visible: true);
			SetConfirmVisible(visible: true);
			SetPlayerReadyVisible(visible: true);
			SetEmptyInviteVisible(visible: false);
			SetTipOrder(isReady: true);
			m_AnimState?.Play("anim_multiteam_state_checkinvite");
			break;
		case EMultiTeamUIState.TeamMatchingAndStartReady:
			SetTipVisible(visible: true);
			SetCancelVisible(visible: true);
			SetConfirmVisible(visible: true);
			SetPlayerReadyVisible(visible: true);
			SetEmptyInviteVisible(visible: true);
			SetTipOrder(isReady: true);
			m_AnimState?.Play("anim_multiteam_state_checkinvite");
			break;
		case EMultiTeamUIState.LeaderMatchingAndStartReady:
			SetTipVisible(visible: true);
			SetCancelVisible(visible: false);
			SetConfirmVisible(visible: false);
			SetPlayerReadyVisible(visible: true);
			SetEmptyInviteVisible(visible: true);
			SetTipOrder(isReady: false);
			break;
		}
	}

	private void SetTipVisible(bool visible)
	{
		m_TxtTips?.gameObject.SetActive(visible);
	}

	private void SetTips(string tips)
	{
		m_TxtTips?.SetText(tips);
	}

	private void SetCancelVisible(bool visible)
	{
		m_BtnCancel?.gameObject.SetActive(visible);
	}

	private void SetConfirmVisible(bool visible)
	{
		m_BtnConfirm?.gameObject.SetActive(visible);
	}

	private void SetPlayerReadyVisible(bool visible)
	{
		foreach (CellMultiMatchHead cellMultiMatchHead in m_CellMultiMatchHeads)
		{
			if (cellMultiMatchHead.GetHeroId() != 0 && m_MultiTeamStore.GetTeamLeaderPlayerId() != (int)cellMultiMatchHead.GetPlayerId())
			{
				cellMultiMatchHead.SetPlayerWaitVisible(visible);
			}
			if (m_MultiTeamStore.GetTeamLeaderPlayerId() == (int)cellMultiMatchHead.GetPlayerId())
			{
				cellMultiMatchHead.SetPlayerWaitVisible(isVisible: false);
			}
		}
	}

	private void SetEmptyInviteVisible(bool visible)
	{
		foreach (CellMultiMatchHead cellMultiMatchHead in m_CellMultiMatchHeads)
		{
			if (cellMultiMatchHead.GetHeroId() == 0)
			{
				cellMultiMatchHead.SetPlayerWaitVisible(visible);
			}
		}
	}

	private void OnClickCancel()
	{
		SetTipVisible(visible: false);
		SetCancelVisible(visible: false);
		SetConfirmVisible(visible: false);
		m_MultiTeamStore.ReqChangeReady((int)m_SelfPlayerId, ready: false);
		m_MultiTeamStore.m_MultiTeamTimer.ClearTimer(MultiTeamConst.C_READY);
		m_MultiTeamStore.m_MultiTeamMatchState.ChangeStartReaderState(isStartReader: false);
		m_MultiTeamStore.m_MultiTeamUIControl.Close();
	}

	private void OnClickConfirm()
	{
		SetTipVisible(visible: false);
		SetCancelVisible(visible: false);
		SetConfirmVisible(visible: false);
		m_MultiTeamStore.m_MultiTeamTimer.ClearTimer(MultiTeamConst.C_READY);
		m_MultiTeamStore.m_MultiTeamMatchState.ChangeStartReaderState(isStartReader: false);
		if (!m_MultiTeamStore.CheckTeamPageOpenCond())
		{
			return;
		}
		m_MultiTeamStore.ReqChangeReady((int)m_SelfPlayerId, ready: true);
		if (!UIManager.IsPageShowed("pageMultiTeam"))
		{
			if (UIManager.IsPageShowed("pageCommonTip"))
			{
				UIManager.Close("pageCommonTip");
			}
			UIManager.Open<PageMultiTeam>();
		}
		m_MultiTeamStore.m_MultiTeamUIControl.Close();
	}

	private void ONewMatchTimer(float deltaTime)
	{
		SetTips(string.Format(C_MATCH_TIPS, deltaTime));
	}

	private void ONewReadyTimer(float deltaTime)
	{
		if (m_MultiTeamStore.GetSelfTeamData(out var data) && !data.IsLeader)
		{
			SetTips(string.Format(C_READY_TIPS, deltaTime));
		}
	}

	private void OnGetChangeTargetTimer(float deltaTime)
	{
		changeTargetWaitTimeCount--;
		if (isReplied)
		{
			m_Timer.RemoveTimer("timer");
		}
		if (changeTargetWaitTimeCount <= 0)
		{
			m_Timer.RemoveTimer("timer");
			m_MultiTeamStore.ReqAcceptLevelChange((int)m_SelfPlayerId, accept: false);
			isTimeOver = true;
		}
	}

	private void UpdateTeam(EMultiTeamEvents id, VarList varList)
	{
		RefreshHeroList();
	}

	private void UpdateUIState(EMultiTeamEvents id, VarList varList)
	{
		if (m_MultiTeamStore.GetCurrentMultiTeamType() == EMultiTeamType.MultiBattle)
		{
			EMultiTeamUIState state = (EMultiTeamUIState)varList.GetInt(0);
			RefreshState(state);
		}
	}

	private void updateReadyState(EMultiTeamEvents id, VarList varList)
	{
		RefreshHeroList();
	}

	private void UpdateOnlineState(EMultiTeamEvents id, VarList varList)
	{
		for (int i = 0; i < m_CellMultiMatchHeads.Count; i++)
		{
			if (m_MultiTeamStore.TryGetTeamData(i, out var data))
			{
				m_CellMultiMatchHeads.get_Item(i).RefreshOffline(data.IsOnLine);
				if (!data.IsOnLine)
				{
					m_CellMultiMatchHeads.get_Item(i).SetPlayerReady(isLeader: false);
				}
			}
		}
	}

	private void Test(EMultiTeamEvents id, VarList varList)
	{
		int num = varList.GetInt(0);
		bool ifOnline = varList.GetBool(1);
		if (num >= 0 && num < m_CellMultiMatchHeads.Count)
		{
			m_CellMultiMatchHeads.get_Item(num).RefreshOffline(ifOnline);
		}
	}

	private void ChangeTarget(EMultiTeamEvents id, VarList varList)
	{
		if (m_MultiTeamStore.GetCurrentMultiTeamType() != EMultiTeamType.MultiBattle)
		{
			return;
		}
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
			m_Timer.AddTimer("timer", OnGetChangeTargetTimer, 1f);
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

	public bool Check(UIOptions options)
	{
		if (UIManager.IsPageShowed("pageGachaShow") || UIManager.IsPageShowed("pageGachaResult"))
		{
			return false;
		}
		return true;
	}
}
