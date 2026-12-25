using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerGuildBattleBase
{
	int _0024RBe();

	bool _0024sBe(GuildBattleSetDefFormationInfo p1, out int p2);

	bool _0024SBe(GuildBattleAttackBattleInfo p1, out int p2);

	void _0024tBe(int p1, GuildBattleAttackBattleInfo p2);

	bool _0024TBe(GuildBattleAttackBattleInfo p1, out int p2);

	void _0024uBe(int p1, GuildBattleAttackBattleInfo p2);

	void _0024UBe(ulong p1, bool p2, List<int> p3, int p4);

	GuildBattleAttackBattleInfo _0024vBe();

	bool _0024VBe(GuildBattlePVEBattleInfo p1, out int p2);

	void _0024wBe(int p1, GuildBattlePVEBattleInfo p2);

	void _0024WBe(bool p1, int p2, int p3, List<int> p4);

	GuildBattlePVEBattleInfo _0024xBe();

	void _0024XBe(GuildBattleSetDefFormationInfo p1);

	GuildBattleSetDefFormationInfo _0024yBe();

	int _0024YBe();

	int _0024zBe();

	int _0024ZBe(int p1);

	void _0024ace();

	bool _0024Ace(int p1, out int p2, out int p3, out int p4);
}
