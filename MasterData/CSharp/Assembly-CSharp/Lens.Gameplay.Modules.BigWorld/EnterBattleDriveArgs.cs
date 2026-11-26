using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class EnterBattleDriveArgs : BaseDriveArgs
{
	public bool isDefaultTimeline;

	public Vector3 timelinePos;

	public Vector3 timelineRot;

	public override void OnReset()
	{
		isDefaultTimeline = true;
		timelinePos = Vector3.zero;
		timelineRot = Vector3.zero;
	}
}
