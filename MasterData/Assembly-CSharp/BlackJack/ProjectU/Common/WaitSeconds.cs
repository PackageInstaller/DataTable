using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class WaitSeconds : CustomYieldInstruction
{
	private float _0024Vcb;

	public override bool keepWaiting
	{
		get
		{
			_0024Vcb -= Time.deltaTime;
			return _0024Vcb >= 0f;
		}
	}

	public WaitSeconds(float p1)
	{
		_0024Vcb = p1;
	}
}
