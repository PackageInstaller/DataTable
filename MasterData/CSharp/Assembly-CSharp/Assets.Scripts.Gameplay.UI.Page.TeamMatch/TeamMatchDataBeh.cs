using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Dungeon;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Framework;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.DungeonEntrust;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.TeamMatch;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Assets.Scripts.Gameplay.UI.Page.TeamMatch;

public class TeamMatchDataBeh
{
	public class TimeInfo
	{
		public double BeginTime;

		public double EndTime;

		public int State;

		public bool IsTimeing()
		{
			if (TimeUtility.NowMillisecond >= BeginTime && TimeUtility.NowMillisecond < EndTime)
			{
				return true;
			}
			return false;
		}

		public void Reset()
		{
			State = 0;
			BeginTime = 0.0;
			EndTime = 0.0;
		}
	}

	public enum SlotUpdateState
	{
		Equal,
		Create,
		Empty,
		Add,
		Change,
		Delete,
		Ready,
		CancelReady
	}

	public class SlotInfo
	{
		public uint PlayerId;

		public uint ControlHero;

		public uint ClothingId;

		public int Slot;

		public SlotInfo(int slot)
		{
			Slot = slot;
		}

		public void ToEmpty()
		{
			PlayerId = 0u;
			ControlHero = 0u;
			ClothingId = 0u;
		}

		public void SetData(TeamV2Member roleInfo)
		{
			if (roleInfo != null)
			{
				ControlHero = roleInfo.data.group.controlHero;
				ClothingId = (uint)AzurWorld.heroMgr.GetUsingClothingId(0uL, (int)roleInfo.data.group.controlHero);
				foreach (TeamV2Hero heroList in roleInfo.data.group.heroLists)
				{
					if (heroList.heroId == ControlHero && heroList.heroSkinId != 0)
					{
						ClothingId = heroList.heroSkinId;
						break;
					}
				}
				PlayerId = roleInfo.playerId;
			}
			else
			{
				ToEmpty();
			}
		}
	}

	private List<SlotInfo> m_roleList = new List<SlotInfo>();

	public const int HERO_COUNT = 3;

	private TeamV2 m_curTeam;

	private List<TeamV2UpdateReason> m_fullUpdateList;

	private long m_leaderPlayrId;

	public TimeInfo ReadyTime = new TimeInfo();

	public TimeInfo EnterTime = new TimeInfo();

	public TimeInfo RandomTime = new TimeInfo();

	public int ReadyTimeLen;

	public int EnterTimeLen;

	private bool m_needRecruitAfterCreate;

	private bool m_hasReqRecruit;

	private int m_recruitMessageIndex;

	private bool isReconnected;

	public TeamMatchBattleData BattleData { get; private set; }

	public List<SlotInfo> SlotList => m_roleList;

	public int SystemId { get; private set; }

	public int InitSystemId { get; private set; }

	public CampaignType CampType { get; private set; }

	public TeamV2 CurTeam => m_curTeam;

	public TeamMatchCmdComp CmdComp { get; private set; }

	public int LoadRatio => 1;

	public uint MyPlayerId => AzurWorld.playerMgr.myPlayerId;

	public ModuleBehType CurBehType { get; private set; }

	public bool BubbleIsOpening { get; set; }

	public bool needRecruitAfterCreateTeam
	{
		set
		{
			m_needRecruitAfterCreate = value;
		}
	}

	public TeamV2 CreateCTeam()
	{
		uint curFormationType = AzurWorld.formationMgr.GetCurFormationType();
		uint usingTeamIndex = AzurWorld.formationMgr.GetUsingTeamIndex(curFormationType);
		ulong mainControl = AzurWorld.formationMgr.GetFormation(curFormationType, usingTeamIndex).mainControl;
		HeroData hero = AzurWorld.heroMgr.GetHero(mainControl);
		List<DungeonEntrustSetTroop.HeroInfo> presetTeamList = DungeonEntrustSetTroopShow.GetPresetTeamList(curFormationType, usingTeamIndex);
		TeamV2 teamV = new TeamV2();
		TeamV2Member teamV2Member = new TeamV2Member
		{
			site = 1
		};
		teamV.typ = CampType;
		teamV.memberLists.Add(teamV2Member);
		teamV2Member.data = new TeamV2MemberData();
		teamV2Member.data.group = new TeamV2MemberGroup();
		teamV2Member.playerId = AzurWorld.playerMgr.myPlayerId;
		teamV2Member.data.name = AzurWorld.playerMgr.myPlayerData.baseInfoData.playerName;
		teamV2Member.data.group.controlHero = (uint)hero.configId;
		int level = AzurWorld.playerMgr.myPlayerData.baseInfoData.level;
		teamV2Member.data.lv = (uint)level;
		foreach (DungeonEntrustSetTroop.HeroInfo item in presetTeamList)
		{
			TeamV2Hero teamV2Hero = new TeamV2Hero();
			teamV2Hero.pet = new TeamV2Pet();
			teamV2Member.data.group.heroLists.Add(teamV2Hero);
			if (item.heroGuid != 0)
			{
				HeroData hero2 = AzurWorld.heroMgr.GetHero(item.heroGuid);
				uint petId = 0u;
				uint color = 0u;
				if (hero2.petId != 0)
				{
					PetData petItem = AzurWorld.petMgr.GetPetItem(hero2.petId);
					petId = (uint)(petItem?.configId).Value;
					color = (petItem?.color).Value;
				}
				teamV2Hero.pet.petId = petId;
				teamV2Hero.pet.color = color;
				teamV2Hero.heroId = (uint)hero2.configId;
				teamV2Hero.heroLevel = (uint)hero2.lv;
			}
		}
		return teamV;
	}

	public void InitSlotList()
	{
		m_roleList.Clear();
		m_roleList.Add(new SlotInfo(0));
		m_roleList.Add(new SlotInfo(1));
		m_roleList.Add(new SlotInfo(2));
		if (!IsCreateSTeamed())
		{
			CurBehType = ModuleBehType.None;
			CreateUpdateCTeam();
			return;
		}
		if (CurBehType == ModuleBehType.Load || CurBehType == ModuleBehType.Enter)
		{
			CurBehType = ModuleBehType.CreateTeam;
		}
		UpdateSlotList();
	}

