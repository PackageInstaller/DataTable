#define LOG_PUBLISH
using System;
using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering.Universal.Internal;
using UnityEngine.UI;

namespace CSnap.Client;

[RequireComponent(typeof(CanvasGroup))]
public class UIBlurStatic : UIComponentBase
{
	public enum BlurType
	{
		StaticSimpleBlur,
		MotionBlur,
		DynamicSimpleBlur
	}

	private class BlurPass : ScriptableRenderPass
	{
		private string profilerTag = "BlurPass";

		private RenderTexture m_Source;

		private RenderTexture m_Target;

		private Material m_BlurMat;

		private Material m_TargetMat;

		private BlurType m_BlurType;

		private int m_BlurTimes;

		private RenderTexture rt1;

		public Material BlurMat => m_BlurMat;

		public BlurPass(RenderPassEvent evt, Material material, Material targetMat)
		{
			renderPassEvent = evt;
			m_BlurMat = material;
			m_TargetMat = targetMat;
			profilingSampler = new ProfilingSampler(profilerTag);
		}

		public void Setup(RenderTexture sourceRT, RenderTexture targetRT, float maxRadius, int blurTimes, uint downSample, BlurType type, (int, int) currentResolution)
		{
			if (blurTimes > 3)
			{
				blurTimes = 3;
			}
			if (blurTimes < 0)
			{
				blurTimes = 0;
			}
			m_BlurMat.SetFloat("_BlurRadius", maxRadius);
			m_BlurTimes = blurTimes;
			m_BlurType = type;
			rt1 = RenderTexture.GetTemporary(currentResolution.Item1 >> (int)downSample, currentResolution.Item2 >> (int)downSample, 0, RenderTextureFormat.Default);
			m_Source = sourceRT;
			m_Target = targetRT;
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			CommandBuffer commandBuffer = CommandBufferPool.Get();
			using (new ProfilingScope(commandBuffer, profilingSampler))
			{
				if (m_BlurType == BlurType.StaticSimpleBlur)
				{
					Blitter.BlitTexture(commandBuffer, m_Source, rt1, m_BlurMat, 1);
					Blitter.BlitTexture(commandBuffer, rt1, m_Target, m_BlurMat, 2);
					Blitter.BlitTexture(commandBuffer, m_Target, rt1, m_BlurMat, 1);
					Blitter.BlitTexture(commandBuffer, rt1, m_Target, m_BlurMat, 2);
					context.ExecuteCommandBuffer(commandBuffer);
					commandBuffer.Clear();
					commandBuffer.SetRenderTarget(RenderTargetHandle.CameraTarget.id);
					context.ExecuteCommandBuffer(commandBuffer);
					commandBuffer.Clear();
				}
				else if (m_BlurType == BlurType.MotionBlur)
				{
					Blitter.BlitTexture(commandBuffer, m_Source, rt1, m_BlurMat, 1);
					Blitter.BlitTexture(commandBuffer, rt1, m_Source, m_BlurMat, 2);
				}
				else
				{
					Blitter.BlitTexture(commandBuffer, m_Source, rt1, m_BlurMat, 1);
					Blitter.BlitTexture(commandBuffer, rt1, m_Target, m_BlurMat, 2);
					Blitter.BlitTexture(commandBuffer, m_Target, rt1, m_BlurMat, 1);
					Blitter.BlitTexture(commandBuffer, rt1, RenderTargetHandle.CameraTarget.id, m_BlurMat, 2);
				}
			}
			context.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			CommandBufferPool.Release(commandBuffer);
		}

		public override void FrameCleanup(CommandBuffer cmd)
		{
			RenderTexture.ReleaseTemporary(rt1);
		}
	}

	[Serializable]
	public struct MaskSetting
	{
		public bool IsSphereMask;

		public bool UseInsideBlur;

		[Tooltip("ScreenUVRect \n Rect(xy: LeftBottle zw: RightTop) \n Sphere(xy: ScreenUVCenter z: Size)")]
		public Vector4 Rect;
	}

