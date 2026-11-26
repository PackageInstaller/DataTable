using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public sealed class EffectToolLODUtils
{
	public static Color[] LODColors = new Color[11]
	{
		new Color(0.4831376f, 0.6211768f, 0.0219608f, 1f),
		new Color(0.279216f, 0.4078432f, 0.5835296f, 1f),
		new Color(0.2070592f, 0.5333336f, 0.6556864f, 1f),
		new Color(0.5333336f, 0.16f, 0.0282352f, 1f),
		new Color(0.3827448f, 0.2886272f, 0.5239216f, 1f),
		new Color(0.8f, 0.4423528f, 0f, 1f),
		new Color(0.4486272f, 0.4078432f, 0.050196f, 1f),
		new Color(0.7749016f, 0.6368624f, 0.0250984f, 1f),
		new Color(0.4831376f, 0.6211768f, 0.0219608f, 1f),
		new Color(0.279216f, 0.4078432f, 0.5835296f, 1f),
		new Color(0.2070592f, 0.5333336f, 0.6556864f, 1f)
	};

	public static string[] LODNames = new string[11]
	{
		"LOD 0", "LOD 1", "LOD 2", "LOD 3", "LOD 4", "LOD 5", "LOD 6", "LOD 7", "LOD 8", "LOD 9",
		"..."
	};

	public static readonly string LODCulled = "Culled";

	public static readonly Color CulledLODColor = new Color(0.4f, 0f, 0f, 1f);
}
