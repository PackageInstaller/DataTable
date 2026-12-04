using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public interface IUnit : IFormulaObject
{
	LVector2 pos { get; }

	LFloat radius { get; }

	int teamIndex { get; }

	EUnitType unitType { get; }

	IUnit summoner { get; }

	ISkill GetSkill(int nSkillID);

	bool IsDead(bool waitDead, bool realDead = true);

	bool ContainsBuffTag(int tag);
}
