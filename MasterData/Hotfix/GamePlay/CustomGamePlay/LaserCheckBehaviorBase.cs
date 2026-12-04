using System.Collections.Generic;

namespace CustomGamePlay;

public abstract class LaserCheckBehaviorBase : LaserBehaviorBase
{
	public List<int>? CheckParamA;

	public List<int>? CheckParamB;

	public List<int>? CheckParamC;

	public void SetCheckParam(List<int> checkParamA, List<int> checkParamB, List<int> checkParamC)
	{
		CheckParamA = checkParamA;
		CheckParamB = checkParamB;
		CheckParamC = checkParamC;
	}

	public abstract bool DoCheck();
}
