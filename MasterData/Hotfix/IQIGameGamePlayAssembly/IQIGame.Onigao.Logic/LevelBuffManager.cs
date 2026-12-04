using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class LevelBuffManager
{
	private BaseLevelFunctionHost _host;

	private BetterLinkedList<LevelNormalBuff> _sortedBuffList = new BetterLinkedList<LevelNormalBuff>();

	private Dictionary<int, LevelNormalBuff> _buffMap = new Dictionary<int, LevelNormalBuff>();

	public LevelBuffManager(BaseLevelFunctionHost host)
	{
		_host = host;
	}

	public void InitBuffs(IReadOnlyList<LevelBuffPOD> buffPODs)
	{
		if (_sortedBuffList.Count != 0 || _buffMap.Count != 0)
		{
			LogicLog.LogError("初始化失败，已经有buff存在");
			return;
		}
		for (int i = 0; i < buffPODs.Count; i++)
		{
			LevelBuffPOD levelBuffPOD = buffPODs.get_Item(i);
			LevelNormalBuff levelNormalBuff = ClassPool.Get<LevelNormalBuff>();
			CfgLevelBuff cfg = TableCenter.levelBuff.Get(levelBuffPOD.cid);
			levelNormalBuff.Init(_host, cfg);
			levelNormalBuff.SetData(levelBuffPOD.stack, levelBuffPOD.leftSec);
			_sortedBuffList.AddLast(levelNormalBuff);
			_buffMap.Add(levelNormalBuff.cfg.Id, levelNormalBuff);
		}
	}

	public bool AddBuff(int buffCid, out LevelNormalBuff changedBuff, out int removeBuffCid)
	{
		changedBuff = null;
		removeBuffCid = 0;
		if (_buffMap.TryGetValue(buffCid, out var value))
		{
			if (value.AddStack(1, isManualModify: false))
			{
				changedBuff = value;
				return false;
			}
			return false;
		}
		CfgLevelBuff cfgLevelBuff = TableCenter.levelBuff.Get(buffCid);
		bool flag = _sortedBuffList.Count == 0;
		BetterLinkedListNode<LevelNormalBuff> betterLinkedListNode = null;
		BetterLinkedListNode<LevelNormalBuff> betterLinkedListNode2 = null;
		for (BetterLinkedListNode<LevelNormalBuff> betterLinkedListNode3 = _sortedBuffList.FirstNode; betterLinkedListNode3 != null; betterLinkedListNode3 = betterLinkedListNode3.next)
		{
			LevelNormalBuff value2 = betterLinkedListNode3.value;
			if (betterLinkedListNode == null && cfgLevelBuff.TriggerPriority < value2.cfg.TriggerPriority)
			{
				betterLinkedListNode = betterLinkedListNode3;
				flag = true;
			}
			if (cfgLevelBuff.CoverType != 0 && value2.cfg.CoverType == cfgLevelBuff.CoverType)
			{
				if (cfgLevelBuff.CoverPriority > value2.cfg.CoverPriority)
				{
					flag = false;
					break;
				}
				betterLinkedListNode2 = betterLinkedListNode3;
			}
			if (betterLinkedListNode != null && (cfgLevelBuff.CoverType == 0 || betterLinkedListNode2 != null))
			{
				break;
			}
			if (betterLinkedListNode3.next == null && betterLinkedListNode == null)
			{
				flag = true;
			}
		}
		if (betterLinkedListNode2 != null)
		{
			LevelNormalBuff value3 = betterLinkedListNode2.value;
			removeBuffCid = value3.cfg.Id;
			_sortedBuffList.RemoveNode(betterLinkedListNode2);
			_buffMap.Remove(removeBuffCid);
			ClassPool.Put(value3);
		}
		if (flag)
		{
			value = ClassPool.Get<LevelNormalBuff>();
			value.Init(_host, cfgLevelBuff);
			_buffMap.Add(value.cfg.Id, value);
			if (_sortedBuffList.Count == 0)
			{
				_sortedBuffList.AddFirst(value);
			}
			else if (betterLinkedListNode != null)
			{
				_sortedBuffList.AddBefore(betterLinkedListNode, value);
			}
			else
			{
				_sortedBuffList.AddLast(value);
			}
			value.OnAdd();
			changedBuff = value;
			return true;
		}
		return false;
	}

	private void RemoveBuffByLinkedNode(BetterLinkedListNode<LevelNormalBuff> node)
	{
		LevelNormalBuff value = node.value;
		int cid = value.cid;
		value.OnRemove();
		_buffMap.Remove(value.cfg.Id);
		_sortedBuffList.RemoveNode(node);
		ClassPool.Put(value);
		LevelBuffChangeParam item = new LevelBuffChangeParam(GetHostType(), _host, LevelBuffOperationType.Remove, null, cid);
		List<LevelBuffChangeParam> list = ListPool<LevelBuffChangeParam>.Get();
		list.Add(item);
		_host.region.NotifyBuffChange(list);
		ListPool<LevelBuffChangeParam>.Put(list);
	}

	private LevelBuffHostType GetHostType()
	{
		if (_host is LevelPlayer)
		{
			return LevelBuffHostType.Player;
		}
		if (_host is LevelEntity)
		{
			return LevelBuffHostType.Entity;
		}
		if (_host is LevelHero)
		{
			return LevelBuffHostType.SingleHero;
		}
		return LevelBuffHostType.None;
	}

	public bool RemoveBuff(int cid)
	{
		if (_buffMap.TryGetValue(cid, out var value))
		{
			value.isExpired = true;
			return true;
		}
		return false;
	}

	public void RemoveAll(bool cleanBuffEvenIsSave, List<int> removedBuffs = null)
	{
		BetterLinkedListNode<LevelNormalBuff> betterLinkedListNode = _sortedBuffList.FirstNode;
		while (betterLinkedListNode != null)
		{
			BetterLinkedListNode<LevelNormalBuff> betterLinkedListNode2 = betterLinkedListNode;
			betterLinkedListNode = betterLinkedListNode.next;
			LevelNormalBuff value = betterLinkedListNode2.value;
			if (cleanBuffEvenIsSave || !value.cfg.IsSave)
			{
				value.OnRemove();
				_sortedBuffList.RemoveNode(betterLinkedListNode2);
				int id = value.cfg.Id;
				_buffMap.Remove(id);
				ClassPool.Put(value);
				removedBuffs?.Add(id);
			}
		}
	}

	public bool AddBuffStack(int cid, int addValue, out LevelNormalBuff changeSuccessBuff)
	{
		changeSuccessBuff = null;
		if (_buffMap.TryGetValue(cid, out var value) && value.AddStack(addValue, isManualModify: true))
		{
			changeSuccessBuff = value;
			return true;
		}
		return false;
	}

	public bool ContainsBuff(int buffCid)
	{
		return _buffMap.ContainsKey(buffCid);
	}

	public void LogicOnUpdate()
	{
		BetterLinkedListNode<LevelNormalBuff> betterLinkedListNode = _sortedBuffList.FirstNode;
		while (betterLinkedListNode != null)
		{
			LevelNormalBuff value = betterLinkedListNode.value;
			value.LogicOnUpdate();
			BetterLinkedListNode<LevelNormalBuff> node = betterLinkedListNode;
			betterLinkedListNode = betterLinkedListNode.next;
			if (value.isExpired)
			{
				RemoveBuffByLinkedNode(node);
			}
		}
	}

	public bool TryTriggerService(ServiceTriggerType triggerType, object objectParam = null, TrigValueTypeParam valueTypeParam = default(TrigValueTypeParam))
	{
		bool result = false;
		for (BetterLinkedListNode<LevelNormalBuff> betterLinkedListNode = _sortedBuffList.FirstNode; betterLinkedListNode != null; betterLinkedListNode = betterLinkedListNode.next)
		{
			LevelNormalBuff value = betterLinkedListNode.value;
			if (!value.isExpired && value.TryTriggerService(triggerType, objectParam, valueTypeParam))
			{
				result = true;
			}
		}
		return result;
	}

	public List<LevelBuffPOD> GenerateBuffPODs()
	{
		if (_sortedBuffList.Count > 0)
		{
			List<LevelBuffPOD> list = new List<LevelBuffPOD>();
			for (BetterLinkedListNode<LevelNormalBuff> betterLinkedListNode = _sortedBuffList.FirstNode; betterLinkedListNode != null; betterLinkedListNode = betterLinkedListNode.next)
			{
				LevelNormalBuff value = betterLinkedListNode.value;
				if (!value.isExpired && (value.leftFrame == -1 || value.leftFrame > 0) && value.cfg.IsSave)
				{
					list.Add(value.GeneratePOD() as LevelBuffPOD);
				}
			}
			if (list.Count <= 0)
			{
				return null;
			}
			return list;
		}
		return null;
	}

	public float CalcSpeedRatio()
	{
		float num = 1f;
		for (BetterLinkedListNode<LevelNormalBuff> betterLinkedListNode = _sortedBuffList.FirstNode; betterLinkedListNode != null; betterLinkedListNode = betterLinkedListNode.next)
		{
			LevelNormalBuff value = betterLinkedListNode.value;
			if (!value.isExpired)
			{
				num *= value.speedRatio;
			}
		}
		return num;
	}

	public int GetServiceCount()
	{
		int num = 0;
		for (BetterLinkedListNode<LevelNormalBuff> betterLinkedListNode = _sortedBuffList.FirstNode; betterLinkedListNode != null; betterLinkedListNode = betterLinkedListNode.next)
		{
			num += betterLinkedListNode.value.GetServiceCount();
		}
		return num;
	}

	public bool HasBuff()
	{
		return _buffMap.Count > 0;
	}

	private void Clear()
	{
		for (BetterLinkedListNode<LevelNormalBuff> betterLinkedListNode = _sortedBuffList.FirstNode; betterLinkedListNode != null; betterLinkedListNode = betterLinkedListNode.next)
		{
			ClassPool.Put(betterLinkedListNode.value);
		}
		_buffMap.Clear();
		_sortedBuffList.Clear();
	}

	public int GetServiceCount(ServiceTriggerType triggerType)
	{
		int num = 0;
		for (BetterLinkedListNode<LevelNormalBuff> betterLinkedListNode = _sortedBuffList.FirstNode; betterLinkedListNode != null; betterLinkedListNode = betterLinkedListNode.next)
		{
			if (!betterLinkedListNode.value.isExpired)
			{
				num += betterLinkedListNode.value.GetServiceCount(triggerType);
			}
		}
		return num;
	}

	public void Dispose()
	{
		Clear();
	}
}
