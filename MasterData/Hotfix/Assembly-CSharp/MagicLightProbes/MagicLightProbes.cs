using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace MagicLightProbes;

[HelpURL("https://motion-games-studio.gitbook.io/magic-light-probes/system-components/main-component")]
[ExecuteInEditMode]
public class MagicLightProbes : MonoBehaviour
{
	public struct OEPDLNCFDFB(int POENKAMMMBN, Vector3 NOKKGPADENC, Vector3 JGFBPOKOFCI)
	{
		public int EGAIAPGHPPB = POENKAMMMBN;

		public Vector3 OPADFCOKLIM = NOKKGPADENC;

		public Vector3 NBJGIELGOGN = JGFBPOKOFCI;
	}

	public enum CFIECCOPDGG
	{
		VerticalDublicating,
		FullFilling,
		SeparateFilling
	}

	public enum GEIDKHCKEIF
	{
		Simple,
		Advanced
	}

	public enum FJCDDPPFPIP
	{
		Always,
		OnSelection
	}

	public enum IOJLCBAKOIG
	{
		MaximumHeight,
		GeometryCollision,
		GeometryIntersections,
		NearGeometry,
		OutOfRange,
		OutOfRangeBorders,
		ShadingBorders,
		ContrastAreas,
		NearLights,
		LightIntensity,
		UnlitProbes,
		EqualProbes,
		GeometryEdges,
		EqualColor
	}

	public enum PPABFKJNMJJ
	{
		Accepted,
		Culled,
		Both
	}

	public enum BOBCAGOEKNA
	{
		GeometryEdges,
		GeneralCalculation
	}

	[Serializable]
	private struct TempPointData(Vector3 NOKKGPADENC)
	{
		public float xPos = NOKKGPADENC.x;

		public float yPos = NOKKGPADENC.y;

		public float zPos = NOKKGPADENC.z;
	}

