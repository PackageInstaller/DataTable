using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerPreviewLevel : IGamePlayerPreviewLevelBase
{
	void _0024haD(int p1, int p2);

	PreviewLevelBattleFinishInterfaceInfo _0024HaD(int p1, int p2, BattleRecord p3, bool p4, List<int> p5, List<BagItem> p6, List<BagItem> p7);
}
