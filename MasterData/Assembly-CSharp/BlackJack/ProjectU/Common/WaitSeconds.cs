using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class WaitSeconds : CustomYieldInstruction
{
	private float _0024Cab;

	public override bool keepWaiting
	{
		get
		{
			_0024Cab -= Time.deltaTime;
			return _0024Cab >= 0f;
		}
	}

	public WaitSeconds(float _1)
	{
		_0024Cab = _1;
	}
}
