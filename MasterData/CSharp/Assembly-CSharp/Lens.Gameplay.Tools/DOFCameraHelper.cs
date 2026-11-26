using System;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

[ExecuteAlways]
public class DOFCameraHelper : MonoBehaviour
{
	public enum UpdateMode
	{
		Update,
		LateUpdate
	}

	[Header("Focus Settings")]
	[Tooltip("The world-space focus point")]
	public Vector3 focusPoint = Vector3.zero;

	[Tooltip("The computed focus distance from camera to focus point")]
	public float focusDistance = 10f;

	[Tooltip("Volume profile containing DOF settings")]
	public VolumeProfile volumeProfile;

	[Tooltip("Update mode for DOF parameters")]
	public UpdateMode updateMode = UpdateMode.LateUpdate;

	[Tooltip("Tracking target - camera will follow this object")]
	public Transform trackingTarget;

	[Tooltip("Enable camera tracking")]
	public bool enableTracking;

	[Tooltip("Tracking speed (0 = instant)")]
	public float trackingSpeed = 5f;

	[Tooltip("Tracking offset from target position")]
	public Vector3 trackingOffset = Vector3.zero;

	[Header("DOF Mode")]
	public DepthOfFieldMode dofMode = DepthOfFieldMode.Bokeh;

	[Header("Auto DOF Settings")]
	[Tooltip("Enable auto DOF parameter calculation based on focus distance")]
	public bool autoSetDOF = true;

	[Tooltip("F-Stop value used for auto DOF calculation (lower = more blur)")]
	[Range(1f, 22f)]
	public float fStop = 5.6f;

	[Tooltip("Field of View in degrees - focal length is derived from this")]
	[Range(1f, 120f)]
	public float fov = 60f;

	[Tooltip("Sensor size in mm (full frame = 36mm width)")]
	public float sensorSize = 36f;

	[Tooltip("Circle of Confusion size in mm (typically 0.03mm for full frame)")]
	public float cocSize = 0.03f;

	[Tooltip("Near blur spread factor relative to focus distance")]
	[Range(0.01f, 1f)]
	public float nearSpread = 0.3f;

	[Tooltip("Far blur spread factor relative to focus distance")]
	[Range(0.01f, 2f)]
	public float farSpread = 1f;

	[Header("Manjuu Parameters")]
	[Range(0f, 150f)]
	public float manjuuGaussianStart = 1f;

	[Range(0f, 150f)]
	public float manjuuGaussianEnd = 30f;

	[Range(0.01f, 3f)]
	public float manjuuGaussianMaxRadius = 1f;

	public bool manjuuEnableAdvanceParam;

	[Range(1f, 3f)]
	public int manjuuIterNum = 2;

	[Range(0.01f, 100f)]
	public float manjuuTransit = 1f;

	[Header("Bokeh Parameters")]
	[Range(0f, 100f)]
	public float bokehFocusDistance = 10f;

	[Range(1f, 64f)]
	public float bokehAperture = 10f;

	[Range(1f, 300f)]
	public float bokehFocalLength = 10f;

	[Range(3f, 9f)]
	public int bokehBladeCount = 5;

	[Range(0f, 1f)]
	public float bokehBladeCurvature = 1f;

	[Range(-180f, 180f)]
	public float bokehBladeRotation;

	[Header("HDRP Physical Camera Parameters")]
	[Range(1f, 300f)]
	public float hdrpPhysicalFocalLength = 50f;

	[Range(1f, 64f)]
	public float hdrpPhysicalAperture = 5.6f;

	[Range(0f, 100f)]
	public float hdrpPhysicalFocusDistance = 10f;

	[Range(3f, 9f)]
	public int hdrpPhysicalBladeCount = 5;

	[Range(0f, 1f)]
	public float hdrpPhysicalBladeCurvature = 1f;

	[Range(0f, 8f)]
	public float hdrpPhysicalNearMaxBlur = 4f;

	[Range(0f, 16f)]
	public float hdrpPhysicalFarMaxBlur = 8f;

	[Header("HDRP Manual Ranges Parameters")]
	public float hdrpManualNearFocusStart;

	public float hdrpManualNearFocusEnd = 5f;

	public float hdrpManualFarFocusStart = 10f;

	public float hdrpManualFarFocusEnd = 20f;

	[Range(0f, 8f)]
	public float hdrpManualNearMaxBlur = 4f;

	[Range(0f, 16f)]
	public float hdrpManualFarMaxBlur = 8f;

