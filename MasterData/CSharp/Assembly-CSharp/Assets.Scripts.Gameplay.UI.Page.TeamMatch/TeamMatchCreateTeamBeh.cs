using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;

namespace Assets.Scripts.Gameplay.UI.Page.TeamMatch;

public class TeamMatchCreateTeamBeh : ITeamMatchModuleBeh
{
	private TeamMatchDataBeh m_dataBeh;

	private LButton m_readyBtn;

	private LButton m_startBtn;

	private LButton m_exitBtn;

	private LButton m_urgeBtn;

	private LButton m_startRandomBtn;

	private LButton m_settingBtn;

	private LButton m_recruitBtn;

	private LButton m_chatBtn;

	private RectTransform m_gbCreateTeaming;

	private ITeamMatchModuleBeh m_randdomBeh;

	public ModuleBehType BehType => ModuleBehType.CreateTeam;

	public TeamMatchCreateTeamBeh(TeamMatchDataBeh dataBeh)
	{
		m_dataBeh = dataBeh;
	}

	public void InitUI(RectTransform gbCreateTeaming, LButton startBtn, LButton startRandomBtn, LButton exitBtn, LButton urgeBtn, LButton settingBtn, LButton recruitBtn, LButton chatBtn)
	{
		m_startBtn = startBtn;
		m_exitBtn = exitBtn;
		m_urgeBtn = urgeBtn;
		m_startRandomBtn = startRandomBtn;
		m_gbCreateTeaming = gbCreateTeaming;
		m_settingBtn = settingBtn;
		m_recruitBtn = recruitBtn;
		m_chatBtn = chatBtn;
		startBtn.onClick.RemoveAllListeners();
		startBtn.onClick.AddListener(OnStart);
		m_urgeBtn.onClick.RemoveAllListeners();
		m_urgeBtn.onClick.AddListener(OnUrge);
		m_exitBtn.onClick.RemoveAllListeners();
		m_exitBtn.onClick.AddListener(OnExitTeam);
		m_settingBtn.onClick.RemoveAllListeners();
		m_settingBtn.onClick.AddListener(_OnClickSetting);
		ShowNode(isShow: true);
	}

	public void SetRandomBeh(ITeamMatchModuleBeh beh)
	{
		m_randdomBeh = beh;
	}

	public void Destroy()
	{
		m_randdomBeh?.Destroy();
	}

