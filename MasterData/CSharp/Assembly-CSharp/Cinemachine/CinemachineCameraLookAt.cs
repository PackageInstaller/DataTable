using UnityEngine;

namespace Cinemachine;

[AddComponentMenu("")]
[ExecuteAlways]
[SaveDuringPlay]
public class CinemachineCameraLookAt : CinemachineExtension
{
	[Tooltip("When to apply the offset")]
	public CinemachineCore.Stage m_ApplyAfter = CinemachineCore.Stage.Aim;

	public float m_MaxLimitVAngel = 30f;

	public float m_MinLimitVAngel = -30f;

	private float maxLimitVAngel = 30f;

	private float minLimitVAngel = -30f;

	public float blendTime;

	private float transitionTime;

	protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
	{
		if (stage == m_ApplyAfter && state.HasLookAt && stage > CinemachineCore.Stage.Body)
		{
			if (transitionTime < blendTime)
			{
				transitionTime += Time.deltaTime;
				float t = Mathf.Clamp01(transitionTime / blendTime);
				maxLimitVAngel = Mathf.SmoothStep(maxLimitVAngel, m_MaxLimitVAngel, t);
				minLimitVAngel = Mathf.SmoothStep(minLimitVAngel, m_MinLimitVAngel, t);
			}
			else
			{
				maxLimitVAngel = m_MaxLimitVAngel;
				minLimitVAngel = m_MinLimitVAngel;
				transitionTime = 0f;
				blendTime = 0f;
			}
			Vector3 eulerAngles = state.RawOrientation.eulerAngles;
			float num = eulerAngles.x;
			if (eulerAngles.x > 180f)
			{
				num -= 360f;
			}
			if (num > maxLimitVAngel)
			{
				eulerAngles.x = maxLimitVAngel;
				state.RawOrientation = Quaternion.Euler(eulerAngles);
			}
			else if (num < minLimitVAngel)
			{
				eulerAngles.x = minLimitVAngel;
				state.RawOrientation = Quaternion.Euler(eulerAngles);
			}
		}
	}
}
