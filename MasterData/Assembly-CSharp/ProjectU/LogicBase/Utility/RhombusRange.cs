using System.Collections.Generic;

namespace ProjectU.LogicBase.Utility;

public static class RhombusRange
{
	private class InnerRhombusRange
	{
		private readonly List<GridOffset> _0024Jf;

		public InnerRhombusRange(int _1)
		{
			_0024Jf = _0024Tf(_1);
		}

		public List<GridOffset> _0024tf()
		{
			return _0024Jf;
		}

		private static List<GridOffset> _0024Tf(int _1)
		{
			List<GridOffset> list = new List<GridOffset>();
			for (int i = -_1; i <= _1; i++)
			{
				if (i <= 0)
				{
					for (int j = -(_1 + i); j <= _1 + i; j++)
					{
						list.Add(GridOffset._0024Bf(i, j));
					}
				}
				else
				{
					for (int k = i - _1; k <= _1 - i; k++)
					{
						list.Add(GridOffset._0024Bf(i, k));
					}
				}
			}
			return list;
		}
	}

	private static int _0024if;

	private static readonly List<InnerRhombusRange> _0024If;

	private static readonly InnerRhombusRange _0024jf;

	static RhombusRange()
	{
		_0024if = GridOffset.WidthMax;
		_0024If = new List<InnerRhombusRange>(_0024if);
		_0024jf = new InnerRhombusRange(_0024if);
		for (int i = 0; i <= _0024if; i++)
		{
			_0024If.Add(new InnerRhombusRange(i));
		}
	}

	public static List<GridOffset> _0024Sf(int _1)
	{
		if (_1 < 0 || _1 > _0024if)
		{
			return _0024jf._0024tf();
		}
		return _0024If.get_Item(_1)._0024tf();
	}
}
