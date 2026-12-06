using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;

namespace Common.Logic.AI.BehaviorTreeAI;

[AKKEFECJKHH]
internal class BehaviorTreeCacheService : IBehaviorTreeCacheService, GBGKODMIKAO, JPICLMBBJGD
{
	private Dictionary<string, List<BehaviorTree>> m_AllBehaviors = new Dictionary<string, List<BehaviorTree>>();

	private Dictionary<string, List<BehaviorTree>> m_BehaviorPool = new Dictionary<string, List<BehaviorTree>>();

	public void Init(INNEPKDCCGK context)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public void Release()
	{
		foreach (KeyValuePair<string, List<BehaviorTree>> allBehavior in m_AllBehaviors)
		{
			foreach (BehaviorTree item in allBehavior.Value)
			{
				item.Dispose();
			}
			allBehavior.Value.Clear();
		}
		RecycleListTree(m_AllBehaviors);
		RecycleListTree(m_BehaviorPool);
	}

	public BehaviorTree CreateBehaviorTree(string path)
	{
		if (!m_BehaviorPool.TryGetValue(path, out var value) || value.Count == 0)
		{
			return CreateBehaviorTreeInternal(path);
		}
		BehaviorTree behaviorTree = value.get_Item(value.Count - 1);
		value.RemoveAt(value.Count - 1);
		behaviorTree.ClearSharedVar();
		return behaviorTree;
	}

	public bool ExistBehaviorTree(string path)
	{
		if (m_BehaviorPool.TryGetValue(path, out var value))
		{
			return value.Count > 0;
		}
		return false;
	}

	public void DestroyBehaviorTree(string path, BehaviorTree tree)
	{
		if (!m_BehaviorPool.TryGetValue(path, out var value))
		{
			value = global::CBJBMMNFNCJ<List<BehaviorTree>>.BPNNBLKPKGL();
			m_BehaviorPool.Add(path, value);
		}
		value.Add(tree);
	}

	private BehaviorTree CreateBehaviorTreeInternal(string path)
	{
		if (!m_AllBehaviors.TryGetValue(path, out var value))
		{
			value = global::CBJBMMNFNCJ<List<BehaviorTree>>.BPNNBLKPKGL();
			m_AllBehaviors.Add(path, value);
		}
		BehaviorSource behaviorSource = BehaviorTree.CreateSource(path);
		if (behaviorSource == null)
		{
			return null;
		}
		behaviorSource.SetVariable("c_SharedBattleContext", new SharedBattleContext());
		behaviorSource.SetVariable("c_SharedBattleRole", new SharedBattleRole());
		behaviorSource.SetVariable("c_SharedBattleOwner", new SharedBattleRole());
		behaviorSource.SetVariable("c_SharedAIDecideStaticCache", new SharedAIDecideStaticCache());
		behaviorSource.SetVariable("c_sharedInteractiveIdx", new SharedInteractiveList
		{
			Value = new List<long> { -1L },
			DisableResetValue = true
		});
		behaviorSource.SetVariable("c_sharedMultiParentSkillId", new SharedSkillID());
		behaviorSource.SetVariable("c_sharedUseLogicContext", new SharedBattleContext());
		BehaviorTree behaviorTree = BehaviorTree.Create(behaviorSource);
		value.Add(behaviorTree);
		return behaviorTree;
	}

	public void RecoverBehaviorPool()
	{
		RecycleListTree(m_BehaviorPool);
		foreach (KeyValuePair<string, List<BehaviorTree>> allBehavior in m_AllBehaviors)
		{
			List<BehaviorTree> list = global::CBJBMMNFNCJ<List<BehaviorTree>>.BPNNBLKPKGL();
			list.AddRange(allBehavior.Value);
			m_BehaviorPool.Add(allBehavior.Key, list);
		}
	}

	public void AddToBehaviorPoolWithoutClear(IDictionary<string, List<BehaviorTree>> cache)
	{
		RecycleListTree(m_BehaviorPool);
		RecycleListTree(m_AllBehaviors);
		foreach (KeyValuePair<string, List<BehaviorTree>> item in cache)
		{
			m_BehaviorPool.Add(item.Key, item.Value);
			List<BehaviorTree> list = global::CBJBMMNFNCJ<List<BehaviorTree>>.BPNNBLKPKGL();
			list.AddRange(item.Value);
			m_AllBehaviors.Add(item.Key, list);
		}
	}

	private static void RecycleListTree(Dictionary<string, List<BehaviorTree>> dic)
	{
		foreach (KeyValuePair<string, List<BehaviorTree>> item in dic)
		{
			JNIOMFNJBID.EJCOJJOOHFG(item.Value);
		}
		dic.Clear();
	}

	public void Reset()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}
}
