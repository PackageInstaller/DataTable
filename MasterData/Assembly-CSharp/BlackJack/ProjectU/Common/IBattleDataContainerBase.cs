using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleDataContainerBase
{
	BattleProcessInfo _0024XQd();

	void _0024yQd(BattleType _1, params int[] _1);

	int _0024YQd();

	void _0024zQd(int _1);

	ControllerId _0024ZQd();

	void _0024ard(ControllerId _1);

	void _0024Ard(string _1, string _1, bool _1, CharInstanceInfo _1, long _1);

	FriendAidBattleInfo _0024brd();

	void _0024Brd();

	void _0024crd();

	void _0024Crd(string _1, int _1, CharInstanceInfo _1);

	List<BotGameAidBattleInfo> _0024drd();

	void _0024Drd(string _1, int _1, bool _1);

	void _0024erd();

	void _0024Erd();

	List<int> _0024frd();

	void _0024Frd(int _1);

	bool _0024grd(int _1);

	void _0024Grd(int _1);

	List<int> _0024hrd();

	void _0024Hrd(int _1);

	bool _0024ird(int _1);

	void _0024Ird(int _1);

	BattleFormationArchiveInfo _0024jrd(BattleFormationArchiveType _1);

	void _0024Jrd(BattleFormationArchiveType _1, IEnumerable<int> _1, int _1, IEnumerable<int> _1, IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> _1);

	ulong _0024krd();

	void _0024Krd(ulong _1);
}
