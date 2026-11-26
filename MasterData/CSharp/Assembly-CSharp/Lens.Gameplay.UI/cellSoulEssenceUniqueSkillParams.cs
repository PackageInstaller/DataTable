using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class cellSoulEssenceUniqueSkillParams : UIOptions
{
	public float skillDesAlpha;

	public string starText;

	public string skillText;

	public string currentText;

	public bool currentBgActive;

	public bool nextBgActive;

	public override void OnReset()
	{
		base.OnReset();
		skillDesAlpha = 1f;
		starText = string.Empty;
		skillText = string.Empty;
		currentText = string.Empty;
		currentBgActive = false;
		nextBgActive = false;
	}
}
