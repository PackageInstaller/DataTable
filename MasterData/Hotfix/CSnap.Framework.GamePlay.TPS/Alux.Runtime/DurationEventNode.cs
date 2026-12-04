using System;
using UnityEngine;

namespace Alux.Runtime;

public class DurationEventNode : BaseEventNode
{
	[HideInInspector]
	public float length;

	private float durationTime;

	public float Start => durationTime;

	public float End
	{
		get
		{
			return durationTime + length;
		}
		set
		{
			if (value > durationTime)
			{
				length = value - durationTime;
				return;
			}
			length = 0f;
			durationTime = value;
		}
	}

	public override void CopyDeep(BaseEventNode src)
	{
		base.CopyDeep(src);
		DurationEventNode durationEventNode = src as DurationEventNode;
		length = durationEventNode.length;
	}

	public virtual void OnTick(Action action, LineTrack lineTrack, float dtTime)
	{
	}

	public virtual void OnInit()
	{
	}

	public virtual void OnEnter(Action action, LineTrack lineTrack)
	{
	}

	public virtual void OnLoopInvoke(Action action, LineTrack lineTrack)
	{
	}

	public virtual void OnEnd(Action action, LineTrack lineTrack)
	{
	}

	public virtual void OnClose(Action action, LineTrack lineTrack)
	{
	}
}
