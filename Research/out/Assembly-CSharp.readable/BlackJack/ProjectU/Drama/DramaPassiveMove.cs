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

	public override bool TryGet(string p1, ref float p2)
	{
		if (p1 != null && p1 == "moveFrame")
		{
			p2 = m_moveFrame;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override void Set(string p1, float p2)
	{
		if (p1 != null && p1 == "moveFrame")
		{
			m_moveFrame = p2;
		}
		base.Set(p1, p2);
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
			m_instanceList.ForEach((PassiveMoveHandler p1) =>
			{
				p1.Start();
			});
		}
		if (m_eventOnStart != null)
		{
			m_eventOnStart();
		}
		base.OnStart();
	}

	protected override void OnTick(float p1)
	{
		bool flag = true;
		if (m_instanceList != null && m_instanceList.Count > 0)
		{
			for (int i = 0; i < m_instanceList.Count; i++)
			{
				if (!m_instanceList.get_Item(i).IsEnd)
				{
					m_instanceList.get_Item(i).Tick(p1);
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

	public void SetStartCallBack(Action p1)
	{
		m_eventOnStart = (Action)Delegate.Combine(m_eventOnStart, p1);
	}

	public void SetFinishCallBack(Action p1)
	{
		m_eventOnFinish = (Action)Delegate.Combine(m_eventOnFinish, p1);
	}
}
