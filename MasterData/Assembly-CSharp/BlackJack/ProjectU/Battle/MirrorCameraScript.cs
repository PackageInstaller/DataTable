using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class MirrorCameraScript : MonoBehaviour
{
	public GameObject m_mMirrorObject;

	private Renderer m_mirrorRenderer;

	private Material m_mirrorMaterial;

	private MirrorScript m_mirrorScript;

	private Camera m_cameraObject;

	private RenderTexture m_reflectionTexture;

	private Matrix4x4 m_reflectionMatrix;

	private int m_oldReflectionTextureSize;

	private static bool m_renderingMirror;

	private void Awake()
	{
		m_mirrorScript = GetComponentInParent<MirrorScript>();
		m_cameraObject = GetComponent<Camera>();
		if (m_mirrorScript.m_addFlareLayer)
		{
			m_cameraObject.gameObject.AddComponent<FlareLayer>();
		}
		m_mirrorRenderer = m_mMirrorObject.GetComponent<Renderer>();
		if (Application.isPlaying)
		{
			Material[] sharedMaterials = m_mirrorRenderer.sharedMaterials;
			foreach (Material material in sharedMaterials)
			{
				if (material.name == "MirrorMaterial")
				{
					m_mirrorRenderer.sharedMaterial = material;
					break;
				}
			}
		}
		m_mirrorMaterial = m_mirrorRenderer.sharedMaterial;
		CreateRenderTexture();
	}

	private void CreateRenderTexture()
	{
		if (m_reflectionTexture == null || m_oldReflectionTextureSize != m_mirrorScript.m_textureSize)
		{
			if ((bool)m_reflectionTexture)
			{
				Object.DestroyImmediate(m_reflectionTexture);
			}
			m_reflectionTexture = new RenderTexture(m_mirrorScript.m_textureSize, m_mirrorScript.m_textureSize, 16);
			m_reflectionTexture.filterMode = FilterMode.Bilinear;
			m_reflectionTexture.antiAliasing = 1;
			m_reflectionTexture.name = "MirrorRenderTexture_" + GetInstanceID();
			m_reflectionTexture.hideFlags = HideFlags.HideAndDontSave;
			m_reflectionTexture.autoGenerateMips = false;
			m_reflectionTexture.wrapMode = TextureWrapMode.Clamp;
			m_mirrorMaterial.SetTexture("_MainTex", m_reflectionTexture);
			m_oldReflectionTextureSize = m_mirrorScript.m_textureSize;
		}
		if (m_cameraObject.targetTexture != m_reflectionTexture)
		{
			m_cameraObject.targetTexture = m_reflectionTexture;
		}
	}

	private void Update()
	{
		if (!(Camera.current == Camera.main))
		{
			CreateRenderTexture();
		}
	}

	private void UpdateCameraProperties(Camera p1, Camera p2)
	{
		p2.clearFlags = p1.clearFlags;
		p2.backgroundColor = p1.backgroundColor;
		if (p1.clearFlags == CameraClearFlags.Skybox)
		{
			Skybox component = p1.GetComponent<Skybox>();
			Skybox component2 = p2.GetComponent<Skybox>();
			if (!component || !component.material)
			{
				if (component2 != null)
				{
					component2.enabled = false;
				}
			}
			else if (component2 != null)
			{
				component2.enabled = true;
				component2.material = component.material;
			}
		}
		p2.orthographic = p1.orthographic;
		p2.orthographicSize = p1.orthographicSize;
		if (m_mirrorScript.m_aspectRatio > 0f)
		{
			p2.aspect = m_mirrorScript.m_aspectRatio;
		}
		else
		{
			p2.aspect = p1.aspect;
		}
		p2.renderingPath = p1.renderingPath;
	}

	internal void RenderMirror()
	{
		Camera current;
		if (m_renderingMirror || !enabled || (current = Camera.current) == null || m_mirrorRenderer == null || m_mirrorMaterial == null || !m_mirrorRenderer.enabled)
		{
			return;
		}
		m_renderingMirror = true;
		int pixelLightCount = QualitySettings.pixelLightCount;
		if (QualitySettings.pixelLightCount != m_mirrorScript.m_maximumPerPixelLights)
		{
			QualitySettings.pixelLightCount = m_mirrorScript.m_maximumPerPixelLights;
		}
		try
		{
			UpdateCameraProperties(current, m_cameraObject);
			if (m_mirrorScript.m_mirrorRecursion)
			{
				m_mirrorMaterial.EnableKeyword("MIRROR_RECURSION");
				m_cameraObject.ResetWorldToCameraMatrix();
				m_cameraObject.ResetProjectionMatrix();
				m_cameraObject.projectionMatrix *= Matrix4x4.Scale(new Vector3(-1f, 1f, 1f));
				m_cameraObject.cullingMask = -17 & m_mirrorScript.m_reflectLayers.value;
				GL.invertCulling = true;
				m_cameraObject.Render();
				GL.invertCulling = false;
				return;
			}
			m_mirrorMaterial.DisableKeyword("MIRROR_RECURSION");
			Vector3 p = transform.position;
			Vector3 p2 = (m_mirrorScript.m_normalIsForward ? transform.forward : transform.up);
			float w = 0f - Vector3.Dot(p2, p) - m_mirrorScript.m_clipPlaneOffset;
			Vector4 p3 = new Vector4(p2.x, p2.y, p2.z, w);
			CalculateReflectionMatrix(ref p3);
			Vector3 position = m_cameraObject.transform.position;
			float farClipPlane = m_cameraObject.farClipPlane;
			Vector3 position2 = m_reflectionMatrix.MultiplyPoint(position);
			Matrix4x4 p4 = current.worldToCameraMatrix;
			p4 *= m_reflectionMatrix;
			m_cameraObject.worldToCameraMatrix = p4;
			Vector4 clipPlane = CameraSpacePlane(ref p4, ref p, ref p2, 1f);
			m_cameraObject.projectionMatrix = current.CalculateObliqueMatrix(clipPlane);
			GL.invertCulling = true;
			m_cameraObject.transform.position = position2;
			m_cameraObject.farClipPlane = m_mirrorScript.m_farClipPlane;
			m_cameraObject.cullingMask = -17 & m_mirrorScript.m_reflectLayers.value;
			m_cameraObject.Render();
			m_cameraObject.transform.position = position;
			m_cameraObject.farClipPlane = farClipPlane;
			GL.invertCulling = false;
		}
		finally
		{
			m_renderingMirror = false;
			if (QualitySettings.pixelLightCount != pixelLightCount)
			{
				QualitySettings.pixelLightCount = pixelLightCount;
			}
		}
	}

	private void OnDisable()
	{
		if ((bool)m_reflectionTexture)
		{
			Object.DestroyImmediate(m_reflectionTexture);
			m_reflectionTexture = null;
		}
	}

	private Vector4 CameraSpacePlane(ref Matrix4x4 p1, ref Vector3 p2, ref Vector3 p3, float p4)
	{
		Vector3 point = p2 + p3 * m_mirrorScript.m_clipPlaneOffset;
		Vector3 lhs = p1.MultiplyPoint(point);
		Vector3 rhs = p1.MultiplyVector(p3).normalized * p4;
		return new Vector4(rhs.x, rhs.y, rhs.z, 0f - Vector3.Dot(lhs, rhs));
	}

	private void CalculateReflectionMatrix(ref Vector4 p1)
	{
		m_reflectionMatrix.m00 = 1f - 2f * p1.get_Item(0) * p1.get_Item(0);
		m_reflectionMatrix.m01 = -2f * p1.get_Item(0) * p1.get_Item(1);
		m_reflectionMatrix.m02 = -2f * p1.get_Item(0) * p1.get_Item(2);
		m_reflectionMatrix.m03 = -2f * p1.get_Item(3) * p1.get_Item(0);
		m_reflectionMatrix.m10 = -2f * p1.get_Item(1) * p1.get_Item(0);
		m_reflectionMatrix.m11 = 1f - 2f * p1.get_Item(1) * p1.get_Item(1);
		m_reflectionMatrix.m12 = -2f * p1.get_Item(1) * p1.get_Item(2);
		m_reflectionMatrix.m13 = -2f * p1.get_Item(3) * p1.get_Item(1);
		m_reflectionMatrix.m20 = -2f * p1.get_Item(2) * p1.get_Item(0);
		m_reflectionMatrix.m21 = -2f * p1.get_Item(2) * p1.get_Item(1);
		m_reflectionMatrix.m22 = 1f - 2f * p1.get_Item(2) * p1.get_Item(2);
		m_reflectionMatrix.m23 = -2f * p1.get_Item(3) * p1.get_Item(2);
		m_reflectionMatrix.m30 = 0f;
		m_reflectionMatrix.m31 = 0f;
		m_reflectionMatrix.m32 = 0f;
		m_reflectionMatrix.m33 = 1f;
	}

	private static void CalculateObliqueMatrix(ref Matrix4x4 p1, ref Vector4 p2)
	{
		Vector4 b = p1.inverse * new Vector4(Sign(p2.x), Sign(p2.y), 1f, 1f);
		Vector4 vector = p2 * (2f / Vector4.Dot(p2, b));
		p1.set_Item(2, vector.x - p1.get_Item(3));
		p1.set_Item(6, vector.y - p1.get_Item(7));
		p1.set_Item(10, vector.z - p1.get_Item(11));
		p1.set_Item(14, vector.w - p1.get_Item(15));
	}

	private static float Sign(float p1)
	{
		if (p1 > 0f)
		{
			return 1f;
		}
		if (p1 < 0f)
		{
			return -1f;
		}
		return 0f;
	}
}
