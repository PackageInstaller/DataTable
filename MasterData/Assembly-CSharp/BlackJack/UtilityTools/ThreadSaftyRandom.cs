using System;

namespace BlackJack.UtilityTools;

public class ThreadSaftyRandom : Random
{
	private object m_lockToken = new object();

	public ThreadSaftyRandom()
	{
	}

	public ThreadSaftyRandom(int p1)
		: base(p1)
	{
	}

	public override int Next()
	{
		lock (m_lockToken)
		{
			return base.Next();
		}
	}

	public override int Next(int p1)
	{
		lock (m_lockToken)
		{
			return base.Next(p1);
		}
	}

	public override int Next(int p1, int p2)
	{
		lock (m_lockToken)
		{
			return base.Next(p1, p2);
		}
	}

	public override double NextDouble()
	{
		lock (m_lockToken)
		{
			return base.NextDouble();
		}
	}
}
