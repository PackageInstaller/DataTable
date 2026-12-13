using System;

[Serializable]
public class PlayAnimationClip : TimelineClipEx<PlayAnimationBehaviour>
{
	public string clipName;

	public float fadeTime;
}
