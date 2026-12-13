using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildGuildBattleDataSection : GuildGuildBattleDataSectionBase, IGuildDataSection, IGuildSelfDataSectionBase
{
	private GuildBattleEntityStaticInfo m_staticInfo = new GuildBattleEntityStaticInfo();

	private GuildBattleEntityDynamicInfo m_dynamicInfo = new GuildBattleEntityDynamicInfo();

	private ConfigDataGuildBattleInfo m_config;

	public bool IsInit => m_staticInfo.BasicInfo.GuildInfo.GuildId != 0;

	public void InitFromPB(object _1)
	{
		ClearInitedData();
		ProGuildBattleDSInfo proGuildBattleDSInfo = _1 as ProGuildBattleDSInfo;
		foreach (ProGuildBattleReportInfo battleReport in proGuildBattleDSInfo.BattleReports)
		{
			m_battleReports.Add(PBTransformer._0024wAB(battleReport));
		}
		_0024Kcb((ushort)proGuildBattleDSInfo.Version, (ushort)proGuildBattleDSInfo.Version);
	}

	public void UpdateGuildBattleInfoFromPB(ProGuildBattleEntityInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.StaticInfo != null)
		{
			if (_1.StaticInfo.BasicInfo != null)
			{
				m_staticInfo.BasicInfo = PBTransformer._0024oaB(_1.StaticInfo.BasicInfo);
			}
			if (_1.StaticInfo.ApplyInfo != null)
			{
				m_staticInfo.ApplyInfo = PBTransformer._0024paB(_1.StaticInfo.ApplyInfo);
			}
			if (_1.StaticInfo.BalanceInfo != null)
			{
				m_staticInfo.BalanceInfo = PBTransformer._0024qaB(_1.StaticInfo.BalanceInfo);
			}
		}
		if (_1.DynamicInfo != null)
		{
			if (_1.DynamicInfo.SeasonInfo != null)
			{
				m_dynamicInfo.SeasonInfo = PBTransformer._0024saB(_1.DynamicInfo.SeasonInfo);
				InitConfig(m_dynamicInfo.SeasonInfo.ConfigId);
			}
			if (_1.DynamicInfo.ScoreInfo != null)
			{
				m_dynamicInfo.ScoreInfo = PBTransformer._0024taB(_1.DynamicInfo.ScoreInfo);
			}
			if (_1.DynamicInfo.GroupInfo != null)
			{
				UpdateGroupInfoFromPB(_1.DynamicInfo.GroupInfo);
			}
			if (_1.DynamicInfo.FormationInfo != null)
			{
				UpdateDefFormationInfoFromPB(_1.DynamicInfo.FormationInfo);
			}
			if (_1.DynamicInfo.AttackInfo != null)
			{
				UpdateAttackInfoFromPB(_1.DynamicInfo.AttackInfo);
			}
			if (_1.DynamicInfo.AttackInstructionInfo != null)
			{
				m_dynamicInfo.AttackInstructionInfo = PBTransformer._0024UaB(_1.DynamicInfo.AttackInstructionInfo);
			}
		}
	}

	public void UpdateGroupInfoFromPB(ProGuildBattleEntityGroupInfo _1)
	{
		GuildBattleEntityGroupInfo groupInfo = m_dynamicInfo.GroupInfo;
		groupInfo.GroupId = _1.GroupId;
		groupInfo.ClientEntityList.Clear();
		foreach (ProGuildBattleEntitySummary entity in _1.EntityList)
		{
			if (entity != null && entity.GuildInfo != null)
			{
				GuildBattleEntityGroupInfo.EntitySummary item = PBTransformer._0024uaB(entity);
				groupInfo.ClientEntityList.Add(item);
			}
		}
	}

	public void UpdateDefFormationInfoFromPB(ProGuildBattleEntityDefFormationInfo _1)
	{
		m_dynamicInfo.FormationInfo.ClientFormationList = PBTransformer._0024WaB(_1.FormationList);
	}

	public void UpdateAttackInfoFromPB(ProGuildBattleEntityAttackInfo _1)
	{
		m_dynamicInfo.AttackInfo.AttackIndexInfo = PBTransformer._0024AAB(_1.AttackIndexInfo);
	}

	public GuildBattleEntityInfoBase GetGuildBattlePartialInfo(GuildBattleEntityInfoType _1)
	{
		return _1 switch
		{
			GuildBattleEntityInfoType.Basic => (GuildBattleEntityInfoBase)m_staticInfo.BasicInfo, 
			GuildBattleEntityInfoType.Apply => m_staticInfo.ApplyInfo, 
			GuildBattleEntityInfoType.Balance => m_staticInfo.BalanceInfo, 
			GuildBattleEntityInfoType.Season => m_dynamicInfo.SeasonInfo, 
			GuildBattleEntityInfoType.Group => m_dynamicInfo.GroupInfo, 
			GuildBattleEntityInfoType.DefFormation => m_dynamicInfo.FormationInfo, 
			GuildBattleEntityInfoType.Attack => m_dynamicInfo.AttackInfo, 
			GuildBattleEntityInfoType.AttackInstruction => m_dynamicInfo.AttackInstructionInfo, 
			_ => null, 
		};
	}

	public int GetGuildBattleInfoVersion(GuildBattleEntityInfoType _1)
	{
		return GetGuildBattlePartialInfo(_1)?.Version ?? 0;
	}

	public void SetIsApply(bool _1)
	{
		GuildBattleEntityApplyInfo applyInfo = m_staticInfo.ApplyInfo;
		applyInfo.IsApply = _1;
		applyInfo._0024oIb();
	}

	public void SetIsAutoApply(bool _1, bool _1)
	{
		GuildBattleEntityApplyInfo applyInfo = m_staticInfo.ApplyInfo;
		applyInfo.IsAutoApply = _1;
		applyInfo.IsApply = _1;
		applyInfo._0024oIb();
	}

	public void SetSingleDefFormation(GuildBattleDefFormationSimpleInfo _1)
	{
		GuildBattleEntityDefFormationInfo formationInfo = m_dynamicInfo.FormationInfo;
		if (_1.Index >= 0 && _1.Index <= formationInfo.ClientFormationList.Count)
		{
			formationInfo.ClientFormationList.set_Item(_1.Index, _1);
			formationInfo._0024oIb();
		}
	}

	public void SetDefFormation(List<GuildBattleDefFormationSimpleInfo> _1)
	{
		GuildBattleEntityDefFormationInfo formationInfo = m_dynamicInfo.FormationInfo;
		formationInfo.ClientFormationList = _1;
		formationInfo._0024oIb();
	}

	public void SetGroupMemberDefFormation(ulong _1, GuildBattleAttackIndexInfo _1, List<GuildBattleDefFormationSimpleInfo> _1)
	{
		GuildBattleEntityGroupInfo.EntitySummary groupMemberSummary = GetGroupMemberSummary(_1);
		if (groupMemberSummary != null)
		{
			groupMemberSummary.AttackIndexInfo = _1;
			groupMemberSummary.FormationList = _1;
		}
	}

	public void ResetDefFormation(int _1)
	{
		GuildBattleEntityDefFormationInfo formationInfo = m_dynamicInfo.FormationInfo;
		formationInfo.ClientFormationList.set_Item(_1, (GuildBattleDefFormationSimpleInfo)null);
		formationInfo._0024oIb();
	}

	public void SwapDefFormationIndex(int _1, int _1)
	{
		GuildBattleEntityDefFormationInfo formationInfo = m_dynamicInfo.FormationInfo;
		if (_1 >= 0 && _1 < formationInfo.ClientFormationList.Count && _1 != _1 && _1 >= 0 && _1 < formationInfo.ClientFormationList.Count)
		{
			GuildBattleDefFormationSimpleInfo guildBattleDefFormationSimpleInfo = formationInfo.ClientFormationList.get_Item(_1);
			GuildBattleDefFormationSimpleInfo guildBattleDefFormationSimpleInfo2 = formationInfo.ClientFormationList.get_Item(_1);
			if (guildBattleDefFormationSimpleInfo != null)
			{
				guildBattleDefFormationSimpleInfo.Index = _1;
			}
			if (guildBattleDefFormationSimpleInfo2 != null)
			{
				guildBattleDefFormationSimpleInfo2.Index = _1;
			}
			formationInfo.ClientFormationList.set_Item(_1, guildBattleDefFormationSimpleInfo2);
			formationInfo.ClientFormationList.set_Item(_1, guildBattleDefFormationSimpleInfo);
			formationInfo._0024oIb();
		}
	}

	public GuildBattleEntityStaticInfo GetGuildBattleEntityStaticInfo()
	{
		return m_staticInfo;
	}

	public GuildBattleEntityDynamicInfo GetGuildBattleEntityDynamicInfo()
	{
		return m_dynamicInfo;
	}

	public ConfigDataGuildBattleInfo GetGuildBattleConfig()
	{
		return m_config;
	}

	public void SetScore(int _1)
	{
		m_dynamicInfo.ScoreInfo.Score = _1;
	}

	public void AddScore(int _1)
	{
		m_dynamicInfo.ScoreInfo.Score += _1;
		m_dynamicInfo.ScoreInfo.SeasonTotalScore += _1;
	}

	private void InitConfig(int _1)
	{
		if (m_config == null || m_config.ID != _1)
		{
			m_config = ConfigDataLoader.Instance.GetConfigDataGuildBattleInfo(_1);
		}
	}

	private GuildBattleEntityGroupInfo.EntitySummary GetGroupMemberSummary(ulong _1)
	{
		foreach (GuildBattleEntityGroupInfo.EntitySummary clientEntity in m_dynamicInfo.GroupInfo.ClientEntityList)
		{
			if (clientEntity.GuildInfo.GuildId == _1)
			{
				return clientEntity;
			}
		}
		return null;
	}

	public void SetAttackInstruction(ulong _1, int _1)
	{
		if (_1 == -1)
		{
			if (m_dynamicInfo.AttackInstructionInfo.Instructions.Remove(_1))
			{
				m_dynamicInfo.AttackInstructionInfo._0024oIb();
			}
		}
		else
		{
			m_dynamicInfo.AttackInstructionInfo.Instructions.set_Item(_1, _1);
			m_dynamicInfo.AttackInstructionInfo._0024oIb();
		}
	}
}
