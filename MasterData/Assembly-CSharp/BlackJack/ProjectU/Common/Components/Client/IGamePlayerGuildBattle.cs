using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerGuildBattle
{
	void _0024Nxd(int _1, GuildBattleAttackBattleInfo _1);

	void _0024oxd(int _1, BattleRecord _1, bool _1);

	void _0024Oxd(int _1, GuildBattleAttackBattleInfo _1);

	void _0024pxd(ulong _1, int _1, BattleRecord _1, bool _1, List<int> _1, List<BagItem> _1, int _1, out GuildBattleAttackFormationFinishInterfaceInfo _1);

	void _0024Pxd(int _1, GuildBattlePVEBattleInfo _1);

	void _0024qxd(int _1, BattleRecord _1, bool _1, List<int> _1, List<BagItem> _1, int _1, GuildBattlePVEFinishInterfaceInfo _1);

	void _0024Qxd(List<BagItem> _1);

	int _0024rxd();

	bool _0024Rxd(int _1);

	HashSet<int> _0024sxd(int _1);

	void _0024Sxd(int _1, List<BagItem> _1);
}
