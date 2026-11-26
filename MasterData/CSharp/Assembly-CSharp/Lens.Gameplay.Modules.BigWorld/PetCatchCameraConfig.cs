using UnityEngine;
using UnityEngine.Serialization;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetCatchCameraConfig : MonoBehaviour
{
	[Range(-2f, 2f)]
	public float VerticaldFixed = -0.15f;

	public Vector3 CameraShoulderOffset;

	public float CameraUpLimit;

	public float CameraDownLimit;

	public float X_SENSITIVE;

	public float Y_SENSITIVE;

	[Range(0f, 1f)]
	public float ScreenCirclePercent = 0.2f;

	[FormerlySerializedAs("ExitLockDuration")]
	public float LockEscapeDuration = 1.5f;

	private PetCatchTacticsManager m_Tastics;

	public void Apply()
	{
		m_Tastics.ApplyConfig();
	}

	public void Init(PetCatchTacticsManager tactics)
	{
		m_Tastics = tactics;
		Apply();
	}
}
