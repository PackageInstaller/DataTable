using System.Collections.Generic;
using UnityEngine;

public class SkillDX78_PreviewGridRangeBuff : BaseSkillStatus
{
	private float _percent;

	private List<MapGridItemCtrl> _rangeGrids = new List<MapGridItemCtrl>();

	private int _buffId;

	private int _buffDuration;

	private int _buffLayer;

	private List<ArmyType> _armyTypes = new List<ArmyType>();

	private List<int> _corps = new List<int>();

	private bool _isManhattanRange;

	private int _range;

	private int _startRound;

	private List<BaseUnitCtrl> _targets = new List<BaseUnitCtrl>();

	private BlockUnitCtrl _block;

	private List<GameObject> _warningGrids = new List<GameObject>();

	public SkillDX78_PreviewGridRangeBuff(string param, MapGridItemCtrl gridTarget)
	{
		StatusId = 10078;
		GridTarget = gridTarget;
		string[] array = param.Split(';');
		int num = 0;
		_startRound = int.Parse(array[num++]);
		_isManhattanRange = array[num++] == "1";
		_range = int.Parse(array[num++]);
		string text = array[num++];
		if (text != "-1")
		{
			string[] array2 = text.Split(',');
			for (int i = 0; i < array2.Length; i++)
			{
				_corps.Add(int.Parse(array2[i]));
			}
		}
		string text2 = array[num++];
		if (text2 != "-1")
		{
			string[] array3 = text2.Split(',');
			for (int j = 0; j < array3.Length; j++)
			{
				_armyTypes.Add((ArmyType)int.Parse(array3[j]));
			}
		}
		_percent = (float)int.Parse(array[num++]) * 0.01f;
		_buffId = int.Parse(array[num++]);
		_buffDuration = int.Parse(array[num++]);
		_buffLayer = int.Parse(array[num++]);
		GridVector gridPos = gridTarget.gridPos;
		if (_range == 0)
		{
			_rangeGrids.Add(gridTarget);
		}
		else
		{
			List<GridVector> list = ((!_isManhattanRange) ? GridVectorHelper.GetSudokuGrids(_range, GridTarget.gridPos) : GridVectorHelper.GetRangeGrids(_range, GridTarget.gridPos));
			for (int k = 0; k < list.Count; k++)
			{
				MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(list.get_Item(k));
				if (byPos != null)
				{
					_rangeGrids.Add(byPos);
				}
			}
		}
		_block = gridTarget.block;
		InitEventListenerInfo(0, OnBattleRound, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 0);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 0);
	}

	public void OnBattleRound(int id, IParam param)
	{
		int curRound = RoundManager.inst.CurRound;
		if (_startRound == curRound && _block != null)
		{
			string extraEffect = _block.blockModel.extraEffect;
			for (int i = 0; i < _rangeGrids.Count; i++)
			{
				_warningGrids.Add(_rangeGrids.get_Item(i).CreatePrefabOnGrid(extraEffect));
			}
		}
		else
		{
			if (_startRound + 1 != curRound)
			{
				return;
			}
			for (int j = 0; j < _warningGrids.Count; j++)
			{
				_warningGrids.get_Item(j).transform.localScale = Vector3.zero;
			}
			BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
			PerformData performData = battleRoundEvtParam.PerformData;
			RawRemoveBuffCommand.CreateAndExcute(performData, null, GridTarget, StatusId);
			RawUnitDeadCommand.CreateAndExcute(performData, GridTarget.block, -1, DamageType.None, forceDead: true);
			List<BaseUnitCtrl> targetsInGrids = FindTargetHelper.GetTargetsInGrids(_rangeGrids);
			for (int num = targetsInGrids.Count - 1; num >= 0; num--)
			{
				BaseUnitCtrl target = targetsInGrids.get_Item(num);
				if (!IsTargetValide(target))
				{
					targetsInGrids.RemoveAt(num);
				}
			}
			_targets = targetsInGrids;
			for (int k = 0; k < targetsInGrids.Count; k++)
			{
				BaseUnitCtrl target2 = targetsInGrids.get_Item(k);
				DamageOrRecover(battleRoundEvtParam, target2);
				if (_buffId != 0)
				{
					AddBuff(battleRoundEvtParam, target2);
				}
			}
		}
	}

	private void DamageOrRecover(BattleRoundEvtParam evtParam, BaseUnitCtrl target)
	{
		if (RepairCheck.CanBeRepairByBuff(target.model) && _percent != 0f)
		{
			int num = Mathf.RoundToInt((float)((int)target.model.MaxHp + (int)target.model.MaxArmor) * _percent);
			if (num < 0)
			{
				RawPassiveDamageCommand.CreateAndExcute(evtParam.PerformData, null, target, DamageType.None, -num);
			}
			else
			{
				RepairCheck.GetRepairDataWithValue(evtParam.PerformData, target, target, DamageType.RecoverHp, num, needTimelineEvent: false);
			}
		}
	}

	private void AddBuff(BattleRoundEvtParam evtParam, BaseUnitCtrl target)
	{
		StatusData statusData = StatusData.CreateDefault();
		statusData.Id = _buffId;
		statusData.Duration = _buffDuration;
		statusData.Layer = _buffLayer;
		RawAddBuffCommand.CreateAndExcute(evtParam.PerformData, null, target, statusData);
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
}
