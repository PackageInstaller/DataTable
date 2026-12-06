using System;
using UnityEngine.Playables;

[Serializable]
public class BarrackFrameMessageBehaviour : PlayableBehaviour
{
	public uint StartEventId;

	public uint StopEventId;

	public override void OnBehaviourPause(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		LHKOAPGFNGG();
	}

	public override void OnBehaviourPlay(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		JEEEBGNFKLB();
	}

	public virtual void LHKOAPGFNGG()
	{
		if (StopEventId != 0)
		{
			new DNJBEJGCEKM(StopEventId, this, null).LOICCCNFFCA();
		}
	}

	public virtual void JEEEBGNFKLB()
	{
		if (StartEventId != 0)
		{
			new DNJBEJGCEKM(StartEventId, this, null).LOICCCNFFCA();
		}
	}
}
