using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.ShatteredPlatform;

public class ShatteredPlatformCameraConfig : MonoBehaviour
{
	public Vector3 CameraShoulderOffset;

	public float CameraUpLimit;

	public float CameraDownLimit;

	public float XSensitive;

	public float YSensitive;

	public float TurnLeftLimit;

	public float TurnRightLimit;

	[Range(0f, 1f)]
	public float ScreenCircleRatio = 0.2f;

	[Range(0f, 1f)]
	public float characterHeightWeight;

	public float LockEscapeDuration = 1.5f;

	private ShatteredPlatformTacticsManager m_Tastics;

	public void Apply()
	{
		m_Tastics.ApplyConfig();
	}

	public void Init(ShatteredPlatformTacticsManager tactics, Vector3 cameraOffset)
	{
		m_Tastics = tactics;
		if (cameraOffset != Vector3.zero)
		{
			CameraShoulderOffset = cameraOffset;
		}
		Apply();
	}
}
