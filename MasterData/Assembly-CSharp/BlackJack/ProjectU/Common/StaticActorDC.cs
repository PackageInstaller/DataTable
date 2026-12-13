using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class StaticActorDC : IActorSkillDataContainer
{
	private CharInstanceInfo _0024fy;

	public StaticActorDC(CharInstanceInfo _1)
	{
		_0024fy = _1;
	}

	public int _0024Xcd()
	{
		throw new NotImplementedException();
	}

	public int _0024ycd()
	{
		throw new NotImplementedException();
	}

	public IEnumerable<int> _0024Ycd()
	{
		throw new NotImplementedException();
	}

	public IEnumerable<int> _0024aCd()
	{
		return _0024fy.m_selectedPassiveSkillIds;
	}

	public void _0024zcd(int _1)
	{
		_0024fy.m_selectedSkillIds.Add(_1);
	}

	public void _0024Zcd(int _1)
	{
		_0024fy.m_selectedSkillIds.Remove(_1);
	}

	public void _0024ADb(int _1)
	{
		_0024fy.m_selectedPassiveSkillIds.Add(_1);
	}

	public void _0024bDb(int _1)
	{
		_0024fy.m_selectedPassiveSkillIds.Remove(_1);
	}
}
