using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildCompGuildBattle : GuildCompGuildBattleBase, IGuildCompGuildBattle, IGuildGuildBattle, IGuildGuildBattleBase, IGuildCompGuildBattleBase, IGuildCompBase
{
	private IGuildGuildBattleDataContainer m_dc;

	private IGuildCompExpeditionTeam m_compExpeditionTeam;

	private IGuildCompBattlePve m_compBattlePve;

	private IGuildContextEnv m_contextEnv;

	public GuildCompGuildBattle(IGuildCompOwner p1, IGuildGuildBattleDataContainer p2, IGuildContextEnv p3)
		: base(p1, p2)
	{
		m_dc = p2;
		m_contextEnv = p3;
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compExpeditionTeam = m_owner._0024HdC() as IGuildCompExpeditionTeam;
		m_compBattlePve = m_owner._0024idC() as IGuildCompBattlePve;
		return true;
	}

	public override bool PostInit()
	{
		if (!base.PostInit())
		{
			return false;
		}
		return true;
	}

	public void OnGuildBattleApplyAck(bool p1)
	{
		if (!p1)
		{
			m_dc.SetIsAutoApply(p1: false, p2: false);
		}
		else
		{
			m_dc.SetIsApply(p1: true);
		}
	}

	public void OnGuildBattleSetAutoApplyAck(bool p1, bool p2)
	{
		m_dc.SetIsAutoApply(p1, p2);
	}

	public void OnGuildBattleSetDefFormationInfoAck(GuildBattleDefFormationSimpleInfo p1)
	{
		m_dc.SetSingleDefFormation(p1);
	}

	public void OnGuildBattleDefFormationInfoGetAck(ulong p1, GuildBattleAttackIndexInfo p2, List<GuildBattleDefFormationSimpleInfo> p3)
	{
		m_dc.SetGroupMemberDefFormation(p1, p2, p3);
	}

	public void OnGuildBattleResetDefFormationInfoAck(int p1)
	{
		m_dc.ResetDefFormation(p1);
	}

	public void OnGuildBattleSwapDefFormationIndexAck(int p1, int p2)
	{
		m_dc.SwapDefFormationIndex(p1, p2);
	}

	public void OnGuildBattleOrderDefFormationAck(List<GuildBattleDefFormationSimpleInfo> p1)
	{
		m_dc.SetDefFormation(p1);
	}

	public void OnGuildBattleAttackFormationFinishAck(string p1, int p2, List<int> p3, GuildBattleAttackFormationFinishInterfaceInfo p4)
	{
		if (p4 != null)
		{
			p4.Score = p2;
			m_dc.AddScore(p2);
			m_compExpeditionTeam.UseExpeditionTeam(p4.TeamIdx, p3, p1);
			m_compMembersBase._0024HCC(p1, p2);
		}
	}

	public void OnGuildBattlePVEFinishAck(string p1, int p2, List<int> p3, GuildBattlePVEFinishInterfaceInfo p4)
	{
		if (p4 != null)
		{
			p4.Score = p2;
			m_dc.AddScore(p2);
			m_compExpeditionTeam.UseExpeditionTeam(p4.TeamIdx, p3, p1);
			m_compBattlePve.UpdatePveLevelGroupId(p4.LibraryId, p4.NextLevelGroupId);
			m_compMembersBase._0024HCC(p1, p2);
		}
	}

	public void OnGuildBattleUrgeAttackAck(string p1)
	{
		m_compMembersBase._0024ICC(p1);
	}

	public void OnGuildBattleAutoUrgeAttackAck()
	{
		m_compMembersBase._0024jCC();
	}

	public void OnGuildBattleSetAttackInstructionAck(ulong p1, int p2)
	{
		m_dc.SetAttackInstruction(p1, p2);
	}

	public GuildBattleEntityStaticInfo GetGuildBattleEntityStaticInfo()
	{
		return m_dc.GetGuildBattleEntityStaticInfo();
	}

	public GuildBattleEntityDynamicInfo GetGuildBattleEntityDynamicInfo()
	{
		return m_dc.GetGuildBattleEntityDynamicInfo();
	}

	public ConfigDataGuildBattleInfo GetGuildBattleConfig()
	{
		return m_dc.GetGuildBattleConfig();
	}

	public GuildBattleStage GetStage()
	{
		return GetGuildBattleEntityDynamicInfo().SeasonInfo.Stage;
	}

	public bool InBattle()
	{
		return GetGuildBattleEntityDynamicInfo().GroupInfo.GroupId != -1;
	}

	public override bool CanGuildBattleApply(string p1, bool p2, out int p3)
	{
		if (!base.CanGuildBattleApply(p1, p2, out p3))
		{
			return false;
		}
		if (GetGuildBattleEntityStaticInfo().ApplyInfo.IsApply == p2)
		{
			if (p2)
			{
				p3 = 8114;
				return false;
			}
			p3 = 8113;
			return false;
		}
		return true;
	}

	public override bool CanGuildBattleSetAutoApply(string p1, bool p2, out int p3)
	{
		if (!base.CanGuildBattleSetAutoApply(p1, p2, out p3))
		{
			return false;
		}
		if (GetGuildBattleEntityStaticInfo().ApplyInfo.IsAutoApply == p2)
		{
			p3 = 8116;
			return false;
		}
		return true;
	}

	public bool CanGuildBattleSetDefFormationAtIndex(string p1, int p2, out int p3)
	{
		p3 = 0;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildBattleDefFormationCount);
		if (p2 < 0 || p2 >= configDataConfigableConstInt)
		{
			p3 = 8122;
			return false;
		}
		GuildBattleEntityDefFormationInfo formationInfo = GetGuildBattleEntityDynamicInfo().FormationInfo;
		if (p2 >= formationInfo.ClientFormationList.Count)
		{
			p3 = 8122;
			return false;
		}
		GuildBattleDefFormationSimpleInfo guildBattleDefFormationSimpleInfo = formationInfo.ClientFormationList.get_Item(p2);
		if (guildBattleDefFormationSimpleInfo != null && guildBattleDefFormationSimpleInfo.DeployerSummary.UserId != p1)
		{
			p3 = 8123;
			return false;
		}
		foreach (GuildBattleDefFormationSimpleInfo clientFormation in formationInfo.ClientFormationList)
		{
			if (clientFormation != null && clientFormation.DeployerSummary.UserId == p1 && clientFormation.Index != p2)
			{
				p3 = 8126;
				return false;
			}
		}
		return true;
	}

	public bool CanGuildBattleSimulateAttackFormationStart(int p1, out int p2)
	{
		p2 = 0;
		GuildBattleEntityDynamicInfo guildBattleEntityDynamicInfo = GetGuildBattleEntityDynamicInfo();
		if (guildBattleEntityDynamicInfo.GroupInfo.GroupId == -1)
		{
			p2 = 8113;
			return false;
		}
		List<GuildBattleDefFormationSimpleInfo> clientFormationList = guildBattleEntityDynamicInfo.FormationInfo.ClientFormationList;
		if (p1 < 0 || p1 >= clientFormationList.Count || clientFormationList.get_Item(p1) == null)
		{
			p2 = 8124;
			return false;
		}
		return true;
	}

	public List<GuildBattleReportInfo> GetAllBattleReports()
	{
		return m_dc.GetAllBattleReports();
	}

	public void OnGuildBattlePveSweepAck(string p1, int p2, int p3, int p4, int p5)
	{
		if (p5 != 0)
		{
			m_dc.AddScore(p5);
		}
		m_compExpeditionTeam.UseExpeditionTeamBySweep(p2, p1);
		m_compBattlePve.UpdatePveLevelGroupId(p3, p4);
		m_compMembersBase._0024HCC(p1, p5);
	}
}