	[Header("Depth Sampling")]
	[Tooltip("Number of depth samples around focus point for averaging")]
	[Range(1f, 32f)]
	public int depthSampleCount = 9;

	[Tooltip("Radius around the focus point for depth sampling")]
	[Range(0.01f, 5f)]
	public float depthSampleRadius = 0.5f;

	[Tooltip("Show debug visualization in SceneView")]
	public bool showDebugGizmos = true;

	private Camera m_Camera;

	private DepthOfField m_DepthOfField;

	private float m_SampledFocusDistance;

	public Camera Camera => m_Camera;

	public float focalLengthFromFOV => sensorSize / (2f * Mathf.Tan(fov * 0.5f * (MathF.PI / 180f)));

	private void OnEnable()
	{
		m_Camera = GetComponent<Camera>();
		if (m_Camera == null)
		{
			m_Camera = Camera.main;
		}
		UpdateDofVolume();
	}

	private void Update()
	{
		if (updateMode == UpdateMode.Update)
		{
			UpdateDOFParameters();
		}
	}

	private void LateUpdate()
	{
		if (updateMode == UpdateMode.LateUpdate)
		{
			UpdateDOFParameters();
		}
	}

	public void UpdateDofVolume()
	{
		if (volumeProfile != null)
		{
			volumeProfile.TryGet<DepthOfField>(out m_DepthOfField);
		}
	}

	public void UpdateDOFParameters()
	{
		if (!(m_Camera == null) && !(m_DepthOfField == null))
		{
			UpdateTracking();
			UpdateFocusDistance();
			if (autoSetDOF)
			{
				AutoSetDOFParameters();
			}
			ApplyDOF();
		}
	}

	public void SetFocusPoint(Vector3 worldPosition)
	{
		focusPoint = worldPosition;
		UpdateFocusDistance();
	}

	public void UpdateFocusDistance()
	{
		if (!(m_Camera == null))
		{
			float num = Vector3.Distance(m_Camera.transform.position, focusPoint);
			focusDistance = num;
		}
	}

	private void UpdateTracking()
	{
		if (enableTracking && !(trackingTarget == null))
		{
			Vector3 vector = trackingTarget.position + trackingOffset;
			if (trackingSpeed <= 0f)
			{
				m_Camera.transform.position = vector;
			}
			else
			{
				m_Camera.transform.position = Vector3.Lerp(m_Camera.transform.position, vector, Time.deltaTime * trackingSpeed);
			}
			focusPoint = trackingTarget.position;
		}
	}

	public void SetTrackingTarget(Transform target)
	{
		trackingTarget = target;
		enableTracking = target != null;
	}

	public void StopTracking()
	{
		enableTracking = false;
		trackingTarget = null;
	}

	public void AutoSetDOFParameters()
	{
		if (!(focusDistance <= 0f))
		{
			float num = focalLengthFromFOV / 1000f;
			float num2 = cocSize / 1000f;
			float num3 = num * num / (fStop * num2) + num;
			float b = num3 * focusDistance / (num3 + (focusDistance - num));
			float num4 = num3 - (focusDistance - num);
			float b2 = ((!(num4 <= 0f)) ? (num3 * focusDistance / num4) : (focusDistance * 2f));
			b = Mathf.Max(0.01f, b);
			b2 = Mathf.Max(b + 0.01f, b2);
			ApplyAutoParameters(b, b2);
		}
	}

	private void ApplyAutoParameters(float nearLimit, float farLimit)
	{
		float num = focusDistance - nearLimit;
		float num2 = farLimit - focusDistance;
		manjuuGaussianStart = Mathf.Max(0f, nearLimit);
		manjuuGaussianEnd = Mathf.Min(150f, farLimit);
		manjuuGaussianMaxRadius = Mathf.Clamp(fStop / 5.6f, 0.01f, 3f);
		if (num2 > 5f)
		{
			manjuuEnableAdvanceParam = true;
			manjuuTransit = Mathf.Min(Mathf.Max(num, num2) / 2f, 100f);
		}
		bokehFocusDistance = focusDistance;
		bokehAperture = fStop;
		bokehFocalLength = focalLengthFromFOV;
		hdrpPhysicalFocusDistance = focusDistance;
		hdrpPhysicalAperture = fStop;
		hdrpPhysicalFocalLength = focalLengthFromFOV;
		float num3 = Mathf.Max(0.1f, focalLengthFromFOV / 50f * (5.6f / fStop));
		hdrpPhysicalNearMaxBlur = Mathf.Clamp(4f * num3, 0f, 8f);
		hdrpPhysicalFarMaxBlur = Mathf.Clamp(8f * num3, 0f, 16f);
		hdrpManualNearFocusStart = Mathf.Max(0f, nearLimit - num * 0.5f);
		hdrpManualNearFocusEnd = Mathf.Max(hdrpManualNearFocusStart + 0.001f, nearLimit);
		hdrpManualFarFocusStart = Mathf.Max(hdrpManualNearFocusEnd + 0.001f, focusDistance + num2 * nearSpread);
		hdrpManualFarFocusEnd = Mathf.Max(hdrpManualFarFocusStart + 0.001f, farLimit + num2 * farSpread);
		hdrpManualNearMaxBlur = hdrpPhysicalNearMaxBlur;
		hdrpManualFarMaxBlur = hdrpPhysicalFarMaxBlur;
	}

