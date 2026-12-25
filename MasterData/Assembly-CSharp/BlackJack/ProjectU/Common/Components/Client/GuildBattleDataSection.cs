using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GuildBattleDataSection : GuildBattleDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		GuildBattleDataSectionNtf guildBattleDataSectionNtf = p1 as GuildBattleDataSectionNtf;
		_0024PCb((ushort)guildBattleDataSectionNtf.Version, (ushort)guildBattleDataSectionNtf.Version);
		if (guildBattleDataSectionNtf.LastSetDefFormation != null)
		{
			m_lastSetDefFormation = new GuildBattleSetDefFormationInfo();
			m_lastSetDefFormation.BattleAssistId = guildBattleDataSectionNtf.LastSetDefFormation.BattleAssistId;
			foreach (ProGuildBattleSetDefFormationActorInfo actor in guildBattleDataSectionNtf.LastSetDefFormation.Actors)
			{
				if (actor == null)
				{
					m_lastSetDefFormation.Actors.Clear();
					break;
				}
				m_lastSetDefFormation.Actors.Add(PBTransformer._0024GbB(actor));
			}
		}
		if (guildBattleDataSectionNtf.CurAttackBattleInfo != null)
		{
			m_curAttackBattleInfo = PBTransformer._0024kbB(guildBattleDataSectionNtf.CurAttackBattleInfo);
		}
		if (guildBattleDataSectionNtf.CurPVEBattleInfo != null)
		{
			m_curPVEBattleInfo = PBTransformer._0024mbB(guildBattleDataSectionNtf.CurPVEBattleInfo);
		}
		m_sweepStorageCount = guildBattleDataSectionNtf.SweepStorageCount;
		foreach (KeyValuePair<int, ProInt32List> finishPveLevelInfo in guildBattleDataSectionNtf.FinishPveLevelInfos)
		{
			m_finishPveLevelInfos.Add(finishPveLevelInfo.Key, new HashSet<int>(finishPveLevelInfo.Value.Values));
		}
	}
}
