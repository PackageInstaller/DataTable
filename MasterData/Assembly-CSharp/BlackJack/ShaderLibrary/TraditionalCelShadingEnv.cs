using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ShaderLibrary;

public struct TraditionalCelShadingEnv
{
	public static class KeyWords
	{
		public static string GradientColor = "_BJ_FEATURE_ENABLE_POINTLIGHT_GRADIENT_COLOR";

		public static string DarkGradientColor = "_BJ_FEATURE_ENABLE_POINTLIGHT_DARK_GRADIENT_COLOR";
	}

	public static class ShaderPropCache
	{
		public static readonly int lightDir = Shader.PropertyToID("_BJTraditionalCelLightDir");

		public static readonly int faceLightAngle = Shader.PropertyToID("_TraditionalCelFaceLightAngle");

		public static readonly int pointLightColor = Shader.PropertyToID("_pointLightColor");

		public static readonly int pointLightGradientColor = Shader.PropertyToID("_BJTraditionalCelGradientColor");

		public static readonly int pointLightGradientTex = Shader.PropertyToID("_BJTraditionalCelGradientTexture");

		public static readonly int pointLightDarkGradientTex = Shader.PropertyToID("_BJTraditionalCelDarkGradientTexture");

		public static readonly int pointLightDarkFaceGradientTex = Shader.PropertyToID("_BJTraditionalFaceDarkGradientTexture");

		public static readonly int pointLightDarkLightFactor = Shader.PropertyToID("_BJTraditionalCelPointLightDarkLightFactor");

		public static readonly int pointLightWorldPos = Shader.PropertyToID("_pointLightWorldPos");

		public static readonly int pointLightParams = Shader.PropertyToID("_pointLightParams");

		public static readonly int pointLightParams1 = Shader.PropertyToID("_pointLightParams1");

		public static readonly int lightAttenParams = Shader.PropertyToID("_lightAttenParams");

		public static readonly int gradientParam = Shader.PropertyToID("_BJTraditionalCelPointLightGradientParam");
	}

	private GameObject m_gameObject;

	public Renderer[] m_rendererList;

	private List<Renderer> m_faceRenderers;

	private List<MaterialPropertyBlock> m_propertyBlocks;

	public ActorShadingContext m_context;

	private Transform m_rootPose;

	private Transform m_headPose;

	private bool m_needFaceAngles;

	private bool m_rendererEnable;

	private Camera m_targetCamera;

	public bool Editing { private get; set; }

	public Vector3 FacePivotRaw { private get; set; }

	public Vector3 FaceFixYawPivotRaw { private get; set; }

	public bool IsNotNull
	{
		get
		{
			if (m_rendererList != null)
			{
				return m_propertyBlocks != null;
			}
			return false;
		}
	}

	public bool RendererEnable
	{
		get
		{
			return m_rendererEnable;
		}
		set
		{
			m_rendererEnable = value;
		}
	}

	public bool NeedReInit
	{
		get
		{
			if (m_faceRenderers != null)
			{
				return m_propertyBlocks == null;
			}
			return true;
		}
	}

	private Camera targetCamera
	{
		get
		{
			if (!m_targetCamera || !m_targetCamera.isActiveAndEnabled)
			{
				int num = 1 << m_gameObject.layer;
				int num2 = int.MaxValue;
				Camera[] allCameras = Camera.allCameras;
				foreach (Camera camera in allCameras)
				{
					if (camera.isActiveAndEnabled && !camera.name.ToLower().Contains("shadow") && (camera.cullingMask < num2 || num2 == -1) && (camera.cullingMask & num) > 0)
					{
						num2 = camera.cullingMask;
						m_targetCamera = camera;
					}
				}
			}
			return m_targetCamera;
		}
	}

	public void InitRenderList(GameObject p1, Transform[] p2)
	{
		InitShadingEnv(p1, p2);
		UpdateShadingEnv();
		UpdatePropblocks();
		SetRenderList();
	}

