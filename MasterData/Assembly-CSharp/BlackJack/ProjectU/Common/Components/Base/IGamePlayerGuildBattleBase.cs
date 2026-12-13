using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerGuildBattleBase
{
	int _0024yvD();

	bool _0024YvD(GuildBattleSetDefFormationInfo _1, out int _1);

	bool _0024zvD(GuildBattleAttackBattleInfo _1, out int _1);

	void _0024ZvD(int _1, GuildBattleAttackBattleInfo _1);

	bool _0024aVD(GuildBattleAttackBattleInfo _1, out int _1);

	void _0024AVD(int _1, GuildBattleAttackBattleInfo _1);

	void _0024bVD(ulong _1, bool _1, List<int> _1, int _1);

	GuildBattleAttackBattleInfo _0024BVD();

	bool _0024cVD(GuildBattlePVEBattleInfo _1, out int _1);

	void _0024CVD(int _1, GuildBattlePVEBattleInfo _1);

	void _0024dVD(bool _1, int _1, int _1, List<int> _1);

	GuildBattlePVEBattleInfo _0024DVD();

	void _0024eVD(GuildBattleSetDefFormationInfo _1);

	GuildBattleSetDefFormationInfo _0024EVD();

	int _0024fVD();

	int _0024FVD();

	int _0024gVD(int _1);

	void _0024GVD();

	bool _0024hVD(int _1, out int _1, out int _1, out int _1);
}
