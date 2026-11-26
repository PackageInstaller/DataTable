using System.Collections.Generic;
using Azur.Gameplay.Core.Net;

namespace Azur.Gameplay.PlayerModule;

public class TemporaryFormation
{
	private int m_sId;

	public int trialsId;

	public OnNetMsgCallback trueCallback;

	private static int m_addId;

	private static Queue<TemporaryFormation> s_Queue = new Queue<TemporaryFormation>();

	private static HashSet<TemporaryFormation> s_QueueHash = new HashSet<TemporaryFormation>();

	public int sId => m_sId;

	public static TemporaryFormation Get()
	{
		if (s_Queue.Count > 0)
		{
			TemporaryFormation temporaryFormation = s_Queue.Dequeue();
			s_QueueHash.Remove(temporaryFormation);
			return temporaryFormation;
		}
		return new TemporaryFormation(++m_addId);
	}

	public static void FreeFormation(TemporaryFormation formation)
	{
		formation.Clear();
		if (!s_QueueHash.Contains(formation))
		{
			s_QueueHash.Add(formation);
			s_Queue.Enqueue(formation);
		}
	}

	private void Clear()
	{
		trialsId = 0;
		trueCallback = null;
	}

	private TemporaryFormation(int mAddId)
	{
		m_sId = mAddId;
	}
}