	private List<Renderer> GetRenderers(Transform[] p1)
	{
		List<Renderer> list = new List<Renderer>();
		foreach (Transform transform in p1)
		{
			if (transform != null)
			{
				list.AddRange(transform.GetComponentsInChildren<Renderer>(includeInactive: true));
			}
		}
		return list;
	}

	private void InitShadingEnv(GameObject p1, Transform[] p2)
	{
		m_gameObject = p1;
		RendererEnable = true;
		m_needFaceAngles = false;
		m_rendererList = GetRenderers(p2).ToArray();
		m_faceRenderers = new List<Renderer>();
		m_propertyBlocks = new List<MaterialPropertyBlock>();
		if (m_rendererList != null)
		{
			Renderer[] rendererList = m_rendererList;
			foreach (Renderer renderer in rendererList)
			{
				if (!renderer || !renderer.enabled || !renderer.sharedMaterial)
				{
					continue;
				}
				if (IsFaceRenderer(renderer))
				{
					m_faceRenderers.Add(renderer);
				}
				Material[] sharedMaterials = renderer.sharedMaterials;
				if (sharedMaterials == null)
				{
					continue;
				}
				Material[] array = sharedMaterials;
				foreach (Material material in array)
				{
					if ((bool)material && material.HasProperty(ShaderPropCache.faceLightAngle))
					{
						m_needFaceAngles = true;
					}
				}
			}
		}
		m_headPose = p1.transform.FindFirstChild("HP");
	}

	public void UpdatePropblocks()
	{
		int count = m_propertyBlocks.Count;
		if (m_rendererList.Length > count)
		{
			int num = m_rendererList.Length - count;
			for (int i = 0; i < num; i++)
			{
				m_propertyBlocks.Add(new MaterialPropertyBlock());
			}
		}
		else if (m_rendererList.Length < count)
		{
			int count2 = count - m_rendererList.Length;
			m_propertyBlocks.RemoveRange(count, count2);
		}
	}

	public void SetRenderList()
	{
		if (m_rendererList == null)
		{
			return;
		}
		for (int i = 0; i < m_rendererList.Length; i++)
		{
			Renderer renderer = m_rendererList[i];
			if ((bool)renderer)
			{
				if (i >= m_propertyBlocks.Count)
				{
					break;
				}
				MaterialPropertyBlock propertyBlock = m_propertyBlocks.get_Item(i);
				if (m_faceRenderers.Contains(renderer))
				{
					renderer.SetPropertyBlock(propertyBlock);
				}
				else
				{
					renderer.SetPropertyBlock(propertyBlock);
				}
			}
		}
	}

	public void UpdateKeyWord()
	{
		if (m_rendererList == null)
		{
			return;
		}
		TraditionalCelPointLight mostSignificantAt = TraditionalCelPointLight.GetMostSignificantAt(m_gameObject.transform.position);
		Renderer[] rendererList = m_rendererList;
		foreach (Renderer renderer in rendererList)
		{
			if (!renderer || !renderer.enabled || !renderer.sharedMaterial)
			{
				continue;
			}
			Material[] sharedMaterials = renderer.sharedMaterials;
			if (sharedMaterials == null)
			{
				continue;
			}
			Material[] array = sharedMaterials;
			foreach (Material material in array)
			{
				if ((bool)material)
				{
					if ((bool)mostSignificantAt && mostSignificantAt.pointLightMode == TraditionalCelPointLightMode.Gradient)
					{
						material.DisableKeyword(KeyWords.DarkGradientColor);
						material.EnableKeyword(KeyWords.GradientColor);
					}
					else if ((bool)mostSignificantAt && mostSignificantAt.pointLightMode == TraditionalCelPointLightMode.GradientDark)
					{
						material.DisableKeyword(KeyWords.GradientColor);
						material.EnableKeyword(KeyWords.DarkGradientColor);
					}
					else
					{
						material.DisableKeyword(KeyWords.GradientColor);
						material.DisableKeyword(KeyWords.DarkGradientColor);
					}
				}
			}
		}
	}

