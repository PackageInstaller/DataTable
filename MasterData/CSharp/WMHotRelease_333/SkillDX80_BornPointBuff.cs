using System.Collections.Generic;
using UnityEngine;

public class SkillDX80_BornPointBuff : BaseSkillStatus
{
	private int _curTriggerIndex;

	private List<string> _unitParams = new List<string>();

	private List<int> _triggerIndexs = new List<int>();

	public SkillDX80_BornPointBuff(string param, MapGridItemCtrl gridTarget)
	{
		StatusId = 10080;
		GridTarget = gridTarget;
		Tags.Add(BuffTag.EnemyBornPoint);
		string[] array = param.Split(';');
		_triggerIndexs.Add(int.Parse(array[0]));
		_unitParams.Add(array[1]);
	}

	public bool CanTrigger(int tirggerTimes)
	{
		_curTriggerIndex = -1;
		for (int i = 0; i < _triggerIndexs.Count; i++)
		{
			if (_triggerIndexs.get_Item(i) == tirggerTimes)
			{
				_curTriggerIndex = i;
				break;
			}
		}
		if (_curTriggerIndex != -1 && _unitParams.get_Item(_curTriggerIndex) != "0")
		{
			return true;
		}
		return false;
	}

	private GridVector FindValidTriggerPos()
	{
		if (!GridTarget.hasUnit)
		{
			return GridTarget.gridPos;
		}
		MapPointUnitData pointData = MapPointUnitData.DeSerialize(1000, _unitParams.get_Item(_curTriggerIndex), '&');
		List<ArmyType> curTriggerMonsterArmyTypes = GetCurTriggerMonsterArmyTypes(pointData);
		UnitForces curTriggerMonsterUnitForces = GetCurTriggerMonsterUnitForces(pointData);
		int num = 1;
		int num2 = 5;
		do
		{
			List<GridVector> circleGrids = GetCircleGrids(num++);
			for (int i = 0; i < circleGrids.Count; i++)
			{
				GridVector gridVector = circleGrids.get_Item(i);
				MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(gridVector);
				if (byPos != null && !byPos.hasUnit && !byPos.data.IsCannotStay(curTriggerMonsterArmyTypes, curTriggerMonsterUnitForces, canWalkOnTheSea: false))
				{
					return gridVector;
				}
			}
		}
		while (num <= num2);
		return null;
	}

	private List<GridVector> GetCircleGrids(int r)
	{
		List<GridVector> list = new List<GridVector>();
		GridVector gridVector = new GridVector(0, r);
		List<GridVector> list2 = new List<GridVector>();
		list2.Add(new GridVector(1, 0));
		list2.Add(new GridVector(0, -1));
		list2.Add(new GridVector(-1, 0));
		list2.Add(new GridVector(0, 1));
		List<GridVector> list3 = list2;
		int num = 0;
		GridVector gridVector2 = gridVector + list3.get_Item(num);
		list.Add(gridVector);
		int num2 = 0;
		while (gridVector2 != gridVector)
		{
			if (Mathf.Abs(gridVector2.x) == Mathf.Abs(gridVector2.y))
			{
				num++;
				num %= 4;
			}
			list.Add(gridVector2);
			gridVector2 += list3.get_Item(num);
			if (num2++ > 30)
			{
				break;
			}
		}
		list.OffsetPositive(GridTarget.gridPos);
		return list;
	}

	public void Trigger(PerformData performData)
	{
		GridVector gridVector = FindValidTriggerPos();
		if (!(gridVector == null))
		{
			RawSummonByGridParamCommand.CreateAndExcute(performData, _unitParams.get_Item(_curTriggerIndex), gridVector);
		}
	}

	private List<ArmyType> GetCurTriggerMonsterArmyTypes(MapPointUnitData pointData)
	{
		int cardId = pointData.cardId;
		string text = LogicCache.DicMonsterConfig.get_Item(cardId).get_Item("army_type");
		string[] array = text.Split(';');
		List<ArmyType> list = new List<ArmyType>();
		for (int i = 0; i < array.Length; i++)
		{
			list.Add((ArmyType)int.Parse(array[i]));
		}
		return list;
	}

	private UnitForces GetCurTriggerMonsterUnitForces(MapPointUnitData pointData)
	{
		return UnitForcesManager.Inst.GetForcesDataByCorpsIndex(pointData.corpsIndex).forces;
	}
}
