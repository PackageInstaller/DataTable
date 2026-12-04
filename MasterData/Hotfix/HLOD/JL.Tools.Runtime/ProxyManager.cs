using System;
using System.Collections.Generic;
using CSnap.CPURaster;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace JL.Tools.Runtime;

[ExecuteInEditMode]
public class ProxyManager : MonoBehaviour
{
	public enum HLODBiasType
	{
		ALL_HLOD = 1,
		NORMAL_HLOD = 0x400,
		NONE_HLOD = 0x100000
	}

	private static bool m_IsDebugging = false;

	public static int DebugLODLevel = -2;

	public static bool UseDebugColor = false;

	public const float HLODBiasFactor = 1f / 1024f;

	public static bool EnableSimplifiedMode = false;

	public static bool EnableBRSceneMode = false;

	public static bool UseShadowProxy = false;

	private static bool m_LastUseShadowProxy = true;

	private static int m_LastFrameCount = int.MinValue;

	public static float LODBias = 1f;

	public static List<Proxy> ProxyList = new List<Proxy>();

	private static Camera m_MainCamera;

	private static Transform m_MainCameraTransform;

	public static int m_BrPlanformPropertyID = Shader.PropertyToID("_CutOffArea");

	public static Dictionary<int, float[]> planformInvisibleAreas = new Dictionary<int, float[]>();

	public static bool IsDebugging
	{
		get
		{
			return m_IsDebugging;
		}
		private set
		{
			m_IsDebugging = value;
		}
	}

	public static HLODBiasType GetHLODBias()
	{
		return (HLODBiasType)(LODBias / (1f / 1024f));
	}

	public static void SetHLODBias(HLODBiasType type)
	{
		LODBias = (float)type * (1f / 1024f);
	}

	[ContextMenu("Recovery Origin")]
	public void DisableProxy()
	{
		foreach (Proxy proxy in ProxyList)
		{
			proxy.ResetProxyRenderer();
		}
	}

	private void OnEnable()
	{
		CPURasterizer.hlodVisableDict.Clear();
	}

	private void OnDisable()
	{
		foreach (Proxy proxy in ProxyList)
		{
			proxy.ResetProxyRenderer();
		}
	}

	private void Update()
	{
		if (Time.frameCount <= m_LastFrameCount)
		{
			return;
		}
		m_LastFrameCount = Time.frameCount;
		if (m_MainCamera == null)
		{
			m_MainCamera = Camera.main;
			if (!(m_MainCamera != null))
			{
				return;
			}
			m_MainCameraTransform = m_MainCamera.transform;
		}
		float qualityPrecent = GetQualityPrecent();
		Vector3 position = m_MainCameraTransform.position;
		float fieldOfView = m_MainCamera.fieldOfView;
		float screenRelativeMetric = CalcScreenRelativeMetric(fieldOfView);
		foreach (Proxy proxy in ProxyList)
		{
			proxy.UpdateVisibility(position, screenRelativeMetric, qualityPrecent);
		}
		m_LastUseShadowProxy = UseShadowProxy;
	}

	public static void StartHLODDebug(int lodLevel = -1)
	{
		if (lodLevel < -1)
		{
			lodLevel = -1;
		}
		else if (lodLevel > 2)
		{
			lodLevel = 2;
		}
		IsDebugging = true;
		DebugLODLevel = lodLevel;
	}

	public static void StopHLODDebug()
	{
		IsDebugging = false;
		DebugLODLevel = -2;
	}

	private float CalcScreenRelativeMetric(float fieldOfView)
	{
		if (EnableSimplifiedMode || EnableBRSceneMode)
		{
			return 2.1474836E+09f;
		}
		float num = Mathf.Tan(MathF.PI / 180f * fieldOfView * 0.5f);
		return 2f * num / LODBias;
	}

	public static void RegisterProxy(Proxy proxy)
	{
		if (!ProxyList.Contains(proxy))
		{
			ProxyList.Add(proxy);
		}
	}

	public static void UnregisterProxy(Proxy proxy)
	{
		ProxyList.Remove(proxy);
	}

	public static void RegisterBrPlanform(int materialInstanceID)
	{
		if (!planformInvisibleAreas.ContainsKey(materialInstanceID))
		{
			planformInvisibleAreas.set_Item(materialInstanceID, new float[8]);
		}
	}

	private float GetQualityPrecent()
	{
		UniversalRenderPipelineAsset universalRenderPipelineAsset = QualitySettings.renderPipeline as UniversalRenderPipelineAsset;
		if (universalRenderPipelineAsset != null)
		{
			return universalRenderPipelineAsset.hlodQuality;
		}
		return 0f;
	}
}