	public void UpdateShadingEnv()
	{
		if (!IsNotNull)
		{
			return;
		}
		for (int i = 0; i < m_rendererList.Length; i++)
		{
			if (i < m_propertyBlocks.Count)
			{
				MaterialPropertyBlock materialPropertyBlock = m_propertyBlocks.get_Item(i);
				m_rendererList[i].GetPropertyBlock(materialPropertyBlock);
				setBlock(m_rendererList[i], materialPropertyBlock, p3: false);
			}
		}
	}

	private float GetDistance(Vector3 p1, Vector3 p2)
	{
		return Mathf.Sqrt(Mathf.Pow(p1.x - p2.x, 2f) + Mathf.Pow(p1.y - p2.y, 2f) + Mathf.Pow(p1.z - p2.z, 2f));
	}

	private float GetMaxDistance(Bounds p1, Vector3 p2)
	{
		Vector3 center = p1.center;
		Vector3 extents = p1.extents;
		Vector3 p3 = new Vector3(center.x - extents.x, center.y - extents.y, center.z - extents.z);
		Vector3 p4 = new Vector3(center.x - extents.x, center.y - extents.y, center.z + extents.z);
		Vector3 p5 = new Vector3(center.x - extents.x, center.y + extents.y, center.z - extents.z);
		Vector3 p6 = new Vector3(center.x - extents.x, center.y + extents.y, center.z + extents.z);
		Vector3 p7 = new Vector3(center.x + extents.x, center.y - extents.y, center.z - extents.z);
		Vector3 p8 = new Vector3(center.x + extents.x, center.y - extents.y, center.z + extents.z);
		Vector3 p9 = new Vector3(center.x + extents.x, center.y + extents.y, center.z - extents.z);
		Vector3 p10 = new Vector3(center.x + extents.x, center.y + extents.y, center.z + extents.z);
		float b = 0f;
		b = Mathf.Max(GetDistance(p2, p3), b);
		b = Mathf.Max(GetDistance(p2, p4), b);
		b = Mathf.Max(GetDistance(p2, p5), b);
		b = Mathf.Max(GetDistance(p2, p6), b);
		b = Mathf.Max(GetDistance(p2, p7), b);
		b = Mathf.Max(GetDistance(p2, p8), b);
		b = Mathf.Max(GetDistance(p2, p9), b);
		return Mathf.Max(GetDistance(p2, p10), b);
	}

