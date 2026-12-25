using System;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FixedCamera : ManualCamera
{
	private CameraConditionShake m_cameraShake;

	public FixedCamera(GameObject p1)
		: base(p1)
	{
	}

	public override void Initialize()
	{
		base.Initialize();
		float fieldOfView = m_virtualCamera.m_Lens.FieldOfView;
		float num = 1.7777778f;
		float num2 = fieldOfView * ((float)Math.PI / 180f);
		float num3 = 2f * Mathf.Atan(Mathf.Tan(num2 / 2f) * num);
		float num4 = (float)Screen.width / (float)Screen.height;
		float num5 = Mathf.Tan(num3 / 2f);
		float b = 2f * Mathf.Atan(num5 / num4) * 57.29578f;
		float fieldOfView2 = Mathf.Max(Mathf.Min(Mathf.Max(fieldOfView, 40f), b), fieldOfView);
		m_virtualCamera.m_Lens.FieldOfView = fieldOfView2;
		m_cameraShake = m_root.GetComponent<CameraConditionShake>();
	}

	public override void Tick(float p1)
	{
		UpdateTouch(p1);
		if (MainCamera != null)
		{
			AudioPlayUtility.Set3DListener(MainCamera.transform.position, MainCamera.transform.rotation);
		}
	}

	public override void Enable()
	{
		m_root.SetActiveSafely(p2: true);
	}

	public override void Disable()
	{
		m_root.SetActiveSafely(p2: false);
	}

	public override void UpdateCameraNoise()
	{
		if (null != m_cameraShake)
		{
			m_cameraShake.UpdateNoise();
		}
	}
}
