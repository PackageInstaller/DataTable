using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerSelectedCard : IGamePlayerSelectCardBase
{
	void _0024XZd(int _1, bool _1, List<int> _1, CardGuaranteeTimesInfo _1, DateTime _1, SelectCardCostTypeResult _1);

	void _0024yZd(int _1, IReadOnlyList<int> _1);

	void _0024YZd(int _1);

	void _0024zZd(int _1, List<SelectedCardUnit> _1, Dictionary<int, SelectedPoolStatistics> _1);

	int _0024ZZd(int _1, bool _1);

	List<SelectedCardUnit> _0024aaD();

	Dictionary<int, SelectedPoolStatistics> _0024AaD();

	CardGuaranteeTimesInfo _0024baD(int _1);

	int _0024BaD(int _1);

	int _0024caD(int _1);

	void _0024CaD(int _1);
}
