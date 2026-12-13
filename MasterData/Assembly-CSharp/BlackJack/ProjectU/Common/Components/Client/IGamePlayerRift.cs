using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerRift : IGamePlayerRiftBase
{
	void _0024pZd(int _1);

	void _0024PZd(int _1, int _1, bool _1, List<int> _1, List<int> _1, BattleRecord _1, int _1, bool _1);

	void _0024qZd(int _1, int _1);

	void _0024QZd(int _1, int _1);

	IEnumerable<RiftChapterInfo> _0024rZd(int _1);

	RiftChapterBehavieInfo _0024RZd(int _1);

	bool _0024sZd();
}
