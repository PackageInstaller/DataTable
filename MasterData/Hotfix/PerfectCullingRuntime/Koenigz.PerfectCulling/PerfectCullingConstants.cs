using System;
using System.Collections.Generic;
using UnityEngine;

namespace Koenigz.PerfectCulling;

public static class PerfectCullingConstants
{
	public const int MaxRenderers = 65535;

	public const int SampleBatchCount = 2048;

	public const int CamBakeLayer = 30;

	public const PerfectCullingRenderToggleMode ToggleRenderMode = PerfectCullingRenderToggleMode.ToggleForceRenderingOff;

	public const bool SafetyChecks = true;

	public static readonly HashSet<Type> SupportedRendererTypes = new HashSet<Type>
	{
		typeof(MeshRenderer),
		typeof(SkinnedMeshRenderer)
	};

	public static Color ClearColor = Color.black;

	public static bool AllowSceneReload = true;

	public static readonly string MultiSceneTempPath = "Assets/PerfectCulling_Temp.unity";

	public const float VolumeInsideAlpha = 0.05f;

	public const int MaxNonEmptyCellSearchRange = 3;

	public const bool ReportInvalidRenderers = false;

	public const bool DisableConfirmationDialogs = false;
}
