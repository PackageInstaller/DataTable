using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class StaticActorDC : IActorSkillDataContainer
{
	private CharInstanceInfo _0024iy;

	public StaticActorDC(CharInstanceInfo _1)
	{
		_0024iy = _1;
	}

	public int _0024ZGd()
	{
		throw new NotImplementedException();
	}

	public int _0024ahd()
	{
		throw new NotImplementedException();
	}

	public IEnumerable<int> _0024Ahd()
	{
		throw new NotImplementedException();
	}

	public IEnumerable<int> _0024chd()
	{
		return _0024iy.m_selectedPassiveSkillIds;
	}

	public void _0024bhd(int _1)
	{
		_0024iy.m_selectedSkillIds.Add(_1);
	}

	public void _0024Bhd(int _1)
	{
		_0024iy.m_selectedSkillIds.Remove(_1);
	}

	public void _0024cDb(int _1)
	{
		_0024iy.m_selectedPassiveSkillIds.Add(_1);
	}

	public void _0024CDb(int _1)
	{
		_0024iy.m_selectedPassiveSkillIds.Remove(_1);
	}
}