	private class EffectUtilsPass : ScriptableRenderPass
	{
		public bool Done;

		private string profilerTag = "EffectUtilsPass";

		private RenderTexture _rt;

		private EffectUtilsPassEvent _event;

		private BlurType m_BlurType;

		public EffectUtilsPass()
		{
			profilingSampler = new ProfilingSampler(profilerTag);
		}

		public void Setup(RenderTexture rt, EffectUtilsPassEvent e, BlurType type)
		{
			Done = false;
			_rt = rt;
			_event = e;
			m_BlurType = type;
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			CommandBuffer commandBuffer = CommandBufferPool.Get();
			using (new ProfilingScope(commandBuffer, profilingSampler))
			{
				switch (_event)
				{
				case EffectUtilsPassEvent.CaptureAndDrawUI:
					commandBuffer.Blit(_rt, RenderTargetHandle.CameraTarget.id);
					break;
				case EffectUtilsPassEvent.EnqueueSetRT:
					commandBuffer.SetRenderTarget(_rt);
					break;
				case EffectUtilsPassEvent.Copy:
				case EffectUtilsPassEvent.BlitToFrameBuffer:
					break;
				}
			}
			context.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			CommandBufferPool.Release(commandBuffer);
		}

		public override void FrameCleanup(CommandBuffer cmd)
		{
			Done = true;
		}
	}

	private enum EffectUtilsPassEvent
	{
		CaptureAndDrawUI,
		EnqueueSetRT,
		Copy,
		BlitToFrameBuffer
	}

	public bool m_UseCustomImage;

	public ImageGlitchController m_GlitchController;

	private Material m_ImageGlitchMaterial;

	[Tooltip("模糊出现时不隐藏其他层级(临时，最终解决办法是需要GuideTutorialPanelController隐藏时不要强行关掉表现和所谓的定时器等监听)")]
	public bool doNoHideEverything;

	[Tooltip("最大模糊半径")]
	public float maxBlurRadius = 4f;

	private uint realDownSample = 2u;

	private float realBlurRadius;

	[Tooltip("使用Circular模糊方法")]
	public bool circularBlur;

	[SerializeField]
	[Header("模糊类型")]
	private BlurType blurType;

	[SerializeField]
	[Header("延迟模糊时间")]
	private float delayTime;

	[SerializeField]
	[Header("模糊退场时间")]
	private float fadeOnTime;

	[SerializeField]
	public MaskSetting m_MaskSetting = new MaskSetting
	{
		Rect = new Vector4(0f, 0f, 1f, 1f),
		UseInsideBlur = true
	};

	private readonly int m_MaskRectID = Shader.PropertyToID("_MaskRect");

	private Shader m_BlurShader;

	private Material m_BlurMat;

	private Material m_MotionBlurMat;

	private Material m_BackgroundMaterial;

	private CanvasGroup m_CanvasGroup;

	private Color m_CachedColor;

	public bool needDrawUI = true;

	[SerializeField]
	private RenderTexture m_UsedRT;

	private EffectUtilsPass m_GrabPass = new EffectUtilsPass();

	private BlurPass m_BlurPass;

	private bool m_Inited;

	private bool m_HasBlurTexture;

	private bool _isOpen;

	[Header("开启时自动模糊")]
	[SerializeField]
	private bool playAutomatically = true;

	[SerializeField]
	private RenderTexture m_UnUsedRT;

	private Image backgroundImage;

	private static readonly int _GrabTexID = Shader.PropertyToID("_GrabScreenTex");

	private static readonly int _MainTexID = Shader.PropertyToID("_BlurTex");

	private static readonly int _GlitchOriginID = Shader.PropertyToID("_MainTex");

	private static readonly int _IntensityID = Shader.PropertyToID("_Intensity");

	private static readonly int _BlurDirectionID = Shader.PropertyToID("_BlurDirection");

	private bool _isInit;

	private int _lastScreenWidth;

