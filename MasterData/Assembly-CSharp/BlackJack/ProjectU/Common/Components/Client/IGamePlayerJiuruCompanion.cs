using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerJiuruCompanion : IGamePlayerJiuruCompanionBase
{
	void _0024oYd(int p1, int p2);

	void _0024OYd(int p1, bool p2, List<BagItem> p3, List<int> p4, BattleRecord p5);

	void _0024pYd(int p1, List<BagItem> p2, List<int> p3);

	void _0024PYd();

	int _0024qYd();

	HashSet<int> _0024QYd();

	Dictionary<int, JiuruCompanionEnterInfo> _0024rYd();

	HashSet<int> _0024RYd();

	JiuruCompanionEnterInfo _0024sYd(int p1);
}
