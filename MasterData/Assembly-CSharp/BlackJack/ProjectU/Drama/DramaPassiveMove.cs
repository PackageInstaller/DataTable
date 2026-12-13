using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Drama;

public class DramaPassiveMove : DramaBase
{
	public enum EMoveActor
	{
		Self,
		Target
	}

	private float m_moveFrame;

	private Action m_eventOnFinish;

	private Action m_eventOnStart;

	private List<PassiveMoveHandler> m_instanceList = new List<PassiveMoveHandler>();

	public override bool TryGet(string _1, ref float _1)
	{
		if (_1 != null && _1 == "moveFrame")
		{
			_1 = m_moveFrame;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override void Set(string _1, float _1)
	{
		if (_1 != null && _1 == "moveFrame")
		{
			m_moveFrame = _1;
		}
		base.Set(_1, _1);
	}

	public override bool ParseData()
	{
		base.ParseData();
		return true;
	}

	protected override void OnStart()
	{
		if (m_instanceList != null)
		{
			m_instanceList.ForEach((PassiveMoveHandler passiveMoveHandler) =>
			{
				passiveMoveHandler.Start();
			});
		}
		if (m_eventOnStart != null)
		{
			m_eventOnStart();
		}
		base.OnStart();
	}

	protected override void OnTick(float _1)
	{
		bool flag = true;
		if (m_instanceList != null && m_instanceList.Count > 0)
		{
			for (int i = 0; i < m_instanceList.Count; i++)
			{
				if (!m_instanceList.get_Item(i).IsEnd)
				{
					m_instanceList.get_Item(i).Tick(_1);
					flag = false;
				}
			}
		}
		mbCheckEnd = flag;
	}

	protected override void OnEnd()
	{
		if (m_eventOnFinish != null)
		{
			m_eventOnFinish();
		}
		base.OnEnd();
	}

	public PassiveMoveHandler CreateInstance()
	{
		PassiveMoveHandler passiveMoveHandler = new PassiveMoveHandler();
		passiveMoveHandler.duration = m_moveFrame / 30f;
		m_instanceList.Add(passiveMoveHandler);
		return passiveMoveHandler;
	}

	public void SetStartCallBack(Action _1)
	{
		m_eventOnStart = (Action)Delegate.Combine(m_eventOnStart, _1);
	}

	public void SetFinishCallBack(Action _1)
	{
		m_eventOnFinish = (Action)Delegate.Combine(m_eventOnFinish, _1);
	}
}
