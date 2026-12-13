using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace ProjectU.LogicBase.Utility;

public interface IGridEnv<T> where T : IGrid
{
	T _0024jzc(int _1, int _1);

	IEnumerable<T> _0024Jzc();

	ListPool<T> _0024kzc();
}
