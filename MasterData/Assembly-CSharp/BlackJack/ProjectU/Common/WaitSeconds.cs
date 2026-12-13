using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class WaitSeconds : CustomYieldInstruction
{
	private float _0024yBb;

	public override bool keepWaiting
	{
		get
		{
			_0024yBb -= Time.deltaTime;
			return _0024yBb >= 0f;
		}
	}

	public WaitSeconds(float _1)
	{
		_0024yBb = _1;
	}
}