	private void setBlock(Renderer p1, MaterialPropertyBlock p2, bool p3)
	{
		Vector3 position = m_gameObject.transform.position;
		TraditionalCelEnv shadingEnvFor = TraditionalCelEnv.GetShadingEnvFor(m_gameObject);
		TraditionalCelPointLight mostSignificantAt = TraditionalCelPointLight.GetMostSignificantAt(position);
		GatherShadingContext(shadingEnvFor, p3);
		if ((bool)shadingEnvFor)
		{
			Bounds bounds = m_context.bounds;
			if ((bool)mostSignificantAt)
			{
				float x = Mathf.Sqrt(bounds.SqrDistance(mostSignificantAt.gameObject.transform.position));
				float maxDistance = GetMaxDistance(bounds, mostSignificantAt.gameObject.transform.position);
				p2.SetVector(ShaderPropCache.gradientParam, new Vector4(x, maxDistance, 0f, 0f));
			}
			p2.SetVector(ShaderPropCache.lightDir, -m_context.lightIncomingDir);
			_ = shadingEnvFor.workingCharacterLightProfile;
			if ((bool)mostSignificantAt)
			{
				mostSignificantAt.SetParam(shadingEnvFor.pointLightAttenuationMax, shadingEnvFor.pointLightDynamicIntensityMax, shadingEnvFor.pointLightDynamicIntensityMin, shadingEnvFor.pointLightExtraSaturate);
				if (mostSignificantAt.pointLightMode == TraditionalCelPointLightMode.Gradient)
				{
					p2.SetTexture(ShaderPropCache.pointLightGradientTex, mostSignificantAt.GradientTex);
				}
				else if (mostSignificantAt.pointLightMode == TraditionalCelPointLightMode.GradientDark)
				{
					p2.SetTexture(ShaderPropCache.pointLightDarkGradientTex, mostSignificantAt.DarkGradientTex);
					p2.SetTexture(ShaderPropCache.pointLightDarkFaceGradientTex, mostSignificantAt.faceDarkGradientTex);
				}
				p2.SetFloat(ShaderPropCache.pointLightDarkLightFactor, mostSignificantAt.darkLightFactor);
			}
			if (m_needFaceAngles)
			{
				Vector3 vector = -m_context.lightIncomingDir;
				if ((bool)mostSignificantAt)
				{
					Vector3 vector2 = mostSignificantAt.transform.position - m_context.headPos;
					if (mostSignificantAt.pointLightMode == TraditionalCelPointLightMode.GradientDark)
					{
						vector2.x = 0f - vector2.x;
						vector2.z = 0f - vector2.z;
					}
					float magnitude = vector2.magnitude;
					float num = Mathf.Clamp01(mostSignificantAt.radius / Mathf.Max(magnitude, 0.0001f));
					num = Mathf.Clamp01((num * num - mostSignificantAt.falloff) / (1f - mostSignificantAt.falloff));
					float t = 1f - Mathf.Clamp01(magnitude / Mathf.Max(mostSignificantAt.radius, 0.0001f));
					num *= Mathf.Lerp(mostSignificantAt.dynamicIntensityMin, mostSignificantAt.dynamicIntensityMax, t);
					vector = vector2 / magnitude * num + (1f - num) * vector;
					vector.Normalize();
				}
				Vector3 p4 = -m_context.headForward;
				float num2;
				for (num2 = YawAngleFromTo(p4, vector); num2 < 0f; num2++)
				{
				}
				while (num2 > 1f)
				{
					num2--;
				}
				float num3;
				for (num3 = PitchAngleFromTo(p4, vector); num3 < 0f; num3++)
				{
				}
				while (num3 > 1f)
				{
					num3--;
				}
				p2.SetVector(ShaderPropCache.faceLightAngle, new Vector4(num2, num3, 0f, 0f));
			}
			if ((bool)mostSignificantAt)
			{
				p2.SetColor(ShaderPropCache.pointLightColor, mostSignificantAt.lightColor);
				p2.SetVector(ShaderPropCache.pointLightWorldPos, mostSignificantAt.transform.position);
				p2.SetVector(ShaderPropCache.pointLightParams, new Vector4(0f, 0f, mostSignificantAt.range, mostSignificantAt.falloff));
				p2.SetVector(ShaderPropCache.pointLightParams1, new Vector4(mostSignificantAt.dynamicIntensityMin, mostSignificantAt.dynamicIntensityMax, mostSignificantAt.attenuationMax, 0f));
			}
			else
			{
				p2.SetVector(ShaderPropCache.pointLightParams, new Vector4(0f, 0f, 0f, 0f));
				p2.SetVector(ShaderPropCache.pointLightParams1, new Vector4(0f, 0f, 0f, 0f));
			}
		}
		else
		{
			Debug.Log("TraditionalCelEnv.Instance is null.");
		}
	}

