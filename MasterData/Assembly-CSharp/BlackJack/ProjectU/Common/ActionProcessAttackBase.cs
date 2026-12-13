using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActionProcessAttackBase(int _1) : ActionProcess(_1)
{
	public int m_skillId;

	public ActorSign? m_changeedSign;

	private List<int> _0024Uw;

	public Grid2D m_centerGridForSeveralAoeSkill = Grid2D.Null;

	public Grid2D m_centerEfxGridForSeveralAoeSkill = Grid2D.Null;

	public Grid2D m_lookAtTargetGrid = Grid2D.Null;

	public IEnumerable<int> _0024LZA()
	{
		if (_0024Uw == null || !_0024Uw.Any())
		{
			return EnumerableEmptyRefs.EmptyInts;
		}
		return _0024Uw;
	}

	public void _0024mZA(int _1)
	{
		if (_0024Uw == null)
		{
			_0024Uw = new List<int>();
		}
		if (!_0024Uw.Contains(_1))
		{
			_0024Uw.Add(_1);
		}
	}

	public void _0024MZA(IEnumerable<int> _1)
	{
		foreach (int item in _1)
		{
			_0024mZA(item);
		}
	}

	public override string ToString()
	{
		return $"{base.ToString()}, skillId:{m_skillId}";
	}
}
