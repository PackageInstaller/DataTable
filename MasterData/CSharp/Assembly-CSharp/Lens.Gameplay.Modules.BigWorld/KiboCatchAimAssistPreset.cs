using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class KiboCatchAimAssistPreset
{
	public EAimAssistPlatform platform = EAimAssistPlatform.PC;

	public EAimAssistStrength strength = EAimAssistStrength.Medium;

	public KiboCatchAimAssistMode adsorbMode = KiboCatchAimAssistMode.SnapAndStick;

	public KiboCatchAimAssistMode1Config mode1 = new KiboCatchAimAssistMode1Config();

	public KiboCatchAimAssistMode2Config mode2 = new KiboCatchAimAssistMode2Config();

	private string EditorLabel => $"{platform} - {strength}";
}
