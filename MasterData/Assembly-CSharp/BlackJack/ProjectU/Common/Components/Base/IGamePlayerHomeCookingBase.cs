using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerHomeCookingBase
{
	bool _0024Ube(int _1, int _1, IEnumerable<int> _1, out int _1);

	void _0024vbe(int _1, int _1, out List<BagItem> _1, List<HomeCookingSeasoningType> _1);

	bool _0024Vbe(int _1, int _1, out int _1);

	void _0024wbe(int _1, int _1, out List<BagItem> _1);

	int _0024Wbe(int _1);
}
