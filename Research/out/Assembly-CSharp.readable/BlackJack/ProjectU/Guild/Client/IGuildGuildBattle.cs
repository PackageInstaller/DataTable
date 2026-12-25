using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public interface IGuildGuildBattle : IGuildGuildBattleBase
{
	void OnGuildBattleApplyAck(bool p1);

	void OnGuildBattleSetAutoApplyAck(bool p1, bool p2);

	void OnGuildBattleSetDefFormationInfoAck(GuildBattleDefFormationSimpleInfo p1);

	void OnGuildBattleDefFormationInfoGetAck(ulong p1, GuildBattleAttackIndexInfo p2, List<GuildBattleDefFormationSimpleInfo> p3);

	void OnGuildBattleResetDefFormationInfoAck(int p1);

	void OnGuildBattleSwapDefFormationIndexAck(int p1, int p2);

	void OnGuildBattleOrderDefFormationAck(List<GuildBattleDefFormationSimpleInfo> p1);

	void OnGuildBattleAttackFormationFinishAck(string p1, int p2, List<int> p3, GuildBattleAttackFormationFinishInterfaceInfo p4);

	void OnGuildBattlePVEFinishAck(string p1, int p2, List<int> p3, GuildBattlePVEFinishInterfaceInfo p4);

	void OnGuildBattleUrgeAttackAck(string p1);

	void OnGuildBattleAutoUrgeAttackAck();

	void OnGuildBattleSetAttackInstructionAck(ulong p1, int p2);

	GuildBattleEntityStaticInfo GetGuildBattleEntityStaticInfo();

	GuildBattleEntityDynamicInfo GetGuildBattleEntityDynamicInfo();

	ConfigDataGuildBattleInfo GetGuildBattleConfig();

	GuildBattleStage GetStage();

	bool InBattle();

	bool CanGuildBattleSetDefFormationAtIndex(string p1, int p2, out int p3);

	bool CanGuildBattleSimulateAttackFormationStart(int p1, out int p2);

	List<GuildBattleReportInfo> GetAllBattleReports();

	void OnGuildBattlePveSweepAck(string p1, int p2, int p3, int p4, int p5);
}
