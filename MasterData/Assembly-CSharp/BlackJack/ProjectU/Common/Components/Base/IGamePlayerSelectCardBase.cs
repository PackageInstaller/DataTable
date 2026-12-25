using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerSelectCardBase
{
	bool _0024XXD(int p1, bool p2, DateTime p3, out SelectCardCostTypeResult p4, out int p5);

	bool _0024yXD(int p1, IReadOnlyList<int> p2, out int p3);

	bool _0024YXD(int p1, out int p2);

	SelectCardCostTypeResult _0024zXD(int p1, bool p2, DateTime p3);

	bool _0024ZXD(int p1);

	void _0024ayD(int p1);

	DateTime _0024AyD(int p1);

	DateTime _0024byD(int p1);

	bool _0024ByD(int p1);

	bool _0024CyD(int p1, bool p2, int p3, int p4, out int p5);

	int _0024dyD(int p1);

	int _0024DyD(int p1, int p2, int p3);

	void _0024eyD(int p1);

	void _0024EyD(int p1, int p2, int p3);

	CardPoolInfo _0024cyD(int p1);

	bool _0024fyD(int p1, out int p2);
}
