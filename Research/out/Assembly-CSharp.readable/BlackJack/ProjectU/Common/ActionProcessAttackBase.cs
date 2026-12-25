using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActionProcessAttackBase(int p1) : ActionProcess(p1)
{
	public int m_skillId;

	public ActorSign? m_changeedSign;

	private List<int> _0024lW;

	public Grid2D m_centerGridForSeveralAoeSkill = Grid2D.Null;

	public Grid2D m_centerEfxGridForSeveralAoeSkill = Grid2D.Null;

	public Grid2D m_lookAtTargetGrid = Grid2D.Null;

	public IEnumerable<int> _0024qab()
	{
		if (_0024lW == null || !_0024lW.Any())
		{
			return EnumerableEmptyRefs.EmptyInts;
		}
		return _0024lW;
	}

	public void _0024Qab(int p1)
	{
		if (_0024lW == null)
		{
			_0024lW = new List<int>();
		}
		if (!_0024lW.Contains(p1))
		{
			_0024lW.Add(p1);
		}
	}

	public void _0024rab(IEnumerable<int> p1)
	{
		foreach (int item in p1)
		{
			_0024Qab(item);
		}
	}

	public override string ToString()
	{
		return $"{base.ToString()}, skillId:{m_skillId}";
	}
}
