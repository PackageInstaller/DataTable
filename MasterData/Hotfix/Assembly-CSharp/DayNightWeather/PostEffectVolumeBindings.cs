using System;
using UnityEngine;

namespace DayNightWeather;

[Serializable]
public class PostEffectVolumeBindings
{
	public string vignetteVolumePath = "_PostEffect";

	[HideInInspector]
	public string vignetteVolumeGlobalObjectId;

	public string colorLookupVolumePath = "_PostEffect";

	[HideInInspector]
	public string colorLookupVolumeGlobalObjectId;

	public string shadowsMidtonesHighlightsVolumePath = "_PostEffect";

	[HideInInspector]
	public string shadowsMidtonesHighlightsVolumeGlobalObjectId;

	public string exponentialHeightFogVolumePath = "_PostEffect";

	[HideInInspector]
	public string exponentialHeightFogVolumeGlobalObjectId;

	public string cloudShadowVolumePath = "_PostEffect";

	[HideInInspector]
	public string cloudShadowVolumeGlobalObjectId;

	public string colorAdjustmentsVolumePath = "_PostEffect";

	[HideInInspector]
	public string colorAdjustmentsVolumeGlobalObjectId;

	public string gameScenePath = "_PostEffect";

	[HideInInspector]
	public string gameSceneGlobalObjectId;

	public string weatherManagerPath = "_PostEffect";

	[HideInInspector]
	public string weatherManagerGlobalObjectId;
}
