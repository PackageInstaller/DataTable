using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.Utility;

namespace Lens.Gameplay.Modules.BigWorld;

public class CombatNumericalCalculation_TableDataProvider : ITableDataProvider
{
	public int GetGameTableInt(string key)
	{
		return TDGameExtend.intVal(TDGameTable.GetData(key));
	}

	public float GetGameTableFloat(string key)
	{
		return TDGameExtend.floatVal(TDGameTable.GetData(key));
	}

	public IReadOnlyList<float> GetGameTableFloatList(string key)
	{
		return TDGameTable.GetData(key).floatListVal();
	}

	public int GetlevelpressureType(int configId)
	{
		TDEnemyPack data = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(configId);
		if (data != null)
		{
			return data.levelpressureType;
		}
		return 0;
	}

	public bool GetLevelpressure(int levelPressureID, out float levelpressure)
	{
		levelpressure = 0f;
		TDTemplateLevelpressure data = TDBaseTable<TDTemplateLevelpressureTable, TDTemplateLevelpressure, int>.GetData(levelPressureID);
		if (data != null)
		{
			levelpressure = data.levelpressure;
			return true;
		}
		return false;
	}

	public bool GetBreakLevelPressure(int levelPressureID, out float breakLevelPressure)
	{
		breakLevelPressure = 0f;
		TDTemplateLevelpressure data = TDBaseTable<TDTemplateLevelpressureTable, TDTemplateLevelpressure, int>.GetData(levelPressureID);
		if (data != null)
		{
			breakLevelPressure = data.break_levelpressure;
			return true;
		}
		return false;
	}

	public List<int> GetSkillTags(int skillId)
	{
		TDSkillsubLogic data = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(skillId);
		if (data != null)
		{
			return data.skillTag;
		}
		return null;
	}

	public int GetBreakItemDamageRate(IDamageElementBase element, ICombatNumericalUnit unit)
	{
		return FormulaUtility.GetBreakItemDamageRate(element as DamageElement, ((AliveEntity)unit).CncBindHandle);
	}

	public float RestraintInternal(IDamageElementParams config, ICombatNumericalUnit executorUnit)
	{
		float num = 0f;
		TDElementType data = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(config.damageElementalType);
		if (data != null)
		{
			List<List<int>> restraint = data.GetRestraint(KiboDuelAPI.IsInKiBoDuel());
			for (int i = 0; i < restraint.Count; i++)
			{
				int damageElementalType = restraint.get_Item(i).get_Item(0);
				int num2 = restraint.get_Item(i).get_Item(1);
				if (((AliveEntity)executorUnit).data.elementProperty.HasTargetElementType((EDamageElementalType)damageElementalType))
				{
					num += (float)num2 / 10000f;
				}
			}
		}
		return num;
	}
}
