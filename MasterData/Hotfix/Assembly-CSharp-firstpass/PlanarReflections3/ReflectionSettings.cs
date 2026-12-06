using System;
using UnityEngine;

namespace PlanarReflections3;

[Serializable]
public class ReflectionSettings
{
	public bool useCustomRenderer;

	public int customRendererIndex = 5;

	public HDFCBGBKJED resolutionMode;

	public NGKEBMJKIGD reflectionClipMode;

	public Vector2 explicitResolution = new Vector2(1024f, 1024f);

	public float resolutionDownscale = 0.5f;

	public int targetFramerate;

	public bool everyFrameUpdate;

	public bool useCustomComponents;

	public string[] customComponentNames = new string[0];

	public bool autoSynchComponents;

	public float nearClipDistance = 0.05f;

	public float farClipDistance = 100f;

	public bool customShadowDistance;

	public bool updateOnCastOnly;

	public float shadowDistance = 25f;

	public RenderingPath renderingPath = RenderingPath.Forward;

	public int pixelLights = -1;

	public bool useMipMaps = true;

	public bool useAntialiasing;

	public bool usePostFX;

	public IJPICJKCFMM PostFXSettingsMode;

	public bool forceFloatOutput;

	public bool useDepth;

	public LayerMask reflectLayers = 1;

	public bool occlusionCulling;

	public bool trackCamerasWithTag;

	public string CamerasTag = "MainCamera";
}
