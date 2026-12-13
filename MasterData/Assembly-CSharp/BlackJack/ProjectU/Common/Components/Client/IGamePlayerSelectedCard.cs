using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerSelectedCard : IGamePlayerSelectCardBase
{
	void _0024Nvd(int _1, bool _1, List<int> _1, CardGuaranteeTimesInfo _1, DateTime _1, SelectCardCostTypeResult _1);

	void _0024ovd(int _1, IReadOnlyList<int> _1);

	void _0024Ovd(int _1);

	void _0024pvd(int _1, List<SelectedCardUnit> _1, Dictionary<int, SelectedPoolStatistics> _1);

	int _0024Pvd(int _1, bool _1);

	List<SelectedCardUnit> _0024qvd();

	Dictionary<int, SelectedPoolStatistics> _0024Qvd();

	CardGuaranteeTimesInfo _0024rvd(int _1);

	int _0024Rvd(int _1);

	int _0024svd(int _1);

	void _0024Svd(int _1);
}
