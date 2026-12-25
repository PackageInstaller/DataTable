using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class Guild : GuildBase, IGuild, IGuildBase, IGuildBasicBase, IGuildMembersBase, IGuildSummaryBase, IGuildMomentBase, IGuildMissionBase, IGuildLogBase, IGuildEventPipeBase, IGuildEventDispatcherBase, IGuildActivityBase, IGuildMailBase, IGuildGMCmdBase, IGuildOperationalActivityBase, IGuildGuildBattleBase, IGuildTalentBase, IGuildExpeditionTeamBase, IGuildBasic, IGuildEventDispatcher, IGuildEventPipe, IGuildMembers, IGuildLog, IGuildMoment, IGuildActivity, IGuildMission, IGuildSummary, IGuildMail, IGuildGMCmd, IGuildOperationalActivity, IGuildGuildBattle, IGuildTalent, IGuildExpeditionTeam, IGuildBattlePve, IGuildBattlePveBase, IGuildEnv, IGuildEnvBase
{
	private IGuildCompBasic m_compBasic;

	private IGuildCompMembers m_compMembers;

	private IGuildCompLog m_compLog;

	private IGuildCompActivity m_compActivity;

	private IGuildCompGuildBattle m_compGuildBattle;

	private IGuildCompTalent m_compTalent;

	private IGuildCompExpeditionTeam m_compExpeditionTeam;

	private IGuildCompBattlePve m_compBattlePve;

	private IGuildContextEnv m_contextEnv;

	public Guild(IGuildDataContainerProvider p1, IGuildContextEnv p2)
		: base(p1)
	{
		m_contextEnv = p2;
	}

	protected override void AfterCreateComps()
	{
		m_compBasic = m_compBasicBase as IGuildCompBasic;
		m_compMembers = m_compMembersBase as IGuildCompMembers;
		m_compLog = m_compLogBase as IGuildCompLog;
		m_compActivity = m_compActivityBase as IGuildCompActivity;
		m_compGuildBattle = m_compGuildBattleBase as IGuildCompGuildBattle;
		m_compTalent = m_compTalentBase as IGuildCompTalent;
		m_compExpeditionTeam = m_compExpeditionTeamBase as IGuildCompExpeditionTeam;
		m_compBattlePve = m_compBattlePveBase as IGuildCompBattlePve;
	}

	protected override IGuildCompBasicBase CreateCompBasic()
	{
		return new GuildCompBasic(this, m_dcProvider._0024oDC() as IGuildBasicDataContainer, m_contextEnv);
	}

	protected override IGuildCompMembersBase CreateCompMembers()
	{
		return new GuildCompMembers(this, m_dcProvider._0024ODC() as IGuildMembersDataContainer);
	}

	protected override IGuildCompSummaryBase CreateCompSummary()
	{
		return new GuildCompSummary(this);
	}

	protected override IGuildCompMomentBase CreateCompMoment()
	{
		return new GuildCompMoment(this, m_dcProvider._0024pDC() as IGuildMomentDataContainer);
	}

	protected override IGuildCompMissionBase CreateCompMission()
	{
		return new GuildCompMission(this, m_dcProvider._0024PDC() as IGuildMissionDataContainer, m_contextEnv);
	}

	protected override IGuildCompLogBase CreateCompLog()
	{
		return new GuildCompLog(this, m_dcProvider._0024qDC() as IGuildLogDataContainer);
	}

	protected override IGuildCompEventPipeBase CreateCompEventPipe()
	{
		return new GuildCompEventPipe(this);
	}

	protected override IGuildCompEventDispatcherBase CreateCompEventDispatcher()
	{
		return new GuildCompEventDispatcher(this);
	}

	protected override IGuildCompActivityBase CreateCompActivity()
	{
		return new GuildCompActivity(this, m_dcProvider._0024QDC() as IGuildActivityDataContainer, this, m_contextEnv);
	}

	protected override IGuildCompMailBase CreateCompMail()
	{
		return new GuildCompMail(this);
	}

	protected override IGuildCompGMCmdBase CreateCompGMCmd()
	{
		return new GuildCompGMCmd(this);
	}

	protected override IGuildCompOperationalActivityBase CreateCompOperationalActivity()
	{
		return new GuildCompOperationalActivity(this, m_dcProvider._0024rDC() as IGuildOperationalActivityDataContainer);
	}

	protected override IGuildCompTalentBase CreateCompTalent()
	{
		return new GuildCompTalent(this, m_dcProvider._0024RDC() as IGuildTalentDataContainer);
	}

	protected override IGuildCompExpeditionTeamBase CreateCompExpeditionTeam()
	{
		return new GuildCompExpeditionTeam(this, m_dcProvider._0024sDC() as IGuildExpeditionTeamDataContainer);
	}

	protected override IGuildCompGuildBattleBase CreateCompGuildBattle()
	{
		return new GuildCompGuildBattle(this, m_dcProvider._0024SDC() as IGuildGuildBattleDataContainer, m_contextEnv);
	}

	protected override IGuildCompBattlePveBase CreateCompBattlePve()
	{
		return new GuildCompBattlePve(this, m_dcProvider._0024tDC() as IGuildBattlePveDataContainer);
	}

	public void OnGuildMemberExpeditionNtf(string p1, ulong p2, int p3, int p4, IEnumerable<int> p5)
	{
		m_compActivity.OnGuildMemberExpeditionNtf(p1, p2, p3, p4, p5);
	}

	public void OnGuildBattleApplyAck(bool p1)
	{
		m_compGuildBattle.OnGuildBattleApplyAck(p1);
	}

	public void OnGuildBattleSetAutoApplyAck(bool p1, bool p2)
	{
		m_compGuildBattle.OnGuildBattleSetAutoApplyAck(p1, p2);
	}

	public void OnGuildBattleSetDefFormationInfoAck(GuildBattleDefFormationSimpleInfo p1)
	{
		m_compGuildBattle.OnGuildBattleSetDefFormationInfoAck(p1);
	}

	public void OnGuildBattleDefFormationInfoGetAck(ulong p1, GuildBattleAttackIndexInfo p2, List<GuildBattleDefFormationSimpleInfo> p3)
	{
		m_compGuildBattle.OnGuildBattleDefFormationInfoGetAck(p1, p2, p3);
	}

	public void OnGuildBattleResetDefFormationInfoAck(int p1)
	{
		m_compGuildBattle.OnGuildBattleResetDefFormationInfoAck(p1);
	}

	public void OnGuildBattleSwapDefFormationIndexAck(int p1, int p2)
	{
		m_compGuildBattle.OnGuildBattleSwapDefFormationIndexAck(p1, p2);
	}

	public void OnGuildBattleOrderDefFormationAck(List<GuildBattleDefFormationSimpleInfo> p1)
	{
		m_compGuildBattle.OnGuildBattleOrderDefFormationAck(p1);
	}

	public void OnGuildBattleAttackFormationFinishAck(string p1, int p2, List<int> p3, GuildBattleAttackFormationFinishInterfaceInfo p4)
	{
		m_compGuildBattle.OnGuildBattleAttackFormationFinishAck(p1, p2, p3, p4);
	}

	public void OnGuildBattlePVEFinishAck(string p1, int p2, List<int> p3, GuildBattlePVEFinishInterfaceInfo p4)
	{
		m_compGuildBattle.OnGuildBattlePVEFinishAck(p1, p2, p3, p4);
	}

	public void OnGuildBattleUrgeAttackAck(string p1)
	{
		m_compGuildBattle.OnGuildBattleUrgeAttackAck(p1);
	}

	public void OnGuildBattleAutoUrgeAttackAck()
	{
		m_compGuildBattle.OnGuildBattleAutoUrgeAttackAck();
	}

	public void OnGuildBattleSetAttackInstructionAck(ulong p1, int p2)
	{
		m_compGuildBattle.OnGuildBattleSetAttackInstructionAck(p1, p2);
	}

	public GuildBattleEntityStaticInfo GetGuildBattleEntityStaticInfo()
	{
		return m_compGuildBattle.GetGuildBattleEntityStaticInfo();
	}

	public GuildBattleEntityDynamicInfo GetGuildBattleEntityDynamicInfo()
	{
		return m_compGuildBattle.GetGuildBattleEntityDynamicInfo();
	}

	public ConfigDataGuildBattleInfo GetGuildBattleConfig()
	{
		return m_compGuildBattle.GetGuildBattleConfig();
	}

	public GuildBattleStage GetStage()
	{
		return m_compGuildBattle.GetStage();
	}

	public bool InBattle()
	{
		return m_compGuildBattle.InBattle();
	}

	public bool CanGuildBattleSetDefFormationAtIndex(string p1, int p2, out int p3)
	{
		return m_compGuildBattle.CanGuildBattleSetDefFormationAtIndex(p1, p2, out p3);
	}

	public bool CanGuildBattleSimulateAttackFormationStart(int p1, out int p2)
	{
		return m_compGuildBattle.CanGuildBattleSimulateAttackFormationStart(p1, out p2);
	}

	public List<GuildBattleReportInfo> GetAllBattleReports()
	{
		return m_compGuildBattle.GetAllBattleReports();
	}

	public void OnGuildBattlePveSweepAck(string p1, int p2, int p3, int p4, int p5)
	{
		m_compGuildBattle.OnGuildBattlePveSweepAck(p1, p2, p3, p4, p5);
	}

	public bool CheckTalentLevelFull(int p1)
	{
		return m_compTalent.CheckTalentLevelFull(p1);
	}

	public bool CheckTalentPrerequestsFilled(int p1)
	{
		return m_compTalent.CheckTalentPrerequestsFilled(p1);
	}

	public void UpdateTalentLevelExp(int p1, int p2, int p3, string p4, bool p5)
	{
		m_compTalent.UpdateTalentLevelExp(p1, p2, p3, p4, p5);
	}

	public int GetTalentTodayItem()
	{
		return m_compTalent.GetTalentTodayItem();
	}

	public DateTime GetTalentTodayItemNextRefreshTime()
	{
		return m_compTalent.GetTalentTodayItemNextRefreshTime();
	}

	public void ResetTalentTodayItemNextRefreshTime()
	{
		m_compTalent.ResetTalentTodayItemNextRefreshTime();
	}

	public void SaveExpeditionTeam(int p1, List<int> p2)
	{
		m_compExpeditionTeam.SaveExpeditionTeam(p1, p2);
	}

	public GuildExpeditionTeamInfo GetExpeditionTeam(int p1)
	{
		return m_compExpeditionTeam.GetExpeditionTeam(p1);
	}

	public void UseExpeditionTeam(int p1, List<int> p2, string p3)
	{
		m_compExpeditionTeam.UseExpeditionTeam(p1, p2, p3);
	}

	public List<int> GetInCoolingCharIds()
	{
		return m_compExpeditionTeam.GetInCoolingCharIds();
	}

	public int GetCurPveLevelGroupId(int p1)
	{
		return m_compBattlePve.GetCurPveLevelGroupId(p1);
	}
}