	private void ApplyDOF()
	{
		if (!(m_DepthOfField == null))
		{
			m_DepthOfField.active = true;
			m_DepthOfField.mode.overrideState = true;
			m_DepthOfField.mode.value = dofMode;
			switch (dofMode)
			{
			case DepthOfFieldMode.Manjuu:
				ApplyManjuu();
				break;
			case DepthOfFieldMode.Bokeh:
				ApplyBokeh();
				break;
			case DepthOfFieldMode.HDRPPhysicalCamera:
				ApplyHDRPPhysicalCamera();
				break;
			case DepthOfFieldMode.HDRPManualRanges:
				ApplyHDRPManualRanges();
				break;
			}
		}
	}

	private void ApplyManjuu()
	{
		m_DepthOfField.gaussianStart.overrideState = true;
		m_DepthOfField.gaussianStart.value = manjuuGaussianStart;
		m_DepthOfField.gaussianEnd.overrideState = true;
		m_DepthOfField.gaussianEnd.value = manjuuGaussianEnd;
		m_DepthOfField.gaussianMaxRadius.overrideState = true;
		m_DepthOfField.gaussianMaxRadius.value = manjuuGaussianMaxRadius;
		m_DepthOfField.highQualitySampling.overrideState = true;
		m_DepthOfField.highQualitySampling.value = false;
		m_DepthOfField.iterNum.overrideState = true;
		m_DepthOfField.iterNum.value = manjuuIterNum;
		m_DepthOfField.transit.overrideState = true;
		m_DepthOfField.transit.value = manjuuTransit;
		float num = manjuuGaussianStart - Mathf.Max(0f, manjuuGaussianStart - 5f);
		float num2 = 5f;
		m_DepthOfField.nearFocusStart.overrideState = true;
		m_DepthOfField.nearFocusStart.value = manjuuGaussianStart - num;
		m_DepthOfField.nearFocusEnd.overrideState = true;
		m_DepthOfField.nearFocusEnd.value = manjuuGaussianStart;
		m_DepthOfField.farFocusStart.overrideState = true;
		m_DepthOfField.farFocusStart.value = manjuuGaussianEnd;
		m_DepthOfField.farFocusEnd.overrideState = true;
		m_DepthOfField.farFocusEnd.value = manjuuGaussianEnd + num2;
	}

	private void ApplyBokeh()
	{
		m_DepthOfField.focusDistance.overrideState = true;
		m_DepthOfField.focusDistance.value = bokehFocusDistance;
		m_DepthOfField.aperture.overrideState = true;
		m_DepthOfField.aperture.value = bokehAperture;
		m_DepthOfField.focalLength.overrideState = true;
		m_DepthOfField.focalLength.value = bokehFocalLength;
		m_DepthOfField.bladeCount.overrideState = true;
		m_DepthOfField.bladeCount.value = bokehBladeCount;
		m_DepthOfField.bladeCurvature.overrideState = true;
		m_DepthOfField.bladeCurvature.value = bokehBladeCurvature;
		m_DepthOfField.bladeRotation.overrideState = true;
		m_DepthOfField.bladeRotation.value = bokehBladeRotation;
		m_DepthOfField.gaussianStart.overrideState = true;
		m_DepthOfField.gaussianStart.value = manjuuGaussianStart;
		m_DepthOfField.gaussianEnd.overrideState = true;
		m_DepthOfField.gaussianEnd.value = manjuuGaussianEnd;
		m_DepthOfField.gaussianMaxRadius.overrideState = true;
		m_DepthOfField.gaussianMaxRadius.value = manjuuGaussianMaxRadius;
		m_DepthOfField.highQualitySampling.overrideState = true;
		m_DepthOfField.highQualitySampling.value = false;
		m_DepthOfField.transit.overrideState = true;
		m_DepthOfField.transit.value = manjuuTransit;
		m_DepthOfField.iterNum.overrideState = true;
		m_DepthOfField.iterNum.value = manjuuIterNum;
		m_DepthOfField.nearFocusStart.overrideState = true;
		m_DepthOfField.nearFocusStart.value = hdrpManualNearFocusStart;
		m_DepthOfField.nearFocusEnd.overrideState = true;
		m_DepthOfField.nearFocusEnd.value = hdrpManualNearFocusEnd;
		m_DepthOfField.farFocusStart.overrideState = true;
		m_DepthOfField.farFocusStart.value = hdrpManualFarFocusStart;
		m_DepthOfField.farFocusEnd.overrideState = true;
		m_DepthOfField.farFocusEnd.value = hdrpManualFarFocusEnd;
		m_DepthOfField.nearMaxBlur.overrideState = true;
		m_DepthOfField.nearMaxBlur.value = hdrpManualNearMaxBlur;
		m_DepthOfField.farMaxBlur.overrideState = true;
		m_DepthOfField.farMaxBlur.value = hdrpManualFarMaxBlur;
	}

