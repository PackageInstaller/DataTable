using System;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

[Serializable]
public class FootAudioInfo
{
	public string boneKey;

	public string audioEventName;

	public string audioEventName_3P = "";

	public bool withTimeline;

	public bool fadeOut;

	public int fadeOutDuration = 300;

	public float maxDistance = 0.1f;
}
