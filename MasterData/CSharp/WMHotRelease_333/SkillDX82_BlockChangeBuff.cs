using System.Collections.Generic;

public class SkillDX82_BlockChangeBuff : BaseSkillStatus, ITrigger
{
	private enum TriggerType
	{
		RightNow,
		Hold
	}

	private BlockUnitView _blockView;

	private List<GridVector> _grids = new List<GridVector>();

	private List<MapGridItemCtrl> _gridItemCtrls = new List<MapGridItemCtrl>();

	private int _originBlockId;

	private int _changeBlockId;

	private List<ArmyType> _armyTypes = new List<ArmyType>();

	private List<int> _corps = new List<int>();

	private int _triggerUnitDynamicId;

	private bool _triggerDelay;

	private int _triggerRoundTick;

	private TriggerType _triggerType;

	private int _triggerCount;

	private int _triggerRound;

	private List<GridVector> _triggerGrids = new List<GridVector>();

	private int _curBlockId;

	private int _tempChangeBlockId;

	private int _triggerTick;

	protected List<Dictionary<string, object>> _selfRecord = new List<Dictionary<string, object>>();

	public SkillDX82_BlockChangeBuff(string param, MapGridItemCtrl gridTarget)
	{
		UndoCtrl.inst.Add(this);
		StatusId = 10082;
		GridTarget = gridTarget;
		string[] array = param.Split(';');
		int num = 0;
		string[] array2 = array[num++].Split('#');
		for (int i = 0; i < array2.Length; i++)
		{
			GridVector gridVector = GridVector.FromString(array2[i]);
			_grids.Add(gridVector);
			_gridItemCtrls.Add(MapGridLayout.inst.GetByPos(gridVector));
		}
		_changeBlockId = int.Parse(array[num++]);
		string text = array[num++];
		if (text != "-1")
		{
			string[] array3 = text.Split(',');
			for (int j = 0; j < array3.Length; j++)
			{
				_armyTypes.Add((ArmyType)int.Parse(array3[j]));
			}
		}
		string text2 = array[num++];
		if (text2 != "-1")
		{
			string[] array4 = text2.Split(',');
			for (int k = 0; k < array4.Length; k++)
			{
				_corps.Add(int.Parse(array4[k]));
			}
		}
		_triggerType = (TriggerType)int.Parse(array[num++]);
		_triggerRound = int.Parse(array[num++]);
		_triggerCount = int.Parse(array[num++]);
		switch (array[num++])
		{
		case "0":
			_triggerGrids.Add(gridTarget.gridPos);
			break;
		case "1":
		{
			string[] array5 = array[num++].Split('#');
			for (int l = 0; l < array5.Length; l++)
			{
				_triggerGrids.Add(GridVector.FromString(array5[l]));
			}
			break;
		}
		case "2":
			_triggerGrids = GridVectorHelper.GetRangeGrids(int.Parse(array[num++]), gridTarget.gridPos);
			break;
		}
		_blockView = gridTarget.block.blockView;
		_originBlockId = _gridItemCtrls.get_Item(0).block.model.cardId;
		_curBlockId = _originBlockId;
		InitEventListenerInfo(3, OnUnitReachGrid, this);
		InitEventListenerInfo(22, OnUnitLeave, this);
		InitEventListenerInfo(4, OnUnitDead, this);
		InitEventListenerInfo(0, OnBattleRound, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 3);
		AddEventListener(performData, 22);
		AddEventListener(performData, 4);
		AddEventListener(performData, 0);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 3);
		RemoveEventListener(performData, 22);
		RemoveEventListener(performData, 4);
		RemoveEventListener(performData, 0);
	}

	protected void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (!battleReachGridEvtParam.isChangePos)
		{
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleReachGridEvtParam.dynamicId);
		if (!IsTargetValide(unitCtrl))
		{
			return;
		}
		GridVector pos = unitCtrl.model.pos;
		if (_triggerGrids.ContainsGridVector(pos))
		{
			if (_triggerType == TriggerType.RightNow || _triggerRound == 0)
			{
				ChangeBlocks(battleReachGridEvtParam.PerformData);
			}
			else if (_triggerType == TriggerType.Hold)
			{
				_triggerDelay = true;
				_triggerRoundTick = 0;
			}
			OnTrigger(battleReachGridEvtParam.dynamicId);
		}
	}

	private void OnUnitLeave(int eventId, IParam param)
	{
		if (_triggerType != TriggerType.RightNow)
		{
			BattleUnitLeaveEvtParam battleUnitLeaveEvtParam = param as BattleUnitLeaveEvtParam;
			if (battleUnitLeaveEvtParam.dynamicId == _triggerUnitDynamicId && _triggerGrids.ContainsGridVector(battleUnitLeaveEvtParam.leavePos))
			{
				ChangeBlocks(battleUnitLeaveEvtParam.PerformData);
			}
		}
	}

	private void OnUnitDead(int id, IParam param)
	{
		if (_triggerType != TriggerType.RightNow)
		{
			BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
			if (battleUnitDeadEvtParam.victimDynamicId == _triggerUnitDynamicId)
			{
				ChangeBlocks(battleUnitDeadEvtParam.PerformData);
			}
		}
	}

	private void OnBattleRound(int id, IParam param)
	{
		if (_triggerDelay)
		{
			BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
			_triggerRoundTick++;
			if (_triggerRoundTick == _triggerRound)
			{
				ChangeBlocks(battleRoundEvtParam.PerformData);
				_triggerDelay = false;
				_triggerRoundTick = 0;
			}
		}
	}

	private bool IsTargetValide(BaseUnitCtrl target)
	{
		if (_armyTypes.Count > 0)
		{
			bool flag = false;
			List<ArmyType> armyTypes = target.model.ArmyTypes;
			for (int i = 0; i < _armyTypes.Count; i++)
			{
				for (int j = 0; j < armyTypes.Count; j++)
				{
					if (_armyTypes.get_Item(i) == armyTypes.get_Item(j))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		if (_corps.Count > 0 && !_corps.Contains(target.model.unitForcesData.corpsIndex))
		{
			return false;
		}
		return true;
	}

	private void ChangeBlocks(PerformData performData)
	{
		if (_triggerCount != 0 && _triggerType == TriggerType.RightNow && _triggerTick >= _triggerCount)
		{
			RawRemoveBuffCommand.CreateAndExcute(performData, null, GridTarget, StatusId);
			return;
		}
		bool flag = false;
		int num;
		if (_gridItemCtrls.get_Item(0).block != null && _gridItemCtrls.get_Item(0).block.model.cardId == _originBlockId)
		{
			num = _changeBlockId;
			flag = true;
		}
		else
		{
			num = _originBlockId;
			flag = false;
		}
		_tempChangeBlockId = num;
		BlockAnimPerformData battleData = BattleDataPool.Inst.GetBattleData<BlockAnimPerformData>();
		battleData.Init(_blockView, (!flag) ? "turn_on" : "turn_off", 1f);
		performData.AppendPerform(battleData);
		BlocksChangePerformData battleData2 = BattleDataPool.Inst.GetBattleData<BlocksChangePerformData>();
		battleData2.Init(_gridItemCtrls, num);
		performData.AppendPerform(battleData2);
		RawTriggerCommand.CreateAndExcuteForGrid(performData, GridTarget, TriggerFrom.Buff, StatusId, flag ? 1 : 0, null, finishOnTrigger: false);
	}

	private void OnTrigger(int dynamicId)
	{
		_triggerUnitDynamicId = dynamicId;
	}

	private void OnTriggerDisable()
	{
		_triggerUnitDynamicId = 0;
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
		_curBlockId = _tempChangeBlockId;
		_triggerTick++;
		if (index == 0)
		{
			OnTriggerDisable();
		}
	}

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		Dictionary<string, object> dictionary = _selfRecord.Undo();
		if (dictionary != null)
		{
			_triggerTick = int.Parse(dictionary.get_Item("triggerTick").ToString());
			_triggerDelay = dictionary.get_Item("triggerDelay").ToString() == "1";
			int num = int.Parse(dictionary.get_Item("curBlockId").ToString());
			if (_curBlockId != num)
			{
				_curBlockId = num;
				BlocksChangePerformData battleData = BattleDataPool.Inst.GetBattleData<BlocksChangePerformData>();
				battleData.Init(_gridItemCtrls, num);
				performData.AppendPerform(battleData);
			}
		}
	}

	public override void Record()
	{
		base.Record();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("triggerTick", _triggerTick);
		dictionary.Add("triggerDelay", (!_triggerDelay) ? "0" : "1");
		dictionary.Add("curBlockId", _curBlockId);
		Dictionary<string, object> data = dictionary;
		_selfRecord.Record(data);
	}
}