	private int _lastScreenHeight;

	private ScreenOrientation _lastScreenOrientation;

	private const string m_AfterBlurString = " AfterBlur";

	private Queue<GameObject> m_ChildTrans = new Queue<GameObject>();

	private Coroutine m_Coroutine;

	public float FadeOnTime => fadeOnTime;

	[ContextMenu("Test Init")]
	public bool InitBlur()
	{
		if (!m_UseCustomImage)
		{
			maxBlurRadius = 3f;
			realDownSample = 1u;
		}
		realBlurRadius = maxBlurRadius;
		try
		{
			m_CanvasGroup = GetComponent<CanvasGroup>();
			switch (blurType)
			{
			case BlurType.StaticSimpleBlur:
			case BlurType.DynamicSimpleBlur:
				m_BlurShader = Shader.Find("UI/Blur");
				if (m_BlurShader == null)
				{
					Log.Error("UI/Blur 找不到");
					return false;
				}
				break;
			case BlurType.MotionBlur:
				m_BlurShader = Shader.Find("Hidden/Universal Render Pipeline/CameraMotionBlur");
				if (m_BlurShader == null)
				{
					Log.Error("Hidden/Universal Render Pipeline/CameraMotionBlur 找不到");
					return false;
				}
				m_MotionBlurMat = new Material(m_BlurShader);
				m_BlurShader = Shader.Find("UI/Blur");
				if (m_BlurShader == null)
				{
					Log.Error("UI/Blur 找不到");
					return false;
				}
				break;
			}
			m_BlurMat = new Material(m_BlurShader);
			m_BlurMat.SetFloat("_BlurRadius", realBlurRadius);
			if (backgroundImage == null)
			{
				backgroundImage = transform.GetComponent<Image>();
			}
			if (!(backgroundImage != null))
			{
				Log.Error("UI Blur组件上无Image组件!");
				return false;
			}
			if (m_BackgroundMaterial == null)
			{
				Shader shader = Shader.Find("UI/BlurMap");
				if (shader == null)
				{
					Log.Error("UI/BlurMap 找不到");
					return false;
				}
				m_BackgroundMaterial = new Material(shader);
			}
			if (m_BlurPass == null)
			{
				m_BlurPass = new BlurPass((RenderPassEvent)1101, m_BlurMat, m_BackgroundMaterial);
			}
			(int, int) mainGameView = GetMainGameView();
			if (blurType == BlurType.DynamicSimpleBlur)
			{
				if (m_UnUsedRT != null)
				{
					m_UnUsedRT.Release();
					m_UnUsedRT = null;
				}
				if (m_UsedRT != null)
				{
					m_UsedRT.Release();
					m_UsedRT = null;
				}
			}
			else if (blurType == BlurType.StaticSimpleBlur)
			{
				m_BlurMat.SetVector(m_MaskRectID, new Vector4(0f, 0f, 1f, 1f));
				if (m_UnUsedRT != null && (m_UnUsedRT.width != mainGameView.Item1 || m_UnUsedRT.height != mainGameView.Item2))
				{
					m_UnUsedRT.Release();
					m_UnUsedRT = null;
				}
				try
				{
					if (m_UsedRT != null && (m_UnUsedRT.width != mainGameView.Item1 >> (int)realDownSample || m_UnUsedRT.height != mainGameView.Item2 >> (int)realDownSample))
					{
						m_UsedRT.Release();
						m_UsedRT = null;
					}
				}
				catch
				{
				}
			}
			if (m_UsedRT == null)
			{
				m_UsedRT = new RenderTexture(mainGameView.Item1, mainGameView.Item2, 24, RenderTextureFormat.Default)
				{
					name = "BlurRT0"
				};
			}
			if (m_UnUsedRT == null)
			{
				m_UnUsedRT = new RenderTexture(mainGameView.Item1 >> (int)realDownSample, mainGameView.Item2 >> (int)realDownSample, 0, RenderTextureFormat.Default)
				{
					name = "BlurRT1"
				};
			}
			if (blurType == BlurType.DynamicSimpleBlur)
			{
				backgroundImage.enabled = false;
			}
			else
			{
				m_CachedColor = (m_UseCustomImage ? backgroundImage.color : (Color.white * 0.6f));
				m_CachedColor.a = 1f;
				backgroundImage.color = Color.clear;
				backgroundImage.enabled = true;
				m_BackgroundMaterial.SetTexture(_MainTexID, m_UnUsedRT);
				if (m_GlitchController != null)
				{
					m_ImageGlitchMaterial = m_GlitchController.GetMaterial();
					if (m_ImageGlitchMaterial != null)
					{
						m_ImageGlitchMaterial.SetTexture(_GlitchOriginID, m_UnUsedRT);
					}
				}
			}
			if (blurType == BlurType.StaticSimpleBlur && m_BackgroundMaterial != null)
			{
				SetMaskSetting(m_BlurMat, m_MaskSetting);
			}
			if (blurType == BlurType.DynamicSimpleBlur && m_BlurPass != null)
			{
				SetMaskSetting(m_BlurMat, m_MaskSetting);
			}
		}
		catch (Exception)
		{
			m_Inited = false;
			return false;
		}
		m_Inited = true;
		return m_Inited;
	}

