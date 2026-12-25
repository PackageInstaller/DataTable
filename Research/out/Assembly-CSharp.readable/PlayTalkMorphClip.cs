using System;

[Serializable]
public class PlayTalkMorphClip : TimelineClipEx<PlayTalkMorphBehaviour>
{
	public bool useSound = true;

	public string RTPCKey;
}
