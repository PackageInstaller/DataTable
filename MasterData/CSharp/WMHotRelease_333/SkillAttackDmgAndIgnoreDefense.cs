using System.Collections.Generic;

public class SkillAttackDmgAndIgnoreDefense : SkillPerformLogic
{
	private int _forcePercent = 100;

	private int _ignorePercent;

	private int _addDamagePercent;

	private int[][] _targetTypeInfo;

	public override void Init(SkillPerformData performData, BaseUnitCtrl unit)
	{
		base.Init(performData, unit);
		_forcePercent = int.Parse(performData.SkillParam[0]);
		_ignorePercent = int.Parse(performData.SkillParam[1]);
		_addDamagePercent = int.Parse(performData.SkillParam[2]);
		_targetTypeInfo = new int[performData.StaticParam.Length][];
		for (int i = 0; i < performData.StaticParam.Length; i++)
		{
			string[] array = performData.StaticParam[i].Split('_');
			_targetTypeInfo[i] = new int[array.Length];
			for (int j = 0; j < array.Length; j++)
			{
				_targetTypeInfo[i][j] = int.Parse(array[j]);
			}
		}
	}

	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		if (_ignorePercent >= 100)
		{
			previewUnit.IgnoreDefense = true;
		}
		else
		{
			previewUnit.IgnoreDefensePercent = _ignorePercent;
		}
		if (CheckTargetParam(targets.get_Item(0)))
		{
			previewUnit.DamageChangePercent += _addDamagePercent;
		}
		DamageCheck.GetSkillDamageData(data, _unit, targets.get_Item(0), PerformData.DamageCount, isAoe: false, PerformData.SkillId, "damage", needCheckAddAttack: true, hitPos);
		return PerformData.NextPerform[0];
	}

	private bool CheckTargetParam(BaseUnitCtrl target)
	{
		if (_targetTypeInfo == null)
		{
			return true;
		}
		bool flag = _targetTypeInfo[0][0] == -1 || target.model.ArmyTypes.Contains((ArmyType)_targetTypeInfo[0][0]);
		for (int i = 1; i < _targetTypeInfo[0].Length; i++)
		{
			flag = flag || target.model.ArmyTypes.Contains((ArmyType)_targetTypeInfo[0][i]);
		}
		bool flag2 = _targetTypeInfo[1][0] == -1 || target.model.ArmySoldier == (ArmySoldier)_targetTypeInfo[1][0];
		for (int j = 1; j < _targetTypeInfo[1].Length; j++)
		{
			flag2 = flag2 || target.model.ArmySoldier == (ArmySoldier)_targetTypeInfo[1][j];
		}
		bool flag3 = _targetTypeInfo[2][0] == -1 || target.model.ArmySpecify == (ArmySpecify)_targetTypeInfo[2][0];
		for (int k = 1; k < _targetTypeInfo[2].Length; k++)
		{
			flag3 = flag3 || target.model.ArmySpecify == (ArmySpecify)_targetTypeInfo[2][k];
		}
		return flag && flag2 && flag3;
	}
}
