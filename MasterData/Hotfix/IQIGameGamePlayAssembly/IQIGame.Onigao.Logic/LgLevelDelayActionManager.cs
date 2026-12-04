using System.Collections.Generic;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public class LgLevelDelayActionManager
{
	private List<LgLevelDelayActionBase> _delayActionList = new List<LgLevelDelayActionBase>();

	private List<LgLevelDelayActionBase> _tempRemoveActions = new List<LgLevelDelayActionBase>();

	public void AddDelayAction(LgLevelDelayActionBase action)
	{
		if (action.entities.Count == 0 && action.player == null)
		{
			LogicLog.LogFatal("添加延迟行为错误，action.player或action.entities至少有一个必须有值。");
		}
		else
		{
			_delayActionList.Add(action);
		}
	}

	public bool ContainsAction<T>(int entityId) where T : LgLevelDelayActionBase
	{
		foreach (LgLevelDelayActionBase delayAction in _delayActionList)
		{
			if (delayAction is T && !delayAction.isExpired && ContainsEntity(delayAction.entities, entityId))
			{
				return true;
			}
		}
		return false;
	}

	private bool ContainsEntity(List<LevelEntity> list, int entityId)
	{
		foreach (LevelEntity item in list)
		{
			if (item.id == entityId)
			{
				return true;
			}
		}
		return false;
	}

	public void LogicOnUpdate()
	{
		for (int i = 0; i < _delayActionList.Count; i++)
		{
			LgLevelDelayActionBase lgLevelDelayActionBase = _delayActionList.get_Item(i);
			lgLevelDelayActionBase.LogicOnUpdate();
			if (lgLevelDelayActionBase.isExpired)
			{
				_tempRemoveActions.Add(lgLevelDelayActionBase);
			}
		}
		for (int j = 0; j < _tempRemoveActions.Count; j++)
		{
			LgLevelDelayActionBase lgLevelDelayActionBase2 = _tempRemoveActions.get_Item(j);
			_delayActionList.Remove(lgLevelDelayActionBase2);
			ClassPool.PutAutoType(lgLevelDelayActionBase2);
		}
		_tempRemoveActions.Clear();
	}

	public void Dispose()
	{
		for (int i = 0; i < _delayActionList.Count; i++)
		{
			ClassPool.PutAutoType(_delayActionList.get_Item(i));
		}
		_delayActionList.Clear();
		_tempRemoveActions.Clear();
	}
}
