using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public interface IGuildGuildBattleDataContainer : IGuildGuildBattleDataContainerBase
{
	void SetIsApply(bool _1);

	void SetIsAutoApply(bool _1, bool _1);

	void SetSingleDefFormation(GuildBattleDefFormationSimpleInfo _1);

	void SetDefFormation(List<GuildBattleDefFormationSimpleInfo> _1);

	void SetGroupMemberDefFormation(ulong _1, GuildBattleAttackIndexInfo _1, List<GuildBattleDefFormationSimpleInfo> _1);

	void ResetDefFormation(int _1);

	void SwapDefFormationIndex(int _1, int _1);

	GuildBattleEntityStaticInfo GetGuildBattleEntityStaticInfo();

	GuildBattleEntityDynamicInfo GetGuildBattleEntityDynamicInfo();

	ConfigDataGuildBattleInfo GetGuildBattleConfig();

	void SetScore(int _1);

	void AddScore(int _1);

	List<GuildBattleReportInfo> GetAllBattleReports();

	void SetAttackInstruction(ulong _1, int _1);
}
