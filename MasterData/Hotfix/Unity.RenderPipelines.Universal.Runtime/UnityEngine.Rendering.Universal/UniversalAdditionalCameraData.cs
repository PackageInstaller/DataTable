using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine.Scripting.APIUpdating;
using UnityEngine.Serialization;

namespace UnityEngine.Rendering.Universal;

[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
[ImageEffectAllowedInSceneView]
[MovedFrom("UnityEngine.Rendering.LWRP")]
public class UniversalAdditionalCameraData : MonoBehaviour, ISerializationCallbackReceiver
{
	[Tooltip("If enabled shadows will render for this camera.")]
	[FormerlySerializedAs("renderShadows")]
	[SerializeField]
	public bool m_RenderShadows = true;

	[Tooltip("If enabled depth texture will render for this camera bound as _CameraDepthTexture.")]
	[SerializeField]
	private CameraOverrideOption m_RequiresDepthTextureOption = CameraOverrideOption.UsePipelineSettings;

	[Tooltip("If enabled opaque color texture will render for this camera and bound as _CameraOpaqueTexture.")]
	[SerializeField]
	private CameraOverrideOption m_RequiresOpaqueTextureOption = CameraOverrideOption.UsePipelineSettings;

	[SerializeField]
	private CameraRenderType m_CameraType;

	[SerializeField]
	private List<Camera> m_Cameras = new List<Camera>();

	[SerializeField]
	private int m_RendererIndex = -1;

	[SerializeField]
	private LayerMask m_VolumeLayerMask = 1;

	[SerializeField]
	private Transform m_VolumeTrigger;

	[SerializeField]
	private bool m_RenderPostProcessing;

	private bool m_OpaqueDepthOnlyEnable;

	[SerializeField]
	private AntialiasingMode m_Antialiasing;

	[SerializeField]
	private SMAAQuality m_SmaaQuality;

	[SerializeField]
	private SMAAEdgeDection m_SmaaEdgeDetection;

	[SerializeField]
	private FXAAQuality m_FxaaQuality;

	[SerializeField]
	private bool m_StopNaN;

	[SerializeField]
	private bool m_Dithering;

	[SerializeField]
	private bool m_ClearDepth = true;

	[SerializeField]
	private ResolutionQuality m_ResolutionQuality;

	[SerializeField]
	private bool m_HasHSR = true;

	[SerializeField]
	private bool m_NeedAlpha;

	[SerializeField]
	private bool m_EnableSGSR;

	[SerializeField]
	private DepthPassPipelineSetting m_DepthPassPipelineSetting;

	private bool m_CloseAdditionalLightShadowForCharacter;

	[SerializeField]
	private List<string> m_ExecuteOrderPass = new List<string>();

	[FormerlySerializedAs("requiresDepthTexture")]
	[SerializeField]
	private bool m_RequiresDepthTexture;

	[FormerlySerializedAs("requiresColorTexture")]
	[SerializeField]
	private bool m_RequiresColorTexture;

	[HideInInspector]
	[SerializeField]
	private float m_Version = 2f;

	private static UniversalAdditionalCameraData s_DefaultAdditionalCameraData;

	public bool CloseAdditionalLightShadowForCharacter
	{
		get
		{
			return m_CloseAdditionalLightShadowForCharacter;
		}
		set
		{
			m_CloseAdditionalLightShadowForCharacter = value;
		}
	}

	public float version => m_Version;

	internal static UniversalAdditionalCameraData defaultAdditionalCameraData
	{
		get
		{
			if (s_DefaultAdditionalCameraData == null)
			{
				s_DefaultAdditionalCameraData = new UniversalAdditionalCameraData();
			}
			return s_DefaultAdditionalCameraData;
		}
	}

	public bool renderShadows
	{
		get
		{
			return m_RenderShadows;
		}
		set
		{
			m_RenderShadows = value;
		}
	}

	public CameraOverrideOption requiresDepthOption
	{
		get
		{
			return m_RequiresDepthTextureOption;
		}
		set
		{
			m_RequiresDepthTextureOption = value;
		}
	}

	public CameraOverrideOption requiresColorOption
	{
		get
		{
			return m_RequiresOpaqueTextureOption;
		}
		set
		{
			m_RequiresOpaqueTextureOption = value;
		}
	}

	public CameraRenderType renderType
	{
		get
		{
			return m_CameraType;
		}
		set
		{
			m_CameraType = value;
		}
	}

	public ResolutionQuality resolutionQuality
	{
		get
		{
			return m_ResolutionQuality;
		}
		set
		{
			m_ResolutionQuality = value;
		}
	}

	public bool hasHSR
	{
		get
		{
			return m_HasHSR;
		}
		set
		{
			m_HasHSR = value;
		}
	}

	public bool needAlpha
	{
		get
		{
			return m_NeedAlpha;
		}
		set
		{
			m_NeedAlpha = value;
		}
	}

	public bool enableSGSR
	{
		get
		{
			return m_EnableSGSR;
		}
		set
		{
			m_EnableSGSR = value;
		}
	}

	public DepthPassPipelineSetting depthPipelineSetting
	{
		get
		{
			return m_DepthPassPipelineSetting;
		}
		set
		{
			m_DepthPassPipelineSetting = value;
		}
	}

	[Obsolete("CameraOutput has been deprecated. Use Camera.targetTexture instead.")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public CameraOutput cameraOutput
	{
		get
		{
			gameObject.TryGetComponent<Camera>(out var component);
			if (component?.targetTexture == null)
			{
				return CameraOutput.Screen;
			}
			return CameraOutput.Texture;
		}
		set
		{
		}
	}

	[Obsolete("cameras property has been deprecated. Use cameraStack property instead.")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public List<Camera> cameras => cameraStack;

	public List<string> executeOrderPass => m_ExecuteOrderPass;

	public List<Camera> cameraStack
	{
		get
		{
			if (renderType != CameraRenderType.Base)
			{
				Camera component = gameObject.GetComponent<Camera>();
				Debug.LogWarning($"{component.name}: This camera is of {renderType} type. Only Base cameras can have a camera stack.");
				return null;
			}
			if (!scriptableRenderer.supportedRenderingFeatures.cameraStacking)
			{
				Camera component2 = gameObject.GetComponent<Camera>();
				Debug.LogWarning($"{component2.name}: This camera has a ScriptableRenderer that doesn't support camera stacking. Camera stack is null.");
				return null;
			}
			return m_Cameras;
		}
	}

	public bool clearDepth
	{
		get
		{
			return m_ClearDepth;
		}
		set
		{
			m_ClearDepth = value;
		}
	}

	public bool requiresDepthTexture
	{
		get
		{
			if (m_RequiresDepthTextureOption == CameraOverrideOption.UsePipelineSettings)
			{
				return UniversalRenderPipeline.asset.supportsCameraDepthTexture;
			}
			return m_RequiresDepthTextureOption == CameraOverrideOption.On;
		}
		set
		{
			m_RequiresDepthTextureOption = (value ? CameraOverrideOption.On : CameraOverrideOption.Off);
		}
	}

	public bool requiresColorTexture
	{
		get
		{
			if (m_RequiresOpaqueTextureOption == CameraOverrideOption.UsePipelineSettings)
			{
				return UniversalRenderPipeline.asset.supportsCameraOpaqueTexture;
			}
			return m_RequiresOpaqueTextureOption == CameraOverrideOption.On;
		}
		set
		{
			m_RequiresOpaqueTextureOption = (value ? CameraOverrideOption.On : CameraOverrideOption.Off);
		}
	}

	public ScriptableRenderer scriptableRenderer => UniversalRenderPipeline.asset.GetRenderer(m_RendererIndex);

	public LayerMask volumeLayerMask
	{
		get
		{
			return m_VolumeLayerMask;
		}
		set
		{
			m_VolumeLayerMask = value;
		}
	}

	public Transform volumeTrigger
	{
		get
		{
			return m_VolumeTrigger;
		}
		set
		{
			m_VolumeTrigger = value;
		}
	}

	public bool renderPostProcessing
	{
		get
		{
			return m_RenderPostProcessing;
		}
		set
		{
			m_RenderPostProcessing = value;
		}
	}

	public bool opaqueDepthOnlyEnable
	{
		get
		{
			return m_OpaqueDepthOnlyEnable;
		}
		set
		{
			m_OpaqueDepthOnlyEnable = value;
		}
	}

	public AntialiasingMode antialiasing
	{
		get
		{
			return m_Antialiasing;
		}
		set
		{
			m_Antialiasing = value;
		}
	}

	public SMAAQuality smaaQuality
	{
		get
		{
			return m_SmaaQuality;
		}
		set
		{
			m_SmaaQuality = value;
		}
	}

	public SMAAEdgeDection smaaEdgeDection
	{
		get
		{
			return m_SmaaEdgeDetection;
		}
		set
		{
			m_SmaaEdgeDetection = value;
		}
	}

	public FXAAQuality fxaaQuality
	{
		get
		{
			return m_FxaaQuality;
		}
		set
		{
			m_FxaaQuality = value;
		}
	}

	public bool stopNaN
	{
		get
		{
			return m_StopNaN;
		}
		set
		{
			m_StopNaN = value;
		}
	}

	public bool dithering
	{
		get
		{
			return m_Dithering;
		}
		set
		{
			m_Dithering = value;
		}
	}

	[Obsolete("AddCamera has been deprecated. You can add cameras to the stack by calling <c>cameraStack</c> property and modifying the camera stack list.")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public void AddCamera(Camera camera)
	{
		m_Cameras.Add(camera);
	}

	public void SetRenderer(int index)
	{
		m_RendererIndex = index;
	}

	public int GetRenderer()
	{
		return m_RendererIndex;
	}

	public void SetRenderer(string rendererName)
	{
		int rendererIdx = UniversalRenderPipeline.asset.GetRendererIdx(rendererName);
		if (rendererIdx >= 0)
		{
			SetRenderer(rendererIdx);
		}
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
		if (version <= 1f)
		{
			m_RequiresDepthTextureOption = (m_RequiresDepthTexture ? CameraOverrideOption.On : CameraOverrideOption.Off);
			m_RequiresOpaqueTextureOption = (m_RequiresColorTexture ? CameraOverrideOption.On : CameraOverrideOption.Off);
		}
	}

	public void OnDrawGizmos()
	{
		string text = "Packages/com.sunborn.rp.universal/Editor/Gizmos/";
		string value = "";
		Color white = Color.white;
		if (m_CameraType == CameraRenderType.Base)
		{
			value = text + "Camera_Base.png";
		}
		else if (m_CameraType == CameraRenderType.Overlay)
		{
			value = text + "Camera_Overlay.png";
		}
		if (!string.IsNullOrEmpty(value))
		{
			Gizmos.DrawIcon(transform.position, value, allowScaling: true, white);
		}
		if (renderPostProcessing)
		{
			Gizmos.DrawIcon(transform.position, text + "Camera_PostProcessing.png", allowScaling: true, white);
		}
	}
}
