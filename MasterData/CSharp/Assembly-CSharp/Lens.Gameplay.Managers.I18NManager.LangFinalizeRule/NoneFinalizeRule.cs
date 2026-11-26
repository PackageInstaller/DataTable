using Lens.Framework.Core;

namespace Lens.Gameplay.Managers.I18NManager.LangFinalizeRule;

public class NoneFinalizeRule : Singleton<NoneFinalizeRule>, ILangFinalizeRule
{
	public bool IsNeedFinalize(string formatted)
	{
		return false;
	}

	public string ProcessFinalizeText(string formatted)
	{
		return formatted;
	}
}
