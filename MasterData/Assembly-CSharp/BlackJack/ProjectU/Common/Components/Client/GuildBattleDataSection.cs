using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GuildBattleDataSection : GuildBattleDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		GuildBattleDataSectionNtf guildBattleDataSectionNtf = _1 as GuildBattleDataSectionNtf;
		_0024jcb((ushort)guildBattleDataSectionNtf.Version, (ushort)guildBattleDataSectionNtf.Version);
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
				m_lastSetDefFormation.Actors.Add(PBTransformer._0024TaB(actor));
			}
		}
		if (guildBattleDataSectionNtf.CurAttackBattleInfo != null)
		{
			m_curAttackBattleInfo = PBTransformer._0024xaB(guildBattleDataSectionNtf.CurAttackBattleInfo);
		}
		if (guildBattleDataSectionNtf.CurPVEBattleInfo != null)
		{
			m_curPVEBattleInfo = PBTransformer._0024zaB(guildBattleDataSectionNtf.CurPVEBattleInfo);
		}
		m_sweepStorageCount = guildBattleDataSectionNtf.SweepStorageCount;
		foreach (KeyValuePair<int, ProInt32List> finishPveLevelInfo in guildBattleDataSectionNtf.FinishPveLevelInfos)
		{
			m_finishPveLevelInfos.Add(finishPveLevelInfo.Key, new HashSet<int>(finishPveLevelInfo.Value.Values));
		}
	}
}
