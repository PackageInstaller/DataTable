using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public interface ISkill : IFormulaSkill
{
	TargetSelect GetMainTargetSelect();
}
