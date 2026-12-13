using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerRift : IGamePlayerRiftBase
{
	void _0024fvd(int _1);

	void _0024Fvd(int _1, int _1, bool _1, List<int> _1, List<int> _1, BattleRecord _1, int _1, bool _1);

	void _0024gvd(int _1, int _1);

	void _0024Gvd(int _1, int _1);

	IEnumerable<RiftChapterInfo> _0024hvd(int _1);

	RiftChapterBehavieInfo _0024Hvd(int _1);

	bool _0024ivd();
}
