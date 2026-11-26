using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[CreateAssetMenu(fileName = "ast_kiboCatchAimAssistConfig", menuName = "Assets/Create/KiboCatchAimAssistConfig")]
public class KiboCatchAimAssistConfigSO : ScriptableObject
{
	public List<KiboCatchAimAssistPreset> presets = new List<KiboCatchAimAssistPreset>();

	public KiboCatchAimAssistPreset GetPreset(EAimAssistPlatform platform, EAimAssistStrength strength)
	{
		KiboCatchAimAssistPreset kiboCatchAimAssistPreset = FindPreset(platform, strength);
		if (kiboCatchAimAssistPreset == null && platform != EAimAssistPlatform.PC)
		{
			kiboCatchAimAssistPreset = FindPreset(EAimAssistPlatform.PC, strength);
		}
		return kiboCatchAimAssistPreset;
	}

	private KiboCatchAimAssistPreset FindPreset(EAimAssistPlatform platform, EAimAssistStrength strength)
	{
		for (int i = 0; i < presets.Count; i++)
		{
			KiboCatchAimAssistPreset kiboCatchAimAssistPreset = presets.get_Item(i);
			if (kiboCatchAimAssistPreset != null && kiboCatchAimAssistPreset.platform == platform && kiboCatchAimAssistPreset.strength == strength)
			{
				return kiboCatchAimAssistPreset;
			}
		}
		return null;
	}
}
