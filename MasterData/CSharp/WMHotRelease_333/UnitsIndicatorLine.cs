using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Render.Object;
using UnityEngine;

public class UnitsIndicatorLine
{
	private class IndicatorTypeAndDirectParam
	{
		public IndicatorType indicatorType;

		public bool direct;
	}

	private Queue<IndicatorLine> _freeLines = new Queue<IndicatorLine>();

	private Dictionary<int, IndicatorLine> _usingLinesDic = new Dictionary<int, IndicatorLine>();

	private int _lineId;

	private IndicatorTypeAndDirectParam _param = new IndicatorTypeAndDirectParam();

	public static UnitsIndicatorLine inst
	{
		[CompilerGenerated]
		get
		{
			return MapCtrl.inst.unitsIndicatorLine;
		}
	}

	public UnitsIndicatorLine()
	{
		_lineId = 0;
		GetOneLine();
	}

	public int ShowLineForAttackReady(BaseUnitCtrl caster, BaseUnitCtrl target, GridVector hitPos)
	{
		if (caster == null || !caster.model.unitForcesData.CanOperate)
		{
			return 0;
		}
		return TryShowLine(caster, target, null, hitPos);
	}

	public int ShowLineForSkillReady(BaseUnitCtrl caster, BaseUnitCtrl target, SkillInfo skillInfo, GridVector hitPos)
	{
		return TryShowLine(caster, target, skillInfo, hitPos);
	}

	public int ShowSpecialLine(BaseUnitCtrl caster, BaseUnitCtrl target, IndicatorType indicatorType, GridVector hitPos)
	{
		if (hitPos == null || hitPos.IsInvalid)
		{
			return 0;
		}
		if (!CheckUnitsValid(caster, target))
		{
			return 0;
		}
		bool flag = false;
		if (!CheckNeedShowLine(caster, indicatorType, flag))
		{
			return 0;
		}
		return GetLineAndShow(caster, target, indicatorType, flag, hitPos);
	}

	private int TryShowLine(BaseUnitCtrl caster, BaseUnitCtrl target, SkillInfo skillInfo, GridVector hitPos)
	{
		if (hitPos == null || hitPos.IsInvalid)
		{
			return 0;
		}
		if (!CheckUnitsValid(caster, target))
		{
			return 0;
		}
		IndicatorTypeAndDirectParam indicatorTypeAndDirectParam = ((skillInfo != null) ? SelectTypeForSkill(skillInfo, caster, target) : SelectTypeForAttack(caster, target));
		if (!CheckNeedShowLine(caster, indicatorTypeAndDirectParam.indicatorType, indicatorTypeAndDirectParam.direct))
		{
			return 0;
		}
		return GetLineAndShow(caster, target, indicatorTypeAndDirectParam.indicatorType, indicatorTypeAndDirectParam.direct, hitPos);
	}

	private int GetLineAndShow(BaseUnitCtrl caster, BaseUnitCtrl target, IndicatorType indicatorType, bool direct, GridVector hitPos)
	{
		IndicatorLine oneLine = GetOneLine();
		oneLine.dynamicUpdate = indicatorType == IndicatorType.AidDefend;
		if (hitPos == null)
		{
			oneLine.SetParameters(indicatorType, direct, caster.view.center, target.view.center, targetIsGrid: false);
		}
		else
		{
			oneLine.SetParameters(indicatorType, direct, caster.view.center, MapGridLayout.inst.GetByPos(hitPos).gameObject.transform, targetIsGrid: true);
		}
		oneLine.gameObject.SetActive(value: true);
		int num = ++_lineId;
		_usingLinesDic.set_Item(num, oneLine);
		return num;
	}

	private bool CheckUnitsValid(BaseUnitCtrl caster, BaseUnitCtrl target)
	{
		if (caster == null || target == null || caster == target)
		{
			return false;
		}
		return true;
	}

	private bool CheckNeedShowLine(BaseUnitCtrl caster, IndicatorType indicatorType, bool isDirect)
	{
		if (indicatorType == IndicatorType.Attack && caster.model.ArmyTypes.Contains(ArmyType.Land) && !isDirect)
		{
			return true;
		}
		if (indicatorType == IndicatorType.AidDefend || indicatorType == IndicatorType.AidAttack)
		{
			return true;
		}
		return false;
	}

	public bool Recycle(int lineId)
	{
		if (_usingLinesDic.ContainsKey(lineId))
		{
			IndicatorLine indicatorLine = _usingLinesDic.get_Item(lineId);
			indicatorLine.dynamicUpdate = false;
			indicatorLine.gameObject.SetActive(value: false);
			_freeLines.Enqueue(indicatorLine);
			_usingLinesDic.Remove(lineId);
			return true;
		}
		return false;
	}

	private void CreateOne()
	{
		GameObject gameObject = Object.Instantiate(WMResources.Load("Battle/BattlePrefabs/IndicatorLine.prefab")) as GameObject;
		Common.SetParent(gameObject.transform, MapCtrl.inst.transform);
		IndicatorLine hotComponent = gameObject.GetHotComponent<IndicatorLine>();
		hotComponent.dynamicUpdate = false;
		gameObject.SetActive(value: false);
		_freeLines.Enqueue(hotComponent);
	}

	private IndicatorLine GetOneLine()
	{
		if (_freeLines.Count == 0)
		{
			CreateOne();
		}
		return _freeLines.Dequeue();
	}

	private IndicatorTypeAndDirectParam SelectTypeForAttack(BaseUnitCtrl caster, BaseUnitCtrl target)
	{
		if (caster.model.ArmySoldier == ArmySoldier.RepairVehicle || caster.model.ArmySoldier == ArmySoldier.AirTransport)
		{
			_param.indicatorType = IndicatorType.Repair;
		}
		else
		{
			_param.indicatorType = IndicatorType.Attack;
		}
		_param.direct = IsDirect(caster.model.MainWeaponShootWay, target.model);
		return _param;
	}

	private IndicatorTypeAndDirectParam SelectTypeForSkill(SkillInfo skill, BaseUnitCtrl caster, BaseUnitCtrl target)
	{
		if (skill.skBase.SkillType == SkillType.Recover)
		{
			_param.indicatorType = IndicatorType.Repair;
		}
		else
		{
			_param.indicatorType = IndicatorType.Attack;
		}
		WeaponShootWay skillWeaponShootWay = skill.skBase.GetSkillWeaponShootWay(caster.model);
		_param.direct = IsDirect(skillWeaponShootWay, target.model);
		return _param;
	}

	private bool IsDirect(WeaponShootWay shootWay, BaseUnitModel target)
	{
		if (shootWay == WeaponShootWay.Line || (shootWay == WeaponShootWay.LandLineAndAirCurve && target.ArmyTypes.Contains(ArmyType.Land)))
		{
			return true;
		}
		return false;
	}
}
