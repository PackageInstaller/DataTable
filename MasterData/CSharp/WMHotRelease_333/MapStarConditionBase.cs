using System;
using System.Collections.Generic;
using UnityEngine;

public class MapStarConditionBase : IBattleDataClear, ITrigger, IUndo
{
	private int _order = -1;

	private List<KeyValuePair<int, Action<int, IParam>>> _eventListenerList = new List<KeyValuePair<int, Action<int, IParam>>>();

	private CallBackInt _onCompleted;

	private CallBackInt _onNoCompleted;

	private CallBackInt _onFailed;

	private CallBackStringInt _onProgress;

	protected string _param = string.Empty;

	protected bool _recordFinished;

	private List<int> _records = new List<int>();

	public virtual void Init(int order, string param, CallBackInt onCompleted, CallBackInt onNoCompleted, CallBackInt onFailed, CallBackStringInt onProgress)
	{
		_order = order;
		_param = param;
		_onCompleted = onCompleted;
		_onNoCompleted = onNoCompleted;
		_onFailed = onFailed;
		_onProgress = onProgress;
		UndoCtrl.inst.Add(this);
	}

	public virtual void Clear()
	{
		_order = -1;
		_param = string.Empty;
		_onCompleted = null;
		_onNoCompleted = null;
		_onFailed = null;
		_recordFinished = false;
		RemoveAllEventListeners(clearFull: true);
	}

	protected void AddEventListener(int id, Action<int, IParam> func)
	{
		BattleEventSystem.Inst.AddEventListener(id, func, this);
		_eventListenerList.Add(new KeyValuePair<int, Action<int, IParam>>(id, func));
	}

	private void RemoveAllEventListeners(bool clearFull)
	{
		foreach (KeyValuePair<int, Action<int, IParam>> eventListener in _eventListenerList)
		{
			BattleEventSystem.Inst.RemoveEventListener(eventListener.Key, eventListener.Value, this);
		}
		if (clearFull)
		{
			_eventListenerList.Clear();
		}
	}

	protected void CreateAndExcuteTriggerCmd(PerformData performData, TriggerParam param = null, int index = 0)
	{
		RawTriggerCommand.CreateAndExcute(performData, null, TriggerFrom.MapStar, _order, index, param, finishOnTrigger: false);
	}

	protected void OnCompleted()
	{
		if (_onCompleted != null)
		{
			_onCompleted(_order);
		}
		_recordFinished = true;
		RemoveAllEventListeners(clearFull: false);
	}

	protected void OnNoCompleted()
	{
		if (_onNoCompleted != null)
		{
			_onNoCompleted(_order);
		}
		_recordFinished = false;
		foreach (KeyValuePair<int, Action<int, IParam>> eventListener in _eventListenerList)
		{
			BattleEventSystem.Inst.AddEventListener(eventListener.Key, eventListener.Value, this);
		}
	}

	protected void OnFailed()
	{
		if (_onFailed != null)
		{
			_onFailed(_order);
		}
		_recordFinished = true;
		RemoveAllEventListeners(clearFull: false);
	}

	protected void OnProgress(string progress)
	{
		if (_onProgress != null)
		{
			_onProgress(progress, _order);
		}
	}

	public virtual void PreExcuteTrigger(int index, TriggerParam param)
	{
	}

	public virtual void RevertTrigger(int index, TriggerParam param)
	{
	}

	public virtual void ExcuteTrigger(int index, TriggerParam param)
	{
	}

	public virtual void Undo(PerformData performData)
	{
		int num = _records.Undo();
		if (num == -1)
		{
			this.RemoveUndo();
			return;
		}
		bool flag = num == 1;
		if (_recordFinished != flag)
		{
			if (!flag)
			{
				OnNoCompleted();
			}
			else
			{
				Debug.LogError("星级条件悔棋问题？ 正常不会走到这里，应该只有从完成-》未完成的情况");
			}
		}
	}

	public virtual void Record()
	{
		_records.Record(_recordFinished ? 1 : 0);
	}
}
