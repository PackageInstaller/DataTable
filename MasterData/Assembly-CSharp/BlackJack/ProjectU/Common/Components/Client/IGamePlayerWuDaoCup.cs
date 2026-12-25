using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerWuDaoCup : IGamePlayerWuDaoCupBase
{
	void _0024vED(int p1, int p2);

	void _0024VED(int p1, int p2, int p3);

	void _0024wED(int p1, int p2, bool p3, List<BagItem> p4, List<BagItem> p5, List<RewardSlotKey> p6, int p7, bool p8, List<int> p9, BattleRecord p10, List<int> p11);

	void _0024WED(int p1, int p2, List<BagItem> p3, List<RewardSlotKey> p4, List<int> p5);

	void _0024xED(int p1);

	void _0024XED(int p1, int p2, int p3);

	ConfigDataWuDaoCupLevelInfo _0024yED(int p1, int p2);

	int _0024YED(int p1, int p2);

	HashSet<int> _0024zED(int p1, int p2);

	int _0024ZED(int p1);

	HashSet<int> _0024afD(int p1);

	IEnumerable<WuDaoCupEntryInfo> _0024AfD();
}
