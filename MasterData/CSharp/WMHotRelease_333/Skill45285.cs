using System;

public class Skill45285 : PassiveSkillCtrl
{
	private int _triggerHpPercent = 60;

	private int _summonCardId = 10150;

	private int _summonCount = 4;

	private SkillFlag _hasTriggerFlag;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_triggerHpPercent = int.Parse(skill.skBase.SkillParameter[0]);
		_summonCardId = int.Parse(skill.skBase.SkillParameter[1]);
		_summonCount = int.Parse(skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(1, OnUnitHPAndArmorChange, this);
		_hasTriggerFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_hasTriggerFlag.SetFlag(flag: false);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 1);
	}

	private void OnUnitHPAndArmorChange(int id, IParam param)
	{
		if (_hasTriggerFlag.GetFlag())
		{
			return;
		}
		UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = param as UnitHpAndArmorChangeEvtParam;
		if (unitHpAndArmorChangeEvtParam.DynamicId != _dynamicId || (float)unitHpAndArmorChangeEvtParam.OldHp / (float)(int)_unit.model.MaxHp * 100f <= (float)_triggerHpPercent || (float)unitHpAndArmorChangeEvtParam.NewHp / (float)(int)_unit.model.MaxHp * 100f > (float)_triggerHpPercent)
		{
			return;
		}
		RawAddBuffCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		for (int i = 0; i < _summonCount; i++)
		{
			for (int j = 2; j < 10; j++)
			{
				GridVector gridVector = ManhattanSearch(_unit.model.pos, j);
				if (gridVector != null)
				{
					RawSummonCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, gridVector, _skill.ID, _summonCardId, isMonster: true, _unit.model.Info.Elite, _unit.model.Info.level);
					break;
				}
			}
		}
		_hasTriggerFlag.RawSetFlag(unitHpAndArmorChangeEvtParam.PerformData, value: true);
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 1);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_hasTriggerFlag.Clear();
	}

	private bool CheckPosCanMoveOrSummon(GridVector checkPos)
	{
		MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(checkPos);
		if (byPos == null)
		{
			return false;
		}
		if (byPos.hasUnit || !byPos.data.isAttackRange)
		{
			return false;
		}
		if (!byPos.data.HasEffect(GridEffect.DX01))
		{
			return false;
		}
		return true;
	}

	private GridVector ManhattanSearch(GridVector originPos, int distance)
	{
		for (int num = originPos.x + distance; num > originPos.x; num--)
		{
			for (int num2 = originPos.y; num2 > originPos.y - distance; num2--)
			{
				if (Math.Abs(num - originPos.x) + Math.Abs(num2 - originPos.y) == distance)
				{
					GridVector gridVector = new GridVector(num, num2);
					if (CheckPosCanMoveOrSummon(gridVector))
					{
						return gridVector;
					}
				}
			}
		}
		for (int num3 = originPos.x; num3 > originPos.x - distance; num3--)
		{
			for (int i = originPos.y - distance; i < originPos.y; i++)
			{
				if (Math.Abs(num3 - originPos.x) + Math.Abs(i - originPos.y) == distance)
				{
					GridVector gridVector2 = new GridVector(num3, i);
					if (CheckPosCanMoveOrSummon(gridVector2))
					{
						return gridVector2;
					}
				}
			}
		}
		for (int j = originPos.x - distance; j < originPos.x; j++)
		{
			for (int k = originPos.y; k < originPos.y + distance; k++)
			{
				if (Math.Abs(j - originPos.x) + Math.Abs(k - originPos.y) == distance)
				{
					GridVector gridVector3 = new GridVector(j, k);
					if (CheckPosCanMoveOrSummon(gridVector3))
					{
						return gridVector3;
					}
				}
			}
		}
		for (int l = originPos.x; l < originPos.x + distance; l++)
		{
			for (int num4 = originPos.y + distance; num4 > originPos.y; num4--)
			{
				if (Math.Abs(l - originPos.x) + Math.Abs(num4 - originPos.y) == distance)
				{
					GridVector gridVector4 = new GridVector(l, num4);
					if (CheckPosCanMoveOrSummon(gridVector4))
					{
						return gridVector4;
					}
				}
			}
		}
		return null;
	}
}
