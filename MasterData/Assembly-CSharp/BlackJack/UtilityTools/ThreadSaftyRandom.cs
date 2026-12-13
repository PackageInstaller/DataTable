using System;

namespace BlackJack.UtilityTools;

public class ThreadSaftyRandom : Random
{
	private object m_lockToken = new object();

	public ThreadSaftyRandom()
	{
	}

	public ThreadSaftyRandom(int _1)
		: base(_1)
	{
	}

	public override int Next()
	{
		lock (m_lockToken)
		{
			return base.Next();
		}
	}

	public override int Next(int _1)
	{
		lock (m_lockToken)
		{
			return base.Next(_1);
		}
	}

	public override int Next(int _1, int _1)
	{
		lock (m_lockToken)
		{
			return base.Next(_1, _1);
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
