using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerGuildBattle
{
	void _0024jSd(int _1, GuildBattleAttackBattleInfo _1);

	void _0024JSd(int _1, BattleRecord _1, bool _1);

	void _0024kSd(int _1, GuildBattleAttackBattleInfo _1);

	void _0024KSd(ulong _1, int _1, BattleRecord _1, bool _1, List<int> _1, List<BagItem> _1, int _1, out GuildBattleAttackFormationFinishInterfaceInfo _1);

	void _0024lSd(int _1, GuildBattlePVEBattleInfo _1);

	void _0024LSd(int _1, BattleRecord _1, bool _1, List<int> _1, List<BagItem> _1, int _1, GuildBattlePVEFinishInterfaceInfo _1);

	void _0024mSd(List<BagItem> _1);

	int _0024MSd();

	bool _0024nSd(int _1);

	HashSet<int> _0024NSd(int _1);

	void _0024oSd(int _1, List<BagItem> _1);
}
