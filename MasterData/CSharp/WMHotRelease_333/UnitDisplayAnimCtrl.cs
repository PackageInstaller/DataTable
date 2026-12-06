using System.Collections.Generic;
using UnityEngine;

public class UnitDisplayAnimCtrl : IInterruptable, IRecoverable
{
	private int _displayCount;

	private int _maxCount;

	private int _selfStartIndex;

	private bool _inVoicePlay;

	private bool _showPlayerFinish;

	private CallBackVoid _finished;

	private List<BaseUnitCtrl> _selfUnits;

	private List<BaseUnitCtrl> _blocks;

	private List<BaseUnitCtrl> _units = new List<BaseUnitCtrl>();

	private List<BaseUnitCtrl> _noEntryIndexBlocks = new List<BaseUnitCtrl>();

	private List<List<BaseUnitCtrl>> _needEntryIndexBlocks = new List<List<BaseUnitCtrl>>();

	private bool _interrupte;

	public void Show(CallBackVoid cbFinished)
	{
		MapRhythmCtrl.inst.RegisterInterruptables(this);
		MapRhythmCtrl.inst.RegisterRecoverables(this);
		_finished = cbFinished;
		_blocks = UnitManager.Inst.GetAllBlocks();
		UnitsPreEnterParam unitsPreEnterParam = new UnitsPreEnterParam();
		unitsPreEnterParam.units = _blocks;
		unitsPreEnterParam.isBlock = true;
		BattleEventSystem.Inst.DispatchEvent(102, unitsPreEnterParam);
		_units.AddRange(_blocks);
		PrepareBlocksIndex();
		List<BaseUnitCtrl> collection = (unitsPreEnterParam.units = UnitManager.Inst.GetAllUnitByType(UnitForcesManager.Inst.enemyUnitForces));
		unitsPreEnterParam.isBlock = false;
		BattleEventSystem.Inst.DispatchEvent(102, unitsPreEnterParam);
		_units.AddRange(collection);
		List<BaseUnitCtrl> collection2 = (unitsPreEnterParam.units = UnitManager.Inst.GetAllUnitByType(UnitForces.ForcesNeutral));
		unitsPreEnterParam.isBlock = false;
		BattleEventSystem.Inst.DispatchEvent(102, unitsPreEnterParam);
		_units.AddRange(collection2);
		List<BaseUnitCtrl> allAliveUnitCtrls = UnitManager.Inst.GetAllAliveUnitCtrls();
		for (int i = 0; i < allAliveUnitCtrls.Count; i++)
		{
			if (!UnitForcesManager.Inst.IsPlayerFriend(allAliveUnitCtrls.get_Item(i).model.unitForce) && !allAliveUnitCtrls.get_Item(i).model.isBlock && !_units.Contains(allAliveUnitCtrls.get_Item(i)) && allAliveUnitCtrls.get_Item(i).model.unitForce != UnitForcesManager.Inst.enemyUnitForces)
			{
				_units.Add(allAliveUnitCtrls.get_Item(i));
			}
		}
		_selfUnits = UnitManager.Inst.GetAllUnitByType(UnitForcesManager.Inst.playerUnitForces);
		unitsPreEnterParam.units = _selfUnits;
		unitsPreEnterParam.isBlock = false;
		BattleEventSystem.Inst.DispatchEvent(102, unitsPreEnterParam);
		_selfUnits.Sort((BaseUnitCtrl a, BaseUnitCtrl b) => ((int)a.model.MotorValue < (int)b.model.MotorValue) ? 1 : (((int)a.model.MotorValue > (int)b.model.MotorValue) ? (-1) : 0));
		int num = _selfUnits.Count - 1;
		for (int num2 = num; num2 >= 0; num2--)
		{
			BaseUnitCtrl baseUnitCtrl = _selfUnits.get_Item(num);
			if (baseUnitCtrl.model.isMapConfigCard)
			{
				_selfUnits.RemoveAt(num);
				_selfUnits.Insert(0, baseUnitCtrl);
			}
			else
			{
				num--;
			}
		}
		_selfStartIndex = _units.Count;
		_units.AddRange(_selfUnits);
		_maxCount = _units.Count;
		ShowNext();
	}