	private void GatherShadingContext(TraditionalCelEnv p1, bool p2)
	{
		if ((bool)p1)
		{
			m_context.lightIncomingDir = (p2 ? p1.GetFaceLight() : p1.characterLightDir);
		}
		Bounds bounds = default;
		Bounds bounds2 = default;
		bool flag = false;
		Renderer[] rendererList = m_rendererList;
		foreach (Renderer renderer in rendererList)
		{
			if ((bool)renderer)
			{
				if (flag)
				{
					bounds2.Encapsulate(renderer.bounds);
					continue;
				}
				bounds2 = renderer.bounds;
				flag = true;
			}
		}
		flag = false;
		foreach (Renderer faceRenderer in m_faceRenderers)
		{
			if ((bool)faceRenderer)
			{
				if (flag)
				{
					bounds.Encapsulate(faceRenderer.bounds);
					continue;
				}
				bounds = faceRenderer.bounds;
				flag = true;
			}
		}
		Bounds bounds3 = bounds2;
		bounds3.Encapsulate(bounds);
		m_context.bounds = bounds3;
		m_context.bodyCenter = bounds2.center;
		m_context.bodyHeight = bounds2.size.y;
		m_context.bodyExtent = bounds2.extents;
		if ((bool)m_headPose)
		{
			m_context.headPos = m_headPose.position;
			m_context.headForward = m_headPose.up;
			m_context.headRight = -m_headPose.forward;
			m_context.headUp = -m_headPose.right;
		}
		else
		{
			Transform transform = m_gameObject.transform;
			m_context.headPos = bounds.center;
			m_context.headForward = transform.forward;
			m_context.headRight = transform.right;
			m_context.headUp = transform.up;
		}
	}

	public bool EnableRender(bool p1, bool p2 = false)
	{
		if (p1 == RendererEnable && !p2)
		{
			return false;
		}
		RendererEnable = p1;
		if (m_rendererList != null)
		{
			Renderer[] rendererList = m_rendererList;
			foreach (Renderer renderer in rendererList)
			{
				if (renderer != null)
				{
					renderer.enabled = RendererEnable;
				}
			}
		}
		return true;
	}

	private void forEachSkinnedMeshRenderer(Action<SkinnedMeshRenderer> p1)
	{
		if (p1 == null || m_rendererList == null)
		{
			return;
		}
		Renderer[] rendererList = m_rendererList;
		foreach (Renderer renderer in rendererList)
		{
			if (!(renderer == null) && renderer is SkinnedMeshRenderer)
			{
				SkinnedMeshRenderer skinnedMeshRenderer = renderer as SkinnedMeshRenderer;
				if (!(skinnedMeshRenderer == null))
				{
					p1(skinnedMeshRenderer);
				}
			}
		}
	}

	public void EnableUpdateOffscreen(bool p1)
	{
		forEachSkinnedMeshRenderer((SkinnedMeshRenderer skinnedMeshRenderer) =>
		{
			skinnedMeshRenderer.updateWhenOffscreen = p1;
		});
	}

	public void ChangeRendererGOLayer(int p1)
	{
		forEachSkinnedMeshRenderer((SkinnedMeshRenderer skinnedMeshRenderer) =>
		{
			skinnedMeshRenderer.gameObject.layer = p1;
		});
	}

	private float YawAngleFromTo(Vector3 p1, Vector3 p2)
	{
		return Mathf.Atan2(p1.x * p2.z - p1.z * p2.x, p1.x * p2.x + p1.z * p2.z) / ((float)Math.PI * 2f);
	}

	private float PitchAngleFromTo(Vector3 p1, Vector3 p2)
	{
		Vector3 normalized = Vector3.Cross(p1, Vector3.up).normalized;
		return Vector3.SignedAngle(p1, p2, normalized) / 360f;
	}

	public static void AutoAttachActorRenderingEnv(GameObject p1)
	{
		Animator[] componentsInChildren = p1.GetComponentsInChildren<Animator>();
		foreach (Animator animator in componentsInChildren)
		{
			if ((bool)animator.transform.Find("fx_stand") && !animator.GetComponent<TraditionalCelRenderingSimple>())
			{
				animator.gameObject.AddComponent<TraditionalCelRenderingSimple>();
			}
		}
	}

	public static bool IsFaceRenderer(Renderer p1)
	{
		string text = p1.name.ToLower();
		if (!text.Contains("face"))
		{
			return text.Contains("head");
		}
		return true;
	}
}
