using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerWuDaoCup : IGamePlayerWuDaoCupBase
{
	void _0024VYd(int _1, int _1);

	void _0024wYd(int _1, int _1, int _1);

	void _0024WYd(int _1, int _1, bool _1, List<BagItem> _1, List<BagItem> _1, List<RewardSlotKey> _1, int _1, bool _1, List<int> _1, BattleRecord _1, List<int> _1);

	void _0024xYd(int _1, int _1, List<BagItem> _1, List<RewardSlotKey> _1, List<int> _1);

	void _0024XYd(int _1);

	void _0024yYd(int _1, int _1, int _1);

	ConfigDataWuDaoCupLevelInfo _0024YYd(int _1, int _1);

	int _0024zYd(int _1, int _1);

	HashSet<int> _0024ZYd(int _1, int _1);

	int _0024azd(int _1);

	HashSet<int> _0024Azd(int _1);

	IEnumerable<WuDaoCupEntryInfo> _0024bzd();
}
