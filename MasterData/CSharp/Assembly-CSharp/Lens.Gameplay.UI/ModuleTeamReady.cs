using System;
using System.Text;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleTeamReady : UIModule
{
	private string m_tmp_1 = string.Empty;

	private string m_tmp_2 = string.Empty;

	private EMultiTeamType m_MultiType;

	private TimerComponent m_Timer;

	private bool m_IsLeader;

	private bool m_IsReady;

	private int m_TeamNumber;

	private int m_ReadyNumber = 1;

	private bool m_IsMatching;

	private int CONST_READTY_TIME = 30;

	private bool m_IsInStartReady;

	private float m_CurrentTime;

	private StringBuilder m_CountdownBuilder = new StringBuilder(15);

	private ulong m_SelfPlayerId;

	private ModuleMultiMatchBtn m_ModuleLeaderMatchBtn = new ModuleMultiMatchBtn();

	private ModuleMultiMatchBtn m_ModuleLeaderMatchCancelBtn = new ModuleMultiMatchBtn();

	private ModuleMultiReadyBtn m_ModuleLeaderReadyBtn = new ModuleMultiReadyBtn();

	private ModuleMultiReadyBtn m_ModuleSingleReadyBtn = new ModuleMultiReadyBtn();

	private ModuleMultiReadyBtn m_ModuleSingleCancelBtn = new ModuleMultiReadyBtn();

	private ModuleMultiReadyBtn m_ModuleStartReadyBtn = new ModuleMultiReadyBtn();

	private LButton m_BackBtn;

	private GameObject m_GoLeader;

	private GameObject m_GoMember;

	private GameObject m_GoReadyTips;

	private LTextMeshProUGUI m_TxtReadyTips;

	private RectTransform m_GoBorad;

	private MultiTeamStore m_MultiTeamStore => StoreManager.GetStore<MultiTeamStore>();

	public override void Created()
	{
		InitStaticModule();
		SetSingleReadyAction(StartSingleReady);
		SetSingleCancelAction(QuitSingleReady);
		SetStartAction(StartBattle);
		SetMatchBtnAction(StartMatch);
		SetMatchCancelAction(QuitReady);
		m_SelfPlayerId = LuaShitManager.L_PlayerStore.DoFunc<ulong>("getPlayerId");
		InitClick();
		InitModule();
		m_Timer = AddComponent<TimerComponent>();
		if (m_MultiTeamStore.m_MultiTeamTimer.TryGetCurrentTime(MultiTeamConst.C_READY, out m_CurrentTime))
		{
			RefreshReadyTips(m_CurrentTime);
		}
		m_MultiTeamStore.m_MultiTeamTimer.AddEventTimer(MultiTeamConst.C_READY, RefreshReadyTips);
		m_tmp_1 = TDWordsTable.GetValue("residual_code_moduleteamready_05");
		m_tmp_2 = TDWordsTable.GetValue("residual_code_moduleteamready_06");
		SetPlatform();
	}

	public override void Destroy()
	{
		m_MultiTeamStore.m_MultiTeamTimer.RemoveEventTimer(MultiTeamConst.C_READY, RefreshReadyTips);
		ClearStaticModule();
		ClearClick();
		base.Destroy();
	}

	public override void OnPreOpen()
	{
	}

	public override void OnOpen()
	{
	}

	public override void OnClose()
	{
	}

	public void InitData(EMultiTeamType multiType, bool isLeader, int teamNumber, int readyNumber, bool isMatching, bool isReady)
	{
		m_MultiType = multiType;
		ChangeNumberState(isLeader);
		ChangeTeamNumber(teamNumber);
		ChangeReadyNumber(readyNumber, isReady);
		ChangeMatchingState(isMatching, teamNumber);
	}

	public void ChangeRdy(bool isrdy)
	{
		if (!m_IsLeader)
		{
			UpdateSingleReady(isrdy);
		}
	}

	public void ChangeNumberState(bool isLeader)
	{
		m_IsLeader = isLeader;
		RefreshLeaderVisible(m_IsLeader);
	}

	public void ChangeTeamNumber(int teamNumber)
	{
		m_TeamNumber = teamNumber;
		if (m_IsLeader)
		{
			IsFullMember(m_TeamNumber);
		}
	}

	public void ChangeReadyNumber(int readyNumber, bool isReady)
	{
		m_ReadyNumber = readyNumber;
		if (m_IsLeader)
		{
			ShowStartBtn(m_TeamNumber == m_ReadyNumber);
			if (!m_MultiTeamStore.m_MultiTeamTimer.IsTimerRunning(MultiTeamConst.C_READY))
			{
				SetLeaderReadyBtnVisible(m_ReadyNumber != m_TeamNumber);
				if (m_ReadyNumber != m_TeamNumber)
				{
					LeaderRefreshStartReadyState(start: true);
				}
			}
			if (m_TeamNumber == m_ReadyNumber)
			{
				CloseTimer();
				LeaderRefreshStartReadyState(start: true);
				SetLeaderReadyBtnVisible(isVisible: false);
			}
		}
		else if (isReady)
		{
			CloseTimer();
		}
	}

	public void ChangeMatchingState(bool isMatching, int teamNumber)
	{
		if (m_IsLeader)
		{
			IsFullMember(teamNumber);
		}
		m_IsMatching = isMatching;
		if (teamNumber != 3)
		{
			RefreshMatchBtnState(m_IsMatching);
		}
		else
		{
			SetMatchBtnVisible(isVisible: false);
		}
	}

	public void UpdateSingleReady(bool isReady)
	{
		SetSingleReadyVisible(isReady);
	}

	public void IsFullMember(int currentNum)
	{
		if (StoreManager.GetStore<MultiTeamStore>().TryGetTeamMaxNum(m_MultiType, out var maxNum))
		{
			SetMatchBtnVisible(maxNum != currentNum);
		}
	}

	private void InitClick()
	{
		m_BackBtn?.onClick.AddListener(BackTeam);
	}

	private void ClearClick()
	{
		m_BackBtn?.onClick.RemoveAllListeners();
	}

	private void InitModule()
	{
		string value = TDWordsTable.GetValue("residual_code_moduleteamready_01");
		m_ModuleLeaderReadyBtn?.Init(value, StartReady);
	}

	public void StartTimer()
	{
		m_IsInStartReady = true;
		StartOrContinueTimer();
	}

	private void SetPlatform()
	{
		m_GoBorad.anchorMin = new Vector2(0f, 0f);
		m_GoBorad.anchorMax = new Vector2(1f, 1f);
		m_GoBorad.offsetMin = Vector2.zero;
		m_GoBorad.offsetMax = Vector2.zero;
	}

	private void StartOrContinueTimer()
	{
	}

	private void BackTeam()
	{
		OnClosePlayerDetailInfo();
		if (!m_IsLeader)
		{
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			string value = TDWordsTable.GetValue("residual_code_moduleteamready_02");
			pageCommonTipParams.txtContent = value;
			pageCommonTipParams.confirmCallback = () =>
			{
				m_MultiTeamStore.ReqExitTeam(isLeader: false);
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
			return;
		}
		PageCommonTipParams pageCommonTipParams2 = PoolManager.Instance.FastGet<PageCommonTipParams>();
		string value2 = TDWordsTable.GetValue("residual_code_moduleteamready_02");
		string value3 = TDWordsTable.GetValue("residual_code_moduleteamready_04");
		pageCommonTipParams2.txtContent = value2;
		pageCommonTipParams2.customTips = value3;
		pageCommonTipParams2.showNoMoreType = EShowNoMoreType.Custom;
		pageCommonTipParams2.customClosedCallBack = () =>
		{
			m_MultiTeamStore.ReqExitTeam(isLeader: true);
		};
		pageCommonTipParams2.confirmCallback = () =>
		{
			m_MultiTeamStore.ReqExitTeam(isLeader: false);
		};
		GameUtil.ShowCommonTip(pageCommonTipParams2);
	}

	private void StartReady()
	{
		OnClosePlayerDetailInfo();
		m_MultiTeamStore.ReqStartReady();
		StartTimer();
	}

	private void StartSingleReady()
	{
		OnClosePlayerDetailInfo();
		m_MultiTeamStore.ReqChangeReady((int)m_SelfPlayerId, ready: true);
	}

	private void QuitSingleReady()
	{
		OnClosePlayerDetailInfo();
		m_MultiTeamStore.ReqChangeReady((int)m_SelfPlayerId, ready: false);
	}

	private void QuitReady()
	{
		OnClosePlayerDetailInfo();
		m_MultiTeamStore.ReqStartMatch(start: false, m_MultiTeamStore.GetCurrentLevelId());
	}

	private void StartBattle()
	{
		OnClosePlayerDetailInfo();
		int currentLevelId = m_MultiTeamStore.GetCurrentLevelId();
		m_MultiTeamStore.ReqEnterLevel(currentLevelId);
	}

	private void StartMatch()
	{
		OnClosePlayerDetailInfo();
		m_MultiTeamStore.ReqStartMatch(start: true, m_MultiTeamStore.GetCurrentLevelId());
	}

	private void RefreshReadyTipComplete()
	{
		LeaderRefreshStartReadyState(start: true);
	}

	private void RefreshReadyTips(float t)
	{
		m_CountdownBuilder?.Clear();
		m_CountdownBuilder?.Append(m_tmp_1);
		m_CountdownBuilder?.Append(t);
		m_CountdownBuilder?.Append(m_tmp_2);
		SetReadyTips(m_CountdownBuilder?.ToString());
		m_CurrentTime--;
		LeaderRefreshStartReadyState(start: false);
		if (t <= 0f)
		{
			LeaderRefreshStartReadyState(start: true);
		}
	}

	private void CloseTimer()
	{
		if (m_MultiTeamStore.m_MultiTeamTimer.IsTimerRunning(MultiTeamConst.C_READY))
		{
			m_MultiTeamStore.m_MultiTeamTimer.ClearTimer(MultiTeamConst.C_READY, immediateExecute: true);
		}
	}

	private void OnClosePlayerDetailInfo()
	{
		if (UIManager.IsPageShowed("pagePlayerDetailInfo"))
		{
			UIManager.Close("pagePlayerDetailInfo");
		}
	}

	private void InitStaticModule()
	{
		m_ModuleLeaderMatchBtn = UIEntityRegistry.CreateAndAddEntity<ModuleMultiMatchBtn, GameObject>(bind.GetComponent<RectTransform>("ModuleMultiMatchBtn")?.gameObject, this);
		m_ModuleLeaderMatchCancelBtn = UIEntityRegistry.CreateAndAddEntity<ModuleMultiMatchBtn, GameObject>(bind.GetComponent<RectTransform>("ModuleMultiMatchCancelBtn")?.gameObject, this);
		m_ModuleLeaderReadyBtn = UIEntityRegistry.CreateAndAddEntity<ModuleMultiReadyBtn, GameObject>(bind.GetComponent<RectTransform>("ModuleMultiLeaderReadyBtn")?.gameObject, this);
		m_ModuleSingleReadyBtn = UIEntityRegistry.CreateAndAddEntity<ModuleMultiReadyBtn, GameObject>(bind.GetComponent<RectTransform>("ModuleMultiMemberReadyBtn")?.gameObject, this);
		m_ModuleSingleCancelBtn = UIEntityRegistry.CreateAndAddEntity<ModuleMultiReadyBtn, GameObject>(bind.GetComponent<RectTransform>("ModuleMultiCancelBtn")?.gameObject, this);
		m_ModuleStartReadyBtn = UIEntityRegistry.CreateAndAddEntity<ModuleMultiReadyBtn, GameObject>(bind.GetComponent<RectTransform>("ModuleMultiStartBtn")?.gameObject, this);
		m_BackBtn = bind.GetComponent<LButton>("btn_reset");
		m_GoLeader = bind.GetComponent<RectTransform>("leader").gameObject;
		m_GoMember = bind.GetComponent<RectTransform>("member").gameObject;
		m_GoReadyTips = bind.GetComponent<RectTransform>("go_readyTips").gameObject;
		m_TxtReadyTips = bind.GetComponent<LTextMeshProUGUI>("txt_readyTips");
		m_GoBorad = bind.GetComponent<RectTransform>("board");
		if (m_ModuleLeaderMatchBtn == null)
		{
			MJLog.LogError("多人组队，ModuleMultiMatchBtn is null obj name: {0}", gameObject?.name);
		}
		if (m_ModuleLeaderMatchCancelBtn == null)
		{
			MJLog.LogError("多人组队，ModuleMultiMatchCancelBtn is null obj name: {0}", gameObject?.name);
		}
		if (m_ModuleLeaderReadyBtn == null)
		{
			MJLog.LogError("多人组队，ModuleMultiLeaderReadyBtn is null obj name: {0}", gameObject?.name);
		}
		if (m_ModuleSingleReadyBtn == null)
		{
			MJLog.LogError("多人组队，ModuleMultiMemberReadyBtn is null obj name: {0}", gameObject?.name);
		}
		if (m_ModuleSingleCancelBtn == null)
		{
			MJLog.LogError("多人组队，ModuleMultiCancelBtn is null obj name: {0}", gameObject?.name);
		}
		if (m_ModuleStartReadyBtn == null)
		{
			MJLog.LogError("多人组队，ModuleMultiStartBtn is null obj name: {0}", gameObject?.name);
		}
		if (m_BackBtn == null)
		{
			MJLog.LogError("多人组队，btn_reset is null obj name: {0}", gameObject?.name);
		}
		if (m_GoLeader == null)
		{
			MJLog.LogError("多人组队，leader is null obj name: {0}", gameObject?.name);
		}
		if (m_GoMember == null)
		{
			MJLog.LogError("多人组队，member is null obj name: {0}", gameObject?.name);
		}
		if (m_GoReadyTips == null)
		{
			MJLog.LogError("多人组队，go_readyTips is null obj name: {0}", gameObject?.name);
		}
		if (m_TxtReadyTips == null)
		{
			MJLog.LogError("多人组队，txt_readyTips is null obj name: {0}", gameObject?.name);
		}
		if (m_GoBorad == null)
		{
			MJLog.LogError("多人组队，board is null obj name: {0}", gameObject?.name);
		}
	}

	private void ClearStaticModule()
	{
		UIEntityRegistry.ReleaseAndRemoveEntity(m_ModuleLeaderMatchBtn);
		m_ModuleLeaderMatchBtn?.Destroy();
		UIEntityRegistry.ReleaseAndRemoveEntity(m_ModuleLeaderMatchCancelBtn);
		m_ModuleLeaderMatchCancelBtn?.Destroy();
		UIEntityRegistry.ReleaseAndRemoveEntity(m_ModuleLeaderReadyBtn);
		m_ModuleLeaderReadyBtn?.Destroy();
		UIEntityRegistry.ReleaseAndRemoveEntity(m_ModuleSingleReadyBtn);
		m_ModuleSingleReadyBtn?.Destroy();
		UIEntityRegistry.ReleaseAndRemoveEntity(m_ModuleSingleCancelBtn);
		m_ModuleSingleCancelBtn?.Destroy();
		UIEntityRegistry.ReleaseAndRemoveEntity(m_ModuleStartReadyBtn);
		m_BackBtn = null;
		m_GoLeader = null;
		m_GoMember = null;
		m_GoBorad = null;
	}

	private void RefreshLeaderVisible(bool isLeader)
	{
		m_GoLeader?.SetActive(isLeader);
		m_GoMember?.SetActive(!isLeader);
	}

	private void SetReadyTips(string tips)
	{
		if (m_TxtReadyTips != null)
		{
			m_TxtReadyTips.text = tips;
		}
	}

	private void ShowStartBtn(bool show)
	{
		m_ModuleStartReadyBtn?.gameObject.SetActive(show);
	}

	private void RefreshMatchBtnState(bool isMatch)
	{
		m_ModuleLeaderMatchBtn?.gameObject.SetActive(!isMatch);
		m_ModuleLeaderMatchCancelBtn?.gameObject.SetActive(isMatch);
	}

	private void SetMatchBtnVisible(bool isVisible)
	{
		m_ModuleLeaderMatchBtn?.gameObject.SetActive(isVisible);
		m_ModuleLeaderMatchCancelBtn?.gameObject.SetActive(isVisible);
	}

	private void LeaderRefreshStartReadyState(bool start)
	{
		m_GoReadyTips?.SetActive(!start);
		m_ModuleLeaderReadyBtn?.gameObject.SetActive(start);
	}

	private void SetLeaderReadyBtnVisible(bool isVisible)
	{
		m_GoReadyTips?.SetActive(isVisible);
		m_ModuleLeaderReadyBtn?.gameObject.SetActive(isVisible);
	}

	private void SetMatchBtnAction(Action isMatch)
	{
		m_ModuleLeaderMatchBtn.Init(TDWordsTable.GetValue("residual_code_moduleviewteamready_01"), isMatch);
	}

	private void SetMatchCancelAction(Action isCancel)
	{
		m_ModuleLeaderMatchCancelBtn.Init(TDWordsTable.GetValue("residual_code_moduleviewteamready_02"), isCancel);
	}

	private void SetSingleReadyVisible(bool isReady)
	{
		m_ModuleSingleReadyBtn?.gameObject.SetActive(!isReady);
		m_ModuleSingleCancelBtn?.gameObject.SetActive(isReady);
	}

	private void SetSingleReadyAction(Action isReady)
	{
		m_ModuleSingleReadyBtn.Init(TDWordsTable.GetValue("residual_code_moduleviewteamready_03"), isReady);
	}

	private void SetSingleCancelAction(Action isCancel)
	{
		m_ModuleSingleCancelBtn.Init(TDWordsTable.GetValue("residual_code_moduleviewteamready_04"), isCancel);
	}

	private void SetStartAction(Action isStart)
	{
		m_ModuleStartReadyBtn.Init(TDWordsTable.GetValue("residual_code_moduleviewteamready_05"), isStart);
	}
}