	private (int, int) GetMainGameView()
	{
		return (Screen.currentResolution.width, Screen.currentResolution.height);
	}

	public void SetMaskSetting(Material mat, MaskSetting setting)
	{
		if (setting.IsSphereMask)
		{
			mat.SetFloat("_MaskType", 1f);
			mat.EnableKeyword("_SPHERE_TYPE");
		}
		else
		{
			mat.SetFloat("_MaskType", 0f);
			mat.DisableKeyword("_SPHERE_TYPE");
		}
		if (setting.UseInsideBlur)
		{
			mat.SetFloat("_InsideType", 1f);
			mat.EnableKeyword("_INSIDE_BLUR");
		}
		else
		{
			mat.SetFloat("_InsideType", 0f);
			mat.DisableKeyword("_INSIDE_BLUR");
		}
		mat.SetVector(m_MaskRectID, setting.Rect);
	}

	public override void Init()
	{
		_isInit = true;
		InitBlur();
	}

	public override void OnOpen()
	{
		if (!playAutomatically)
		{
			return;
		}
		_isOpen = true;
		if (!_window.IsOpenInHistory)
		{
			if (!_isInit && (_lastScreenWidth != Screen.width || _lastScreenHeight != Screen.height || _lastScreenOrientation != Screen.orientation))
			{
				ResetUIBlur();
			}
			else
			{
				StartEffect();
				_lastScreenWidth = Screen.width;
				_lastScreenHeight = Screen.height;
				_lastScreenOrientation = Screen.orientation;
			}
			AddUpdate();
			_isInit = false;
		}
	}

	protected override void OnUpdate()
	{
		if (_lastScreenWidth != Screen.width || _lastScreenHeight != Screen.height || _lastScreenOrientation != Screen.orientation)
		{
			ResetUIBlur();
		}
	}

	private void ResetUIBlur()
	{
		_lastScreenWidth = Screen.width;
		_lastScreenHeight = Screen.height;
		_lastScreenOrientation = Screen.orientation;
		if (m_UnUsedRT != null)
		{
			m_UnUsedRT.Release();
			m_UnUsedRT = null;
		}
		if (m_UsedRT != null)
		{
			m_UsedRT.Release();
			m_UsedRT = null;
		}
		InitBlur();
		StartEffect();
	}

