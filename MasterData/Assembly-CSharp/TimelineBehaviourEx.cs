using System;
using UnityEngine.Playables;

[Serializable]
public class TimelineBehaviourEx : PlayableBehaviour
{
	protected TimelineClipEx m_clip;

	public void Init(TimelineClipEx p1)
	{
		m_clip = p1;
		OnInit();
	}

	protected virtual void OnInit()
	{
	}
}