	private void ApplyHDRPPhysicalCamera()
	{
		m_DepthOfField.focalLength.overrideState = true;
		m_DepthOfField.focalLength.value = hdrpPhysicalFocalLength;
		m_DepthOfField.aperture.overrideState = true;
		m_DepthOfField.aperture.value = hdrpPhysicalAperture;
		m_DepthOfField.focusDistance.overrideState = true;
		m_DepthOfField.focusDistance.value = hdrpPhysicalFocusDistance;
		m_DepthOfField.bladeCount.overrideState = true;
		m_DepthOfField.bladeCount.value = hdrpPhysicalBladeCount;
		m_DepthOfField.bladeCurvature.overrideState = true;
		m_DepthOfField.bladeCurvature.value = hdrpPhysicalBladeCurvature;
		m_DepthOfField.nearMaxBlur.overrideState = true;
		m_DepthOfField.nearMaxBlur.value = hdrpPhysicalNearMaxBlur;
		m_DepthOfField.farMaxBlur.overrideState = true;
		m_DepthOfField.farMaxBlur.value = hdrpPhysicalFarMaxBlur;
	}

	private void ApplyHDRPManualRanges()
	{
		m_DepthOfField.nearFocusStart.overrideState = true;
		m_DepthOfField.nearFocusStart.value = hdrpManualNearFocusStart;
		m_DepthOfField.nearFocusEnd.overrideState = true;
		m_DepthOfField.nearFocusEnd.value = hdrpManualNearFocusEnd;
		m_DepthOfField.farFocusStart.overrideState = true;
		m_DepthOfField.farFocusStart.value = hdrpManualFarFocusStart;
		m_DepthOfField.farFocusEnd.overrideState = true;
		m_DepthOfField.farFocusEnd.value = hdrpManualFarFocusEnd;
		m_DepthOfField.nearMaxBlur.overrideState = true;
		m_DepthOfField.nearMaxBlur.value = hdrpManualNearMaxBlur;
		m_DepthOfField.farMaxBlur.overrideState = true;
		m_DepthOfField.farMaxBlur.value = hdrpManualFarMaxBlur;
		m_DepthOfField.gaussianStart.overrideState = true;
		m_DepthOfField.gaussianStart.value = hdrpManualNearFocusEnd;
		m_DepthOfField.gaussianEnd.overrideState = true;
		m_DepthOfField.gaussianEnd.value = hdrpManualFarFocusStart;
	}

	private void OnDrawGizmos()
	{
		if (!showDebugGizmos)
		{
			return;
		}
		Camera camera = ((m_Camera != null) ? m_Camera : Camera.main);
		if (!(camera == null))
		{
			float radius = Mathf.Max(0.05f, Vector3.Distance(camera.transform.position, focusPoint) * 0.02f);
			if (trackingTarget != null && enableTracking)
			{
				Gizmos.color = Color.green;
				Gizmos.DrawLine(camera.transform.position, trackingTarget.position);
				Gizmos.DrawWireSphere(trackingTarget.position, radius);
			}
			else
			{
				Gizmos.color = Color.yellow;
				Gizmos.DrawLine(camera.transform.position, focusPoint);
				Gizmos.DrawWireSphere(focusPoint, radius);
			}
			DrawDOFVisualization(camera);
		}
	}

