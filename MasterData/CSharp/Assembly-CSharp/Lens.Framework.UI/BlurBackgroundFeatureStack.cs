using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Live2D.Cubism.Rendering;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;

namespace Lens.Framework.UI;

[ExecuteInEditMode]
public class BlurBackgroundFeatureStack : SingletonMono<BlurBackgroundFeatureStack>
{
	public const string LayerName_UI = "UI";

	public const string LayerName_UITop = "UI_TopLayer";

	public const string InstanceObjectName = "[BlurBackgroundFeatureStack]";

	[SerializeField]
	private int m_renderIndex = 1;

	[SerializeField]
	private float m_defaultRadius = 1.5f;

	[SerializeField]
	private float m_defaultFadeInTime = 0.333f;

	[SerializeField]
	private float m_defaultFadeOutTime = 0.264f;

	private float m_radius;

	private float m_fadeInTime;

	private float m_fadeOutTime;

	private float m_fadeSpeed;

	[SerializeField]
	public BlurBackgroundFeatureSetting feature;

	private static List<LBlurBackground> m_stack = new List<LBlurBackground>();

	private static Dictionary<int, RenderTexture> m_renderTextureDict = new Dictionary<int, RenderTexture>();

	[SerializeField]
	private LRawImage m_staticBlurImage;

	[SerializeField]
	private Canvas m_staticBlurCanvas;

	private bool m_staticActive;

	private static int topInstanceId;

	private RenderTexture m_renderTexture;

	private bool m_useRealTime;

	private float m_lastRealTime;

	public static float radius
	{
		get
		{
			if (!SingletonMono<BlurBackgroundFeatureStack>.p_instance)
			{
				return 0f;
			}
			return SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_radius;
		}
		set
		{
			if ((bool)SingletonMono<BlurBackgroundFeatureStack>.p_instance)
			{
				SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_radius = value;
			}
		}
	}

	public static void ClearRenderTexturByInstanceId(int instanceId)
	{
		if (!m_renderTextureDict.ContainsKey(instanceId))
		{
			return;
		}
		RenderTexture renderTexture = m_renderTextureDict.get_Item(instanceId);
		bool flag = true;
		foreach (KeyValuePair<int, RenderTexture> item in m_renderTextureDict)
		{
			if (item.Value.name == renderTexture.name && item.Key != instanceId)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			RenderTexture rt = m_renderTextureDict.get_Item(instanceId);
			RTManager.Release(ref rt);
		}
		m_renderTextureDict.Remove(instanceId);
	}

	public static RenderTexture GetRenderTexture(int instanceId, RenderTexture rt = null)
	{
		if (m_renderTextureDict.ContainsKey(instanceId))
		{
			return m_renderTextureDict.get_Item(instanceId);
		}
		RenderTexture renderTexture;
		if (rt != null)
		{
			renderTexture = rt;
		}
		else
		{
			renderTexture = RTManager.Get(ERTTier.Tier3, "BlurBackgroundFeatureStack", temp: true, -1, RenderTextureFormat.RGB565);
			renderTexture.name = instanceId.ToString();
		}
		m_renderTextureDict.Add(instanceId, renderTexture);
		return renderTexture;
	}

	public static bool IsRenderTextureExists(int instanceId)
	{
		return m_renderTextureDict.ContainsKey(instanceId);
	}

	public static void UseDefaultRadius()
	{
		if ((bool)SingletonMono<BlurBackgroundFeatureStack>.p_instance)
		{
			radius = SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_defaultRadius;
		}
	}

	public static LBlurBackground GetTop()
	{
		if (m_stack.Count <= 0)
		{
			return null;
		}
		return m_stack.get_Item(m_stack.Count - 1);
	}

	private static Canvas GetLowestCanvas(Transform trans)
	{
		if (trans == null)
		{
			return null;
		}
		if ((bool)trans.GetComponent<Canvas>())
		{
			return trans.GetComponent<Canvas>();
		}
		return GetLowestCanvas(trans.parent);
	}

