using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerCompRift : IGamePlayerRift, IGamePlayerRiftBase, IGamePlayerCompRiftBase, IGamePlayerComp
{
	void _0024QAD(int p1, RiftSectionGradeType p2, List<int> p3, List<int> p4);
}
