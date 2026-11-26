using System;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

[Serializable]
public class AnimatorTimelineAudioGroupInfo
{
	public string id = "";

	public string name = "";

	public int groupCD;

	public string enterAudioEvent = "";

	public int enterCD;

	public string exitAudioEvent = "";

	public int exitCD;
}