	private void DrawDOFVisualization(Camera cam)
	{
		if (!(cam == null))
		{
			Vector3 position = cam.transform.position;
			Vector3 forward = cam.transform.forward;
			switch (dofMode)
			{
			case DepthOfFieldMode.Manjuu:
				DrawRangeVisualization(cam, position, forward, manjuuGaussianStart, manjuuGaussianEnd, Color.magenta);
				break;
			case DepthOfFieldMode.Bokeh:
				DrawRangeVisualization(cam, position, forward, bokehFocusDistance - bokehFocusDistance * nearSpread, bokehFocusDistance + bokehFocusDistance * farSpread, Color.blue);
				break;
			case DepthOfFieldMode.HDRPPhysicalCamera:
				DrawRangeVisualization(cam, position, forward, hdrpPhysicalFocusDistance - hdrpPhysicalFocusDistance * nearSpread, hdrpPhysicalFocusDistance + hdrpPhysicalFocusDistance * farSpread, Color.cyan);
				break;
			case DepthOfFieldMode.HDRPManualRanges:
				DrawManualRangesVisualization(cam, position, forward);
				break;
			}
		}
	}

	private void DrawRangeVisualization(Camera cam, Vector3 camPos, Vector3 camForward, float nearStart, float farEnd, Color color)
	{
		DrawDepthPlane(cam, nearStart, color * 0.5f);
		DrawDepthPlane(cam, farEnd, color * 0.5f);
		DrawDepthPlane(cam, focusDistance, color);
	}

	private void DrawManualRangesVisualization(Camera cam, Vector3 camPos, Vector3 camForward)
	{
		DrawDepthPlane(cam, hdrpManualNearFocusStart, Color.red * 0.5f);
		DrawDepthPlane(cam, hdrpManualNearFocusEnd, Color.red);
		DrawDepthPlane(cam, hdrpManualFarFocusStart, Color.blue);
		DrawDepthPlane(cam, hdrpManualFarFocusEnd, Color.blue * 0.5f);
		DrawDepthPlane(cam, hdrpManualNearFocusEnd, Color.green);
		DrawDepthPlane(cam, hdrpManualFarFocusStart, Color.green);
	}

	private static void GetFrustumSizeAtDistance(Camera cam, float distance, out float halfHeight, out float halfWidth)
	{
		if (cam.orthographic)
		{
			halfHeight = cam.orthographicSize;
		}
		else
		{
			halfHeight = distance * Mathf.Tan(cam.fieldOfView * 0.5f * (MathF.PI / 180f));
		}
		halfWidth = halfHeight * cam.aspect;
	}

	private void DrawDepthPlane(Camera cam, float distance, Color color)
	{
		if (!(distance <= 0f))
		{
			GetFrustumSizeAtDistance(cam, distance, out var halfHeight, out var halfWidth);
			Vector3 position = cam.transform.position;
			Vector3 forward = cam.transform.forward;
			Vector3 right = cam.transform.right;
			Vector3 up = cam.transform.up;
			Vector3 vector = position + forward * distance;
			Gizmos.color = color;
			Vector3 vector2 = vector - right * halfWidth + up * halfHeight;
			Vector3 vector3 = vector + right * halfWidth + up * halfHeight;
			Vector3 vector4 = vector - right * halfWidth - up * halfHeight;
			Vector3 vector5 = vector + right * halfWidth - up * halfHeight;
			Gizmos.DrawLine(vector2, vector3);
			Gizmos.DrawLine(vector3, vector5);
			Gizmos.DrawLine(vector5, vector4);
			Gizmos.DrawLine(vector4, vector2);
			Gizmos.DrawLine(vector4, vector3);
			Gizmos.DrawLine(vector5, vector2);
		}
	}

	public static Vector3 ClampToFrustum(Camera cam, Vector3 worldPoint)
	{
		if (cam == null)
		{
			return worldPoint;
		}
		Vector3 vector = cam.transform.InverseTransformPoint(worldPoint);
		float z = vector.z;
		z = Mathf.Clamp(z, cam.nearClipPlane, cam.farClipPlane);
		GetFrustumSizeAtDistance(cam, z, out var halfHeight, out var halfWidth);
		float x = Mathf.Clamp(vector.x, 0f - halfWidth, halfWidth);
		float y = Mathf.Clamp(vector.y, 0f - halfHeight, halfHeight);
		return cam.transform.TransformPoint(new Vector3(x, y, z));
	}
}
