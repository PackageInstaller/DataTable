using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class StaticActorDC : IActorSkillDataContainer
{
	private CharInstanceInfo _0024Yy;

	public StaticActorDC(CharInstanceInfo p1)
	{
		_0024Yy = p1;
	}

	public int _0024Bid()
	{
		throw new NotImplementedException();
	}

	public int _0024cid()
	{
		throw new NotImplementedException();
	}

	public IEnumerable<int> _0024Cid()
	{
		throw new NotImplementedException();
	}

	public IEnumerable<int> _0024eid()
	{
		return _0024Yy.m_selectedPassiveSkillIds;
	}

	public void _0024did(int p1)
	{
		_0024Yy.m_selectedSkillIds.Add(p1);
	}

	public void _0024Did(int p1)
	{
		_0024Yy.m_selectedSkillIds.Remove(p1);
	}

	public void _0024Heb(int p1)
	{
		_0024Yy.m_selectedPassiveSkillIds.Add(p1);
	}

	public void _0024ieb(int p1)
	{
		_0024Yy.m_selectedPassiveSkillIds.Remove(p1);
	}
}
