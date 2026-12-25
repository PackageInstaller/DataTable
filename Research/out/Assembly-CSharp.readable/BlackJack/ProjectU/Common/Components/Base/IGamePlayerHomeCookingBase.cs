using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerHomeCookingBase
{
	bool _0024Wce(int p1, int p2, IEnumerable<int> p3, out int p4);

	void _0024xce(int p1, int p2, out List<BagItem> p3, List<HomeCookingSeasoningType> p4);

	bool _0024Xce(int p1, int p2, out int p3);

	void _0024yce(int p1, int p2, out List<BagItem> p3);

	int _0024Yce(int p1);
}
