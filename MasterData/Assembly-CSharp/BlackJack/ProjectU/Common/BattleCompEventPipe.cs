using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompEventPipe(IBattleCompOwner _1) : BattleCompBase(_1), IBattleCompEventPipe, IBattleCompBase
{
	private readonly Queue<BattleEvent> _0024MS = new Queue<BattleEvent>();

	protected readonly List<IBattleEventProcessor> m_processorList = new List<IBattleEventProcessor>();

	private bool _0024nS;

	private Action _0024NS;

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		m_processorList.Add(m_owner._0024syC());
		m_processorList.Add(m_owner._0024XyC());
		m_processorList.Add(m_owner._0024QyC());
		m_processorList.Add(m_owner._0024SyC());
		m_processorList.Add(m_owner._0024WyC());
		m_processorList.Add(m_owner._0024xyC());
		m_processorList.Add(m_owner._0024pyC());
		m_processorList.Add(m_owner._0024RyC());
		m_processorList.Add(m_owner._0024bYC());
		_0024oNA();
		IBattleCompExploreLevel battleCompExploreLevel = m_owner._0024dYC();
		if (battleCompExploreLevel != null)
		{
			m_processorList.Add(battleCompExploreLevel);
		}
		return true;
	}

	private void _0024oNA()
	{
		IBattleCompMoralePoint battleCompMoralePoint = m_owner._0024CYC();
		if (battleCompMoralePoint._0024nbd())
		{
			m_processorList.Add(battleCompMoralePoint);
		}
	}

	public bool _0024KTC()
	{
		if (_0024MS.Count == 0)
		{
			if (_0024nS)
			{
				if (_0024NS != null)
				{
					_0024NS();
				}
				_0024nS = false;
			}
			return false;
		}
		BattleEvent battleEvent = _0024MS.Dequeue();
		foreach (IBattleEventProcessor processor in m_processorList)
		{
			processor._0024iqC(battleEvent);
		}
		return true;
	}

	public bool _0024lTC()
	{
		return _0024MS.Count > 0;
	}

	public void _0024LTC(Action _1)
	{
		_0024NS = (Action)Delegate.Combine(_0024NS, _1);
	}

	public void _0024mTC(BattleEvent _1)
	{
		_0024MS.Enqueue(_1);
		_0024nS = true;
	}
}
