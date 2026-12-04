using UnityEngine;

namespace CSnap.Client;

public class UTCACenterPointPositionParam : UTCAParamBase
{
	public bool isReset;

	public Vector3 uiPosition;

	public override void Reset()
	{
		isReset = false;
		uiPosition = Vector3.zero;
		base.Reset();
	}
}