	private void OnExitTeam()
	{
		EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.RequestExitTeam);
	}

	private void OnStart()
	{
		if (m_dataBeh.GetPlayerCount() < 2)
		{
			EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.PlayMsgTip, VarList.Get().AddString("ui_notice_multiple_team_start_numlimit"));
		}
		else if (m_dataBeh.GetPlayerCount() == 2)
		{
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_comfirm_multiple_team_start");
			pageCommonTipParams.confirmCallback = () =>
			{
				m_dataBeh.CSProtoTeamV2StartPrepare();
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
		else
		{
			m_dataBeh.CSProtoTeamV2StartPrepare();
		}
	}

	private void OnStartRandom()
	{
		m_dataBeh.CSProtoTeamV2StartTeamMatch();
	}

	private void _OnClickSetting()
	{
		UIManager.Open<PageMultipleTeamSetting>();
	}

	public void Enter()
	{
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.MatchTeamStateUpdate, OnMatchTeamStateUpdate);
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.CSProtoTeamV2VoteChangeTargetNotify, OnCSProtoTeamV2VoteChangeTargetNotify);
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.CSProtoTeamV2StartChangeTargetNotify, OnCSProtoTeamV2StartChangeTargetNotify);
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.UrgeTeam, OnUrgeTeam);
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.RoleAdd, OnUpdateCount);
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.RoleDelete, OnUpdateCount);
		m_startRandomBtn.onClick.RemoveAllListeners();
		m_startRandomBtn.onClick.AddListener(OnStartRandom);
		m_recruitBtn.onClick.RemoveAllListeners();
		m_recruitBtn.onClick.AddListener(_OnClickRecruit);
		m_chatBtn.onClick.RemoveAllListeners();
		m_chatBtn.onClick.AddListener(_OnClickChat);
		InputManager.AddKeyListener(EInputKeyType.EMultiChat, _OnChatEnter);
		ShowNode(isShow: true);
		OnUpdateCount(TeamMatchEvents.RoleDelete, null);
		m_exitBtn.SetActive(_active: true);
		OnMatchTeamStateUpdate(TeamMatchEvents.MatchTeamStateUpdate, null);
	}

	public void Exit()
	{
		m_randdomBeh?.Exit();
		ShowNode(isShow: false);
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.CSProtoTeamV2VoteChangeTargetNotify, OnCSProtoTeamV2VoteChangeTargetNotify);
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.CSProtoTeamV2StartChangeTargetNotify, OnCSProtoTeamV2StartChangeTargetNotify);
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.MatchTeamStateUpdate, OnMatchTeamStateUpdate);
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.UrgeTeam, OnUrgeTeam);
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.RoleAdd, OnUpdateCount);
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.RoleDelete, OnUpdateCount);
		m_recruitBtn.onClick.RemoveAllListeners();
		m_chatBtn.onClick.RemoveAllListeners();
		InputManager.RemoveKeyListener(EInputKeyType.EMultiChat, _OnChatEnter);
	}

	private void OnUpdateCount(TeamMatchEvents eventEnum, VarList args)
	{
		OnMatchTeamStateUpdate(TeamMatchEvents.MatchTeamStateUpdate, null);
	}

	private void OnMatchTeamStateUpdate(TeamMatchEvents eventEnum, VarList args)
	{
		m_urgeBtn.SetActive(_active: false);
		m_startRandomBtn.SetActive(_active: false);
		m_startBtn.SetActive(_active: false);
		if (m_dataBeh.MyIsLeader())
		{
			m_startBtn.SetActive(_active: true);
		}
		if (m_dataBeh.IsRandomState())
		{
			m_randdomBeh?.Enter();
			return;
		}
		m_randdomBeh?.Exit();
		if (m_dataBeh.MyIsLeader() && m_dataBeh.GetPlayerCount() < m_dataBeh.SlotList.Count)
		{
			m_startRandomBtn.SetActive(_active: true);
		}
	}

	private void OnCSProtoTeamV2StartChangeTargetNotify(TeamMatchEvents id, VarList pram)
	{
		int key = pram.GetInt(0);
		long num = pram.GetLong(2) - (long)TimeUtility.NowMillisecond;
		if (num < 1000)
		{
			return;
		}
		float timeLen = (float)num * 0.001f;
		TeamV2Member leaderInfo = m_dataBeh.GetLeaderInfo();
		if (m_dataBeh.MyIsLeader())
		{
			UIManager.Close<PageMultipleTeamChangeLevel>();
			return;
		}
		string format = TDWordsTable.Get("ui_change_team_target");
		(string, int, int, string) tuple;
		switch (m_dataBeh.CampType)
		{
		case CampaignType.CtDungeonMaterial:
		{
			TDDungeonMaterial data3 = TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(key);
			tuple = (data3.name.value, data3.diff, data3.dungeonId, TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(1734).name.value);
			break;
		}
		case CampaignType.CtDungeonWeekly:
		{
			TDDungeonWeekly data2 = TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(key);
			tuple = (data2.name.value, data2.difficulty, data2.dungeonId, TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(1735).name.value);
			break;
		}
		case CampaignType.CtScene:
		{
			TDDungeonCrisiscrusade data = TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetData(key);
			tuple = (data.name.value, data.difficulty, data.dungeonId, TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(1733).name.value);
			break;
		}
		default:
			tuple = ("", 1, 1, "");
			break;
		}
		(string, int, int, string) tuple2 = tuple;
		string item = tuple2.Item1;
		int item2 = tuple2.Item2;
		string item3 = tuple2.Item4;
		TDDungeonMaterialDiff data4 = TDBaseTable<TDDungeonMaterialDiffTable, TDDungeonMaterialDiff, int>.GetData(item2);
		FlymsgMultiTeamUrge.TeamUrgeParam teamUrgeParam = ClassManager.Get<FlymsgMultiTeamUrge.TeamUrgeParam>();
		teamUrgeParam.id = leaderInfo.playerId;
		teamUrgeParam.name = m_dataBeh.GetLeaderName();
		teamUrgeParam.bubbleType = 1;
		teamUrgeParam.des = string.Format(format, m_dataBeh.GetLeaderName(), data4.name, item);
		teamUrgeParam.title = item3;
		teamUrgeParam.acceptCall = OnChangeLevelAccept;
		teamUrgeParam.refuseCall = OnChangeLevelRefuse;
		teamUrgeParam.timeLen = timeLen;
		EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.ShowUrgeBubble, VarList.Get().AddObject(teamUrgeParam));
	}

	private void OnUrgeTeam(TeamMatchEvents id, VarList pram)
	{
		uint num = pram.GetUint(0);
		string des = TDWordsTable.Get("ui_multiple_team_hurry");
		FlymsgMultiTeamUrge.TeamUrgeParam teamUrgeParam = ClassManager.Get<FlymsgMultiTeamUrge.TeamUrgeParam>();
		teamUrgeParam.id = num;
		teamUrgeParam.name = m_dataBeh.GetRoleInfo(num).data.name;
		teamUrgeParam.des = des;
		teamUrgeParam.bubbleType = 1;
		teamUrgeParam.title = TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(1734).name.value;
		teamUrgeParam.acceptCall = OnUrgeAccept;
		teamUrgeParam.refuseCall = OnUrgeRefuse;
		teamUrgeParam.timeLen = TDGameTable.GetDataByDefaultInt("MULTI_CHANGE_TARGET_CD", 10);
		EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.ShowUrgeBubble, VarList.Get().AddObject(teamUrgeParam));
	}

	private void OnUrge()
	{
		m_dataBeh.CSProtoTeamV2Urge();
	}

	private void OnUrgeAccept()
	{
		OnStart();
	}

	private void OnUrgeRefuse()
	{
	}

	private void OnCSProtoTeamV2VoteChangeTargetNotify(TeamMatchEvents id, VarList pram)
	{
	}

	private void OnChangeLevelAccept()
	{
		m_dataBeh.CSProtoTeamV2VoteChangeTarget(accept: true);
	}

	private void OnChangeLevelRefuse()
	{
		m_dataBeh.CSProtoTeamV2VoteChangeTarget(accept: false);
	}

	public void ShowNode(bool isShow)
	{
		m_startBtn.SetActive(isShow);
		m_startRandomBtn.SetActive(isShow);
		m_gbCreateTeaming.SetActive(isShow);
		m_urgeBtn.SetActive(isShow);
		m_randdomBeh?.ShowNode(isShow);
		m_settingBtn.SetActive(isShow && m_dataBeh.MyIsLeader());
		m_recruitBtn.SetActive(isShow);
		m_chatBtn.SetActive(isShow);
	}

	public void SecoUpdate(int time)
	{
		m_randdomBeh.SecoUpdate(time);
	}

	public int GetTime()
	{
		return m_randdomBeh.GetTime();
	}

	private void _OnClickRecruit()
	{
		m_dataBeh.Recruit();
	}

	private void _OnChatEnter(bool isPress)
	{
		if (isPress && !m_dataBeh.BubbleIsOpening)
		{
			_OnClickChat();
		}
	}

	private void _OnClickChat()
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.table.Set("type", 1);
		luaOptions.table.Set("sub_type", 3);
		UIManager.Open("pageChat", luaOptions);
	}
}
