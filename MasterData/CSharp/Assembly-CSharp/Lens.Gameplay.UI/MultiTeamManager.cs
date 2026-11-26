using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework;

namespace Lens.Gameplay.UI;

public class MultiTeamManager
{
	public static void ReqCreateTeam(int levelId)
	{
		if (IsInMultiTeam())
		{
			PageMultiData pageMultiData = ClassManager.Get<PageMultiData>();
			pageMultiData.LevelId = levelId;
			UIManager.Open<PageMultiTeam>(pageMultiData);
		}
		else
		{
			StoreManager.GetStore<MultiTeamStore>().ReqCreateTeam(levelId);
		}
	}

	public static void SetShowBossHp(bool show)
	{
		StoreManager.GetStore<MultiTeamStore>().SetShowBossHp(show);
	}

	public static void MatchTeam(bool start, int LevelId)
	{
		StoreManager.GetStore<MultiTeamStore>().ReqStartMatch(start, LevelId);
	}

	public static void InviteMember(int id, int pos)
	{
		StoreManager.GetStore<MultiTeamStore>().ReqInvitePlayer(id, pos);
	}

	public static bool IsInMultiTeam()
	{
		return StoreManager.GetStore<MultiTeamStore>().GetTeamCount() != 0;
	}

	public static void EnterTeam(int TeamId)
	{
		StoreManager.GetStore<MultiTeamStore>().ReqEnterTeam(TeamId, MultiTeamApplySrc.ChatChannel);
	}

	public static MultTeamNumData GetAllPlayersData(uint playerId)
	{
		StoreManager.GetStore<MultiTeamStore>().TryGetTeamDatByPlayerId((int)playerId, out var data);
		return data;
	}

	public static int GetDungeonId()
	{
		return StoreManager.GetStore<MultiTeamStore>().GetCurrentLevelId();
	}

	public static int GetMatchingId()
	{
		return StoreManager.GetStore<MultiTeamStore>().GetCurrentMatchingLevelId();
	}

	public static int GetTeamMemberCount()
	{
		return StoreManager.GetStore<MultiTeamStore>().GetTeamCount();
	}

	public static int GetTeamMemberReadyCount()
	{
		return StoreManager.GetStore<MultiTeamStore>().GetReadyCount();
	}

	public static List<int> GetLimiteEntrust()
	{
		return StoreManager.GetStore<MultiTeamStore>().m_MultiLimitEntrust.GetLimitedMultiLimitEntrust();
	}

	public static void PostReadyRequest()
	{
		StoreManager.GetStore<MultiTeamStore>().ReqStartReady();
	}

	public static void ChangeReady(int playerId, bool isReady)
	{
		if (isReady)
		{
			UIManager.Open<PageMultiTeam>();
		}
		StoreManager.GetStore<MultiTeamStore>().ReqChangeReady(playerId, isReady);
	}

	public static void EnterDungeon(int dungeonId)
	{
		StoreManager.GetStore<MultiTeamStore>().ReqEnterLevel(dungeonId);
	}

	public static void ChangeUIState(bool isOpen, int state)
	{
		if (isOpen)
		{
			StoreManager.GetStore<MultiTeamStore>().ChangePlayerState((EMultiTeamPlayerState)state);
		}
		else
		{
			StoreManager.GetStore<MultiTeamStore>().ClosePlayerState((EMultiTeamPlayerState)state);
		}
	}

	public static void ReqChangeCurDungeon(int dungeonId, bool isAsk)
	{
		StoreManager.GetStore<MultiTeamStore>().ReqChangeLevelId(dungeonId, isAsk, EMultiTeamType.MultiBattle, 0);
	}

	public static List<int> GetAllTeamMemberPlayerId()
	{
		return StoreManager.GetStore<MultiTeamStore>().GetAllMemberId();
	}

	public static void StartTimer(string name, int interval, Action callback, int repeatCount, int startCount, bool isIncrement, bool immediateExecute)
	{
		StoreManager.GetStore<MultiTeamStore>().m_MultiTeamTimer.StartTimer(name, interval, null, callback, repeatCount, startCount, isIncrement, immediateExecute);
	}

	public static void AddSelfRemoveTimer(string name)
	{
	}

	public static bool IsExitTimer(string name)
	{
		return StoreManager.GetStore<MultiTeamStore>().m_MultiTeamTimer.IsTimerRunning(name);
	}

	public static void RemoveTimerCallBack(string name)
	{
		StoreManager.GetStore<MultiTeamStore>().m_MultiTeamTimer.RemoveCallback(name);
	}

	public static void StartExitTimer(string name, Action callback)
	{
		StoreManager.GetStore<MultiTeamStore>().m_MultiTeamTimer.StartExistTimer(name, null, callback);
	}

	public static void AddEventTimer(string eventName, Action<float> callback)
	{
		StoreManager.GetStore<MultiTeamStore>().m_MultiTeamTimer.AddEventTimer(eventName, callback);
	}

	public static void RemoveEventTimer(string eventName, Action<float> callback)
	{
		StoreManager.GetStore<MultiTeamStore>().m_MultiTeamTimer.RemoveEventTimer(eventName, callback);
	}

	public static bool IsTeamMember(ulong playerId)
	{
		return StoreManager.GetStore<MultiTeamStore>().IsTeamMember(playerId);
	}

	public static bool GetIsMatching()
	{
		return StoreManager.GetStore<MultiTeamStore>().GetIsMatchingState();
	}

	public static void ReqLeaderChange(int playerId)
	{
		StoreManager.GetStore<MultiTeamStore>().ReqLeaderChange(playerId);
	}

	public static void KickOutTeam(int playerId)
	{
		StoreManager.GetStore<MultiTeamStore>().KickOutTeam(playerId);
	}

	public static int GetPlayTimeLenSec()
	{
		return StoreManager.GetStore<MultiTeamStore>().GetPlayTimeLenSec();
	}

	public static void ClearTimer(string name)
	{
		StoreManager.GetStore<MultiTeamStore>().m_MultiTeamTimer.ClearTimer(name);
	}

	public static MultTeamNumData GetSelfTeamData()
	{
		StoreManager.GetStore<MultiTeamStore>().GetSelfTeamData(out var data);
		return data;
	}

	public static void CheckPageMultiTeamFormation(int playerId)
	{
		StoreManager.GetStore<MultiTeamStore>().CheckPageMultiTeamFormation(playerId);
	}

	public static uint GetEntrustData(int id)
	{
		StoreManager.GetStore<MultiTeamStore>().m_MultiLimitEntrust.TryGetEntrustEndTime(id, out var endTime);
		return endTime;
	}

	public static bool isMultiBattleTeam()
	{
		return StoreManager.GetStore<MultiTeamStore>().GetCurrentMultiTeamType() == EMultiTeamType.MultiBattle;
	}
}
