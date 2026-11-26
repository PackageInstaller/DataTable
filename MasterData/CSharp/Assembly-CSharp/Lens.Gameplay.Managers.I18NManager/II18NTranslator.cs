namespace Lens.Gameplay.Managers.I18NManager;

public interface II18NTranslator
{
	void OnLanguageChange(I18NConst.ELanguage language);

	string GetResourcePath();

	void SetResourcePath(string path);

	bool ShouldCheckRegion();

	object GetLanguageResource();
}
