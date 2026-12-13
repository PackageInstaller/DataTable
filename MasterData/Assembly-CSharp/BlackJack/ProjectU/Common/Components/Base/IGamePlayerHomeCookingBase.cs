using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerHomeCookingBase
{
	bool _0024dwD(int _1, int _1, IEnumerable<int> _1, out int _1);

	void _0024DwD(int _1, int _1, out List<BagItem> _1, List<HomeCookingSeasoningType> _1);

	bool _0024ewD(int _1, int _1, out int _1);

	void _0024EwD(int _1, int _1, out List<BagItem> _1);

	int _0024fwD(int _1);
}
