using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public sealed class BattleResourcePlan
{
	private static int m_nextBatchId;

	private readonly Dictionary<string, BattleResourceRequest> m_requestMap = new Dictionary<string, BattleResourceRequest>();

	private readonly List<BattleResourceRequest> m_requests = new List<BattleResourceRequest>();

	private int m_requestVersion;

	public readonly int BatchId;

	public readonly float CreateTime;

	public readonly float Deadline;

	public string ProcessName;

	public int SkillId;

	public int ActorId;

	public IList<BattleResourceRequest> Requests => m_requests;

	public int RequestVersion => m_requestVersion;

	public int BlockingCount => CountByPriority(BattleResourcePriority.Blocking);

	public int OptionalCount => CountByPriority(BattleResourcePriority.Optional);

	public int WarmupCount
	{
		get
		{
			int num = 0;
			for (int i = 0; i < m_requests.Count; i++)
			{
				if (m_requests.get_Item(i).WarmupType != BattleResourceWarmupType.None)
				{
					num++;
				}
			}
			return num;
		}
	}

	public BattleResourcePlan(string p1)
	{
		BatchId = ++m_nextBatchId;
		CreateTime = Time.realtimeSinceStartup;
		Deadline = CreateTime + 10f;
		ProcessName = p1;
	}

	public void SetContext(int p1, int p2)
	{
		if (SkillId <= 0 && p1 > 0)
		{
			SkillId = p1;
		}
		if (ActorId <= 0 && p2 > 0)
		{
			ActorId = p2;
		}
	}

	public void Add<T>(string p1, BattleResourcePriority p2, string p3, BattleResourceWarmupType p4 = BattleResourceWarmupType.None) where T : UnityEngine.Object
	{
		Add(p1, typeof(T), p2, p3, p4);
	}

	public void Add(string p1, Type p2, BattleResourcePriority p3, string p4, BattleResourceWarmupType p5 = BattleResourceWarmupType.None)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return;
		}
		Type p6 = p2 ?? typeof(UnityEngine.Object);
		string key = BattleResourceRequest.GetKey(p1, p6);
		if (m_requestMap.TryGetValue(key, out var value))
		{
			if (value.Merge(p3, p5, p4))
			{
				m_requestVersion++;
			}
		}
		else
		{
			value = new BattleResourceRequest(p1, p6, p3, BattleResourceScope.Battle, p5, p4);
			m_requestMap.Add(key, value);
			m_requests.Add(value);
			m_requestVersion++;
		}
	}

	private int CountByPriority(BattleResourcePriority p1)
	{
		int num = 0;
		for (int i = 0; i < m_requests.Count; i++)
		{
			if (m_requests.get_Item(i).Priority == p1)
			{
				num++;
			}
		}
		return num;
	}
}
