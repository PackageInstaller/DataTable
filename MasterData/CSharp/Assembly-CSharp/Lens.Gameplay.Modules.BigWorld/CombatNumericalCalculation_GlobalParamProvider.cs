using Lens.Framework.Utility;
using Lens.Gameplay.Managers;

namespace Lens.Gameplay.Modules.BigWorld;

public class CombatNumericalCalculation_GlobalParamProvider : IGlobalParamProvider
{
	public int GetWorldLevel()
	{
		return GlobalParamManager.GetWorldLevel();
	}

	public int GetActivityAttr(int attrId)
	{
		return GlobalParamManager.GetActivityAttr(attrId);
	}
}
