using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompRiftBase : IGamePlayerComp, IGamePlayerRiftBase
{
	bool _0024BEe(int _1, RiftSectionGradeType _1, out int _1);

	bool _0024CEe(int _1, RiftSectionGradeType _1, List<int> _1, List<int> _1, List<BagItem> _1, int _1, out int _1);

	bool _0024dEe(int _1, out int _1);

	bool _0024DEe(int _1, out int _1);

	bool _0024eEe(out int _1);

	void _0024EEe();

	int _0024fEe(int _1);

	int _0024FEe(int _1);

	int _0024gEe();
}
