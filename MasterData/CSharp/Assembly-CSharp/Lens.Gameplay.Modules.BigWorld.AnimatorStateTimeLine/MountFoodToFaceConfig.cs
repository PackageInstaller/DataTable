using System;
using Azur.Gameplay.PlayerModule;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

[Serializable]
public struct MountFoodToFaceConfig
{
	public EMountStaminaType staminaType;

	public EmoteIndexType moteIndexType;

	public bool separateConfig;

	public EmoteIndexType eyeEmote;

	public EmoteIndexType mouthEmote;
}
