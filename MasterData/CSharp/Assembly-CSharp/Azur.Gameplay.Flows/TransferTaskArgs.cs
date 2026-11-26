using UnityEngine;

namespace Azur.Gameplay.Flows;

public class TransferTaskArgs : FlowTaskArgs
{
	public Vector3 transPos;

	public Vector3 transRot;

	public int controlEntityId;

	public override void Reset()
	{
		transRot = Vector3.zero;
		transPos = Vector3.zero;
		controlEntityId = 0;
	}
}
