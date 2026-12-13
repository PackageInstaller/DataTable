using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompEventPipe(IBattleCompOwner _1) : BattleCompBase(_1), IBattleCompEventPipe, IBattleCompBase
{
	private readonly Queue<BattleEvent> _0024QS = new Queue<BattleEvent>();

	protected readonly List<IBattleEventProcessor> m_processorList = new List<IBattleEventProcessor>();

	private bool _0024rS;

	private Action _0024RS;

	public override bool _0024iUC()
	{
		if (!base._0024iUC())
		{
			return false;
		}
		m_processorList.Add(m_owner._0024uCd());
		m_processorList.Add(m_owner._0024ZCd());
		m_processorList.Add(m_owner._0024SCd());
		m_processorList.Add(m_owner._0024UCd());
		m_processorList.Add(m_owner._0024YCd());
		m_processorList.Add(m_owner._0024zCd());
		m_processorList.Add(m_owner._0024rCd());
		m_processorList.Add(m_owner._0024TCd());
		m_processorList.Add(m_owner._0024ddd());
		_0024SNA();
		IBattleCompExploreLevel battleCompExploreLevel = m_owner._0024fdd();
		if (battleCompExploreLevel != null)
		{
			m_processorList.Add(battleCompExploreLevel);
		}
		return true;
	}

	private void _0024SNA()
	{
		IBattleCompMoralePoint battleCompMoralePoint = m_owner._0024Edd();
		if (battleCompMoralePoint._0024pFd())
		{
			m_processorList.Add(battleCompMoralePoint);
		}
	}

	public bool _0024nyC()
	{
		if (_0024QS.Count == 0)
		{
			if (_0024rS)
			{
				if (_0024RS != null)
				{
					_0024RS();
				}
				_0024rS = false;
			}
			return false;
		}
		BattleEvent battleEvent = _0024QS.Dequeue();
		foreach (IBattleEventProcessor processor in m_processorList)
		{
			processor._0024KUC(battleEvent);
		}
		return true;
	}

	public bool _0024NyC()
	{
		return _0024QS.Count > 0;
	}

	public void _0024oyC(Action _1)
	{
		_0024RS = (Action)Delegate.Combine(_0024RS, _1);
	}

	public void _0024OyC(BattleEvent _1)
	{
		_0024QS.Enqueue(_1);
		_0024rS = true;
	}
}
