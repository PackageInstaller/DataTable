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

	public void InitFromPB(object p1)
	{
		ClearInitedData();
		ProGuildBattleDSInfo proGuildBattleDSInfo = p1 as ProGuildBattleDSInfo;
		foreach (ProGuildBattleReportInfo battleReport in proGuildBattleDSInfo.BattleReports)
		{
			m_battleReports.Add(PBTransformer._0024DBB(battleReport));
		}
		_0024PCb((ushort)proGuildBattleDSInfo.Version, (ushort)proGuildBattleDSInfo.Version);
	}

	public void UpdateGuildBattleInfoFromPB(ProGuildBattleEntityInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.StaticInfo != null)
		{
			if (p1.StaticInfo.BasicInfo != null)
			{
				m_staticInfo.BasicInfo = PBTransformer._0024VAB(p1.StaticInfo.BasicInfo);
			}
			if (p1.StaticInfo.ApplyInfo != null)
			{
				m_staticInfo.ApplyInfo = PBTransformer._0024WAB(p1.StaticInfo.ApplyInfo);
			}
			if (p1.StaticInfo.BalanceInfo != null)
			{
				m_staticInfo.BalanceInfo = PBTransformer._0024XAB(p1.StaticInfo.BalanceInfo);
			}
		}
		if (p1.DynamicInfo != null)
		{
			if (p1.DynamicInfo.SeasonInfo != null)
			{
				m_dynamicInfo.SeasonInfo = PBTransformer._0024ZAB(p1.DynamicInfo.SeasonInfo);
				InitConfig(m_dynamicInfo.SeasonInfo.ConfigId);
			}
			if (p1.DynamicInfo.ScoreInfo != null)
			{
				m_dynamicInfo.ScoreInfo = PBTransformer._0024AbB(p1.DynamicInfo.ScoreInfo);
			}
			if (p1.DynamicInfo.GroupInfo != null)
			{
				UpdateGroupInfoFromPB(p1.DynamicInfo.GroupInfo);
			}
			if (p1.DynamicInfo.FormationInfo != null)
			{
				UpdateDefFormationInfoFromPB(p1.DynamicInfo.FormationInfo);
			}
			if (p1.DynamicInfo.AttackInfo != null)
			{
				UpdateAttackInfoFromPB(p1.DynamicInfo.AttackInfo);
			}
			if (p1.DynamicInfo.AttackInstructionInfo != null)
			{
				m_dynamicInfo.AttackInstructionInfo = PBTransformer._0024cbB(p1.DynamicInfo.AttackInstructionInfo);
			}
		}
	}

	public void UpdateGroupInfoFromPB(ProGuildBattleEntityGroupInfo p1)
	{
		GuildBattleEntityGroupInfo groupInfo = m_dynamicInfo.GroupInfo;
		groupInfo.GroupId = p1.GroupId;
		groupInfo.ClientEntityList.Clear();
		foreach (ProGuildBattleEntitySummary entity in p1.EntityList)
		{
			if (entity != null && entity.GuildInfo != null)
			{
				GuildBattleEntityGroupInfo.EntitySummary item = PBTransformer._0024BbB(entity);
				groupInfo.ClientEntityList.Add(item);
			}
		}
	}

	public void UpdateDefFormationInfoFromPB(ProGuildBattleEntityDefFormationInfo p1)
	{
		m_dynamicInfo.FormationInfo.ClientFormationList = PBTransformer._0024ebB(p1.FormationList);
	}

	public void UpdateAttackInfoFromPB(ProGuildBattleEntityAttackInfo p1)
	{
		m_dynamicInfo.AttackInfo.AttackIndexInfo = PBTransformer._0024ibB(p1.AttackIndexInfo);
	}

	public GuildBattleEntityInfoBase GetGuildBattlePartialInfo(GuildBattleEntityInfoType p1)
	{
		return p1 switch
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

	public int GetGuildBattleInfoVersion(GuildBattleEntityInfoType p1)
	{
		return GetGuildBattlePartialInfo(p1)?.Version ?? 0;
	}

	public void SetIsApply(bool p1)
	{
		GuildBattleEntityApplyInfo applyInfo = m_staticInfo.ApplyInfo;
		applyInfo.IsApply = p1;
		applyInfo._0024ujb();
	}

	public void SetIsAutoApply(bool p1, bool p2)
	{
		GuildBattleEntityApplyInfo applyInfo = m_staticInfo.ApplyInfo;
		applyInfo.IsAutoApply = p1;
		applyInfo.IsApply = p2;
		applyInfo._0024ujb();
	}

	public void SetSingleDefFormation(GuildBattleDefFormationSimpleInfo p1)
	{
		GuildBattleEntityDefFormationInfo formationInfo = m_dynamicInfo.FormationInfo;
		if (p1.Index >= 0 && p1.Index <= formationInfo.ClientFormationList.Count)
		{
			formationInfo.ClientFormationList.set_Item(p1.Index, p1);
			formationInfo._0024ujb();
		}
	}

	public void SetDefFormation(List<GuildBattleDefFormationSimpleInfo> p1)
	{
		GuildBattleEntityDefFormationInfo formationInfo = m_dynamicInfo.FormationInfo;
		formationInfo.ClientFormationList = p1;
		formationInfo._0024ujb();
	}

	public void SetGroupMemberDefFormation(ulong p1, GuildBattleAttackIndexInfo p2, List<GuildBattleDefFormationSimpleInfo> p3)
	{
		GuildBattleEntityGroupInfo.EntitySummary groupMemberSummary = GetGroupMemberSummary(p1);
		if (groupMemberSummary != null)
		{
			groupMemberSummary.AttackIndexInfo = p2;
			groupMemberSummary.FormationList = p3;
		}
	}

	public void ResetDefFormation(int p1)
	{
		GuildBattleEntityDefFormationInfo formationInfo = m_dynamicInfo.FormationInfo;
		formationInfo.ClientFormationList.set_Item(p1, (GuildBattleDefFormationSimpleInfo)null);
		formationInfo._0024ujb();
	}

	public void SwapDefFormationIndex(int p1, int p2)
	{
		GuildBattleEntityDefFormationInfo formationInfo = m_dynamicInfo.FormationInfo;
		if (p1 >= 0 && p1 < formationInfo.ClientFormationList.Count && p1 != p2 && p2 >= 0 && p2 < formationInfo.ClientFormationList.Count)
		{
			GuildBattleDefFormationSimpleInfo guildBattleDefFormationSimpleInfo = formationInfo.ClientFormationList.get_Item(p1);
			GuildBattleDefFormationSimpleInfo guildBattleDefFormationSimpleInfo2 = formationInfo.ClientFormationList.get_Item(p2);
			if (guildBattleDefFormationSimpleInfo != null)
			{
				guildBattleDefFormationSimpleInfo.Index = p2;
			}
			if (guildBattleDefFormationSimpleInfo2 != null)
			{
				guildBattleDefFormationSimpleInfo2.Index = p1;
			}
			formationInfo.ClientFormationList.set_Item(p1, guildBattleDefFormationSimpleInfo2);
			formationInfo.ClientFormationList.set_Item(p2, guildBattleDefFormationSimpleInfo);
			formationInfo._0024ujb();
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

	public void SetScore(int p1)
	{
		m_dynamicInfo.ScoreInfo.Score = p1;
	}

	public void AddScore(int p1)
	{
		m_dynamicInfo.ScoreInfo.Score += p1;
		m_dynamicInfo.ScoreInfo.SeasonTotalScore += p1;
	}

	private void InitConfig(int p1)
	{
		if (m_config == null || m_config.ID != p1)
		{
			m_config = ConfigDataLoader.Instance.GetConfigDataGuildBattleInfo(p1);
		}
	}

	private GuildBattleEntityGroupInfo.EntitySummary GetGroupMemberSummary(ulong p1)
	{
		foreach (GuildBattleEntityGroupInfo.EntitySummary clientEntity in m_dynamicInfo.GroupInfo.ClientEntityList)
		{
			if (clientEntity.GuildInfo.GuildId == p1)
			{
				return clientEntity;
			}
		}
		return null;
	}

	public void SetAttackInstruction(ulong p1, int p2)
	{
		if (p2 == -1)
		{
			if (m_dynamicInfo.AttackInstructionInfo.Instructions.Remove(p1))
			{
				m_dynamicInfo.AttackInstructionInfo._0024ujb();
			}
		}
		else
		{
			m_dynamicInfo.AttackInstructionInfo.Instructions.set_Item(p1, p2);
			m_dynamicInfo.AttackInstructionInfo._0024ujb();
		}
	}
}
