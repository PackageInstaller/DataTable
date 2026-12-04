using System.Collections.Generic;
using IQIGame.Onigao.Logic;
using LFloatMath.Math;

namespace IQIGame.Onigao.GamePlay;

public interface IFormulaObject
{
	int guid { get; }

	AttributeProperty GetAttr();

	Random GetBattleRandom();

	int GetBattleRound();

	EBackstabType CheckBackstab(LVector2 aspect);

	int GetSkillLevel(int skillId, ESkillType skillType = ESkillType.None);

	IFormulaObject GetUnitByCid(int configId);

	IEnumerable<IFormulaObject> GetUnits(int nTeamIndex);

	int GetTeamIndex();

	int GetBuffStack(int buffID, int tag);

	int GetBuffGroupStack(int group);

	int GetShield();

	T GetCustomProperty<T>(ECustomProperty propertyType);

	int GetCustomProperty(string propertyKey);

	LVector2 GetPos();

	EUnitType GetUnitType();

	bool IsDead();

	int GetWeaknessPoint(EWeaknessType weaknessType);
}
