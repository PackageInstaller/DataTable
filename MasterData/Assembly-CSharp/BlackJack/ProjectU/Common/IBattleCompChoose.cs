using System;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompChoose : IBattleCompBase
{
	bool _0024hGd(int p1, int p2, int p3);

	void _0024HGd();

	bool _0024iGd();

	bool _0024IGd(Func<int, int, bool> p1);
}
