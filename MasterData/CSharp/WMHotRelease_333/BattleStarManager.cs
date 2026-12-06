using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BattleStarManager
{
	private Dictionary<int, bool> _starsStateDic = new Dictionary<int, bool>();

	private Dictionary<int, MapStarConditionBase> _mapStarConditionDic = new Dictionary<int, MapStarConditionBase>();

	public static BattleStarManager Inst
	{
		[CompilerGenerated]
		get
		{
			return BaseBattleScene.inst.BattleStarManager;
		}
	}

	public event Action<int> OnStarCompleted;

	public event Action<int> OnStarUndoCompleted;

	public event Action<int> OnStarFailed;

	public event Action<string, int> OnStarProgress;

	public BattleStarManager()
	{
		_starsStateDic = new Dictionary<int, bool>
		{
			{ 1, false },
			{ 2, false },
			{ 3, false }
		};
	}

	public void Init(Dictionary<MapStarConditionType, List<KeyValuePair<string, int>>> starsConditionDic)
	{
		foreach (KeyValuePair<MapStarConditionType, List<KeyValuePair<string, int>>> item in starsConditionDic)
		{
			int key = (int)item.Key;
			List<KeyValuePair<string, int>> value = item.Value;
			foreach (KeyValuePair<string, int> item2 in value)
			{
				string typeName = "MapStarCondition" + key;
				try
				{
					MapStarConditionBase battleData = BattleDataPool.Inst.GetBattleData<MapStarConditionBase>(typeName);
					battleData.Init(item2.Value, item2.Key, OnStarCompletedCallBack, OnStarUndoCompletedCallBack, OnStarFailedCallBack, OnStarProgressCallBack);
					_mapStarConditionDic.Add(item2.Value, battleData);
				}
				catch (Exception ex)
				{
					Debug.LogError("BattleStarManager.Init error: 战斗星级评价 MapStarCondition" + key + " 逻辑脚本未找到 , ERROR:" + ex.Message);
				}
			}
		}
	}

	private void OnStarCompletedCallBack(int order)
	{
		if (OnStarCompleted != null)
		{
			OnStarCompleted(order);
		}
		_starsStateDic.set_Item(order, true);
	}

	private void OnStarUndoCompletedCallBack(int order)
	{
		if (OnStarUndoCompleted != null)
		{
			OnStarUndoCompleted(order);
		}
		_starsStateDic.set_Item(order, false);
	}

	private void OnStarFailedCallBack(int order)
	{
		if (OnStarFailed != null)
		{
			OnStarFailed(order);
		}
	}

	private void OnStarProgressCallBack(string progress, int order)
	{
		if (OnStarProgress != null)
		{
			OnStarProgress(progress, order);
		}
	}

	public void OnDamage(BaseUnitCtrl victim, int damage)
	{
		if (victim.model.markId == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, MapStarConditionBase> item in _mapStarConditionDic)
		{
			if (item.Value.GetType().Name == "MapStarCondition" + 20)
			{
				MapStarCondition20 mapStarCondition = item.Value as MapStarCondition20;
				mapStarCondition.OnDamage(victim.model.markId);
			}
		}
	}

	public void Clear()
	{
		_starsStateDic.Clear();
		foreach (KeyValuePair<int, MapStarConditionBase> item in _mapStarConditionDic)
		{
			item.Value.Clear();
			BattleDataPool.Inst.ClearBattleData(item.Value);
		}
		_mapStarConditionDic.Clear();
	}

	public MapStarConditionBase GetMapStarCondition(int order)
	{
		return _mapStarConditionDic.get_Item(order);
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
	}

	public bool GetStarState(int order)
	{
		return _starsStateDic.get_Item(order);
	}

	public int GetStarsNum()
	{
		int num = 0;
		foreach (KeyValuePair<int, bool> item in _starsStateDic)
		{
			if (item.Value)
			{
				num++;
			}
		}
		return num;
	}
}
