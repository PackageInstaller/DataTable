using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompRiftBase : IGamePlayerComp, IGamePlayerRiftBase
{
	bool _0024NKe(int _1, RiftSectionGradeType _1, out int _1);

	bool _0024OKe(int _1, RiftSectionGradeType _1, List<int> _1, List<int> _1, List<BagItem> _1, int _1, out int _1);

	bool _0024pKe(int _1, out int _1);

	bool _0024PKe(int _1, out int _1);

	bool _0024qKe(out int _1);

	void _0024QKe();

	int _0024rKe(int _1);

	int _0024RKe(int _1);

	int _0024sKe();
}