	public override void OnClose()
	{
		RemoveUpdate();
		if (!_isOpen || _window.IsCloseToHistory)
		{
			return;
		}
		try
		{
			if (m_Coroutine != null)
			{
				StopCoroutine(m_Coroutine);
			}
			RenderPipelineManager.beginCameraRendering -= EnqueueUIEffectPass;
			if (blurType != BlurType.DynamicSimpleBlur)
			{
				RenderPipelineManager.endCameraRendering -= Release;
			}
			backgroundImage.color = m_CachedColor;
		}
		catch (Exception)
		{
		}
		EX_AfterBlurPass.NeedEnqueue = false;
		if (blurType == BlurType.DynamicSimpleBlur)
		{
			if (m_UnUsedRT != null)
			{
				m_UnUsedRT.Release();
				m_UnUsedRT = null;
			}
			if (m_UsedRT != null)
			{
				m_UsedRT.Release();
				m_UsedRT = null;
			}
		}
		_isOpen = false;
	}

	protected override void OnDestroy()
	{
		if (m_UnUsedRT != null)
		{
			m_UnUsedRT.Release();
			m_UnUsedRT = null;
		}
		if (m_UsedRT != null)
		{
			m_UsedRT.Release();
			m_UsedRT = null;
		}
		base.OnDestroy();
	}

	public void DoStartEffect()
	{
		StartEffect();
		_lastScreenWidth = Screen.width;
		_lastScreenHeight = Screen.height;
		_lastScreenOrientation = Screen.orientation;
		AddUpdate();
	}

	[ContextMenu("Test Open")]
	public void StartEffect()
	{
		if (!m_Inited)
		{
			Log.Error("UI Blur 未初始化!");
			return;
		}
		m_CanvasGroup.alpha = 1f;
		if (!isActiveAndEnabled)
		{
			_isOpen = false;
			return;
		}
		if (delayTime < 0f)
		{
			delayTime = 0f;
		}
		if (fadeOnTime < 0f)
		{
			fadeOnTime = 0f;
		}
		if (m_Coroutine != null)
		{
			StopCoroutine(m_Coroutine);
		}
		if (blurType == BlurType.DynamicSimpleBlur && transform.parent != null)
		{
			for (int i = transform.GetSiblingIndex() + 1; i < transform.parent.childCount; i++)
			{
				transform.parent.GetChild(i--).SetParent(transform);
			}
		}
		if (backgroundImage.color != Color.clear)
		{
			m_CachedColor = backgroundImage.color;
			backgroundImage.color = Color.clear;
		}
		m_Coroutine = StartCoroutine(GrabCurrentScreenIE(delayTime, fadeOnTime));
	}

	private IEnumerator GrabCurrentScreenIE(float delayTime, float fadeOnTime)
	{
		HideTipsLayer();
		yield return new WaitForSeconds(delayTime);
		RenderPipelineManager.beginCameraRendering += EnqueueUIEffectPass;
		if (blurType != BlurType.DynamicSimpleBlur)
		{
			RenderPipelineManager.endCameraRendering += Release;
			yield return new WaitForEndOfFrame();
			if (m_GrabPass == null || !m_GrabPass.Done)
			{
				yield return new WaitForEndOfFrame();
			}
			GameObject gameObject = default;
			while (m_ChildTrans.TryDequeue(ref gameObject))
			{
				gameObject.SetActive(value: true);
			}
			if (m_GlitchController != null)
			{
				backgroundImage.material = m_ImageGlitchMaterial;
				m_GlitchController.PlayAnimation();
				backgroundImage.color = Color.white;
			}
			else
			{
				backgroundImage.material = m_BackgroundMaterial;
				backgroundImage.color = m_CachedColor;
			}
			switch (blurType)
			{
			case BlurType.MotionBlur:
				StartCoroutine(MotionBlur(fadeOnTime));
				break;
			}
			ShowTipsLayer();
		}
	}

	private void HideTipsLayer()
	{
		if (!doNoHideEverything)
		{
			MonoSingleton<UIViewManager>.Instance.HideLayerPanel(PanelPriority.Tips);
			MonoSingleton<UIViewManager>.Instance.HideLayerPanel(PanelPriority.Tutorial);
			MonoSingleton<UIViewManager>.Instance.HideLayerPanel(PanelPriority.System);
		}
	}

