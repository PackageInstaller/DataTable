using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerSelectCardBase
{
	bool _0024eRD(int _1, bool _1, DateTime _1, out SelectCardCostTypeResult _1, out int _1);

	bool _0024ERD(int _1, IReadOnlyList<int> _1, out int _1);

	bool _0024fRD(int _1, out int _1);

	SelectCardCostTypeResult _0024FRD(int _1, bool _1, DateTime _1);

	bool _0024gRD(int _1);

	void _0024GRD(int _1);

	DateTime _0024hRD(int _1);

	DateTime _0024HRD(int _1);

	bool _0024iRD(int _1);

	bool _0024jRD(int _1, bool _1, int _1, int _1, out int _1);

	int _0024JRD(int _1);

	int _0024kRD(int _1, int _1, int _1);

	void _0024KRD(int _1);

	void _0024lRD(int _1, int _1, int _1);

	CardPoolInfo _0024IRD(int _1);

	bool _0024LRD(int _1, out int _1);
}
