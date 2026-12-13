using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerYunShan : IGamePlayerYunShanBase
{
	void _0024Mzd(int _1, int _1, bool _1, int _1);

	void _0024nzd(int _1, int _1, bool _1, int _1);

	void _0024Nzd(int _1, List<BagItem> _1);

	YunShanActorInfo _0024ozd(int _1, int _1);

	IEnumerable<YunShanActorInfo> _0024Ozd(int _1);

	void _0024pzd(int _1, int _1);

	void _0024Pzd(int _1, List<BagItem> _1, YunShanEventBattleResult _1);

	IEnumerable<YunShanGuardInfo> _0024qzd(int _1);

	YunShanGuardInfo _0024Qzd(int _1, int _1);

	void _0024rzd(int _1, int _1, ushort _1, int _1);

	void _0024Rzd(int _1, int _1, ushort _1);

	void _0024szd(int _1, int _1);

	void _0024Szd(int _1, bool _1, List<BagItem> _1, BattleRecord _1);

	void _0024tzd(int _1, List<BagItem> _1);

	YunShanClientData _0024Tzd(int _1);

	void _0024uzd(int _1, YunShanRefineDemonSingleGameStatistic _1);
}
