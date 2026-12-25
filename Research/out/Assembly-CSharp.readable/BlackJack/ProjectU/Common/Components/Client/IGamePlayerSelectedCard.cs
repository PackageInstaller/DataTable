using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerSelectedCard : IGamePlayerSelectCardBase
{
	void _0024ZAD(int p1, bool p2, List<int> p3, CardGuaranteeTimesInfo p4, DateTime p5, SelectCardCostTypeResult p6);

	void _0024abD(int p1, IReadOnlyList<int> p2);

	void _0024AbD(int p1);

	void _0024bbD(int p1, List<SelectedCardUnit> p2, Dictionary<int, SelectedPoolStatistics> p3);

	int _0024BbD(int p1, bool p2);

	List<SelectedCardUnit> _0024cbD();

	Dictionary<int, SelectedPoolStatistics> _0024CbD();

	CardGuaranteeTimesInfo _0024dbD(int p1);

	int _0024DbD(int p1);

	int _0024ebD(int p1);

	void _0024EbD(int p1);
}
