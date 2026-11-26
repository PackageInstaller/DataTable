using System.Reflection;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering.Azur;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class LPetBoxCamera : MonoBehaviour
{
	public Camera petCamera;

	public Transform sceneBgBoard;

	public Material material;

	private RenderTexture m_renderTexture;

	private bool init;

	private float m_ratio;

	public void OnEnable()
	{
	}

	public void OnDisable()
	{
	}

	public void LateUpdate()
	{
		UniversalAdditionalCameraData component = petCamera.GetComponent<UniversalAdditionalCameraData>();
		if ((bool)component && !component.cameraStack.Contains(CameraManager.uiCamera))
		{
			component.cameraStack.Add(CameraManager.uiCamera);
		}
		if (!init)
		{
			if (m_renderTexture == null && (bool)material)
			{
				UpdateStaticBlur();
			}
			petCamera.enabled = false;
			petCamera.enabled = true;
			ResetSacle();
			init = true;
		}
	}

	public void UpdateStaticBlur()
	{
		ClearRenderTexture();
		Camera mainCamera = CameraManager.mainCamera;
		if (!(mainCamera == null))
		{
			if (m_renderTexture == null)
			{
				int pixelWidth = mainCamera.pixelWidth;
				int pixelHeight = mainCamera.pixelHeight;
				m_renderTexture = RenderTexture.GetTemporary(pixelWidth, pixelHeight, 24, GraphicsFormat.B10G11R11_UFloatPack32);
			}
			UniversalAdditionalCameraData component = mainCamera.GetComponent<UniversalAdditionalCameraData>();
			typeof(ScriptableRenderer).GetProperty("rendererFeatures", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(component.scriptableRenderer);
			RenderTexture targetTexture = mainCamera.targetTexture;
			mainCamera.targetTexture = m_renderTexture;
			mainCamera.Render();
			if (material != null)
			{
				material.SetTexture("_MainTex", m_renderTexture);
			}
			mainCamera.targetTexture = targetTexture;
		}
	}

	public float GetRatio()
	{
		if (m_ratio == 0f)
		{
			CanvasScaler component = GameObject.Find("[UI Root]").GetComponent<CanvasScaler>();
			m_ratio = component.referenceResolution.x / component.referenceResolution.y;
		}
		return m_ratio;
	}

	public void ResetSacle()
	{
		float num = petCamera.orthographicSize / 4f;
		float num2 = (float)Screen.width / (float)Screen.height;
		float ratio = GetRatio();
		if (num2 > ratio)
		{
			num *= num2 / ratio;
		}
		Vector3 localScale = new Vector3(num, num / num2, 1f);
		sceneBgBoard.localScale = localScale;
	}

	public void ClearRenderTexture()
	{
		if (m_renderTexture != null)
		{
			RenderTexture.ReleaseTemporary(m_renderTexture);
			m_renderTexture = null;
		}
	}

	public void OnDestroy()
	{
		ClearRenderTexture();
	}
}
