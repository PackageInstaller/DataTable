using System.Collections.Generic;

public class SkillDX75_IgnoreDamageBuff : BaseSkillStatus
{
	private List<ArmyType> _armyTypes = new List<ArmyType>();

	private List<int> _corps = new List<int>();

	private int _percent;

	public SkillDX75_IgnoreDamageBuff(string param, MapGridItemCtrl gridTarget)
	{
		StatusId = 10075;
		GridTarget = gridTarget;
		int num = 0;
		string[] array = param.Split(';');
		_percent = int.Parse(array[num++]);
		string text = array[num++];
		if (text != "-1")
		{
			string[] array2 = text.Split(',');
			for (int i = 0; i < array2.Length; i++)
			{
				_armyTypes.Add((ArmyType)int.Parse(array2[i]));
			}
		}
		string text2 = array[num++];
		if (text2 != "-1")
		{
			string[] array3 = text2.Split(',');
			for (int j = 0; j < array3.Length; j++)
			{
				_corps.Add(int.Parse(array3[j]));
			}
		}
		InitEventListenerInfo(43, OnBeforeDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 43);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 43);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		if (!GridTarget.hasUnit)
		{
			return;
		}
		int dynamicId = GridTarget.curUnit.dynamicId;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(dynamicId);
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.Target != unitCtrl || !IsTargetValide(unitCtrl))
		{
			return;
		}
		ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(beforeDamageParam.PerformData);
		if (probabilityTriggerData.GetIsTriggerByProbability(_percent))
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			if (previewUnit != null)
			{
				previewUnit.IsDodge = true;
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
}
