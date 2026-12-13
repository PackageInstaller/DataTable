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

	public BattleResourcePlan(string _1)
	{
		BatchId = ++m_nextBatchId;
		CreateTime = Time.realtimeSinceStartup;
		Deadline = CreateTime + 10f;
		ProcessName = _1;
	}

	public void SetContext(int _1, int _1)
	{
		if (SkillId <= 0 && _1 > 0)
		{
			SkillId = _1;
		}
		if (ActorId <= 0 && _1 > 0)
		{
			ActorId = _1;
		}
	}

	public void Add<T>(string _1, BattleResourcePriority _1, string _1, BattleResourceWarmupType _1 = BattleResourceWarmupType.None) where T : UnityEngine.Object
	{
		Add(_1, typeof(T), _1, _1, _1);
	}

	public void Add(string _1, Type _1, BattleResourcePriority _1, string _1, BattleResourceWarmupType _1 = BattleResourceWarmupType.None)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return;
		}
		Type type = _1 ?? typeof(UnityEngine.Object);
		string key = BattleResourceRequest.GetKey(_1, type);
		if (m_requestMap.TryGetValue(key, out var value))
		{
			if (value.Merge(_1, _1, _1))
			{
				m_requestVersion++;
			}
		}
		else
		{
			value = new BattleResourceRequest(_1, type, _1, BattleResourceScope.Battle, _1, _1);
			m_requestMap.Add(key, value);
			m_requests.Add(value);
			m_requestVersion++;
		}
	}

	private int CountByPriority(BattleResourcePriority _1)
	{
		int num = 0;
		for (int i = 0; i < m_requests.Count; i++)
		{
			if (m_requests.get_Item(i).Priority == _1)
			{
				num++;
			}
		}
		return num;
	}
}
