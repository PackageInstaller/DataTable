using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerGuildBattle
{
	void _0024Pyd(int p1, GuildBattleAttackBattleInfo p2);

	void _0024qyd(int p1, BattleRecord p2, bool p3);

	void _0024Qyd(int p1, GuildBattleAttackBattleInfo p2);

	void _0024ryd(ulong p1, int p2, BattleRecord p3, bool p4, List<int> p5, List<BagItem> p6, int p7, out GuildBattleAttackFormationFinishInterfaceInfo p8);

	void _0024Ryd(int p1, GuildBattlePVEBattleInfo p2);

	void _0024syd(int p1, BattleRecord p2, bool p3, List<int> p4, List<BagItem> p5, int p6, GuildBattlePVEFinishInterfaceInfo p7);

	void _0024Syd(List<BagItem> p1);

	int _0024tyd();

	bool _0024Tyd(int p1);

	HashSet<int> _0024uyd(int p1);

	void _0024Uyd(int p1, List<BagItem> p2);
}
