using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerGuildBattleBase
{
	int _0024PAe();

	bool _0024qAe(GuildBattleSetDefFormationInfo _1, out int _1);

	bool _0024QAe(GuildBattleAttackBattleInfo _1, out int _1);

	void _0024rAe(int _1, GuildBattleAttackBattleInfo _1);

	bool _0024RAe(GuildBattleAttackBattleInfo _1, out int _1);

	void _0024sAe(int _1, GuildBattleAttackBattleInfo _1);

	void _0024SAe(ulong _1, bool _1, List<int> _1, int _1);

	GuildBattleAttackBattleInfo _0024tAe();

	bool _0024TAe(GuildBattlePVEBattleInfo _1, out int _1);

	void _0024uAe(int _1, GuildBattlePVEBattleInfo _1);

	void _0024UAe(bool _1, int _1, int _1, List<int> _1);

	GuildBattlePVEBattleInfo _0024vAe();

	void _0024VAe(GuildBattleSetDefFormationInfo _1);

	GuildBattleSetDefFormationInfo _0024wAe();

	int _0024WAe();

	int _0024xAe();

	int _0024XAe(int _1);

	void _0024yAe();

	bool _0024YAe(int _1, out int _1, out int _1, out int _1);
}
