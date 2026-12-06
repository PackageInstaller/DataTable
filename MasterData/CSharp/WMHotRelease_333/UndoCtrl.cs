using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class UndoCtrl
{
	public readonly int MaxUndoCount;

	private List<IUndo> _undos = new List<IUndo>();

	private List<IUndo> _undosPriority = new List<IUndo>();

	private List<IUndo> _undosLow = new List<IUndo>();

	private int _recordCount;

	private bool _isUndoToPlayerOperateState;

	public static UndoCtrl inst
	{
		[CompilerGenerated]
		get
		{
			return BaseBattleScene.inst.UndoCtrl;
		}
	}

	public int RecordCount
	{
		[CompilerGenerated]
		get
		{
			return _recordCount;
		}
	}

	public UndoCtrl()
	{
		BattleEventSystem.Inst.AddEventListener(-2, OnUndo, this);
		BattleEventSystem.Inst.AddEventListener(-1, OnRecord, this);
		MaxUndoCount = GetMaxUndoCount();
	}

	public void Clear()
	{
		BattleEventSystem.Inst.RemoveEventListener(-2, OnUndo, this);
		BattleEventSystem.Inst.RemoveEventListener(-1, OnRecord, this);
		_undos.Clear();
		_undosPriority.Clear();
		_undosLow.Clear();
	}

	public void Add(IUndo undo, UndoPriority priority = UndoPriority.Normal)
	{
		switch (priority)
		{
		case UndoPriority.High:
			TryAdd(undo, _undosPriority);
			break;
		case UndoPriority.Low:
			TryAdd(undo, _undosLow);
			break;
		default:
			TryAdd(undo, _undos);
			break;
		}
	}

	private void TryAdd(IUndo undo, List<IUndo> undos)
	{
		if (!undos.Contains(undo))
		{
			undos.Add(undo);
		}
	}

	public void Remove(IUndo undo)
	{
		if (!_undos.Remove(undo) && !_undosPriority.Remove(undo))
		{
			_undosLow.Remove(undo);
		}
	}

	public void OnUndo(int id, IParam param)
	{
		if (_recordCount <= 1)
		{
			Debug.LogError("悔棋错误，这时候不能再持续悔棋操作了。");
			return;
		}
		_recordCount--;
		PerformData performData = new PerformData();
		for (int num = _undosPriority.Count - 1; num >= 0; num--)
		{
			try
			{
				_undosPriority.get_Item(num).Undo(performData);
			}
			catch (Exception ex)
			{
				Debug.LogError(ex.ToString());
			}
		}
		for (int num2 = _undos.Count - 1; num2 >= 0; num2--)
		{
			try
			{
				_undos.get_Item(num2).Undo(performData);
			}
			catch (Exception ex2)
			{
				Debug.LogError(ex2.ToString());
			}
		}
		for (int num3 = _undosLow.Count - 1; num3 >= 0; num3--)
		{
			try
			{
				_undosLow.get_Item(num3).Undo(performData);
			}
			catch (Exception ex3)
			{
				Debug.LogError(ex3.ToString());
			}
		}
		_isUndoToPlayerOperateState = true;
		GameCtrl.inst.ClearStateQueue();
		GameCtrl.inst.AddStateToQueue(BattleStateType.PerformState, performData);
		GameCtrl.inst.AddStateToQueue(BattleStateType.PlayerOperateState, performData);
		GameCtrl.inst.GetCurBattleState().End();
		SelectGridManager.inst.RecycleAll();
	}

	public void OnRecord(int id, IParam param)
	{
		_recordCount++;
		_recordCount = Mathf.Min(_recordCount, GetMaxRecordCount());
		for (int i = 0; i < _undosPriority.Count; i++)
		{
			_undosPriority.get_Item(i).Record();
		}
		for (int j = 0; j < _undos.Count; j++)
		{
			_undos.get_Item(j).Record();
		}
		for (int k = 0; k < _undosLow.Count; k++)
		{
			_undosLow.get_Item(k).Record();
		}
	}

	private int GetMaxRecordCount()
	{
		return MaxUndoCount + 1;
	}

	public bool IsUndoToPlayerOperateState()
	{
		bool isUndoToPlayerOperateState = _isUndoToPlayerOperateState;
		_isUndoToPlayerOperateState = false;
		return isUndoToPlayerOperateState;
	}

	private int GetMaxUndoCount()
	{
		if (LocalPlayer.inst.model.IsMonthCardTimeValid())
		{
			return 9;
		}
		return 3;
	}
}
