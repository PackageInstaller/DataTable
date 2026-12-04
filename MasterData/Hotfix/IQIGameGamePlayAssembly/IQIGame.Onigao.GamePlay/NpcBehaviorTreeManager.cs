using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class NpcBehaviorTreeManager : Singleton<NpcBehaviorTreeManager>
{
	private Dictionary<int, InterruptibleBehaviorTreeEngine> _npcInterruptibleTrees = new Dictionary<int, InterruptibleBehaviorTreeEngine>();

	private Dictionary<int, BehaviorTreeBlackboard> _npcBlackboards = new Dictionary<int, BehaviorTreeBlackboard>();

	private float _updateInterval = 0.1f;

	private float _updateTimer;

	private readonly List<int> _toRemoveNpcIds = new List<int>(16);

	private NpcBehaviorTreeManager()
	{
	}

	public void Initialize()
	{
		Clear();
	}

	public void RegisterInterruptibleNpc(HomeLandNpcEntity npcEntity, BehaviorTreeNode behaviorTreeRoot)
	{
		RegisterNpcInternal(npcEntity, behaviorTreeRoot);
	}

	private void RegisterNpcInternal(HomeLandNpcEntity npcEntity, BehaviorTreeNode behaviorTreeRoot)
	{
		if (npcEntity == null || behaviorTreeRoot == null)
		{
			return;
		}
		int id = npcEntity.id;
		if (_npcBlackboards.TryGetValue(id, out var value))
		{
			if (value.npcEntity != npcEntity)
			{
				LogGame.LogError($"家园 NPC 行为树 ID 重复，注册失败: {id}");
				return;
			}
			UnregisterNpc(id);
		}
		BehaviorTreeBlackboard behaviorTreeBlackboard = new BehaviorTreeBlackboard();
		behaviorTreeBlackboard.npcEntity = npcEntity;
		_npcBlackboards.set_Item(id, behaviorTreeBlackboard);
		InterruptibleBehaviorTreeEngine interruptibleBehaviorTreeEngine = new InterruptibleBehaviorTreeEngine(behaviorTreeRoot, behaviorTreeBlackboard);
		_npcInterruptibleTrees.set_Item(id, interruptibleBehaviorTreeEngine);
		interruptibleBehaviorTreeEngine.Start();
	}

	public void UnregisterNpc(int npcId)
	{
		DragInterruptManager.ClearDragState(npcId);
		if (_npcInterruptibleTrees.ContainsKey(npcId))
		{
			_npcInterruptibleTrees.get_Item(npcId).Stop();
			_npcInterruptibleTrees.Remove(npcId);
		}
		if (_npcBlackboards.ContainsKey(npcId))
		{
			_npcBlackboards.Remove(npcId);
		}
	}

	public void UnregisterNpc(HomeLandNpcEntity npcEntity)
	{
		if (npcEntity != null && (!_npcBlackboards.TryGetValue(npcEntity.id, out var value) || value.npcEntity == npcEntity))
		{
			UnregisterNpc(npcEntity.id);
		}
	}

	public void Update(float deltaTime)
	{
		_updateTimer += deltaTime;
		if (!(_updateTimer >= _updateInterval))
		{
			return;
		}
		float num = _updateTimer - _updateTimer % _updateInterval;
		_updateTimer -= num;
		_toRemoveNpcIds.Clear();
		foreach (KeyValuePair<int, InterruptibleBehaviorTreeEngine> npcInterruptibleTree in _npcInterruptibleTrees)
		{
			int key = npcInterruptibleTree.Key;
			InterruptibleBehaviorTreeEngine value = npcInterruptibleTree.Value;
			if (value.IsRunning)
			{
				if (!_npcBlackboards.TryGetValue(key, out var value2))
				{
					_toRemoveNpcIds.Add(key);
				}
				else if (value2.npcEntity == null)
				{
					_toRemoveNpcIds.Add(key);
				}
				else if (value2.npcEntity.isSuccessfullyLoaded)
				{
					value.Update(num);
				}
			}
			else if (!value.IsPaused)
			{
				_toRemoveNpcIds.Add(key);
			}
		}
		foreach (int toRemoveNpcId in _toRemoveNpcIds)
		{
			UnregisterNpc(toRemoveNpcId);
		}
	}

	public void Clear()
	{
		DragInterruptManager.Clear();
		List<int> list = ListPool<int>.Get();
		list.AddRange(_npcInterruptibleTrees.Keys);
		foreach (int item in list)
		{
			UnregisterNpc(item);
		}
		ListPool<int>.Put(list);
		_toRemoveNpcIds.Clear();
	}

	public BehaviorTreeBlackboard GetBlackboard(int npcId)
	{
		_npcBlackboards.TryGetValue(npcId, out var value);
		return value;
	}

	public bool HasBehaviorTree(int npcId)
	{
		return _npcInterruptibleTrees.ContainsKey(npcId);
	}

	public InterruptibleBehaviorTreeEngine GetInterruptibleEngine(int npcId)
	{
		_npcInterruptibleTrees.TryGetValue(npcId, out var value);
		return value;
	}

	public void SetInterruptibleEngine(int npcId, InterruptibleBehaviorTreeEngine engine)
	{
		_npcInterruptibleTrees.set_Item(npcId, engine);
	}
}
