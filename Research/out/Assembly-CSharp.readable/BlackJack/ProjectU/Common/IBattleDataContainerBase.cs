using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleDataContainerBase
{
	BattleProcessInfo _0024ZRd();

	void _0024asd(BattleType p1, params int[] p2);

	int _0024Asd();

	void _0024bsd(int p1);

	ControllerId _0024Bsd();

	void _0024csd(ControllerId p1);

	void _0024Csd(string p1, string p2, bool p3, CharInstanceInfo p4, long p5);

	FriendAidBattleInfo _0024dsd();

	void _0024Dsd();

	void _0024esd();

	void _0024Esd(string p1, int p2, CharInstanceInfo p3);

	List<BotGameAidBattleInfo> _0024fsd();

	void _0024Fsd(string p1, int p2, bool p3);

	void _0024gsd();

	void _0024Gsd();

	List<int> _0024hsd();

	void _0024Hsd(int p1);

	bool _0024isd(int p1);

	void _0024Isd(int p1);

	List<int> _0024jsd();

	void _0024Jsd(int p1);

	bool _0024ksd(int p1);

	void _0024Ksd(int p1);

	BattleFormationArchiveInfo _0024lsd(BattleFormationArchiveType p1);

	void _0024Lsd(BattleFormationArchiveType p1, IEnumerable<int> p2, int p3, IEnumerable<int> p4, IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> p5);

	ulong _0024msd();

	void _0024Msd(ulong p1);
}
