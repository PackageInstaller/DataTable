using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerSixXuanXuBase
{
	bool _0024mee(int _1, out int _1);

	bool _0024Mee(int _1, IEnumerable<int> _1, out int _1);

	bool _0024nee(int _1, int _1, out int _1);

	bool _0024Nee(int _1, int _1, out int _1);

	bool _0024oee(int _1, int _1, out int _1);

	ConfigDataSixXuanXuEntryInfo _0024Oee(int _1);

	bool _0024pee(int _1, SixXuanXuCondition _1);

	bool _0024Pee(int _1, IEnumerable<SixXuanXuCondition> _1);

	SixXuanXuEntryInfo _0024qee(int _1);

	void _0024Qee(int _1);

	void _0024ree(int _1, int _1);
}
