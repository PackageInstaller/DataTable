using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerFish : IGamePlayerFishBase
{
	void _0024xxd(int p1, int p2, List<int> p3);

	void _0024Xxd(List<FishScoreInfo> p1);

	int _0024yxd(int p1);

	bool _0024Yxd(int p1);

	bool _0024zxd();

	FishScoreInfo _0024Zxd();
}