	public static void SetTop(LBlurBackground comp)
	{
		m_stack.Remove(comp);
		int num = 0;
		Canvas lowestCanvas = GetLowestCanvas(comp.transform);
		if (lowestCanvas == null)
		{
			MJLog.LogError("[BlurBackgroundFeatureStack] GetLowestCanvas failed, transform is null{0}", comp.gameObject.name);
		}
		int num2 = lowestCanvas?.sortingOrder ?? 0;
		for (int num3 = m_stack.Count - 1; num3 >= 0; num3--)
		{
			LBlurBackground lBlurBackground = m_stack.get_Item(num3);
			Canvas lowestCanvas2 = GetLowestCanvas(lBlurBackground.transform);
			if (lowestCanvas2 == null)
			{
				MJLog.LogError("[BlurBackgroundFeatureStack] GetLowestCanvas failed, compInStack is null{0}", lBlurBackground.gameObject.name);
			}
			int num4 = lowestCanvas2?.sortingOrder ?? 0;
			if (num2 > num4)
			{
				num = num3 + 1;
				break;
			}
			if (num2 == num4)
			{
				if (comp.pinOnTop)
				{
					num = num3 + 1;
					break;
				}
				if (!lBlurBackground.pinOnTop)
				{
					num = num3 + 1;
					break;
				}
			}
		}
		bool flag = num == m_stack.Count;
		m_stack.Insert(num, comp);
		if (m_stack.Count > 1)
		{
			int layer = LayerMask.NameToLayer("UI");
			List<LBlurBackground> stack = m_stack;
			SetLayer(stack.get_Item(stack.Count - 2), layer, isAllCanvas: true);
		}
		if (!SingletonMono<BlurBackgroundFeatureStack>.isInstanced)
		{
			SingletonMono<BlurBackgroundFeatureStack>.GetInstance("[BlurBackgroundFeatureStack]");
		}
		if (flag)
		{
			SetLayer(comp, LayerMask.NameToLayer("UI_TopLayer"), isAllCanvas: true);
			SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_radius = (comp.overrideRadius ? comp.radius : SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_defaultRadius);
			SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_fadeInTime = (comp.overrideFadeInTime ? comp.fadeInTime : SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_defaultFadeInTime);
			float num5 = (SingletonMono<BlurBackgroundFeatureStack>.p_instance.feature ? SingletonMono<BlurBackgroundFeatureStack>.p_instance.feature.radius : 0f);
			float num6 = ((SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_fadeInTime > 0f) ? SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_fadeInTime : 0.001f);
			SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_fadeSpeed = (SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_radius - num5) / num6;
			UpdateStaticBlur(comp);
		}
	}

	public static void CheckRefreshStaticBlurState(LBlurBackground checkComp)
	{
		if (m_stack != null && m_stack.Count > 0 && checkComp == m_stack.get_Item(m_stack.Count - 1))
		{
			UpdateStaticBlur(checkComp);
		}
	}

	private static void SetLayer(LBlurBackground comp, int layer, bool isAllCanvas = false)
	{
		GameObject gameObject = comp.gameObject;
		if (isAllCanvas)
		{
			Canvas[] componentsInChildren = gameObject.GetComponentsInChildren<Canvas>(includeInactive: true);
			CubismRenderer[] componentsInChildren2 = gameObject.GetComponentsInChildren<CubismRenderer>(includeInactive: true);
			MeshRenderer[] componentsInChildren3 = gameObject.GetComponentsInChildren<MeshRenderer>(includeInactive: true);
			foreach (Canvas canvas in componentsInChildren)
			{
				LSortingOrderFromCanvas component = canvas.GetComponent<LSortingOrderFromCanvas>();
				if ((!(component != null) || !component.ignoreParentLayer) && (comp.ignoreCanvases == null || !comp.ignoreCanvases.Contains(canvas)))
				{
					canvas.gameObject.layer = layer;
				}
			}
			for (int j = 0; j < componentsInChildren2.Length; j++)
			{
				componentsInChildren2[j].gameObject.layer = layer;
			}
			for (int k = 0; k < componentsInChildren3.Length; k++)
			{
				componentsInChildren3[k].gameObject.layer = layer;
			}
		}
		else
		{
			gameObject.layer = LayerMask.NameToLayer("UI");
		}
	}

	public static void Remove(LBlurBackground comp, bool resetLayer = false)
	{
		LBlurBackground lBlurBackground = null;
		bool ignoreTimeScale = comp.ignoreTimeScale;
		if (m_stack != null)
		{
			m_stack.Remove(comp);
			if (resetLayer)
			{
				SetLayer(comp, LayerMask.NameToLayer("UI"), isAllCanvas: true);
			}
			if (m_stack.Count > 0)
			{
				List<LBlurBackground> stack = m_stack;
				lBlurBackground = stack.get_Item(stack.Count - 1);
				SetLayer(lBlurBackground, LayerMask.NameToLayer("UI_TopLayer"), isAllCanvas: true);
			}
		}
		if (SingletonMono<BlurBackgroundFeatureStack>.isInstanced)
		{
			SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_fadeOutTime = (comp.overrideFadeOutTime ? comp.fadeOutTime : SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_defaultFadeOutTime);
			float num = (SingletonMono<BlurBackgroundFeatureStack>.p_instance.feature ? SingletonMono<BlurBackgroundFeatureStack>.p_instance.feature.radius : 0f);
			float num2 = ((SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_fadeOutTime > 0f) ? SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_fadeOutTime : 0.001f);
			if ((bool)lBlurBackground)
			{
				SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_radius = (lBlurBackground.overrideRadius ? lBlurBackground.radius : SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_defaultRadius);
			}
			else
			{
				SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_radius = 0f;
			}
			SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_fadeSpeed = (SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_radius - num) / num2;
			SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_useRealTime = ignoreTimeScale;
		}
		UpdateStaticBlur(lBlurBackground);
	}

