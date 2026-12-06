using System;
using System.Collections.Generic;

namespace IWanna;

[Serializable]
public class WalkerAnimationProxy
{
	public IWannaWalkerBlackboard Blackboard;

	public IMAJGGLJHOP AnimaStatus = IMAJGGLJHOP.Idle;

	private static Dictionary<IMAJGGLJHOP, WalkerAnimContext> animData;

	public void PADJHECFOCO(IMAJGGLJHOP MAMBHNAGHMB)
	{
		if (!animData.TryGetValue(MAMBHNAGHMB, out var value) || (value.isLoop && AnimaStatus == MAMBHNAGHMB))
		{
			return;
		}
		AnimaStatus = MAMBHNAGHMB;
		try
		{
			Blackboard.spine.PADJHECFOCO(value.animName, value.isLoop);
		}
		catch (Exception)
		{
		}
	}

	public void LPGHBBNLIFA()
	{
		animData = new Dictionary<IMAJGGLJHOP, WalkerAnimContext>();
		animData.Add(IMAJGGLJHOP.Idle, new WalkerAnimContext(IJNCFLMAJLB: true, "wait"));
		animData.Add(IMAJGGLJHOP.Move, new WalkerAnimContext(IJNCFLMAJLB: true, "move"));
		animData.Add(IMAJGGLJHOP.Die, new WalkerAnimContext(IJNCFLMAJLB: false, "die"));
	}
}
