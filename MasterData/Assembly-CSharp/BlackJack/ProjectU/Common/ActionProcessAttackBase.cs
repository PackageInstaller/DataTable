using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActionProcessAttackBase(int _1) : ActionProcess(_1)
{
	public int m_skillId;

	public ActorSign? m_changeedSign;

	private List<int> _0024Rw;

	public Grid2D m_centerGridForSeveralAoeSkill = Grid2D.Null;

	public Grid2D m_centerEfxGridForSeveralAoeSkill = Grid2D.Null;

	public Grid2D m_lookAtTargetGrid = Grid2D.Null;

	public IEnumerable<int> _0024kZA()
	{
		if (_0024Rw == null || !_0024Rw.Any())
		{
			return EnumerableEmptyRefs.EmptyInts;
		}
		return _0024Rw;
	}

	public void _0024KZA(int _1)
	{
		if (_0024Rw == null)
		{
			_0024Rw = new List<int>();
		}
		if (!_0024Rw.Contains(_1))
		{
			_0024Rw.Add(_1);
		}
	}

	public void _0024lZA(IEnumerable<int> _1)
	{
		foreach (int item in _1)
		{
			_0024KZA(item);
		}
	}

	public override string ToString()
	{
		return $"{base.ToString()}, skillId:{m_skillId}";
	}
}
