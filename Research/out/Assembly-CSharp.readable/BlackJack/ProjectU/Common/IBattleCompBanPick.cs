using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompBanPick : IBattleCompBase, IBattleBanPick
{
	void _0024IyC();

	bool _0024jyC();

	bool _0024JyC(ControllerId p1, int p2);

	long _0024kyC();

	void _0024KyC(string p1, List<CharInstanceInfo> p2, List<CharInstanceInfo> p3, List<CharInstanceInfo> p4);
}
