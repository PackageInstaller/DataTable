using System;
using UnityEngine;

namespace DayNightWeather;

[Serializable]
public class SharedWeatherMaterialDefinition
{
	public const string DefaultAlbedoPropertyName = "_BaseColor";

	public const string DefaultEmissionPropertyName = "_EmissionColor";

	public string displayName;

	public string rendererHierarchyPath;

	[HideInInspector]
	public string rendererGlobalObjectId;

	[Min(0f)]
	public int materialSlotIndex;

	public Material material;

	public bool overrideAlbedo = true;

	public string albedoPropertyName = "_BaseColor";

	public bool overrideEmission;

	public string emissionPropertyName = "_EmissionColor";
}