	private void PrepareBlocksIndex()
	{
		Dictionary<int, List<BaseUnitCtrl>> dictionary = new Dictionary<int, List<BaseUnitCtrl>>();
		List<int> list = new List<int>();
		for (int i = 0; i < _blocks.Count; i++)
		{
			BlockUnitCtrl blockUnitCtrl = (BlockUnitCtrl)_blocks.get_Item(i);
			if (blockUnitCtrl.blockModel.entryIndex == 0)
			{
				_noEntryIndexBlocks.Add(blockUnitCtrl);
				continue;
			}
			int entryIndex = blockUnitCtrl.blockModel.entryIndex;
			if (dictionary.ContainsKey(entryIndex))
			{
				dictionary.get_Item(entryIndex).Add(blockUnitCtrl);
				continue;
			}
			list.Add(entryIndex);
			List<BaseUnitCtrl> list2 = new List<BaseUnitCtrl>();
			list2.Add(blockUnitCtrl);
			dictionary.Add(entryIndex, list2);
		}
		list.Sort((int a, int b) => (a > b) ? 1 : ((a < b) ? (-1) : 0));
		for (int num = 0; num < list.Count; num++)
		{
			_needEntryIndexBlocks.Add(dictionary.get_Item(list.get_Item(num)));
		}
	}

	private void ShowNext()
	{
		BaseBattleScene.inst.BattleStory.TriggerEvents(null);
		if (_interrupte)
		{
			return;
		}
		if (_displayCount >= _maxCount)
		{
			WMTimer.Delay(1.6f, () =>
			{
				OnFinished();
			});
		}
		else if (_noEntryIndexBlocks.Count > 0)
		{
			for (int num = 0; num < _noEntryIndexBlocks.Count; num++)
			{
				_noEntryIndexBlocks.get_Item(num).OnEnterBattle(null);
			}
			_displayCount += _noEntryIndexBlocks.Count;
			_noEntryIndexBlocks.Clear();
			WMTimer.WaitForSeveralFrame(1, ShowNext);
		}
		else if (_needEntryIndexBlocks.Count > 0)
		{
			List<BaseUnitCtrl> list = _needEntryIndexBlocks.get_Item(0);
			_needEntryIndexBlocks.RemoveAt(0);
			Vector3 zero = Vector3.zero;
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				list.get_Item(num2).OnEnterBattle(null);
				zero += MapGridLayout.inst.ToWorldPos(list.get_Item(num2).model.pos);
			}
			_displayCount += list.Count;
			WMTimer.Delay(1f, ShowNext);
		}
		else if (IsEqualNextBirthIndex())
		{
			_units.get_Item(_displayCount).OnEnterBattle(null);
			WMTimer.Delay(0.01f, ShowNext);
			_displayCount++;
		}
		else
		{
			_units.get_Item(_displayCount).OnEnterBattle(ShowNext);
			_displayCount++;
		}
	}

	private bool IsEqualNextBirthIndex()
	{
		if (_displayCount < _maxCount - 1 && _units.get_Item(_displayCount + 1).model.unitForce != UnitForcesManager.Inst.playerUnitForces && !_units.get_Item(_displayCount).model.isBlock)
		{
			return true;
		}
		return false;
	}

	private void OnFinished()
	{
		if (_inVoicePlay)
		{
			_showPlayerFinish = true;
			return;
		}
		MapRhythmCtrl.inst.DeregisterInterruptables(this);
		MapRhythmCtrl.inst.DeregisterRecoverables(this);
		if (_finished != null)
		{
			_finished();
		}
		_displayCount = 0;
	}

	private void OnVoiceFinish()
	{
		_inVoicePlay = false;
		if (_showPlayerFinish)
		{
			OnFinished();
		}
	}

	public void Interrupt()
	{
		_interrupte = true;
	}

	public void Recovery()
	{
		_interrupte = false;
		ShowNext();
	}
}
