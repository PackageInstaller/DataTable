using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompEventPipe(IBattleCompOwner p1) : BattleCompBase(p1), IBattleCompEventPipe, IBattleCompBase
{
	private readonly Queue<BattleEvent> _0024At = new Queue<BattleEvent>();

	protected readonly List<IBattleEventProcessor> m_processorList = new List<IBattleEventProcessor>();

	private bool _0024bt;

	private Action _0024Bt;

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		m_processorList.Add(m_owner._0024wDd());
		m_processorList.Add(m_owner._0024Bed());
		m_processorList.Add(m_owner._0024UDd());
		m_processorList.Add(m_owner._0024WDd());
		m_processorList.Add(m_owner._0024Aed());
		m_processorList.Add(m_owner._0024bed());
		m_processorList.Add(m_owner._0024tDd());
		m_processorList.Add(m_owner._0024VDd());
		m_processorList.Add(m_owner._0024fed());
		_0024IoA();
		IBattleCompExploreLevel battleCompExploreLevel = m_owner._0024hed();
		if (battleCompExploreLevel != null)
		{
			m_processorList.Add(battleCompExploreLevel);
		}
		return true;
	}

	private void _0024IoA()
	{
		IBattleCompMoralePoint battleCompMoralePoint = m_owner._0024Ged();
		if (battleCompMoralePoint._0024rGd())
		{
			m_processorList.Add(battleCompMoralePoint);
		}
	}

	public bool _0024NzC()
	{
		if (_0024At.Count == 0)
		{
			if (_0024bt)
			{
				if (_0024Bt != null)
				{
					_0024Bt();
				}
				_0024bt = false;
			}
			return false;
		}
		BattleEvent p = _0024At.Dequeue();
		foreach (IBattleEventProcessor processor in m_processorList)
		{
			processor._0024lVC(p);
		}
		return true;
	}

	public bool _0024ozC()
	{
		return _0024At.Count > 0;
	}

	public void _0024OzC(Action p1)
	{
		_0024Bt = (Action)Delegate.Combine(_0024Bt, p1);
	}

	public void _0024pzC(BattleEvent p1)
	{
		_0024At.Enqueue(p1);
		_0024bt = true;
	}
}
