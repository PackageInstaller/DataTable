using Cinemachine;
using UnityEngine;

[AddComponentMenu("CinemachineOrientation")]
[ExecuteAlways]
public class CinemachineOrientation : CinemachineExtension
{
	[Tooltip("When to apply the adjustment")]
	public CinemachineCore.Stage m_ApplyAfter;

	[Tooltip("Tilt the camera by this much")]
	public float m_Dutch;

	[Tooltip("Multiply the camera fovy by this much")]
	public float m_FovyMultiplier;

	private Camera m_Camera;

	protected override void Awake()
	{
		base.Awake();
		m_Camera = GetComponentInChildren<Camera>();
		if (m_Camera == null)
		{
			Debug.LogWarning("Cinemachine Orientation没找到Camera组件");
		}
	}

	private void Reset()
	{
		m_ApplyAfter = CinemachineCore.Stage.Finalize;
		m_Dutch = 0f;
		m_FovyMultiplier = 1f;
	}

	private void OnValidate()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
	{
		if (stage == m_ApplyAfter)
		{
			LensSettings lens = state.Lens;
			lens.Dutch = m_Dutch;
			if (m_Camera != null)
			{
				lens.FieldOfView = m_FovyMultiplier * m_Camera.fieldOfView;
			}
			else
			{
				lens.FieldOfView *= m_FovyMultiplier;
			}
			state.Lens = lens;
		}
	}

	public CinemachineOrientation()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}
}
