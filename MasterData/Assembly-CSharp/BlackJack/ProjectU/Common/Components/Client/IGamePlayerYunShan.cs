using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerYunShan : IGamePlayerYunShanBase
{
	void _0024keD(int _1, int _1, bool _1, int _1);

	void _0024KeD(int _1, int _1, bool _1, int _1);

	void _0024leD(int _1, List<BagItem> _1);

	YunShanActorInfo _0024LeD(int _1, int _1);

	IEnumerable<YunShanActorInfo> _0024meD(int _1);

	void _0024MeD(int _1, int _1);

	void _0024neD(int _1, List<BagItem> _1, YunShanEventBattleResult _1);

	IEnumerable<YunShanGuardInfo> _0024NeD(int _1);

	YunShanGuardInfo _0024oeD(int _1, int _1);

	void _0024OeD(int _1, int _1, ushort _1, int _1);

	void _0024peD(int _1, int _1, ushort _1);

	void _0024PeD(int _1, int _1);

	void _0024qeD(int _1, bool _1, List<BagItem> _1, BattleRecord _1);

	void _0024QeD(int _1, List<BagItem> _1);

	YunShanClientData _0024reD(int _1);

	void _0024ReD(int _1, YunShanRefineDemonSingleGameStatistic _1);
}
