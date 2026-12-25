using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public interface IGuildGuildBattleDataContainer : IGuildGuildBattleDataContainerBase
{
	void SetIsApply(bool p1);

	void SetIsAutoApply(bool p1, bool p2);

	void SetSingleDefFormation(GuildBattleDefFormationSimpleInfo p1);

	void SetDefFormation(List<GuildBattleDefFormationSimpleInfo> p1);

	void SetGroupMemberDefFormation(ulong p1, GuildBattleAttackIndexInfo p2, List<GuildBattleDefFormationSimpleInfo> p3);

	void ResetDefFormation(int p1);

	void SwapDefFormationIndex(int p1, int p2);

	GuildBattleEntityStaticInfo GetGuildBattleEntityStaticInfo();

	GuildBattleEntityDynamicInfo GetGuildBattleEntityDynamicInfo();

	ConfigDataGuildBattleInfo GetGuildBattleConfig();

	void SetScore(int p1);

	void AddScore(int p1);

	List<GuildBattleReportInfo> GetAllBattleReports();

	void SetAttackInstruction(ulong p1, int p2);
}
