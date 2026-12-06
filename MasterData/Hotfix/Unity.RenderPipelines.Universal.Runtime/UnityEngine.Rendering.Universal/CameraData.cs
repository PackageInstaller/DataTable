using System;
using System.Collections.Generic;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Rendering.Universal;

[MovedFrom("UnityEngine.Rendering.LWRP")]
public struct CameraData
{
	public Camera camera;

	public CameraRenderType renderType;

	public RenderTexture targetTexture;

	public RenderTextureDescriptor cameraTargetDescriptor;

	internal Matrix4x4 viewMatrix;

	internal Matrix4x4 projectionMatrix;

	internal Rect pixelRect;

	internal int pixelWidth;

	internal int pixelHeight;

	internal float aspectRatio;

	public float renderScale;

	public bool clearDepth;

	public bool isSceneViewCamera;

	public bool isDefaultViewport;

	public bool isHdrEnabled;

	public bool requiresDepthPrepass;

	public bool requiresDepthTexture;

	public bool requiresOpaqueTexture;

	public bool isNeedAlpha;

	public bool isUIClearColor;

	public bool requiresDepthTextureForOpaquePostFX;

	public bool requiresDepthTextureForPostFX;

	public DepthPassPipeline depthPassPipeline;

	public bool requiresDepthTextureForSucceedingOperation;

	public SortingCriteria defaultOpaqueSortFlags;

	public bool isStereoEnabled;

	internal int numberOfXRPasses;

	internal bool isXRMultipass;

	public float maxShadowDistance;

	public bool postProcessEnabled;

	public bool opaqueDepthOnlyEnabled;

	public IEnumerator<Action<RenderTargetIdentifier, CommandBuffer>> captureActions;

	public LayerMask volumeLayerMask;

	public Transform volumeTrigger;

	public bool isStopNaNEnabled;

	public bool isDitheringEnabled;

	public AntialiasingMode antialiasing;

	public SMAAQuality smaaQuality;

	public SMAAEdgeDection smaaEdgeDetection;

	public FXAAQuality fxaaQuality;

	public bool enableSGSR;

	public bool hasHSR;

	public ResolutionQuality resolutionQuality;

	internal ScriptableRenderer renderer;

	public bool closeAdditionalLightShadowForCharacter;

	public bool validAdditionalLightShadow;
}
