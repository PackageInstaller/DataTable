using Cinemachine;
using UnityEngine;
using UnityEngine.Serialization;

namespace Lens.Gameplay.Tools;

[ExecuteAlways]
[DisallowMultipleComponent]
public class CustomCart : MonoBehaviour
{
	[Tooltip("The path to follow")]
	public CinemachinePathBase Path;

	[Tooltip("When to move the cart, if Velocity is non-zero")]
	public UpdateMethod UpdateMethod;

	public CustomRotationType CustomRotationType;

	[Tooltip("How to interpret the Path Position.  If set to Path Units, values are as follows: 0 represents the first waypoint on the path, 1 is the second, and so on.  Values in-between are points on the path in between the waypoints.  If set to Distance, then Path Position represents distance along the path.")]
	public CinemachinePathBase.PositionUnits PositionUnits = CinemachinePathBase.PositionUnits.Distance;

	[Tooltip("Move the cart with this speed along the path.  The value is interpreted according to the Position Units setting.")]
	[FormerlySerializedAs("m_Velocity")]
	public float Speed;

	[Tooltip("The position along the path at which the cart will be placed.  This can be animated directly or, if the velocity is non-zero, will be updated automatically.  The value is interpreted according to the Position Units setting.")]
	[FormerlySerializedAs("m_CurrentDistance")]
	public float Position;

	private void FixedUpdate()
	{
		if (UpdateMethod == UpdateMethod.FixedUpdate)
		{
			SetCartPosition(Position + Speed * Time.deltaTime);
		}
	}

	private void Update()
	{
		float num = (Application.isPlaying ? Speed : 0f);
		if (UpdateMethod == UpdateMethod.Update)
		{
			SetCartPosition(Position + num * Time.deltaTime);
		}
	}

	private void LateUpdate()
	{
		if (!Application.isPlaying)
		{
			SetCartPosition(Position);
		}
		else if (UpdateMethod == UpdateMethod.LateUpdate)
		{
			SetCartPosition(Position + Speed * Time.deltaTime);
		}
	}

	private void SetCartPosition(float distanceAlongPath)
	{
		if (Path != null)
		{
			Position = Path.StandardizeUnit(distanceAlongPath, PositionUnits);
			transform.position = Path.EvaluatePositionAtUnit(Position, PositionUnits);
			if (CustomRotationType == CustomRotationType.FollowPath)
			{
				transform.rotation = Path.EvaluateOrientationAtUnit(Position, PositionUnits);
			}
		}
	}
}