	private void ShowTipsLayer()
	{
		if (!doNoHideEverything)
		{
			MonoSingleton<UIViewManager>.Instance.ShowLayerPanel(PanelPriority.Tips);
			MonoSingleton<UIViewManager>.Instance.ShowLayerPanel(PanelPriority.Tutorial);
			MonoSingleton<UIViewManager>.Instance.ShowLayerPanel(PanelPriority.System);
		}
	}

	public IEnumerator MotionBlur(float fadeOnTime)
	{
		if (!(m_BackgroundMaterial == null) && m_BackgroundMaterial.HasProperty(_MainTexID))
		{
			CommandBuffer cmd = CommandBufferPool.Get();
			for (float time = 0f; time < fadeOnTime; time += 0.02f)
			{
				m_MotionBlurMat.SetFloat(_IntensityID, time / fadeOnTime);
				Blitter.BlitTexture(cmd, m_UsedRT, m_UnUsedRT, m_MotionBlurMat, 0);
				Graphics.ExecuteCommandBuffer(cmd);
				cmd.Clear();
				yield return new WaitForSeconds(0.02f);
			}
			m_MotionBlurMat.SetFloat(_IntensityID, 1f);
			Blitter.BlitTexture(cmd, m_UsedRT, m_UnUsedRT, m_MotionBlurMat, 0);
			Graphics.ExecuteCommandBuffer(cmd);
			cmd.Clear();
			CommandBufferPool.Release(cmd);
		}
	}

	private void SetAfterBlur(Graphic graphic)
	{
	}

	private void EnqueueUIEffectPass(ScriptableRenderContext context, Camera camera)
	{
		if (camera.cameraType != CameraType.Game)
		{
			return;
		}
		UniversalAdditionalCameraData universalAdditionalCameraData = camera.GetUniversalAdditionalCameraData();
		if (universalAdditionalCameraData.renderType != CameraRenderType.Base)
		{
			return;
		}
		camera.targetTexture = m_UsedRT;
		Debug.Log("[GrabDebug Temp]Base Do!");
		if (blurType == BlurType.DynamicSimpleBlur)
		{
			RenderPipelineManager.endCameraRendering += Release;
		}
		if (universalAdditionalCameraData.ex_RenderType == EX_CameraRenderType.UI)
		{
			Debug.Log("[GrabDebug Temp]UI Do!");
			m_GrabPass.Setup(m_UsedRT, EffectUtilsPassEvent.CaptureAndDrawUI, blurType);
			m_GrabPass.renderPassEvent = (RenderPassEvent)1100;
			if (blurType != BlurType.DynamicSimpleBlur)
			{
				universalAdditionalCameraData.scriptableRenderer.EnqueuePass(m_GrabPass);
			}
			if (m_BlurMat != null)
			{
				m_BlurPass.Setup(m_UsedRT, m_UnUsedRT, realBlurRadius, 1, realDownSample, blurType, GetMainGameView());
				universalAdditionalCameraData.scriptableRenderer.EnqueuePass(m_BlurPass);
			}
			if (blurType != BlurType.DynamicSimpleBlur)
			{
				RenderPipelineManager.beginCameraRendering -= EnqueueUIEffectPass;
			}
			else if (!EX_AfterBlurPass.NeedEnqueue)
			{
				EX_AfterBlurPass.NeedEnqueue = true;
			}
		}
	}

	private void Release(ScriptableRenderContext context, Camera camera)
	{
		if (camera.cameraType != CameraType.Game)
		{
			return;
		}
		UniversalAdditionalCameraData universalAdditionalCameraData = camera.GetUniversalAdditionalCameraData();
		if (universalAdditionalCameraData.renderType == CameraRenderType.Base)
		{
			camera.targetTexture = null;
			if (universalAdditionalCameraData.ex_RenderType == EX_CameraRenderType.UI)
			{
				RenderPipelineManager.endCameraRendering -= Release;
			}
		}
	}
}
