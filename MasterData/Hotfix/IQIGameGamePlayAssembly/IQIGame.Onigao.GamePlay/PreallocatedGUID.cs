using System.Collections.Generic;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class PreallocatedGUID : Singleton<PreallocatedGUID>
{
	private readonly Queue<long> guids = new Queue<long>();

	private PreallocatedGUID()
	{
	}

	public void AddGuid(List<long> ids)
	{
		foreach (long id in ids)
		{
			guids.Enqueue(id);
		}
	}

	public long ConsumeId()
	{
		return guids.Dequeue();
	}
}
