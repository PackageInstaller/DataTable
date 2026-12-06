using UnityEngine;
using UnityEngine.Rendering;

public class LightingScenarioData : ScriptableObject
{
	public string sceneName;

	public int terrainCount = 1;

	public RendererInfo[] rendererInfos;

	public Texture2D[] lightmaps;

	public Texture2D[] lightmapsDir;

	public Texture2D[] shadowMasks;

	public LightmapsMode lightmapsMode;

	public SphericalHarmonicsL2[] lightProbes;
}
