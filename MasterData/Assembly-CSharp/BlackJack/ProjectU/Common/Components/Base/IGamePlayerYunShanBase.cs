using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerYunShanBase
{
	bool _0024RZD(int _1);

	bool _0024fAD(int _1, int _1);

	bool _0024sZD(int _1, out int _1);

	IEnumerable<IStaticActor> _0024SZD(int _1);

	bool _0024tZD(int _1, out int _1);

	bool _0024TZD(int _1, YunShanEventBattleParam _1, out int _1);

	void _0024uZD(int _1, out int _1, out int _1);

	bool _0024UZD(int _1, int _1, ushort _1, int _1, out int _1);

	bool _0024vZD(int _1, int _1, ushort _1, out int _1);

	bool _0024VZD(int _1, int _1, bool _1, int _1, out int _1);

	bool _0024wZD(int _1, int _1, bool _1, int _1, out int _1);

	bool _0024WZD(int _1, out int _1);

	bool _0024xZD(int _1, out int _1);

	bool _0024XZD(int _1, int _1);

	bool _0024yZD(int _1, RefineDemonFireLevel _1);

	List<int> _0024YZD(int _1);

	int _0024zZD(int _1);

	ConfigDataRefineDemonOrderDispatchInfo _0024ZZD(int _1);

	bool _0024aae(int _1, out int _1);
}
