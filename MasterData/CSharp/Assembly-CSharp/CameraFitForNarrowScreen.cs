using System;
using Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(Camera))]
public class CameraFitForNarrowScreen : MonoBehaviour
{
	[Tooltip("设计稿宽高比(默认 16:9)")]
	public float designAspect = 1.7777778f;

	[Tooltip("最窄宽高比下限(默认 4:3)。屏幕比这个还窄时，垂直 FOV 锁定为该宽高比下算出的值，不再继续放大，避免画面竖向过度拉伸；水平视角则会随屏幕继续变窄而被动收窄。")]
	public float minAspect = 1f;

	[Tooltip("水平偏移(屏幕宽度的比例, 即 NDC 半宽的倍数)。\n这里配置的是\"aspect = 1:1 时\"想要的偏移值, aspect = designAspect 时偏移为 0,\n中间 aspect 在两端之间线性插值 (越窄越接近这个配置值, 越宽越接近 0);\naspect 比 1:1 还窄时不再继续放大, 钳在配置值上限。\n+0.1 = 画面整体向右; -0.1 = 向左。\n通过 off-center 投影矩阵实现, 不动相机位置/旋转, 也不改变 vfov 与水平 FOV。")]
	[Range(-1f, 1f)]
	public float horizontalShift;

	public bool useProjectionMatrixOverride = true;

	private Camera cam;

	private bool m_subscribed;

	public float EffectiveVerticalFov { get; private set; }

	public float EffectiveHorizontalFov { get; private set; }

	private void OnEnable()
	{
		if (cam == null)
		{
			cam = GetComponent<Camera>();
		}
		Subscribe();
		Apply();
	}

	private void OnDisable()
	{
		Unsubscribe();
		if (cam != null)
		{
			cam.ResetProjectionMatrix();
		}
		horizontalShift = 0f;
		minAspect = 1f;
	}

	private void Subscribe()
	{
		if (!m_subscribed)
		{
			CinemachineCore.CameraUpdatedEvent.AddListener(OnCameraUpdated);
			RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
			Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(OnBuiltinPreCull));
			m_subscribed = true;
		}
	}

	private void Unsubscribe()
	{
		if (m_subscribed)
		{
			CinemachineCore.CameraUpdatedEvent.RemoveListener(OnCameraUpdated);
			RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
			Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(OnBuiltinPreCull));
			m_subscribed = false;
		}
	}

	private void OnCameraUpdated(CinemachineBrain brain)
	{
		if (brain.OutputCamera == cam)
		{
			Apply();
		}
	}

	private void OnBeginCameraRendering(ScriptableRenderContext ctx, Camera renderingCam)
	{
		if (renderingCam == cam)
		{
			Apply();
		}
	}

	private void OnBuiltinPreCull(Camera renderingCam)
	{
		if (renderingCam == cam)
		{
			Apply();
		}
	}

	private void Apply()
	{
		if (cam == null)
		{
			cam = GetComponent<Camera>();
		}
		float num = cam.aspect;
		if (num <= 0f)
		{
			num = (float)Screen.width / (float)Screen.height;
		}
		float num2 = (EffectiveVerticalFov = ComputeEffectiveVerticalFov(cam.fieldOfView, num));
		EffectiveHorizontalFov = 2f * Mathf.Atan(Mathf.Tan(num2 * (MathF.PI / 180f) * 0.5f) * num) * 57.29578f;
		float num4 = ComputeEffectiveHorizontalShift(num);
		if (useProjectionMatrixOverride || !Mathf.Approximately(num4, 0f))
		{
			Matrix4x4 projectionMatrix = Matrix4x4.Perspective(num2, num, cam.nearClipPlane, cam.farClipPlane);
			if (!Mathf.Approximately(num4, 0f))
			{
				projectionMatrix.m02 = -2f * num4;
			}
			cam.projectionMatrix = projectionMatrix;
		}
		else
		{
			cam.fieldOfView = num2;
			cam.ResetProjectionMatrix();
		}
	}

	private float ComputeEffectiveHorizontalShift(float currentAspect)
	{
		if (Mathf.Approximately(horizontalShift, 0f))
		{
			return 0f;
		}
		if (currentAspect >= designAspect)
		{
			return 0f;
		}
		if (currentAspect <= 1f)
		{
			return horizontalShift;
		}
		float num = designAspect - 1f;
		if (num <= 0.0001f)
		{
			return horizontalShift;
		}
		float num2 = (designAspect - currentAspect) / num;
		return horizontalShift * num2;
	}

	private float ComputeEffectiveVerticalFov(float vFovAtDesign, float currentAspect)
	{
		if (currentAspect >= designAspect)
		{
			return vFovAtDesign;
		}
		float num = Mathf.Max(currentAspect, Mathf.Max(minAspect, 0.0001f));
		float num2 = 2f * Mathf.Atan(Mathf.Tan(vFovAtDesign * (MathF.PI / 180f) * 0.5f) * designAspect);
		return 2f * Mathf.Atan(Mathf.Tan(num2 * 0.5f) / num) * 57.29578f;
	}

	public static float GetEffectiveVerticalFov(Camera c)
	{
		if (c == null)
		{
			return 0f;
		}
		float m = c.projectionMatrix.m11;
		if (Mathf.Abs(m) < 1E-06f)
		{
			return c.fieldOfView;
		}
		return 2f * Mathf.Atan(1f / m) * 57.29578f;
	}

	public static float GetHorizontalShift(Camera c)
	{
		if (c == null)
		{
			return 0f;
		}
		return -0.5f * c.projectionMatrix.m02;
	}

	private void Reset()
	{
		horizontalShift = 0f;
		minAspect = 1.7777778f;
	}

	public void SetCameraFitForNarrowScreen(float aspect, float shift)
	{
		Reset();
		minAspect = aspect;
		horizontalShift = shift;
		Apply();
	}
}
