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

	private void UpdateCameraProperties(Camera _1, Camera _1)
	{
		_1.clearFlags = _1.clearFlags;
		_1.backgroundColor = _1.backgroundColor;
		if (_1.clearFlags == CameraClearFlags.Skybox)
		{
			Skybox component = _1.GetComponent<Skybox>();
			Skybox component2 = _1.GetComponent<Skybox>();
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
		_1.orthographic = _1.orthographic;
		_1.orthographicSize = _1.orthographicSize;
		if (m_mirrorScript.m_aspectRatio > 0f)
		{
			_1.aspect = m_mirrorScript.m_aspectRatio;
		}
		else
		{
			_1.aspect = _1.aspect;
		}
		_1.renderingPath = _1.renderingPath;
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
			Vector3  = transform.position;
			Vector3 _2 = (m_mirrorScript.m_normalIsForward ? transform.forward : transform.up);
			float w = 0f - Vector3.Dot(_2, ) - m_mirrorScript.m_clipPlaneOffset;
			Vector4 _3 = new Vector4(_2.x, _2.y, _2.z, w);
			CalculateReflectionMatrix(ref _3);
			Vector3 position = m_cameraObject.transform.position;
			float farClipPlane = m_cameraObject.farClipPlane;
			Vector3 position2 = m_reflectionMatrix.MultiplyPoint(position);
			Matrix4x4 _4 = current.worldToCameraMatrix;
			_4 *= m_reflectionMatrix;
			m_cameraObject.worldToCameraMatrix = _4;
			Vector4 clipPlane = CameraSpacePlane(ref _4, ref , ref _2, 1f);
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

	private Vector4 CameraSpacePlane(ref Matrix4x4 _1, ref Vector3 _1, ref Vector3 _1, float _1)
	{
		Vector3 point = _1 + _1 * m_mirrorScript.m_clipPlaneOffset;
		Vector3 lhs = _1.MultiplyPoint(point);
		Vector3 rhs = _1.MultiplyVector(_1).normalized * _1;
		return new Vector4(rhs.x, rhs.y, rhs.z, 0f - Vector3.Dot(lhs, rhs));
	}

	private void CalculateReflectionMatrix(ref Vector4 _1)
	{
		m_reflectionMatrix.m00 = 1f - 2f * _1.get_Item(0) * _1.get_Item(0);
		m_reflectionMatrix.m01 = -2f * _1.get_Item(0) * _1.get_Item(1);
		m_reflectionMatrix.m02 = -2f * _1.get_Item(0) * _1.get_Item(2);
		m_reflectionMatrix.m03 = -2f * _1.get_Item(3) * _1.get_Item(0);
		m_reflectionMatrix.m10 = -2f * _1.get_Item(1) * _1.get_Item(0);
		m_reflectionMatrix.m11 = 1f - 2f * _1.get_Item(1) * _1.get_Item(1);
		m_reflectionMatrix.m12 = -2f * _1.get_Item(1) * _1.get_Item(2);
		m_reflectionMatrix.m13 = -2f * _1.get_Item(3) * _1.get_Item(1);
		m_reflectionMatrix.m20 = -2f * _1.get_Item(2) * _1.get_Item(0);
		m_reflectionMatrix.m21 = -2f * _1.get_Item(2) * _1.get_Item(1);
		m_reflectionMatrix.m22 = 1f - 2f * _1.get_Item(2) * _1.get_Item(2);
		m_reflectionMatrix.m23 = -2f * _1.get_Item(3) * _1.get_Item(2);
		m_reflectionMatrix.m30 = 0f;
		m_reflectionMatrix.m31 = 0f;
		m_reflectionMatrix.m32 = 0f;
		m_reflectionMatrix.m33 = 1f;
	}

	private static void CalculateObliqueMatrix(ref Matrix4x4 _1, ref Vector4 _1)
	{
		Vector4 b = _1.inverse * new Vector4(Sign(_1.x), Sign(_1.y), 1f, 1f);
		Vector4 vector = _1 * (2f / Vector4.Dot(_1, b));
		_1.set_Item(2, vector.x - _1.get_Item(3));
		_1.set_Item(6, vector.y - _1.get_Item(7));
		_1.set_Item(10, vector.z - _1.get_Item(11));
		_1.set_Item(14, vector.w - _1.get_Item(15));
	}

	private static float Sign(float _1)
	{
		if (_1 > 0f)
		{
			return 1f;
		}
		if (_1 < 0f)
		{
			return -1f;
		}
		return 0f;
	}
}
