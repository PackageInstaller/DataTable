namespace Lens.Gameplay.UI;

public interface IPetDuelPetPropertyPanel
{
	void ShowModuleInfo(bool show, ulong petGuid = 0uL, bool fromFormation = false);

	void HideAllSkillDetails();

	void CheckTipsHeight(bool expand);

	void SetArrowActive(bool active);
}
