using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerRift : IGamePlayerRiftBase
{
	void _0024rAD(int p1);

	void _0024RAD(int p1, int p2, bool p3, List<int> p4, List<int> p5, BattleRecord p6, int p7, bool p8);

	void _0024sAD(int p1, int p2);

	void _0024SAD(int p1, int p2);

	IEnumerable<RiftChapterInfo> _0024tAD(int p1);

	RiftChapterBehavieInfo _0024TAD(int p1);

	bool _0024uAD();
}
