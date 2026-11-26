using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class EmoteBehaviorData : SkillBehaviorData
{
	public EmoteIndexType emoteIndexType;

	public bool resetToNormal = true;

	public bool separateConfig;

	public EmoteIndexType eyeEmote;

	public EmoteIndexType mouthEmote;

	public override Type runtimeType => typeof(EmoteBehavior);

	public override bool runOnRemote => true;
}
