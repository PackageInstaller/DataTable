using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.Scene;

namespace Assets.Scripts.Gameplay.UI.Page.TeamMatch;

public class TeamMatchBattleData
{
	private TeamMatchDataBeh m_dataBeh;

	private List<MultiCampaignPlayerStatus> m_stateList = new List<MultiCampaignPlayerStatus>();

	private Dictionary<int, MultTeamNumData> m_MultiTeamMap = new Dictionary<int, MultTeamNumData>(3);

	private bool initEvented;

	public void Init(TeamMatchDataBeh dataBeh)
	{
		m_dataBeh = dataBeh;
	}

	public void Destroy()
	{
		initEvented = false;
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.AttributeDamageChange, OnAttributeDamageChange);
		ClearBattleData();
	}

	public void ClearBattleData()
	{
		m_MultiTeamMap.Clear();
		m_stateList = new List<MultiCampaignPlayerStatus>();
	}

	private void InitEvent()
	{
		if (!initEvented)
		{
			initEvented = true;
			EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.AttributeDamageChange, OnAttributeDamageChange);
		}
	}

	private void OnAttributeDamageChange(TeamMatchEvents eventEnum, VarList varList)
	{
		foreach (PlayerDmgInfo info in (varList.GetObject(0) as SCPlayerDmgInfoSync).infoes)
		{
			MultTeamNumData teamDataByPlayerId = GetTeamDataByPlayerId((int)info.playerId);
			if (teamDataByPlayerId != null)
			{
				teamDataByPlayerId.ChangeDamage((int)info.sumDmg);
				teamDataByPlayerId.ChangeBossDamage((int)info.bossDmg);
				UpdateView(info.playerId);
			}
		}
	}

	private void UpdateView(long playerId)
	{
		MultTeamNumData teamDataByPlayerId = GetTeamDataByPlayerId(playerId);
		if (teamDataByPlayerId != null)
		{
			TeamFormationData mainHeroHero = GetMainHeroHero(teamDataByPlayerId);
			if (mainHeroHero != null)
			{
				EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.AttributeChangeView, VarList.Get() < (long)teamDataByPlayerId.PlayerId < mainHeroHero.HeroHp < mainHeroHero.HeroEnergy < (float)teamDataByPlayerId.Damage < mainHeroHero.HeroMaxHp < mainHeroHero.HeroMaxEnergy < teamDataByPlayerId.BossDamage < mainHeroHero.HeroAliveState);
			}
		}
	}

	private TeamFormationData GetMainHeroHero(MultTeamNumData data)
	{
		foreach (KeyValuePair<int, TeamFormationData> hero in data.Heroes)
		{
			if (hero.Value.HeroId == data.MainHeroPos)
			{
				return hero.Value;
			}
		}
		return null;
	}

	public void GetTeamAllData(ref List<MultTeamNumData> dataList)
	{
		if (dataList == null)
		{
			dataList = new List<MultTeamNumData>();
		}
		dataList.Clear();
		if (!StoreManager.GetStore<MultiTeamStore>().MultiTeamNumberMaxMap.TryGetValue(EMultiTeamType.MultiBattle, out var value))
		{
			return;
		}
		for (int i = 0; i < value; i++)
		{
			MultTeamNumData teamData = GetTeamData(i + 1);
			if (teamData != null && HasLivePlayer(teamData.PlayerId))
			{
				dataList.Add(teamData);
			}
		}
	}

	public bool HasLivePlayer(int playerId)
	{
		MultiCampaignPlayerStatusType playerState = GetPlayerState((uint)playerId);
		if (playerState != MultiCampaignPlayerStatusType.McpsManualQuit && playerState != MultiCampaignPlayerStatusType.McpsQuit)
		{
			return true;
		}
		return false;
	}

	public MultTeamNumData TryGetTeamDatByPlayerId(long playerId)
	{
		return GetTeamDataByPlayerId(playerId);
	}

	private MultTeamNumData GetTeamDataByPlayerId(long PlayerId)
	{
		foreach (KeyValuePair<int, MultTeamNumData> item in m_MultiTeamMap)
		{
			if (item.Value.PlayerId == PlayerId)
			{
				return item.Value;
			}
		}
		return null;
	}

	private bool AddTeamData(InitMapMember NemberData, int site)
	{
		ulong startMatchTime = 0uL;
		TeamV2Member roleInfo = m_dataBeh.GetRoleInfo(NemberData.pid);
		if (roleInfo != null)
		{
			site = roleInfo.site;
		}
		_ = m_MultiTeamMap.Count;
		MultTeamNumData localData = GetTeamData(site);
		if (localData != null)
		{
			SetTeamData(NemberData, site, startMatchTime, ref localData);
		}
		else
		{
			localData = ClassManager.Get<MultTeamNumData>();
			SetTeamData(NemberData, site, startMatchTime, ref localData);
			m_MultiTeamMap.Add(localData.TeamPos, localData);
		}
		return true;
	}

	private void SetTeamData(InitMapMember netData, int site, ulong startMatchTime, ref MultTeamNumData localData)
	{
		localData.ChangeDamage(0);
		localData.ChangeBossDamage(0);
		localData.ChangePlayerId((int)netData.pid);
		localData.ChangeTeamPos(site - 1);
		localData.ChangePlayerName(netData.data.name);
		localData.ChangeLevel((int)netData.data.lv);
		localData.ChangeMainHeroId((int)netData.data.group.controlHero);
		localData.ChangeMatchTime(startMatchTime);
		EMultiTeamPlayerState state = EMultiTeamPlayerState.InWorld;
		localData.ChangePlayerState(state);
		List<MatchTeamHeroData> list = new List<MatchTeamHeroData>();
		foreach (TeamV2Hero heroList in netData.data.group.heroLists)
		{
			MatchTeamHeroData matchTeamHeroData = new MatchTeamHeroData();
			list.Add(matchTeamHeroData);
			matchTeamHeroData.heroId = heroList.heroId;
			matchTeamHeroData.heroSkinId = heroList.heroSkinId;
			matchTeamHeroData.petId = 0u;
			matchTeamHeroData.petSpecialType = 0u;
			matchTeamHeroData.color = 0u;
			if (heroList.pet != null)
			{
				matchTeamHeroData.petId = heroList.pet.petId;
				matchTeamHeroData.color = heroList.pet.color;
				matchTeamHeroData.petSpecialType = heroList.pet.special;
			}
		}
		localData.SetHeroList(list, null, null);
		localData.SetAvatarData(netData.data.wardrobe, netData.data.clothes);
	}

	public int ResolveDisplayPing(uint playerId, uint fallbackPing)
	{
		bool num = AzurWorld.popperPartyMgr != null && AzurWorld.popperPartyMgr.IsInPopperPary();
		bool flag = AzurWorld.playerMgr != null;
		uint ping = 0u;
		bool flag2 = flag && AzurWorld.playerMgr.TryGetCampaignPing(playerId, out ping);
		if ((num & flag2) && ping != 0)
		{
			return (int)ping;
		}
		return (int)fallbackPing;
	}

	public MultTeamNumData GetTeamData(int site)
	{
		if (m_MultiTeamMap.TryGetValue(site - 1, out var value) && HasLivePlayer(value.PlayerId))
		{
			return value;
		}
		return null;
	}

	public int GetPlayerCount()
	{
		return m_MultiTeamMap.Count;
	}

	public Dictionary<int, MultTeamNumData> GetTeamMap()
	{
		return m_MultiTeamMap;
	}

	public void CSProtoMultiCampaignMemberAttrSync(int errorCode, TeamMemberAttr rsp)
	{
		UIUtils.Print(rsp);
		if (errorCode <= 0 && m_dataBeh != null)
		{
			bool flag = UpdateArr(rsp);
			UpdateView(rsp.playerId);
			if (flag)
			{
				EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiTeamMemberUpdate);
			}
		}
	}

	private bool UpdateArr(TeamMemberAttr att)
	{
		MultTeamNumData teamDataByPlayerId = GetTeamDataByPlayerId(att.playerId);
		return UpdateTeamArr(att, teamDataByPlayerId);
	}

	private bool UpdateTeamArr(TeamMemberAttr att, MultTeamNumData teamData)
	{
		if (teamData != null)
		{
			bool result = teamData.MainHeroPos != (int)att.heroId;
			if (teamData.TryGetHeroById((int)att.heroId, out var data))
			{
				data.ChangeHp((int)att.hp);
				data.ChangeEnergy((int)att.sp);
				data.ChangeMaxHp((int)att.maxHp);
				data.ChangeMaxEnergy((int)att.maxSp);
				data.ChangeHeroAliveState((int)att.aliveState);
				teamData.ChangeMainHeroId((int)att.heroId);
			}
			return result;
		}
		return false;
	}

	public MultiCampaignPlayerStatusType GetPlayerState(uint playerId)
	{
		foreach (MultiCampaignPlayerStatus state in m_stateList)
		{
			if (state.playerId == playerId)
			{
				return state.status;
			}
		}
		return MultiCampaignPlayerStatusType.McpsInit;
	}

	public void CSProtoMultiCampaignPlayerStatusSync(int errorCode, MultiCampaignPlayerStatus rsp)
	{
		UIUtils.Print(rsp);
		int num = m_stateList.FindIndex((MultiCampaignPlayerStatus a) => a.playerId == rsp.playerId);
		if (num >= 0)
		{
			m_stateList.set_Item(num, rsp);
			EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiTeamMemberUpdate);
		}
	}

	public void CSProtoMultiCampaignBaseInfoSync(int errorCode, MultiCampaignBaseInfo rsp)
	{
		UIUtils.Print(rsp);
		if (errorCode > 0 || m_dataBeh == null)
		{
			return;
		}
		InitEvent();
		m_MultiTeamMap.Clear();
		m_stateList = rsp.playerStatusLists;
		for (int i = 0; i < rsp.playerLists.Count; i++)
		{
			AddTeamData(rsp.playerLists.get_Item(i), i + 1);
		}
		foreach (TeamMemberAttr playerAttrList in rsp.playerAttrLists)
		{
			UpdateArr(playerAttrList);
		}
		foreach (InitMapMember playerList in rsp.playerLists)
		{
			UpdateView(playerList.pid);
		}
	}
}
