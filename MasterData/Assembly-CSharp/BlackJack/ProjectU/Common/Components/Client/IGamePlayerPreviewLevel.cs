using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerPreviewLevel : IGamePlayerPreviewLevelBase
{
	void _0024vud(int _1, int _1);

	PreviewLevelBattleFinishInterfaceInfo _0024Vud(int _1, int _1, BattleRecord _1, bool _1, List<int> _1, List<BagItem> _1, List<BagItem> _1);
}
