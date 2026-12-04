using System.Collections.Generic;

namespace CustomGamePlay;

public abstract class LaserTickBehaviorBase : LaserBehaviorBase
{
	public List<int>? TickParamA;

	public List<int>? TickParamB;

	public List<int>? TickParamC;

	public void SetTickParam(List<int> tickParamA, List<int> tickParamB, List<int> tickParamC)
	{
		TickParamA = tickParamA;
		TickParamB = tickParamB;
		TickParamC = tickParamC;
	}

	public abstract void DoTick();
}
