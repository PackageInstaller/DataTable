using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace ProjectU.LogicBase.Utility;

public interface IGridEnv<T> where T : IGrid
{
	T _0024eaC(int p1, int p2);

	IEnumerable<T> _0024EaC();

	ListPool<T> _0024faC();
}
