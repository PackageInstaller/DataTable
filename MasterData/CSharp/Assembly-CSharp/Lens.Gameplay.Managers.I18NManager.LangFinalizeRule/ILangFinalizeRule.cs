namespace Lens.Gameplay.Managers.I18NManager.LangFinalizeRule;

public interface ILangFinalizeRule
{
	bool IsNeedFinalize(string formatted);

	string ProcessFinalizeText(string formatted);
}
