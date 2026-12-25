using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompRiftBase : IGamePlayerComp, IGamePlayerRiftBase
{
	bool _0024Cme(int p1, RiftSectionGradeType p2, out int p3);

	bool _0024Dme(int p1, RiftSectionGradeType p2, List<int> p3, List<int> p4, List<BagItem> p5, int p6, out int p7);

	bool _0024eme(int p1, out int p2);

	bool _0024Eme(int p1, out int p2);

	bool _0024fme(out int p1);

	void _0024Fme();

	int _0024gme(int p1);

	int _0024Gme(int p1);

	int _0024hme();
}