	[Serializable]
	public class WorkPathFoundEvent : UnityEvent<string>
	{
		public WorkPathFoundEvent()
		{
			//IL_0003: Invalid comparison between Unknown and I8
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((long)/*Error near IL_0004: Stack underflow*/ >= ((long[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}
	}

	private const string EFGGFPBBDGM = "/Passes/Compute Shaders/";

	public IEnumerator colorThresholdRecalculationRoutine;

	public IEnumerator lightProbesVolumeCalculatingRoutine;

	public IEnumerator lightProbesVolumeCalculatingSubRoutine;

	public IEnumerator executingPassesRoutine;

	public IEnumerator volumeDivideingRoutine;

	public List<string> groundAndFloorKeywords = new List<string>();

	public List<string> storedGroundAndFloorKeywords = new List<string>();

	public GameObject probesVolume;

	public bool useDynamicDensity;

	public float volumeSpacing = 0.4f;

	public float volumeSpacingMin = 0.4f;

	public float volumeSpacingMax = 5f;

	public float cornersDetectionThreshold = 0.4f;

	public float cornersDetectionThresholdMin = 0.4f;

	public float cornersDetectionThresholdMax = 5f;

	public float lastCornersDetectionThreshold;

	public float lastCornersDetectionThresholdMin;

	public float lastCornersDetectionThresholdMax;

	public int lastMaxProbesInVolume;

	public int maxProbesInVolume = 10000;

	public int defaultMaxProbesCount;

	public float lastVolumeSpacing;

	public float lastVolumeSpacingMin;

	public float lastVolumeSpacingMax;

	public bool volumeSpacingChanged;

	public bool tooManySubVolumes;

	public CFIECCOPDGG fillingMode = CFIECCOPDGG.SeparateFilling;

	public GEIDKHCKEIF workflow;

	public float maxHeightAboveGeometry = 3.5f;

	public float lastMaxHeightAboveGeometry;

	public float maxHeightAboveTerrain = 3.5f;

	public bool considerDistanceToLights = true;

	public float lightIntensityTreshold = 0.5f;

	public float colorTreshold = 0.01f;

	public float collisionDetectionRadius = 0.1f;

	public bool saveProbesNearbyGeometry = true;

	public float cornerProbesSpacing = 0.5f;

	public float nearbyGeometryDetectionRadius = 0.5f;

	public float nearbyGeometryDetectionRadiusMin;

	public float nearbyGeometryDetectionRadiusMax;

	public float distanceFromNearbyGeometry = 0.1f;

	public bool fillEquivalentVolume;

	public float equivalentVolumeFillingRate;

	public bool fillUnlitVolume;

	public bool fillFreeVolume = true;

	public float unlitVolumeFillingRate;

	public float freeVolumeFillingRate = 0.01f;

	public bool cullAcceptedVolume;

	public float acceptedVolumeFillingRate;

	public float nearbyGeometryVolumeFillingRate;

	public float verticalDublicatingHeight = 3.5f;

	public float verticalDublicatingStep = 1f;

	public LayerMask raycastFilter;

	public List<MLPLight> excludedLights = new List<MLPLight>();

	public LayerMask layerMask = 1;

	public int firstCollisionLayer;

	public bool useMultithreading = true;

	public GameObject previousSelection;

	public bool unloaded;

	public bool sceneChanging;

	public bool waitForPrevious;

	public MagicLightProbes previousVolume;

	public bool optimizeForMixedLighting;

	public bool lastOptimizeForMixedLightingValue;

	public bool lastUseDynamicDensityValue;

	public bool preventLeakageThroughWalls;

	public bool useVolumeBottom;

	public bool placeProbesOnGeometryEdges = true;

	public float lastColorThreshold;

	public float lastLightIntensityThreshold;

	public float lastEquivalentVolumeFillingRate;

	public float lastUnlitVolumeFillingRate;

	public float lastFreeVolumeFillingRate;

	public float lastCornerProbesSpacing;

	public float lastDistanceFromGeometry;

	public bool debugMode;

	public float debugObjectScale = 0.1f;

	public FJCDDPPFPIP boundsDisplayMode;

	public IOJLCBAKOIG debugPass;

	public PPABFKJNMJJ drawMode;

	public bool debugShowLightIntensity;

	public bool showPreviewGrid;

	public bool nextStep;

	public bool cullByColor = true;

	public bool forceSaveProbesOnShadingBorders = true;

	public string dataPath;

	public string workPath;

	public bool workPathFound;

	public List<Vector3> localFinishedPositions = new List<Vector3>();

	public ComputeShader calculateVolumeFilling;

	public ComputeShader calculateProbeSpacing;

	public ComputeShader calculateDistanceFromGeometry;

	public MLPVolume currentVolume;

	public MLPQuickEditing quickEditingComponent;

	public bool recalculationRequired;

	private List<Collider> MEHPJOLIAHA = new List<Collider>();

	private List<Collider> JMCDJBEADCH = new List<Collider>();

	private List<FDFFBJICMBB> LFPJHEJKBOO = new List<FDFFBJICMBB>();

	private List<FDFFBJICMBB> IABAGDFMALO = new List<FDFFBJICMBB>();

	private List<GameObject> KFMKLNOMPOI = new List<GameObject>();

	private List<GameObject> KBEIBJJCABP = new List<GameObject>();

	private List<GameObject> DANOOBPAKND = new List<GameObject>();

	private GameObject KPMKKMAIGHL;

	private OEPDLNCFDFB MBFPNEJDELO;

	private Vector3 IOOJBBHJBDO;

	private GameObject NJCOPEGAJAL;

	public bool cancelCombination;

	public List<IEnumerator> passesToExecute = new List<IEnumerator>();

	public List<GameObject> staticObjects = new List<GameObject>();

	public List<MLPLight> lights = new List<MLPLight>();

	public List<FDFFBJICMBB> tmpSharedPointsArray = new List<FDFFBJICMBB>();

	public List<FDFFBJICMBB> tmpOutOfRangePoints = new List<FDFFBJICMBB>();

	public List<FDFFBJICMBB> tmpOutOfMaxHeightPoints = new List<FDFFBJICMBB>();

	public List<FDFFBJICMBB> tmpGeometryCollisionPoints = new List<FDFFBJICMBB>();

	public List<FDFFBJICMBB> tmpContrastOnOutOfRangePoints = new List<FDFFBJICMBB>();

	public List<FDFFBJICMBB> tmpContrastShadingBordersPoints = new List<FDFFBJICMBB>();

	public List<FDFFBJICMBB> tmpUnlitPoints = new List<FDFFBJICMBB>();

	public List<FDFFBJICMBB> tmpFreePoints = new List<FDFFBJICMBB>();

	public List<FDFFBJICMBB> tmpNearbyGeometryPoints = new List<FDFFBJICMBB>();

	public List<FDFFBJICMBB> tmpPointsNearGeometryIntersections = new List<FDFFBJICMBB>();

	public List<FDFFBJICMBB> tmpNearbyLightsPoints = new List<FDFFBJICMBB>();

	public List<FDFFBJICMBB> tmpEqualPoints = new List<FDFFBJICMBB>();

	public List<FDFFBJICMBB> debugCulledPoints = new List<FDFFBJICMBB>();

	public List<FDFFBJICMBB> debugAcceptedPoints = new List<FDFFBJICMBB>();

	public List<GameObject> subVolumesDivided = new List<GameObject>();

	public List<Vector3> points = new List<Vector3>();

	public List<OEPDLNCFDFB> innerVolumes = new List<OEPDLNCFDFB>();

	public List<OEPDLNCFDFB> subVolumesParameters = new List<OEPDLNCFDFB>();

	public List<MagicLightProbes> innerVolumesObjects = new List<MagicLightProbes>();

	public List<LayerMask> layerMasks = new List<LayerMask>();

	public List<Vector3> transformedPoints = new List<Vector3>();

	public string assetEditorPath;

	public MagicLightProbes parentVolume;

	public static bool operationalDataLost = true;

	public bool localOperationalDataLost = true;

	public bool recombinationNeeded;

	public bool isInBackground;

	public bool realtimeEditing;

	public bool calculated;

	public bool calculatingError;

	public int xPointsCount;

	public int yPointsCount;

	public int zPointsCount;

	public float prevVolumeScaleX;

	public float prevVolumeScaleY;

	public float prevVolumeScaleZ;

	public int totalProbes;

	public int totalProbesInSubVolume;

	public int totalProbesInVolume;

	public bool calculatingVolume;

	public bool calculatingVolumeSubPass;

	public string currentPass;

	public int currentPassProgressCounter;

	public int currentPassProgressFrameSkipper;

	public float totalProgress;

	public float currentPassProgress;

	public int selectedTab;

	public bool showOptionsInManagerWindow;

	public bool restored = true;

	public int currentVolumePart;

	public float eta;

	public bool changed;

	public bool redivideParts;

	public bool combinedVolumeError;

	private bool MKBANAOGCDF;

	private int MJIGAJKHMBC;

	private int MCONBCIHNJD;

	private float BKAHDCCPEHL;

	private float JIOKLLGBMKC;

	private bool BFOPCLOLOFE;

	private bool NDFDBBEPJNA(int CCFNJIAIHMB, int LJIIFBMDKCB = 100)
	{
		totalProgress = (float)MJIGAJKHMBC / (float)CCFNJIAIHMB * 100f;
		MJIGAJKHMBC++;
		MCONBCIHNJD++;
		if (MCONBCIHNJD == LJIIFBMDKCB)
		{
			MCONBCIHNJD = 0;
			return true;
		}
		return false;
	}

	public bool JONMCMPPKML(int CCFNJIAIHMB, int LJIIFBMDKCB = 100)
	{
		currentPassProgress = (float)currentPassProgressCounter / (float)CCFNJIAIHMB * 100f;
		currentPassProgressCounter++;
		currentPassProgressFrameSkipper++;
		if (currentPassProgressFrameSkipper == LJIIFBMDKCB)
		{
			currentPassProgressFrameSkipper = 0;
			return true;
		}
		return false;
	}

	public void FDGAACPJGDL(FDFFBJICMBB GEOMCCHHNHA)
	{
		bool flag = true;
		List<FDFFBJICMBB> list = new List<FDFFBJICMBB>();
		foreach (FDFFBJICMBB item in tmpSharedPointsArray)
		{
			if (Vector3.Distance(item.OPADFCOKLIM, GEOMCCHHNHA.OPADFCOKLIM) <= 2f)
			{
				list.Add(item);
			}
		}
		foreach (FDFFBJICMBB item2 in list)
		{
			if (!item2.ENEKGJHIKEJ && !item2.LBIJFEMAOKF)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			tmpSharedPointsArray.Add(GEOMCCHHNHA);
		}
	}
}
