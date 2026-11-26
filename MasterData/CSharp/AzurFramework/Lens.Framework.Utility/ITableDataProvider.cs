using System.Collections.Generic;

namespace Lens.Framework.Utility;

public interface ITableDataProvider
{
	int GetGameTableInt(string key);

	IReadOnlyList<float> GetGameTableFloatList(string key);

	float GetGameTableFloat(string key);

	int GetlevelpressureType(int configId);

	bool GetBreakLevelPressure(int levelPressureID, out float levelpressure);

	bool GetLevelpressure(int levelPressureID, out float levelpressure);

	List<int> GetSkillTags(int skillId);

	int GetBreakItemDamageRate(IDamageElementBase element, ICombatNumericalUnit unit);

	float RestraintInternal(IDamageElementParams config, ICombatNumericalUnit executorData);
}
