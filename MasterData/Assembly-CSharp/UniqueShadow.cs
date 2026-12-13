using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class UniqueShadow : MonoBehaviour
{
	[Serializable]
	public class FocusSetup
	{
		public bool autoFocus;

		public float autoFocusRadiusBias;

		public Transform target;

		public Vector3 offset;

		public float radius = 1f;

		public float depthBias = 0.0005f;

		public float sceneCaptureDistance = 50f;
	}

	public enum Dimension
	{
		x256 = 0x100,
		x512 = 0x200,
		x1024 = 0x400,
		x2048 = 0x800,
		x4096 = 0x1000,
		x8192 = 0x2000
	}

	public Shader uniqueShadowDepthShader;

	public Dimension shadowMapSize = Dimension.x2048;

	public float cullingDistance = 15f;

	public LayerMask inclusionMask;

	public bool useSceneCapture = true;

	public float blockerSearchDistance = 24f;

	public float blockerDistanceScale = 1f;

	public float lightNearSize = 4f;

	public float lightFarSize = 22f;

	public float fallbackFilterWidth = 6f;

	public int startFocus;

	public FocusSetup[] shadowFoci;

	private int m_downscale;

	private int m_activeFocus = -1;

	private Light m_lightSource;

	private List<Material> m_materialInstances;

	private static Texture2D ms_shadowTextureFakePoint;

	private static int ms_shadowMatrixID;

	private static int ms_shadowTextureID;

	private RenderTexture m_shadowTexture;

	private Matrix4x4 m_shadowMatrix;

	private Camera m_shadowCamera;

	private Matrix4x4 m_shadowSpaceMatrix;

	public void SetDownscale(int _1)
	{
		m_downscale = _1;
		if ((bool)m_shadowTexture)
		{
			ReleaseTarget();
			AllocateTarget();
		}
	}

	private void Awake()
	{
		if (!ms_shadowTextureFakePoint)
		{
			ms_shadowTextureFakePoint = new Texture2D(1, 1, TextureFormat.Alpha8, mipChain: false, linear: true);
			ms_shadowTextureFakePoint.filterMode = FilterMode.Point;
			ms_shadowTextureFakePoint.SetPixel(0, 0, new Color(0f, 0f, 0f, 0f));
			ms_shadowTextureFakePoint.Apply(updateMipmaps: false, makeNoLongerReadable: true);
			ms_shadowMatrixID = Shader.PropertyToID("u_UniqueShadowMatrix");
			ms_shadowTextureID = Shader.PropertyToID("u_UniqueShadowTexture");
		}
		EnsureLightSource();
		m_shadowMatrix = Matrix4x4.identity;
		GameObject gameObject = new GameObject("#> _Shadow Camera < " + name);
		m_shadowCamera = gameObject.AddComponent<Camera>();
		m_shadowCamera.renderingPath = RenderingPath.Forward;
		m_shadowCamera.clearFlags = CameraClearFlags.Depth;
		m_shadowCamera.depthTextureMode = DepthTextureMode.None;
		m_shadowCamera.useOcclusionCulling = false;
		m_shadowCamera.cullingMask = (useSceneCapture ? ((LayerMask)(-1)) : inclusionMask);
		m_shadowCamera.orthographic = true;
		m_shadowCamera.depth = -100f;
		m_shadowCamera.aspect = 1f;
		m_shadowCamera.SetReplacementShader(uniqueShadowDepthShader, "RenderType");
		m_shadowCamera.enabled = false;
		SetFocus(startFocus);
		m_materialInstances = new List<Material>();
		Dictionary<Material, Material> dictionary = new Dictionary<Material, Material>();
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			if (!renderer.receiveShadows)
			{
				continue;
			}
			bool flag = false;
			Material[] sharedMaterials = renderer.sharedMaterials;
			int j = 0;
			for (int num = sharedMaterials.Length; j < num; j++)
			{
				Material material = sharedMaterials[j];
				Material value = null;
				if (!dictionary.TryGetValue(material, out value))
				{
					dictionary.set_Item(material, value = new Material(material));
					value.name = material.name + " (uniq)";
					value.shaderKeywords = material.shaderKeywords;
					value.renderQueue = material.renderQueue;
					SetStaticShaderUniforms(value);
					m_materialInstances.Add(value);
				}
				sharedMaterials[j] = value;
				flag = true;
			}
			if (flag)
			{
				renderer.sharedMaterials = sharedMaterials;
			}
		}
		if (m_materialInstances.Count > 0)
		{
			Mesh mesh = new Mesh();
			mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 1000f);
			mesh.hideFlags = HideFlags.HideAndDontSave;
			base.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
			MeshRenderer meshRenderer = base.gameObject.AddComponent<MeshRenderer>();
			meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
			meshRenderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
			meshRenderer.useLightProbes = false;
		}
	}

	private void OnEnable()
	{
		AllocateTarget();
		ToggleUniqueVariant();
	}

	private void OnDisable()
	{
		ReleaseTarget();
		ToggleUniqueVariant();
	}

	private void OnDestroy()
	{
		MeshFilter component = GetComponent<MeshFilter>();
		if ((bool)component)
		{
			UnityEngine.Object.DestroyImmediate(component.sharedMesh);
		}
		if ((bool)m_shadowCamera)
		{
			UnityEngine.Object.DestroyImmediate(m_shadowCamera.gameObject);
		}
	}

	private void OnValidate()
	{
		if (!Application.isPlaying || !m_shadowCamera)
		{
			return;
		}
		ReleaseTarget();
		AllocateTarget();
		if (m_materialInstances != null)
		{
			int i = 0;
			for (int count = m_materialInstances.Count; i < count; i++)
			{
				SetStaticShaderUniforms(m_materialInstances.get_Item(i));
			}
		}
		m_shadowCamera.cullingMask = (useSceneCapture ? ((LayerMask)(-1)) : inclusionMask);
		SetFocus((m_activeFocus >= 0) ? m_activeFocus : startFocus);
		ToggleUniqueVariant();
	}

	private void AllocateTarget()
	{
		m_shadowTexture = new RenderTexture((int)shadowMapSize >> m_downscale, (int)shadowMapSize >> m_downscale, 16, RenderTextureFormat.Shadowmap, RenderTextureReadWrite.Linear);
		m_shadowTexture.filterMode = FilterMode.Bilinear;
		m_shadowTexture.useMipMap = false;
		m_shadowTexture.autoGenerateMips = false;
		m_shadowCamera.targetTexture = m_shadowTexture;
	}

	private void ReleaseTarget()
	{
		m_shadowCamera.targetTexture = null;
		UnityEngine.Object.DestroyImmediate(m_shadowTexture);
		m_shadowTexture = null;
	}

	private void ToggleUniqueVariant()
	{
		bool flag = m_lightSource;
		int i = 0;
		for (int count = m_materialInstances.Count; i < count; i++)
		{
			Material material = m_materialInstances.get_Item(i);
			material.DisableKeyword("UNIQUE_SHADOW");
			material.DisableKeyword("UNIQUE_SHADOW_LIGHT_COOKIE");
			if (flag && (bool)m_shadowTexture)
			{
				if ((bool)m_lightSource.cookie)
				{
					material.EnableKeyword("UNIQUE_SHADOW_LIGHT_COOKIE");
				}
				else
				{
					material.EnableKeyword("UNIQUE_SHADOW");
				}
			}
		}
	}

	private void SetStaticShaderUniforms(Material _1)
	{
		_1.SetTexture("u_UniqueShadowTextureFakePoint", ms_shadowTextureFakePoint);
		float num = (float)shadowMapSize;
		float num2 = num / 2048f;
		_1.SetVector("u_UniqueShadowFilterWidth", new Vector2(1f / (float)shadowMapSize, 1f / (float)shadowMapSize) * fallbackFilterWidth * num2);
		float num3 = num2 * blockerSearchDistance / num;
		_1.SetVector("u_UniqueShadowBlockerWidth", Vector4.one * num3);
		FocusSetup focusSetup = shadowFoci[m_activeFocus];
		float value = blockerDistanceScale * focusSetup.radius * 0.5f / 10f;
		_1.SetFloat("u_UniqueShadowBlockerDistanceScale", value);
		Vector2 vector = new Vector2(lightNearSize, lightFarSize) * num2 / num;
		_1.SetVector("u_UniqueShadowLightWidth", vector);
	}

	private bool EnsureLightSource()
	{
		bool flag = m_lightSource;
		bool flag2 = (bool)m_lightSource && (bool)m_lightSource.cookie;
		m_lightSource = UniqueShadowSun.instance;
		if (useSceneCapture && (bool)m_lightSource && (bool)m_shadowCamera)
		{
			m_shadowCamera.cullingMask = m_lightSource.cullingMask;
		}
		if (flag == (bool)m_lightSource)
		{
			return flag2 != ((bool)m_lightSource && (bool)m_lightSource.cookie);
		}
		return true;
	}

	private void UpdateAutoFocus(FocusSetup _1)
	{
		if (!_1.autoFocus)
		{
			return;
		}
		Vector3 center = _1.target.position + _1.target.right * _1.offset.x + _1.target.up * _1.offset.y + _1.target.forward * _1.offset.z;
		Renderer component = GetComponent<Renderer>();
		Bounds bounds = new Bounds(center, Vector3.one * 0.1f);
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			if (renderer != component)
			{
				bounds.Encapsulate(renderer.bounds);
			}
		}
		_1.offset = bounds.center - _1.target.position;
		_1.radius = _1.autoFocusRadiusBias + bounds.extents.magnitude;
	}

	private void SetFocus(int _1)
	{
		if (_1 < 0 || _1 >= shadowFoci.Length)
		{
			Debug.LogError("Invalid active focus: " + m_activeFocus);
			return;
		}
		m_activeFocus = _1;
		FocusSetup focusSetup = shadowFoci[m_activeFocus];
		UpdateAutoFocus(focusSetup);
		m_shadowCamera.orthographicSize = focusSetup.radius;
		m_shadowCamera.nearClipPlane = (useSceneCapture ? (0f - focusSetup.sceneCaptureDistance) : 0f);
		m_shadowCamera.farClipPlane = focusSetup.radius * 2f;
		Matrix4x4 proj = Matrix4x4.Ortho(0f - focusSetup.radius, focusSetup.radius, 0f - focusSetup.radius, focusSetup.radius, 0f, focusSetup.radius * 2f);
		proj.set_Item(2, 0, 0f - proj.get_Item(2, 0));
		proj.set_Item(2, 1, 0f - proj.get_Item(2, 1));
		proj.set_Item(2, 2, 0f - proj.get_Item(2, 2));
		proj.set_Item(2, 3, 0f - proj.get_Item(2, 3));
		m_shadowCamera.projectionMatrix = GL.GetGPUProjectionMatrix(proj, renderIntoTexture: false);
		bool flag = SystemInfo.graphicsDeviceType == GraphicsDeviceType.Direct3D9;
		bool flag2 = flag || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Direct3D11;
		float num = (flag ? (0.5f / (float)shadowMapSize) : 0f);
		float z = (flag2 ? 1f : 0.5f);
		float num2 = (flag2 ? 0f : 0.5f);
		float depthBias = focusSetup.depthBias;
		m_shadowSpaceMatrix.SetRow(0, new Vector4(0.5f, 0f, 0f, 0.5f + num));
		m_shadowSpaceMatrix.SetRow(1, new Vector4(0f, 0.5f, 0f, 0.5f + num));
		m_shadowSpaceMatrix.SetRow(2, new Vector4(0f, 0f, z, num2 + depthBias));
		m_shadowSpaceMatrix.SetRow(3, new Vector4(0f, 0f, 0f, 1f));
	}

	private void UpdateFocus()
	{
		FocusSetup focusSetup = shadowFoci[m_activeFocus];
		Vector3 vector = focusSetup.target.position + focusSetup.target.right * focusSetup.offset.x + focusSetup.target.up * focusSetup.offset.y + focusSetup.target.forward * focusSetup.offset.z;
		Vector3 forward = m_lightSource.transform.forward;
		Quaternion rotation = m_lightSource.transform.rotation;
		m_shadowCamera.transform.position = vector - forward * focusSetup.radius;
		m_shadowCamera.transform.rotation = rotation;
		Matrix4x4 worldToCameraMatrix = m_shadowCamera.worldToCameraMatrix;
		Matrix4x4 gPUProjectionMatrix = GL.GetGPUProjectionMatrix(m_shadowCamera.projectionMatrix, renderIntoTexture: false);
		m_shadowMatrix = m_shadowSpaceMatrix * gPUProjectionMatrix * worldToCameraMatrix;
	}

	private bool CheckVisibility(Camera _1)
	{
		FocusSetup focusSetup = shadowFoci[m_activeFocus];
		UpdateAutoFocus(focusSetup);
		Vector3 vector = focusSetup.target.position + focusSetup.target.right * focusSetup.offset.x + focusSetup.target.up * focusSetup.offset.y + focusSetup.target.forward * focusSetup.offset.z;
		Bounds bounds = new Bounds(vector, Vector3.one * focusSetup.radius * 2f);
		if ((vector - _1.transform.position).sqrMagnitude < cullingDistance * cullingDistance)
		{
			return GeometryUtility.TestPlanesAABB(GeometryUtility.CalculateFrustumPlanes(_1), bounds);
		}
		return false;
	}

	private bool CheckCamera(Camera _1)
	{
		if (_1 == Camera.main)
		{
			return true;
		}
		return false;
	}

	private void OnWillRenderObject()
	{
		if (EnsureLightSource())
		{
			ToggleUniqueVariant();
		}
		if (!m_lightSource)
		{
			return;
		}
		Camera current = Camera.current;
		if (CheckCamera(current) && CheckVisibility(current))
		{
			UpdateFocus();
			float shadowDistance = QualitySettings.shadowDistance;
			QualitySettings.shadowDistance = 0f;
			m_shadowCamera.Render();
			QualitySettings.shadowDistance = shadowDistance;
			int i = 0;
			for (int count = m_materialInstances.Count; i < count; i++)
			{
				Material material = m_materialInstances.get_Item(i);
				material.SetTexture(ms_shadowTextureID, m_shadowTexture);
				material.SetMatrix(ms_shadowMatrixID, m_shadowMatrix);
			}
		}
	}

	private void OnDrawGizmosSelected()
	{
		if (shadowFoci == null)
		{
			return;
		}
		FocusSetup[] array = shadowFoci;
		foreach (FocusSetup focusSetup in array)
		{
			if (!(focusSetup.target == null))
			{
				Gizmos.color = (focusSetup.autoFocus ? Color.cyan : Color.green);
				Gizmos.DrawWireSphere(focusSetup.target.position + focusSetup.target.right * focusSetup.offset.x + focusSetup.target.up * focusSetup.offset.y + focusSetup.target.forward * focusSetup.offset.z, focusSetup.radius + (focusSetup.autoFocus ? focusSetup.autoFocusRadiusBias : 0f));
			}
		}
	}
}
