using CSnap.Core;
using UnityEngine;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class PlayerAutoAimDataComponent : BaseComponent
{
	public bool bIsActive;

	public Quaternion CurrentFrameExtraRotation;

	public Quaternion CurrentTargetRotation;

	public uint FocusOneTargetEntityId;

	public override void OnReset()
	{
		bIsActive = false;
		CurrentFrameExtraRotation = Quaternion.identity;
		FocusOneTargetEntityId = 0u;
	}
}
