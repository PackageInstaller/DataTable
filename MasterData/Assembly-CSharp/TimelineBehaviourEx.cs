using System;
using UnityEngine.Playables;

[Serializable]
public class TimelineBehaviourEx : PlayableBehaviour
{
	protected TimelineClipEx m_clip;

	public void Init(TimelineClipEx _1)
	{
		m_clip = _1;
		OnInit();
	}

	protected virtual void OnInit()
	{
	}
}