	public static void UpdateStaticBlur(LBlurBackground top = null)
	{
		if (!SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_staticBlurImage)
		{
			return;
		}
		if ((bool)top && top.useStaticBackground)
		{
			if (SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_staticActive)
			{
				int instanceID = top.GetInstanceID();
				if (topInstanceId == instanceID || !IsGraphicsDeviceSafe())
				{
					return;
				}
				bool flag = IsRenderTextureExists(top.gameObject.GetInstanceID());
				SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_renderTexture = GetRenderTexture(top.gameObject.GetInstanceID());
				if (flag)
				{
					SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_staticBlurImage.texture = SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_renderTexture;
				}
				else
				{
					SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_staticBlurCanvas.sortingOrder = 0;
					UniversalRenderPipeline.CaptureFrame(CameraManager.uiCamera, SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_renderTexture, top.onlyCapture3D, _linear: false, () =>
					{
						SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_staticBlurImage.gameObject.SetActive(value: true);
						SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_staticBlurImage.texture = SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_renderTexture;
						SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_staticBlurCanvas.sortingOrder = 100;
					}, _ignoreTop: true);
				}
				topInstanceId = instanceID;
			}
			else
			{
				if (!IsGraphicsDeviceSafe())
				{
					return;
				}
				bool flag2 = IsRenderTextureExists(top.gameObject.GetInstanceID());
				SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_renderTexture = GetRenderTexture(top.gameObject.GetInstanceID());
				SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_staticActive = true;
				if (flag2)
				{
					SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_staticBlurImage.texture = SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_renderTexture;
					SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_staticBlurImage.gameObject.SetActive(value: true);
				}
				else
				{
					SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_staticBlurCanvas.sortingOrder = 0;
					UniversalRenderPipeline.CaptureFrame(CameraManager.uiCamera, SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_renderTexture, top.onlyCapture3D, _linear: false, () =>
					{
						SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_staticBlurImage.gameObject.SetActive(value: true);
						SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_staticBlurImage.texture = SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_renderTexture;
						SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_staticBlurCanvas.sortingOrder = 100;
					}, _ignoreTop: true);
				}
				topInstanceId = top.GetInstanceID();
			}
		}
		else
		{
			SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_staticBlurImage.texture = null;
			SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_staticBlurImage.gameObject.SetActive(value: false);
			SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_staticActive = false;
			if (SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_renderTexture != null)
			{
				SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_renderTexture = null;
			}
		}
	}

	public static void RefreshBlurSource(RenderTexture rt)
	{
		SingletonMono<BlurBackgroundFeatureStack>.p_instance.feature.blurSource = rt;
		SingletonMono<BlurBackgroundFeatureStack>.p_instance.feature.blurBackgroundOnly = false;
	}

	public static void RemoveBlur()
	{
		SingletonMono<BlurBackgroundFeatureStack>.p_instance.feature.blurSource = null;
	}

	public static RenderTexture GetBlurSource()
	{
		return SingletonMono<BlurBackgroundFeatureStack>.p_instance.feature.blurSource;
	}

	public static float GetBlurRadius()
	{
		return radius;
	}

	public static void SetBlurRadius(float r)
	{
		radius = r;
		SingletonMono<BlurBackgroundFeatureStack>.p_instance.feature.radius = r;
	}

	private static bool IsGraphicsDeviceSafe()
	{
		try
		{
			if (!Application.isPlaying)
			{
				return false;
			}
			if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
			{
				return false;
			}
			if (Screen.width <= 0 || Screen.height <= 0)
			{
				return false;
			}
			try
			{
				_ = SystemInfo.graphicsDeviceName;
				_ = SystemInfo.graphicsMemorySize;
			}
			catch
			{
				return false;
			}
			if (CameraManager.uiCamera == null || !CameraManager.uiCamera.isActiveAndEnabled)
			{
				return false;
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private void RefreshFeatureRadius()
	{
		if (!feature)
		{
			return;
		}
		float num = (m_useRealTime ? (Time.realtimeSinceStartup - m_lastRealTime) : Time.deltaTime);
		m_lastRealTime = Time.realtimeSinceStartup;
		if (Mathf.Abs(feature.radius - m_radius) < 0.01f)
		{
			feature.radius = m_radius;
			return;
		}
		float num2 = feature.radius + m_fadeSpeed * num;
		if (m_fadeSpeed > 0f)
		{
			if (num2 > m_radius)
			{
				num2 = m_radius;
			}
		}
		else if (num2 < m_radius)
		{
			num2 = m_radius;
		}
		feature.radius = num2;
	}

	private void OnEnable()
	{
		FeatureSettings component = GetComponent<FeatureSettings>();
		if (component != null)
		{
			foreach (FeatureSetting setting in component.runtimeProfile.settings)
			{
				if (setting as BlurBackgroundFeatureSetting != null)
				{
					feature = setting as BlurBackgroundFeatureSetting;
				}
			}
		}
		m_radius = 0f;
		m_lastRealTime = Time.realtimeSinceStartup;
		m_useRealTime = false;
		if ((bool)feature)
		{
			feature.radius = m_radius;
		}
		SingletonMono<BlurBackgroundFeatureStack>.p_instance = this;
		if ((bool)SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_staticBlurImage)
		{
			SingletonMono<BlurBackgroundFeatureStack>.p_instance.m_staticBlurImage.gameObject.SetActive(value: false);
		}
		m_staticActive = false;
	}

	private void Update()
	{
		RefreshFeatureRadius();
	}
}
