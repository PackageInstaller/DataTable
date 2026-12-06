using System;
using System.Collections.Generic;
using UnityEngine.Playables;

namespace UnityEngine.Timeline;

[Serializable]
[Obsolete("For best performance use PlayableAsset and PlayableBehaviour.")]
public class BasicPlayableBehaviour : ScriptableObject, IPlayableAsset, IPlayableBehaviour
{
	public virtual double duration => PlayableBinding.DefaultDuration;

	public unsafe virtual IEnumerable<PlayableBinding> outputs
	{
		get
		{
			//IL_0002: Invalid comparison between Unknown and F4
			if ((float)/*Error near IL_0004: Stack underflow*/ < ((float[])/*Error near IL_0002: Stack underflow*/)[*(double*)(nint)/*Error near IL_0001: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		}
	}

	public virtual void OnGraphStart(Playable playable)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void OnGraphStop(Playable playable)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void OnPlayableCreate(Playable playable)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void OnPlayableDestroy(Playable playable)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void OnBehaviourPlay(Playable playable, FrameData info)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void OnBehaviourPause(Playable playable, FrameData info)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void PrepareFrame(Playable playable, FrameData info)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public virtual Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<BasicPlayableBehaviour>.Create(graph, this);
	}
}
