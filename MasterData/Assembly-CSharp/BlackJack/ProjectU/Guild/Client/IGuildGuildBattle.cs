using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public interface IGuildGuildBattle : IGuildGuildBattleBase
{
	void OnGuildBattleApplyAck(bool _1);

	void OnGuildBattleSetAutoApplyAck(bool _1, bool _1);

	void OnGuildBattleSetDefFormationInfoAck(GuildBattleDefFormationSimpleInfo _1);

	void OnGuildBattleDefFormationInfoGetAck(ulong _1, GuildBattleAttackIndexInfo _1, List<GuildBattleDefFormationSimpleInfo> _1);

	void OnGuildBattleResetDefFormationInfoAck(int _1);

	void OnGuildBattleSwapDefFormationIndexAck(int _1, int _1);

	void OnGuildBattleOrderDefFormationAck(List<GuildBattleDefFormationSimpleInfo> _1);

	void OnGuildBattleAttackFormationFinishAck(string _1, int _1, List<int> _1, GuildBattleAttackFormationFinishInterfaceInfo _1);

	void OnGuildBattlePVEFinishAck(string _1, int _1, List<int> _1, GuildBattlePVEFinishInterfaceInfo _1);

	void OnGuildBattleUrgeAttackAck(string _1);

	void OnGuildBattleAutoUrgeAttackAck();

	void OnGuildBattleSetAttackInstructionAck(ulong _1, int _1);

	GuildBattleEntityStaticInfo GetGuildBattleEntityStaticInfo();

	GuildBattleEntityDynamicInfo GetGuildBattleEntityDynamicInfo();

	ConfigDataGuildBattleInfo GetGuildBattleConfig();

	GuildBattleStage GetStage();

	bool InBattle();

	bool CanGuildBattleSetDefFormationAtIndex(string _1, int _1, out int _1);

	bool CanGuildBattleSimulateAttackFormationStart(int _1, out int _1);

	List<GuildBattleReportInfo> GetAllBattleReports();

	void OnGuildBattlePveSweepAck(string _1, int _1, int _1, int _1, int _1);
}
