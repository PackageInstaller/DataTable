using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerSelectCardBase
{
	bool _0024VWD(int _1, bool _1, DateTime _1, out SelectCardCostTypeResult _1, out int _1);

	bool _0024wWD(int _1, IReadOnlyList<int> _1, out int _1);

	bool _0024WWD(int _1, out int _1);

	SelectCardCostTypeResult _0024xWD(int _1, bool _1, DateTime _1);

	bool _0024XWD(int _1);

	void _0024yWD(int _1);

	DateTime _0024YWD(int _1);

	DateTime _0024zWD(int _1);

	bool _0024ZWD(int _1);

	bool _0024AxD(int _1, bool _1, int _1, int _1, out int _1);

	int _0024bxD(int _1);

	int _0024BxD(int _1, int _1, int _1);

	void _0024cxD(int _1);

	void _0024CxD(int _1, int _1, int _1);

	CardPoolInfo _0024axD(int _1);

	bool _0024dxD(int _1, out int _1);
}