	private void UpdateSlotList()
	{
		foreach (SlotInfo slot in SlotList)
		{
			TeamV2Member slotSData = GetSlotSData(slot.Slot);
			slot.SetData(slotSData);
		}
	}

	public void ClearSlot()
	{
		m_roleList.Clear();
		m_leaderPlayrId = 0L;
	}

	public void Clear()
	{
		BattleData.Destroy();
	}

	public TeamV2Member GetRoleInfo(uint playerId)
	{
		if (CurTeam != null)
		{
			foreach (TeamV2Member memberList in CurTeam.memberLists)
			{
				if (memberList.playerId == playerId)
				{
					return memberList;
				}
			}
		}
		return null;
	}

	public void InitDungeon(int systemId, CampaignType campType)
	{
		int initSystemId = (SystemId = systemId);
		InitSystemId = initSystemId;
		SetCampType(campType);
		InitSlotList();
		UIUtils.Print("InitDungeon " + systemId + "/" + campType);
	}

	private void SetCampType(CampaignType campType)
	{
		CampType = campType;
		UIUtils.Print("SetCampType /" + campType);
	}

	public void ChangeDungeon(int systemId)
	{
		SystemId = systemId;
		UIUtils.Print("ChangeDungeon " + systemId);
	}

	private void RemoveTeamOherSlotRole()
	{
		if (m_curTeam == null)
		{
			return;
		}
		for (int num = m_curTeam.memberLists.Count - 1; num >= 0; num--)
		{
			if (m_curTeam.memberLists.get_Item(num).site != 1)
			{
				DeleteRole(m_curTeam.memberLists.get_Item(num).playerId);
			}
		}
	}

	public void GotoCTeam()
	{
		CreateUpdateCTeam();
	}

	public void ClearSTeam()
	{
		RemoveTeamOherSlotRole();
		if (m_curTeam != null)
		{
			m_curTeam.teamId = 0L;
		}
		RandomTime.Reset();
		EnterTime.Reset();
		ReadyTime.Reset();
		m_recruitMessageIndex = 0;
		SetCurBeh(ModuleBehType.None);
	}

	private bool IsNewTeam(TeamV2UpdateReason reason)
	{
		if (reason == TeamV2UpdateReason.T2urCreate || reason == TeamV2UpdateReason.T2urJoin || reason == TeamV2UpdateReason.T2urLogin)
		{
			return true;
		}
		return false;
	}

