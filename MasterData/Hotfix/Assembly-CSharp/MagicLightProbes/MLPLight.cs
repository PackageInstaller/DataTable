using System.Collections.Generic;
using UnityEngine;

namespace MagicLightProbes;

[DisallowMultipleComponent]
[ExecuteInEditMode]
[HelpURL("https://motion-games-studio.gitbook.io/magic-light-probes/system-components/mlp-light")]
public class MLPLight : MonoBehaviour
{
	public enum MLCBECDEKDF
	{
		AccurateShadows,
		LightIntensity
	}

	public enum PKEFOKAPFKC
	{
		Spot,
		Directional,
		Point,
		Area,
		Mesh
	}

	public enum KBCLDECPAAF
	{
		Area = 3,
		Mesh
	}

	public enum AONNBPAIPIC
	{
		Auto,
		Custom
	}

	public enum LNECLFFOPMI
	{
		Shadowmask,
		DistanceShadowmask
	}

	public PKEFOKAPFKC lightType;

	public PKEFOKAPFKC lastLightType;

	public KBCLDECPAAF lightTypeMA;

	public MLCBECDEKDF calculationMode;

	public AONNBPAIPIC tracePointSettingMode;

	public LightmapBakeType lightMode;

	public LNECLFFOPMI shadowmaskMode;

	public Light targetLight;

	public GameObject parentGameObject;

	public Vector3 position;

	public Vector3 forward;

	public bool saveNearbyProbes;

	public float saveRadius;

	public float range;

	public bool useSourceParameters;

	public bool reverseDirection;

	public float angle;

	public bool customTracePoints;

	public bool accurateTrace;

	public int accuracy;

	public int lastAccuracy;

	public bool isDirectional;

	public float tracePointSize = 0.3f;

	public float lastTracePointSize;

	public MeshFilter lastMesh;

	public List<GameObject> tracePoints = new List<GameObject>();

	public List<MLPTracePoint> tracePointsData = new List<MLPTracePoint>();

	public MLPTracePoint mainTracePoint;

	public MagicLightProbes parentVolume;

	public bool showOptionsInManagerWindow;

	public float intensity;

	public bool resetEditor;

	public bool showLightOnScene;

	public bool saveOnOutOfRange;

	public bool isHDRP;

	public Vector2 hdrpAreaSize;
}
