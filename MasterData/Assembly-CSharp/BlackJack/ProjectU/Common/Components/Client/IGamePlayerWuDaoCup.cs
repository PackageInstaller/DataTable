using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerWuDaoCup : IGamePlayerWuDaoCupBase
{
	void _0024tDD(int _1, int _1);

	void _0024TDD(int _1, int _1, int _1);

	void _0024uDD(int _1, int _1, bool _1, List<BagItem> _1, List<BagItem> _1, List<RewardSlotKey> _1, int _1, bool _1, List<int> _1, BattleRecord _1, List<int> _1);

	void _0024UDD(int _1, int _1, List<BagItem> _1, List<RewardSlotKey> _1, List<int> _1);

	void _0024vDD(int _1);

	void _0024VDD(int _1, int _1, int _1);

	ConfigDataWuDaoCupLevelInfo _0024wDD(int _1, int _1);

	int _0024WDD(int _1, int _1);

	HashSet<int> _0024xDD(int _1, int _1);

	int _0024XDD(int _1);

	HashSet<int> _0024yDD(int _1);

	IEnumerable<WuDaoCupEntryInfo> _0024YDD();
}
