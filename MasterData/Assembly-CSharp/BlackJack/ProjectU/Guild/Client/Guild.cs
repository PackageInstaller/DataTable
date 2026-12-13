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

	public Guild(IGuildDataContainerProvider _1, IGuildContextEnv _1)
		: base(_1)
	{
		m_contextEnv = _1;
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
		return new GuildCompBasic(this, m_dcProvider._0024xyc() as IGuildBasicDataContainer, m_contextEnv);
	}

	protected override IGuildCompMembersBase CreateCompMembers()
	{
		return new GuildCompMembers(this, m_dcProvider._0024Xyc() as IGuildMembersDataContainer);
	}

	protected override IGuildCompSummaryBase CreateCompSummary()
	{
		return new GuildCompSummary(this);
	}

	protected override IGuildCompMomentBase CreateCompMoment()
	{
		return new GuildCompMoment(this, m_dcProvider._0024yyc() as IGuildMomentDataContainer);
	}

	protected override IGuildCompMissionBase CreateCompMission()
	{
		return new GuildCompMission(this, m_dcProvider._0024Yyc() as IGuildMissionDataContainer, m_contextEnv);
	}

	protected override IGuildCompLogBase CreateCompLog()
	{
		return new GuildCompLog(this, m_dcProvider._0024zyc() as IGuildLogDataContainer);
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
		return new GuildCompActivity(this, m_dcProvider._0024Zyc() as IGuildActivityDataContainer, this, m_contextEnv);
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
		return new GuildCompOperationalActivity(this, m_dcProvider._0024aYc() as IGuildOperationalActivityDataContainer);
	}

	protected override IGuildCompTalentBase CreateCompTalent()
	{
		return new GuildCompTalent(this, m_dcProvider._0024AYc() as IGuildTalentDataContainer);
	}

	protected override IGuildCompExpeditionTeamBase CreateCompExpeditionTeam()
	{
		return new GuildCompExpeditionTeam(this, m_dcProvider._0024bYc() as IGuildExpeditionTeamDataContainer);
	}

	protected override IGuildCompGuildBattleBase CreateCompGuildBattle()
	{
		return new GuildCompGuildBattle(this, m_dcProvider._0024BYc() as IGuildGuildBattleDataContainer, m_contextEnv);
	}

	protected override IGuildCompBattlePveBase CreateCompBattlePve()
	{
		return new GuildCompBattlePve(this, m_dcProvider._0024cYc() as IGuildBattlePveDataContainer);
	}

	public void OnGuildMemberExpeditionNtf(string _1, ulong _1, int _1, int _1, IEnumerable<int> _1)
	{
		m_compActivity.OnGuildMemberExpeditionNtf(_1, _1, _1, _1, _1);
	}

	public void OnGuildBattleApplyAck(bool _1)
	{
		m_compGuildBattle.OnGuildBattleApplyAck(_1);
	}

	public void OnGuildBattleSetAutoApplyAck(bool _1, bool _1)
	{
		m_compGuildBattle.OnGuildBattleSetAutoApplyAck(_1, _1);
	}

	public void OnGuildBattleSetDefFormationInfoAck(GuildBattleDefFormationSimpleInfo _1)
	{
		m_compGuildBattle.OnGuildBattleSetDefFormationInfoAck(_1);
	}

	public void OnGuildBattleDefFormationInfoGetAck(ulong _1, GuildBattleAttackIndexInfo _1, List<GuildBattleDefFormationSimpleInfo> _1)
	{
		m_compGuildBattle.OnGuildBattleDefFormationInfoGetAck(_1, _1, _1);
	}

	public void OnGuildBattleResetDefFormationInfoAck(int _1)
	{
		m_compGuildBattle.OnGuildBattleResetDefFormationInfoAck(_1);
	}

	public void OnGuildBattleSwapDefFormationIndexAck(int _1, int _1)
	{
		m_compGuildBattle.OnGuildBattleSwapDefFormationIndexAck(_1, _1);
	}

	public void OnGuildBattleOrderDefFormationAck(List<GuildBattleDefFormationSimpleInfo> _1)
	{
		m_compGuildBattle.OnGuildBattleOrderDefFormationAck(_1);
	}

	public void OnGuildBattleAttackFormationFinishAck(string _1, int _1, List<int> _1, GuildBattleAttackFormationFinishInterfaceInfo _1)
	{
		m_compGuildBattle.OnGuildBattleAttackFormationFinishAck(_1, _1, _1, _1);
	}

	public void OnGuildBattlePVEFinishAck(string _1, int _1, List<int> _1, GuildBattlePVEFinishInterfaceInfo _1)
	{
		m_compGuildBattle.OnGuildBattlePVEFinishAck(_1, _1, _1, _1);
	}

	public void OnGuildBattleUrgeAttackAck(string _1)
	{
		m_compGuildBattle.OnGuildBattleUrgeAttackAck(_1);
	}

	public void OnGuildBattleAutoUrgeAttackAck()
	{
		m_compGuildBattle.OnGuildBattleAutoUrgeAttackAck();
	}

	public void OnGuildBattleSetAttackInstructionAck(ulong _1, int _1)
	{
		m_compGuildBattle.OnGuildBattleSetAttackInstructionAck(_1, _1);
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

	public bool CanGuildBattleSetDefFormationAtIndex(string _1, int _1, out int _1)
	{
		return m_compGuildBattle.CanGuildBattleSetDefFormationAtIndex(_1, _1, out _1);
	}

	public bool CanGuildBattleSimulateAttackFormationStart(int _1, out int _1)
	{
		return m_compGuildBattle.CanGuildBattleSimulateAttackFormationStart(_1, out _1);
	}

	public List<GuildBattleReportInfo> GetAllBattleReports()
	{
		return m_compGuildBattle.GetAllBattleReports();
	}

	public void OnGuildBattlePveSweepAck(string _1, int _1, int _1, int _1, int _1)
	{
		m_compGuildBattle.OnGuildBattlePveSweepAck(_1, _1, _1, _1, _1);
	}

	public bool CheckTalentLevelFull(int _1)
	{
		return m_compTalent.CheckTalentLevelFull(_1);
	}

	public bool CheckTalentPrerequestsFilled(int _1)
	{
		return m_compTalent.CheckTalentPrerequestsFilled(_1);
	}

	public void UpdateTalentLevelExp(int _1, int _1, int _1, string _1, bool _1)
	{
		m_compTalent.UpdateTalentLevelExp(_1, _1, _1, _1, _1);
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

	public void SaveExpeditionTeam(int _1, List<int> _1)
	{
		m_compExpeditionTeam.SaveExpeditionTeam(_1, _1);
	}

	public GuildExpeditionTeamInfo GetExpeditionTeam(int _1)
	{
		return m_compExpeditionTeam.GetExpeditionTeam(_1);
	}

	public void UseExpeditionTeam(int _1, List<int> _1, string _1)
	{
		m_compExpeditionTeam.UseExpeditionTeam(_1, _1, _1);
	}

	public List<int> GetInCoolingCharIds()
	{
		return m_compExpeditionTeam.GetInCoolingCharIds();
	}

	public int GetCurPveLevelGroupId(int _1)
	{
		return m_compBattlePve.GetCurPveLevelGroupId(_1);
	}
}
