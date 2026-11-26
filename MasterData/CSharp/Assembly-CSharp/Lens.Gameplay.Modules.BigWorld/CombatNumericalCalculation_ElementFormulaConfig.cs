using Lens.Framework.Utility;

namespace Lens.Gameplay.Modules.BigWorld;

public class CombatNumericalCalculation_ElementFormulaConfig : IElementFormulaConfig
{
	public IFormulaTable GetId(int functionId)
	{
		return BattleConfigManager.elementFormulaConfig.GetId(functionId);
	}
}
