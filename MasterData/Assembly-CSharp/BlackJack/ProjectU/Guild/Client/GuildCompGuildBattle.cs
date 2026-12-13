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

	public GuildCompGuildBattle(IGuildCompOwner _1, IGuildGuildBattleDataContainer _1, IGuildContextEnv _1)
		: base(_1, _1)
	{
		m_dc = _1;
		m_contextEnv = _1;
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compExpeditionTeam = m_owner._0024QXc() as IGuildCompExpeditionTeam;
		m_compBattlePve = m_owner._0024rXc() as IGuildCompBattlePve;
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

	public void OnGuildBattleApplyAck(bool _1)
	{
		if (!_1)
		{
			m_dc.SetIsAutoApply(false, false);
		}
		else
		{
			m_dc.SetIsApply(_1: true);
		}
	}

	public void OnGuildBattleSetAutoApplyAck(bool _1, bool _1)
	{
		m_dc.SetIsAutoApply(_1, _1);
	}

	public void OnGuildBattleSetDefFormationInfoAck(GuildBattleDefFormationSimpleInfo _1)
	{
		m_dc.SetSingleDefFormation(_1);
	}

	public void OnGuildBattleDefFormationInfoGetAck(ulong _1, GuildBattleAttackIndexInfo _1, List<GuildBattleDefFormationSimpleInfo> _1)
	{
		m_dc.SetGroupMemberDefFormation(_1, _1, _1);
	}

	public void OnGuildBattleResetDefFormationInfoAck(int _1)
	{
		m_dc.ResetDefFormation(_1);
	}

	public void OnGuildBattleSwapDefFormationIndexAck(int _1, int _1)
	{
		m_dc.SwapDefFormationIndex(_1, _1);
	}

	public void OnGuildBattleOrderDefFormationAck(List<GuildBattleDefFormationSimpleInfo> _1)
	{
		m_dc.SetDefFormation(_1);
	}

	public void OnGuildBattleAttackFormationFinishAck(string _1, int _1, List<int> _1, GuildBattleAttackFormationFinishInterfaceInfo _1)
	{
		if (_1 != null)
		{
			_1.Score = _1;
			m_dc.AddScore(_1);
			m_compExpeditionTeam.UseExpeditionTeam(_1.TeamIdx, _1, _1);
			m_compMembersBase._0024Qxc(_1, _1);
		}
	}

	public void OnGuildBattlePVEFinishAck(string _1, int _1, List<int> _1, GuildBattlePVEFinishInterfaceInfo _1)
	{
		if (_1 != null)
		{
			_1.Score = _1;
			m_dc.AddScore(_1);
			m_compExpeditionTeam.UseExpeditionTeam(_1.TeamIdx, _1, _1);
			m_compBattlePve.UpdatePveLevelGroupId(_1.LibraryId, _1.NextLevelGroupId);
			m_compMembersBase._0024Qxc(_1, _1);
		}
	}

	public void OnGuildBattleUrgeAttackAck(string _1)
	{
		m_compMembersBase._0024Rxc(_1);
	}

	public void OnGuildBattleAutoUrgeAttackAck()
	{
		m_compMembersBase._0024sxc();
	}

	public void OnGuildBattleSetAttackInstructionAck(ulong _1, int _1)
	{
		m_dc.SetAttackInstruction(_1, _1);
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

	public override bool CanGuildBattleApply(string _1, bool _1, out int _1)
	{
		if (!base.CanGuildBattleApply(_1, _1, out _1))
		{
			return false;
		}
		if (GetGuildBattleEntityStaticInfo().ApplyInfo.IsApply == _1)
		{
			if (_1)
			{
				_1 = 8114;
				return false;
			}
			_1 = 8113;
			return false;
		}
		return true;
	}

	public override bool CanGuildBattleSetAutoApply(string _1, bool _1, out int _1)
	{
		if (!base.CanGuildBattleSetAutoApply(_1, _1, out _1))
		{
			return false;
		}
		if (GetGuildBattleEntityStaticInfo().ApplyInfo.IsAutoApply == _1)
		{
			_1 = 8116;
			return false;
		}
		return true;
	}

	public bool CanGuildBattleSetDefFormationAtIndex(string _1, int _1, out int _1)
	{
		_1 = 0;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildBattleDefFormationCount);
		if (_1 < 0 || _1 >= configDataConfigableConstInt)
		{
			_1 = 8122;
			return false;
		}
		GuildBattleEntityDefFormationInfo formationInfo = GetGuildBattleEntityDynamicInfo().FormationInfo;
		if (_1 >= formationInfo.ClientFormationList.Count)
		{
			_1 = 8122;
			return false;
		}
		GuildBattleDefFormationSimpleInfo guildBattleDefFormationSimpleInfo = formationInfo.ClientFormationList.get_Item(_1);
		if (guildBattleDefFormationSimpleInfo != null && guildBattleDefFormationSimpleInfo.DeployerSummary.UserId != _1)
		{
			_1 = 8123;
			return false;
		}
		foreach (GuildBattleDefFormationSimpleInfo clientFormation in formationInfo.ClientFormationList)
		{
			if (clientFormation != null && clientFormation.DeployerSummary.UserId == _1 && clientFormation.Index != _1)
			{
				_1 = 8126;
				return false;
			}
		}
		return true;
	}

	public bool CanGuildBattleSimulateAttackFormationStart(int _1, out int _1)
	{
		_1 = 0;
		GuildBattleEntityDynamicInfo guildBattleEntityDynamicInfo = GetGuildBattleEntityDynamicInfo();
		if (guildBattleEntityDynamicInfo.GroupInfo.GroupId == -1)
		{
			_1 = 8113;
			return false;
		}
		List<GuildBattleDefFormationSimpleInfo> clientFormationList = guildBattleEntityDynamicInfo.FormationInfo.ClientFormationList;
		if (_1 < 0 || _1 >= clientFormationList.Count || clientFormationList.get_Item(_1) == null)
		{
			_1 = 8124;
			return false;
		}
		return true;
	}

	public List<GuildBattleReportInfo> GetAllBattleReports()
	{
		return m_dc.GetAllBattleReports();
	}

	public void OnGuildBattlePveSweepAck(string _1, int _1, int _1, int _1, int _1)
	{
		if (_1 != 0)
		{
			m_dc.AddScore(_1);
		}
		m_compExpeditionTeam.UseExpeditionTeamBySweep(_1, _1);
		m_compBattlePve.UpdatePveLevelGroupId(_1, _1);
		m_compMembersBase._0024Qxc(_1, _1);
	}
}