	public Dictionary<int, SlotUpdateState> SetTeam(TeamV2 value, bool isNewTeamId = false)
	{
		Dictionary<int, SlotUpdateState> updateSlotRoleDct = GetUpdateSlotRoleDct(value);
		if (m_curTeam != null && m_curTeam.captain != value.captain && value.captain != 0)
		{
			EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.TeamPageUpdate);
		}
		long teamId = ((m_curTeam != null) ? m_curTeam.teamId : 0);
		m_curTeam = value;
		SetCampType(m_curTeam.typ);
		if (!isNewTeamId)
		{
			m_curTeam.teamId = teamId;
		}
		if (m_curTeam.target != null && m_curTeam.target.dungeonSystemId != 0)
		{
			ChangeDungeon((int)m_curTeam.target.dungeonSystemId);
		}
		UpdateSlotList();
		return updateSlotRoleDct;
	}

	public void CreateUpdateCTeam()
	{
		Dictionary<int, SlotUpdateState> updateRoleDic = SetTeam(CreateCTeam(), isNewTeamId: true);
		UpdateTeamRoles(updateRoleDic);
	}

	private void UpdateTeamRoles(Dictionary<int, SlotUpdateState> updateRoleDic)
	{
		if (updateRoleDic == null)
		{
			return;
		}
		foreach (KeyValuePair<int, SlotUpdateState> item in updateRoleDic)
		{
			ExecuteUpdateState(item.Value, item.Key);
		}
		foreach (TeamV2Member memberList in m_curTeam.memberLists)
		{
			if (!updateRoleDic.ContainsKey(memberList.site))
			{
				VarList varList = VarList.Get();
				varList.AddInt(memberList.site - 1);
				varList.AddInt(0);
				EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.StateUpdate, varList);
			}
		}
	}

	public bool IsCreateSTeamed()
	{
		if (m_curTeam != null && m_curTeam.teamId > 0)
		{
			return true;
		}
		return false;
	}

	public bool IsReadying(TeamV2 team, uint playerId)
	{
		if (team.prepares != null)
		{
			uint[] prepares = team.prepares;
			foreach (uint num in prepares)
			{
				if (playerId == num)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsReadying(uint playerId)
	{
		return IsReadying(m_curTeam, playerId);
	}

	public TeamV2Member GetSlotSData(int slot)
	{
		if (m_curTeam != null)
		{
			foreach (TeamV2Member memberList in m_curTeam.memberLists)
			{
				if (memberList.site - 1 == slot)
				{
					return memberList;
				}
			}
		}
		return null;
	}

	public TeamMatchDataBeh()
	{
		ReadyTimeLen = TDGameTable.GetDataByDefaultInt("MULIT_PREPARE_TIME", 10) * 1000;
		EnterTimeLen = TDGameTable.GetDataByDefaultInt("MULIT_START_TIME", 5) * 1000;
		m_fullUpdateList = new List<TeamV2UpdateReason>
		{
			TeamV2UpdateReason.T2urNone,
			TeamV2UpdateReason.T2urCreate,
			TeamV2UpdateReason.T2urLogin,
			TeamV2UpdateReason.T2urJoin
		};
		BattleData = new TeamMatchBattleData();
		BattleData.Init(this);
		CmdComp = new TeamMatchCmdComp(this);
	}

	public void CSProtoTeamV2CreateTeam()
	{
		TeamV2Limit teamV2Limit = ProtoFactory.Get<TeamV2Limit>();
		teamV2Limit.level = (uint)AzurWorld.MultiTeamMgr.GetMultipleTeamLevelLimit();
		TeamV2CreateTeamReq teamV2CreateTeamReq = new TeamV2CreateTeamReq();
		teamV2CreateTeamReq.playerId = AzurWorld.playerMgr.myPlayerId;
		teamV2CreateTeamReq.typ = CampType;
		teamV2CreateTeamReq.target = new TeamV2Target();
		teamV2CreateTeamReq.target.dungeonSystemId = (uint)SystemId;
		teamV2CreateTeamReq.limit = teamV2Limit;
		UIUtils.Print(teamV2CreateTeamReq);
		NetManager.SendMessage(CSProtoIDType.CSProtoTeamV2CreateTeam, teamV2CreateTeamReq);
	}

	public void CSProtoTeamV2DismissTeam()
	{
		TeamV2DismissTeamReq teamV2DismissTeamReq = new TeamV2DismissTeamReq();
		teamV2DismissTeamReq.teamId = CurTeam.teamId;
		UIUtils.Print(teamV2DismissTeamReq);
		NetManager.SendMessage(CSProtoIDType.CSProtoTeamV2DismissTeam, teamV2DismissTeamReq);
	}

	public bool OpenPage(bool isOpen, CampaignType campType, uint systemId)
	{
		string pName = "PageMultipleTeam";
		if (isOpen)
		{
			Azur.Gameplay.UI.Page page = UIManager.GetPage(pName);
			if (page == null || !page.isShowed)
			{
				switch (campType)
				{
				case CampaignType.CtDungeonMaterial:
				{
					PageMultipleTeamParams pageMultipleTeamParams2 = AzurWorld.MultiTeamMgr.ParseDungeonMaterialConfig((int)systemId);
					if (pageMultipleTeamParams2 == null)
					{
						return false;
					}
					if (UIManager.IsPageShowed("pageChat"))
					{
						UIManager.Close("pageChat");
					}
					AzurWorld.DungeonEntrustManager.store.SetCurChallenge(EDungeonEntrustChallengeType.MultiMaterial, (int)systemId);
					PageDungeonEntrustEntranceParam pageDungeonEntrustEntranceParam2 = ClassManager.Get<PageDungeonEntrustEntranceParam>();
					pageDungeonEntrustEntranceParam2.OnReset();
					pageDungeonEntrustEntranceParam2.EntrustType = EDungeonEntrustEntranceType.DailyEntrust;
					pageDungeonEntrustEntranceParam2.jumpOptions = pageMultipleTeamParams2;
					UIManager.Open<PageDungeonEntrustEntrance>(pageDungeonEntrustEntranceParam2);
					break;
				}
				case CampaignType.CtDungeonWeekly:
				{
					PageMultipleTeamParams pageMultipleTeamParams3 = AzurWorld.MultiTeamMgr.ParseDungeonWeeklyConfig((int)systemId);
					if (pageMultipleTeamParams3 == null)
					{
						return false;
					}
					if (UIManager.IsPageShowed("pageChat"))
					{
						UIManager.Close("pageChat");
					}
					PageDungeonEntrustEntranceParam pageDungeonEntrustEntranceParam3 = ClassManager.Get<PageDungeonEntrustEntranceParam>();
					pageDungeonEntrustEntranceParam3.OnReset();
					pageDungeonEntrustEntranceParam3.EntrustType = EDungeonEntrustEntranceType.WeeklyBoss;
					pageDungeonEntrustEntranceParam3.jumpOptions = pageMultipleTeamParams3;
					UIManager.Open<PageDungeonEntrustEntrance>(pageDungeonEntrustEntranceParam3);
					break;
				}
				case CampaignType.CtScene:
				{
					PageMultipleTeamParams pageMultipleTeamParams = AzurWorld.MultiTeamMgr.ParseDungeonCrisiscrusadeConfig((int)systemId);
					if (pageMultipleTeamParams == null)
					{
						return false;
					}
					if (UIManager.IsPageShowed("pageChat"))
					{
						UIManager.Close("pageChat");
					}
					PageDungeonEntrustEntranceParam pageDungeonEntrustEntranceParam = ClassManager.Get<PageDungeonEntrustEntranceParam>();
					pageDungeonEntrustEntranceParam.OnReset();
					pageDungeonEntrustEntranceParam.EntrustType = EDungeonEntrustEntranceType.CrisisCrusade;
					pageDungeonEntrustEntranceParam.jumpOptions = pageMultipleTeamParams;
					UIManager.Open<PageDungeonEntrustEntrance>(pageDungeonEntrustEntranceParam);
					break;
				}
				}
			}
			else
			{
				EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.ChangeDungeonLevelSucess, VarList.Get().AddInt((int)systemId));
			}
			return true;
		}
		UIManager.Close(pName);
		return false;
	}

	public void CSProtoTeamV2TeamUpdateNotify(int errorCode, TeamV2TeamUpdateNotify rsp)
	{
		if (errorCode > 0)
		{
			return;
		}
		UIUtils.Print(rsp);
		if (IsValidTeam(rsp.team.teamId, rsp.reason))
		{
			if (rsp.team.typ == CampaignType.CtKiboduelArenaPvp)
			{
				StoreManager.GetStore<KiboArenaStore>().SyncKiboArenaTeamUpdate_11823(rsp);
			}
			else
			{
				UpdateSTeam(rsp);
			}
		}
	}

	public void UpdateSTeam(TeamV2TeamUpdateNotify rsp)
	{
		Dictionary<int, SlotUpdateState> updateRoleDic = null;
		if (m_fullUpdateList.Contains(rsp.reason))
		{
			updateRoleDic = SetTeam(rsp.team, IsNewTeam(rsp.reason));
			TryClearBattleTeamDataAfterTeamLeave();
		}
		else
		{
			m_curTeam.state = rsp.team.state;
		}
		if (rsp.reason == TeamV2UpdateReason.T2urFsmPrepare)
		{
			m_curTeam.prepares = rsp.team.prepares;
			m_curTeam.preStartTime = rsp.team.preStartTime;
			ReadyTime.BeginTime = ToBeginTime(m_curTeam.preStartTime);
			ReadyTime.EndTime = ReadyTime.BeginTime + (double)ReadyTimeLen;
		}
		else if (rsp.reason == TeamV2UpdateReason.T2urCreate)
		{
			EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.PlayCreateTeam, VarList.Get().AddString("ui_notice_multiple_team_create"));
			StoreManager.GetStore<TeamMatchStore>().ClearFriendInviteQueue();
		}
		else if (rsp.reason == TeamV2UpdateReason.T2urJoin)
		{
			OpenPage(isOpen: true, rsp.team.typ, rsp.team.target.dungeonSystemId);
		}
		else if (rsp.reason == TeamV2UpdateReason.T2urLogin)
		{
			if (CurBehType != ModuleBehType.Load && CurBehType == ModuleBehType.Enter)
			{
			}
		}
		else if (rsp.reason != TeamV2UpdateReason.T2urNone)
		{
			if (rsp.reason == TeamV2UpdateReason.T2urPrepare)
			{
				SlotUpdateState slotReadyState = GetSlotReadyState(rsp.team, rsp.playerId);
				m_curTeam.prepares = rsp.team.prepares;
				if (rsp.playerId != 0)
				{
					ExecuteUpdateState(slotReadyState, GetSlotIndex(rsp.playerId) + 1);
				}
			}
			else if (rsp.reason == TeamV2UpdateReason.T2urFsmCamcelPrepare)
			{
				ReadyTime.Reset();
				m_curTeam.prepares = rsp.team.prepares;
				EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.PlayExitTeamTip);
			}
			else if (rsp.reason == TeamV2UpdateReason.T2urFsmPreStart)
			{
				m_curTeam.prepares = rsp.team.prepares;
				m_curTeam.startTime = rsp.team.startTime;
				EnterTime.BeginTime = ToBeginTime(rsp.team.startTime);
				EnterTime.EndTime = EnterTime.BeginTime + (double)EnterTimeLen;
				UIUtils.Print((TimeUtility.NowMillisecond - EnterTime.BeginTime).ToString());
			}
			else if (rsp.reason == TeamV2UpdateReason.T2urFsmChange)
			{
				long changeVoteTime = rsp.team.changeVoteTime;
				long num = TDGameTable.GetDataByDefaultInt("MULTI_CHANGE_TARGET_CD", 10) * 1000;
				long num2 = changeVoteTime + num;
				List<object> list = new List<object>
				{
					rsp.team.changeTarget.dungeonSystemId,
					m_curTeam.teamId,
					num2
				};
				CmdComp.AddCmd(TeamMatchEvents.CSProtoTeamV2StartChangeTargetNotify, list);
			}
			else if (rsp.reason == TeamV2UpdateReason.T2urVoteChange)
			{
				SetChangeDungeon(rsp.team);
				EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.CSProtoTeamV2VoteChangeTargetNotify);
			}
			else if (rsp.reason == TeamV2UpdateReason.T2urFsmChangeSucc)
			{
				SetChangeDungeon(rsp.team);
				EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.ChangeDungeonLevelResult, VarList.Get().AddInt(1).AddInt((int)rsp.team.target.dungeonSystemId));
			}
			else if (rsp.reason == TeamV2UpdateReason.T2urFsmChangeFail)
			{
				SetChangeDungeon(rsp.team);
				EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.ChangeDungeonLevelResult, VarList.Get().AddInt(3).AddUint(rsp.playerId));
			}
			else
			{
				TeamV2UpdateReason reason = rsp.reason;
				if (reason == TeamV2UpdateReason.T2urFsmChangeCheckFail || reason == TeamV2UpdateReason.T2urFsmChangeCheckEquipBagFull)
				{
					SetChangeDungeon(rsp.team);
					int value = ((rsp.reason == TeamV2UpdateReason.T2urFsmChangeCheckFail) ? 2 : 4);
					EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.ChangeDungeonLevelResult, VarList.Get().AddInt(value).AddUint(rsp.playerId)
						.AddObject(rsp.checkLists));
				}
				else if (rsp.reason == TeamV2UpdateReason.T2urUrge)
				{
					if (MyIsLeader())
					{
						EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.UrgeTeam, VarList.Get().AddUint(rsp.playerId));
					}
				}
				else if (rsp.reason == TeamV2UpdateReason.T2urFsmMatch)
				{
					TeamV2Match match = new TeamV2Match
					{
						state = TeamV2MatchState.T2msMatching,
						timestamp = rsp.team.matchTime
					};
					SetMatchInfo(new TeamV2MatchNotify
					{
						match = match
					});
				}
				else if (rsp.reason == TeamV2UpdateReason.T2urFsmMatchSucc)
				{
					TeamV2Match match2 = new TeamV2Match
					{
						state = TeamV2MatchState.T2msSuccess
					};
					SetMatchInfo(new TeamV2MatchNotify
					{
						match = match2
					});
				}
				else if (rsp.reason == TeamV2UpdateReason.T2urFsmMatchCancel)
				{
					TeamV2Match match3 = new TeamV2Match
					{
						state = TeamV2MatchState.T2msNone
					};
					SetMatchInfo(new TeamV2MatchNotify
					{
						match = match3
					});
				}
				else if (rsp.reason == TeamV2UpdateReason.T2urFsmMatchTimeout)
				{
					SetMatchInfo(new TeamV2MatchNotify(), isTimeOut: true);
				}
				else if (rsp.reason != TeamV2UpdateReason.T2urFsmPlayFinish)
				{
					if (rsp.reason == TeamV2UpdateReason.T2urWorldInvite)
					{
						if (m_hasReqRecruit)
						{
							m_hasReqRecruit = false;
							_PushRecruitToWorld(rsp.worldInvite);
						}
					}
					else if (rsp.reason == TeamV2UpdateReason.T2urLimit)
					{
						if (MyIsLeader())
						{
							AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("ui_notice_multiple_team_set_success"));
						}
						AzurWorld.MultiTeamMgr.SetLocalMultipleTeamSetting((int)rsp.team.limit.level);
						EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.TeamSetSuccess);
					}
				}
			}
		}
		if (m_curTeam.state == TeamV2State.TsNormal)
		{
			SetCurBeh(ModuleBehType.CreateTeam);
			if (m_needRecruitAfterCreate)
			{
				req_CSProtoTeamV2WorldInvite();
				m_needRecruitAfterCreate = false;
			}
		}
		else if (m_curTeam.state == TeamV2State.TsPrepare)
		{
			SetCurBeh(ModuleBehType.Ready);
		}
		else if (m_curTeam.state == TeamV2State.TsPreStart)
		{
			SetCurBeh(ModuleBehType.Enter);
		}
		else if (m_curTeam.state == TeamV2State.TsPlay)
		{
			SetCurBeh(ModuleBehType.Load);
		}
		CheckLeaderChange();
		if (rsp.reason == TeamV2UpdateReason.T2urJoin && rsp.team.matchTime > 0)
		{
			TeamV2Match match4 = new TeamV2Match
			{
				state = TeamV2MatchState.T2msMatching,
				timestamp = rsp.team.matchTime
			};
			SetMatchInfo(new TeamV2MatchNotify
			{
				match = match4
			});
		}
		UpdateTeamRoles(updateRoleDic);
	}

	private long ToBeginTime(long starTime)
	{
		if (TimeUtility.NowMillisecond - (double)starTime >= 1000.0)
		{
			return starTime;
		}
		return (long)TimeUtility.NowMillisecond;
	}

	public void SetCurBeh(ModuleBehType behType)
	{
		CurBehType = behType;
		if (!IsLocking())
		{
			SetReconnect(value: false);
		}
		EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.SwitchTeamStep);
	}

	private void SetChangeDungeon(TeamV2 team)
	{
		m_curTeam.changeVotes = team.changeVotes;
		m_curTeam.changeTarget = team.changeTarget;
	}

	public void CSProtoTeamV2MemberUpdateNotify(int errorCode, TeamV2MemberUpdateNotify rsp)
	{
		UIUtils.Print(rsp);
		if (errorCode <= 0 && IsValidTeam(rsp.teamId))
		{
			if (rsp.member.data.petDuelGroup != null)
			{
				StoreManager.GetStore<KiboArenaStore>().SyncTeamMemberInfo_11825(rsp);
				return;
			}
			_ = rsp.reason;
			_ = 3;
			UpdateRole(rsp.member, rsp.reason == TeamV2MemberUpdateReason.T2murDataChange);
			CheckLeaderChange();
		}
	}

	private void TryClearBattleTeamDataAfterTeamLeave()
	{
		if (IsCreateSTeamed())
		{
			return;
		}
		ProxyManager proxyCenter = AzurWorld.proxyCenter;
		if (proxyCenter == null || proxyCenter.curWorldType != EWorldType.MultiDungeon)
		{
			MultipleDungeonManager multipleDungeonMgr = AzurWorld.MultipleDungeonMgr;
			if (multipleDungeonMgr == null || !multipleDungeonMgr.IsBattleSceneActive)
			{
				StoreManager.GetStore<MultiTeamStore>()?.LeaveTeam((int)AzurWorld.playerMgr.myPlayerId, 0);
				BattleData?.ClearBattleData();
			}
		}
	}

	public void CSProtoTeamV2MemberLeaveNotify(int errorCode, TeamV2MemberLeaveNotify rsp)
	{
		UIUtils.Print(rsp);
		if (errorCode > 0 || !IsValidTeam(rsp.teamId) || CampType == 0)
		{
			return;
		}
		if (CampType == CampaignType.CtKiboduelArenaPvp)
		{
			StoreManager.GetStore<KiboArenaStore>().SyncLeaveTeam_11826(rsp);
			return;
		}
		if (!IsMySelf(rsp.playerId) && CurBehType == ModuleBehType.Ready)
		{
			EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.PlayExitTeamTip);
		}
		if (rsp.reason != TeamV2LeaveReason.T2lrLeave)
		{
			_ = rsp.reason;
			_ = 2;
		}
		if (IsMySelf(rsp.playerId))
		{
			ClearSTeam();
			TryClearBattleTeamDataAfterTeamLeave();
			EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.ExitTeamed);
		}
		else
		{
			DeleteRole(rsp.playerId);
		}
		CheckLeaderChange();
	}

	private bool IsFindSlotInTeam(TeamV2 team, int site, out TeamV2Member menber)
	{
		if (team != null)
		{
			foreach (TeamV2Member memberList in team.memberLists)
			{
				if (memberList.site == site)
				{
					menber = memberList;
					return true;
				}
			}
		}
		menber = null;
		return false;
	}

	private Dictionary<int, SlotUpdateState> GetUpdateSlotRoleDct(TeamV2 team)
	{
		Dictionary<int, SlotUpdateState> dictionary = new Dictionary<int, SlotUpdateState>();
		if (team != null)
		{
			if (CurTeam != null)
			{
				foreach (TeamV2Member memberList in CurTeam.memberLists)
				{
					if (!IsFindSlotInTeam(team, memberList.site, out var _))
					{
						dictionary.Add(memberList.site, SlotUpdateState.Delete);
					}
				}
			}
			foreach (TeamV2Member memberList2 in team.memberLists)
			{
				SlotUpdateState slotUpdateState = GetSlotUpdateState(memberList2);
				if (slotUpdateState != SlotUpdateState.Equal)
				{
					dictionary.Add(memberList2.site, slotUpdateState);
				}
			}
		}
		return dictionary;
	}

	private SlotUpdateState GetSlotReadyState(TeamV2 team, uint playerId)
	{
		if (playerId != 0)
		{
			bool flag = IsReadying(playerId);
			bool flag2 = IsReadying(team, playerId);
			if (flag && !flag2)
			{
				return SlotUpdateState.CancelReady;
			}
			if (!flag & flag2)
			{
				return SlotUpdateState.Ready;
			}
		}
		return SlotUpdateState.Equal;
	}

	private bool IsChangeFormation(TeamV2Member aInfo, TeamV2Member bInfo)
	{
		if (aInfo.data.group.controlHero != bInfo.data.group.controlHero)
		{
			return true;
		}
		for (int i = 0; i < 3; i++)
		{
			uint heroId = aInfo.data.group.heroLists.get_Item(i).heroId;
			uint heroId2 = bInfo.data.group.heroLists.get_Item(i).heroId;
			if (heroId != heroId2)
			{
				return true;
			}
		}
		for (int j = 0; j < 3; j++)
		{
			uint num = 0u;
			if (aInfo.data.group.heroLists.get_Item(j).pet != null)
			{
				num = aInfo.data.group.heroLists.get_Item(j).pet.petId;
			}
			uint num2 = 0u;
			if (bInfo.data.group.heroLists.get_Item(j).pet != null)
			{
				num2 = bInfo.data.group.heroLists.get_Item(j).pet.petId;
			}
			if (num != num2)
			{
				return true;
			}
		}
		return false;
	}

	private SlotUpdateState GetSlotUpdateState(TeamV2Member info)
	{
		SlotUpdateState slotUpdateState = SlotUpdateState.Empty;
		if (CurTeam != null && IsFindSlotInTeam(CurTeam, info.site, out var menber))
		{
			slotUpdateState = SlotUpdateState.Equal;
			if (menber.playerId != info.playerId)
			{
				if (info.playerId != 0 && menber.playerId != 0)
				{
					slotUpdateState = SlotUpdateState.Change;
				}
				else if (menber.playerId == 0)
				{
					slotUpdateState = SlotUpdateState.Add;
				}
				else if (info.playerId == 0)
				{
					slotUpdateState = SlotUpdateState.Delete;
				}
			}
			else if (info.playerId != 0 && IsChangeFormation(info, menber))
			{
				slotUpdateState = SlotUpdateState.Change;
			}
		}
		if (slotUpdateState == SlotUpdateState.Empty && info.playerId != 0)
		{
			slotUpdateState = SlotUpdateState.Add;
		}
		return slotUpdateState;
	}

	private void UpdateRole(TeamV2Member info, bool forceSceneRefresh = false)
	{
		if (CurTeam != null)
		{
			SlotUpdateState slotUpdateState = GetSlotUpdateState(info);
			if (forceSceneRefresh && slotUpdateState == SlotUpdateState.Equal)
			{
				slotUpdateState = SlotUpdateState.Change;
			}
			int num = CurTeam.memberLists.FindIndex((TeamV2Member a) => a.playerId == info.playerId);
			if (num >= 0)
			{
				CurTeam.memberLists.set_Item(num, info);
			}
			else
			{
				CurTeam.memberLists.Add(info);
			}
			UpdateSlotList();
			ExecuteUpdateState(slotUpdateState, info.site);
		}
	}

	private void ExecuteUpdateState(SlotUpdateState state, int site)
	{
		VarList varList = VarList.Get();
		varList.AddInt(site - 1);
		varList.AddInt((int)state);
		if (state == SlotUpdateState.Add || state == SlotUpdateState.Delete)
		{
			EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.RoleAdd, varList);
		}
		else if (state == SlotUpdateState.Delete)
		{
			EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.RoleDelete, varList);
		}
		else
		{
			EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.StateUpdate, varList);
		}
	}

	private int GetSlotIndex(uint playerId)
	{
		foreach (SlotInfo slot in SlotList)
		{
			if (slot.PlayerId == playerId)
			{
				return slot.Slot;
			}
		}
		return -1;
	}

	private void DeleteRole(uint playerId)
	{
		if (playerId == 0 || CurTeam == null)
		{
			return;
		}
		int num = CurTeam.memberLists.FindIndex((TeamV2Member a) => a.playerId == playerId);
		if (num >= 0)
		{
			CurTeam.memberLists.RemoveAt(num);
			num = GetSlotIndex(playerId);
			UpdateSlotList();
			if (num >= 0)
			{
				SlotList.get_Item(num).ToEmpty();
				ExecuteUpdateState(SlotUpdateState.Delete, SlotList.get_Item(num).Slot + 1);
			}
		}
	}

	public bool IsMySelf(uint playerId)
	{
		return playerId == MyPlayerId;
	}

	public bool CheckDungeonLevel(int dungeonLevel)
	{
		if (dungeonLevel == SystemId)
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("ui_notice_multiple_team_change_same_target"));
			return false;
		}
		VarList varList = VarList.Get();
		varList.AddInt(dungeonLevel);
		EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.RequestChangeDungeonLevel, varList);
		return false;
	}

	public int GetPlayerCount()
	{
		int num = 0;
		foreach (SlotInfo slot in SlotList)
		{
			if (slot.PlayerId != 0)
			{
				num++;
			}
		}
		return num;
	}

	public bool MyIsLeader()
	{
		if (CurTeam.captain == AzurWorld.playerMgr.myPlayerId)
		{
			return true;
		}
		return false;
	}

	public bool IsLeader(uint playerId)
	{
		if (CurTeam.captain == playerId)
		{
			return true;
		}
		return false;
	}

	public TeamV2Member GetLeaderInfo()
	{
		foreach (TeamV2Member memberList in m_curTeam.memberLists)
		{
			if (memberList.playerId == m_curTeam.captain)
			{
				return memberList;
			}
		}
		return null;
	}

	public string GetLeaderName()
	{
		return GetLeaderInfo().data.name;
	}

	public void CSProtoTeamV2StartChangeTarget(int dungeonLevel)
	{
		TeamV2StartChangeTargetReq teamV2StartChangeTargetReq = new TeamV2StartChangeTargetReq();
		teamV2StartChangeTargetReq.teamId = CurTeam.teamId;
		teamV2StartChangeTargetReq.target = new TeamV2Target();
		teamV2StartChangeTargetReq.target.dungeonSystemId = (uint)dungeonLevel;
		UIUtils.Print(teamV2StartChangeTargetReq);
		NetManager.SendMessage(CSProtoIDType.CSProtoTeamV2StartChangeTarget, teamV2StartChangeTargetReq);
	}

	public void CSProtoTeamV2VoteChangeTarget(bool accept)
	{
		TeamV2VoteChangeTargetReq teamV2VoteChangeTargetReq = new TeamV2VoteChangeTargetReq();
		teamV2VoteChangeTargetReq.teamId = CurTeam.teamId;
		teamV2VoteChangeTargetReq.accept = accept;
		UIUtils.Print(teamV2VoteChangeTargetReq);
		NetManager.SendMessage(CSProtoIDType.CSProtoTeamV2VoteChangeTarget, teamV2VoteChangeTargetReq);
	}

	public void CSProtoTeamV2Urge()
	{
	}

	public void SCProtoToastNotify(int errorCode, ToastNotify rsp)
	{
		UIUtils.Print(rsp);
		if (errorCode <= 0)
		{
			VarList varList = VarList.Get();
			varList.AddString(rsp.key);
			EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.PlayMsgTip, varList);
		}
	}

	private bool IsValidTeam(long teamId, TeamV2UpdateReason reason = TeamV2UpdateReason.T2urNone)
	{
		if (IsNewTeam(reason))
		{
			return true;
		}
		if (CurTeam != null && CurTeam.teamId != 0L)
		{
			return CurTeam.teamId == teamId;
		}
		return true;
	}

	public void TeamV2StartPrepareReq()
	{
		TeamV2StartPrepareReq teamV2StartPrepareReq = new TeamV2StartPrepareReq();
		teamV2StartPrepareReq.teamId = CurTeam.teamId;
		UIUtils.Print(teamV2StartPrepareReq);
		NetManager.SendMessage(CSProtoIDType.CSProtoTeamV2StartPrepare, teamV2StartPrepareReq);
	}

	public void Exit()
	{
		if (IsCreateSTeamed())
		{
			if (MyIsLeader())
			{
				CSProtoTeamV2DismissTeam();
			}
			else
			{
				CSProtoTeamV2LeaveTeam();
			}
		}
		else if (IsRandoming())
		{
			EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.ExitRandom);
		}
	}

	public bool IsRandoming()
	{
		return RandomTime.State == 1;
	}

	public void CSProtoTeamV2LeaveTeam()
	{
		if (IsCreateSTeamed())
		{
			TeamV2LeaveTeamReq teamV2LeaveTeamReq = new TeamV2LeaveTeamReq();
			teamV2LeaveTeamReq.teamId = CurTeam.teamId;
			UIUtils.Print(teamV2LeaveTeamReq);
			NetManager.SendMessage(CSProtoIDType.CSProtoTeamV2LeaveTeam, teamV2LeaveTeamReq);
		}
	}

	public void CSProtoTeamV2KickoutMember(uint playerId)
	{
		TeamV2KickoutMemberReq teamV2KickoutMemberReq = new TeamV2KickoutMemberReq();
		teamV2KickoutMemberReq.playerId = AzurWorld.playerMgr.myPlayerId;
		teamV2KickoutMemberReq.targetPlayer = playerId;
		teamV2KickoutMemberReq.teamId = m_curTeam.teamId;
		UIUtils.Print(teamV2KickoutMemberReq);
		NetManager.SendMessage(CSProtoIDType.CSProtoTeamV2KickoutMember, teamV2KickoutMemberReq);
	}

	public bool IsRandomState()
	{
		return RandomTime.State > 0;
	}

	public void CSProtoTeamV2StartMatch()
	{
		TeamV2StartMatchReq teamV2StartMatchReq = new TeamV2StartMatchReq();
		teamV2StartMatchReq.target = new TeamV2MatchTarget
		{
			dungeonSystemId = (uint)SystemId,
			typ = CampType
		};
		UIUtils.Print(teamV2StartMatchReq);
		NetManager.SendMessage(CSProtoIDType.CSProtoTeamV2StartMatch, teamV2StartMatchReq);
	}

	public void CSProtoTeamV2CancelMatch()
	{
		TeamV2CancelMatchReq teamV2CancelMatchReq = new TeamV2CancelMatchReq();
		teamV2CancelMatchReq.target = new TeamV2MatchTarget
		{
			dungeonSystemId = (uint)SystemId,
			typ = CampType
		};
		UIUtils.Print(teamV2CancelMatchReq);
		NetManager.SendMessage(CSProtoIDType.CSProtoTeamV2CancelMatch, teamV2CancelMatchReq);
	}

	public void CSProtoTeamV2StartTeamMatch()
	{
		TeamV2StartTeamMatchReq teamV2StartTeamMatchReq = new TeamV2StartTeamMatchReq();
		teamV2StartTeamMatchReq.teamId = m_curTeam.teamId;
		UIUtils.Print(teamV2StartTeamMatchReq);
		NetManager.SendMessage(CSProtoIDType.CSProtoTeamV2StartTeamMatch, teamV2StartTeamMatchReq);
	}

	public void CSProtoTeamV2CancelTeamMatch()
	{
		TeamV2CancelTeamMatchReq teamV2CancelTeamMatchReq = new TeamV2CancelTeamMatchReq();
		teamV2CancelTeamMatchReq.teamId = m_curTeam.teamId;
		UIUtils.Print(teamV2CancelTeamMatchReq);
		NetManager.SendMessage(CSProtoIDType.CSProtoTeamV2CancelTeamMatch, teamV2CancelTeamMatchReq);
	}

	public void CSProtoTeamV2MatchNotify(int errorCode, TeamV2MatchNotify rsp)
	{
		UIUtils.Print(rsp);
		if (errorCode <= 0)
		{
			SetMatchInfo(rsp, rsp.reason == TeamV2MatchUpdateReason.T2mrTimeout);
		}
	}

	private void SetMatchInfo(TeamV2MatchNotify rsp, bool isTimeOut = false)
	{
		if (isTimeOut)
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.Get("notice_pageMultiDungeonMatching_16"));
		}
		if (rsp.match != null && rsp.match.state == TeamV2MatchState.T2msSuccess)
		{
			RandomTime.BeginTime = ToBeginTime(rsp.match.timestamp);
			RandomTime.State = 2;
			EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.MatchStateUpdate);
		}
		else if (rsp.match != null && rsp.match.state == TeamV2MatchState.T2msMatching)
		{
			RandomTime.BeginTime = ToBeginTime(rsp.match.timestamp);
			RandomTime.State = 1;
			EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.MatchStateUpdate);
		}
		else
		{
			RandomTime.Reset();
		}
		EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.MatchTeamStateUpdate);
	}

	private void CheckLeaderChange()
	{
		TeamV2Member leaderInfo = GetLeaderInfo();
		if (leaderInfo != null)
		{
			if (m_leaderPlayrId != leaderInfo.playerId)
			{
				EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.MatchTeamStateUpdate);
			}
			m_leaderPlayrId = leaderInfo.playerId;
		}
	}

	public void CSProtoTeamV2StartPrepare()
	{
		TeamV2StartPrepareReq teamV2StartPrepareReq = new TeamV2StartPrepareReq();
		teamV2StartPrepareReq.teamId = m_curTeam.teamId;
		UIUtils.Print(teamV2StartPrepareReq);
		NetManager.SendMessage(CSProtoIDType.CSProtoTeamV2StartPrepare, teamV2StartPrepareReq);
	}

	public bool IsLocking()
	{
		if (CurBehType == ModuleBehType.Load || CurBehType == ModuleBehType.Enter)
		{
			return true;
		}
		return false;
	}

	public bool IsEnterReadying()
	{
		if (CurBehType == ModuleBehType.Ready || IsLocking())
		{
			return true;
		}
		return false;
	}

	public void CSProtoTeamV2Prepare(bool isCancel)
	{
		TeamV2PrepareReq teamV2PrepareReq = new TeamV2PrepareReq();
		teamV2PrepareReq.teamId = m_curTeam.teamId;
		teamV2PrepareReq.cancel = isCancel;
		UIUtils.Print(teamV2PrepareReq);
		NetManager.SendMessage(CSProtoIDType.CSProtoTeamV2Prepare, teamV2PrepareReq);
	}

	public int GetReadyTime()
	{
		float b = (float)(ReadyTime.EndTime - TimeUtility.NowMillisecond) * 0.001f;
		b = Mathf.Max(0f, b);
		return Mathf.CeilToInt(b);
	}

	public void Recruit()
	{
		double num = LuaShitManager.L_ChatStore.DoFunc<double>("getWorldChannelChatCD");
		if (num > 0.0)
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", StringTool.Format(TDWordsTable.GetValue("tips_chat_cd"), num));
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.table.Set("type", 1);
			luaOptions.table.Set("sub_type", 1);
			UIManager.Open("pageChat", luaOptions);
		}
		else if (!IsCreateSTeamed())
		{
			needRecruitAfterCreateTeam = true;
			CSProtoTeamV2CreateTeam();
		}
		else
		{
			req_CSProtoTeamV2WorldInvite();
		}
	}

	public void req_CSProtoTeamV2WorldInvite()
	{
		needRecruitAfterCreateTeam = false;
		if (IsCreateSTeamed())
		{
			m_hasReqRecruit = true;
			TeamV2WorldInviteReq teamV2WorldInviteReq = ProtoFactory.Get<TeamV2WorldInviteReq>();
			teamV2WorldInviteReq.SetTeamId(m_curTeam.teamId);
			NetManager.SendMessage(CSProtoIDType.CSProtoTeamV2WorldInvite, teamV2WorldInviteReq);
		}
	}

	public void req_TeamV2ApplyEnterTeam(long teamId, int campType, int systemId, long worldInvite)
	{
		if (IsCreateSTeamed())
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("notice_chat_multiple_recruitment_nowinteam"));
			return;
		}
		PageMultipleTeam page = UIManager.GetPage<PageMultipleTeam>("PageMultipleTeam");
		if (page != null && TeamMatchStore.GetCampTypeBySystemId(page.SystemType) != (CampaignType)campType)
		{
			UIManager.BackToRoot();
		}
		TeamV2ApplyEnterTeamReq teamV2ApplyEnterTeamReq = ProtoFactory.Get<TeamV2ApplyEnterTeamReq>();
		teamV2ApplyEnterTeamReq.SetTeamId(teamId);
		teamV2ApplyEnterTeamReq.SetInviteId(worldInvite);
		TeamV2Target teamV2Target = ProtoFactory.Get<TeamV2Target>();
		teamV2Target.SetDungeonSystemId((uint)systemId);
		teamV2ApplyEnterTeamReq.target = teamV2Target;
		NetManager.SendMessage(CSProtoIDType.CSProtoTeamV2ApplyEnterTeam, teamV2ApplyEnterTeamReq);
	}

	private void _PushRecruitToWorld(long worldInvite)
	{
		if (IsCreateSTeamed())
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.table.Set("type", 1);
			luaOptions.table.Set("sub_type", 1);
			UIManager.Open("pageChat", luaOptions);
			req_PushRecruitToWorld(worldInvite);
		}
	}

	public void req_PushRecruitToWorld(long worldInvite)
	{
		string value = GetRoleInfo(AzurWorld.playerMgr.myPlayerId)?.data?.name ?? string.Empty;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(m_curTeam.teamId);
		stringBuilder.Append(":");
		stringBuilder.Append(SystemId);
		stringBuilder.Append(":");
		stringBuilder.Append(value);
		stringBuilder.Append(":");
		stringBuilder.Append((int)CampType);
		stringBuilder.Append(":");
		stringBuilder.Append(m_recruitMessageIndex++);
		stringBuilder.Append(":");
		stringBuilder.Append(worldInvite);
		string t = stringBuilder.ToString();
		int t2 = LuaShitManager.L_ChatStore.DoFunc<int>("getCurrentWorldChannelId");
		CampaignType campType = CampType;
		int t3 = campType switch
		{
			CampaignType.CtDungeonMaterial => 7, 
			CampaignType.CtDungeonWeekly => 8, 
			CampaignType.CtScene => 9, 
		};
		LuaShitManager.L_ChatStore.DoAction("req_multiChatInfo", t2, 2, t3, t, TDWordsTable.GetValue("residual_code_multiteamaction_02"));
	}

	public void SetReconnect(bool value)
	{
		isReconnected = value;
	}

	public bool IsLockTeamPageing()
	{
		if (!isReconnected && IsLocking())
		{
			return true;
		}
		return false;
	}
}
