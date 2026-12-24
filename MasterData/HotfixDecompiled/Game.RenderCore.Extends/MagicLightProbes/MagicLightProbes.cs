namespace MagicLightProbes
{
	[ExecuteInEditMode]
	[HelpURL("https://motion-games-studio.gitbook.io/magic-light-probes/system-components/main-component")]
	public class MagicLightProbes : MonoBehaviour
	{
		public struct VolumeParameters(int _volumeIndex, Vector3 _position, Vector3 _demensions)
		{
			public int volumeIndex = _volumeIndex;

			public Vector3 position = _position;

			public Vector3 demensions = _demensions;
		}

		public enum FillingMode
		{
			VerticalDublicating,
			FullFilling,
			SeparateFilling
		}

		public enum ExcludingLightsMode
		{
			AllInList,
			AllExceptInList
		}

		public enum Workflow
		{
			Simple,
			Advanced
		}

		public enum BoundsDisplayMode
		{
			Always,
			OnSelection
		}

		public enum DebugPasses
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

		public enum DrawModes
		{
			Accepted,
			Culled,
			Both
		}

		public enum CalculationTarget
		{
			GeometryEdges,
			GeneralCalculation
		}

		[Serializable]
		private struct TempPointData(Vector3 _position)
		{
			public float xPos = _position.x;

			public float yPos = _position.y;

			public float zPos = _position.z;
		}

		[Serializable]
		public class WorkPathFoundEvent : UnityEvent<string>
		{
		}

		private const string COMPUTE_SHADERS_FOLDER = "/Passes/ComputeShaders/";

		public IEnumerator colorThresholdRecalculationRoutine;

		public IEnumerator lightProbesVolumeCalculatingRoutine;

		public IEnumerator lightProbesVolumeCalculatingSubRoutine;

		public IEnumerator executingPassesRoutine;

		public IEnumerator volumeDivideingRoutine;

		public bool autoSaveSettings;

		public MLPSettings lastSettingsAsset;

		public List<string> groundAndFloorObjects = new List<string>();

		public List<string> storedGroundAndFloorKeywords = new List<string>();

		public GameObject probesVolume;

		public bool useDynamicDensity;

		public float volumeSpacing = -1116974225;

		public float volumeSpacingMin = -1116974225;

		public float volumeSpacingMax = -2146324607;

		public float cornersDetectionThreshold = -1116974225;

		public float cornersDetectionThresholdMin = -1116974225;

		public float cornersDetectionThresholdMax = -2146324607;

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

		public FillingMode fillingMode = (FillingMode)2;

		public ExcludingLightsMode excludingLightsMode;

		public MLPSettings settingsAsset;

		public Workflow workflow;

		public float maxHeightAboveGeometry = -367162369;

		public float lastMaxHeightAboveGeometry;

		public float maxHeightAboveTerrain = -367162369;

		public bool considerDistanceToLights = (byte)(1) != 0;

		public float lightIntensityTreshold = 1671585825;

		public float colorTreshold = 755033775;

		public float collisionDetectionRadius = 1657413863;

		public bool saveProbesNearbyGeometry = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public float cornerProbesSpacing = 1671585825;

		public float nearbyGeometryDetectionRadius = 1671585825;

		public float nearbyGeometryDetectionRadiusMin;

		public float nearbyGeometryDetectionRadiusMax;

		public float distanceFromNearbyGeometry = 1657413863;

		public bool fillEquivalentVolume;

		public float equivalentVolumeFillingRate;

		public bool fillUnlitVolume;

		public bool fillFreeVolume = (byte)(1) != 0;

		public float unlitVolumeFillingRate;

		public float freeVolumeFillingRate = 755033775;

		public bool cullAcceptedVolume;

		public float acceptedVolumeFillingRate;

		public float nearbyGeometryVolumeFillingRate;

		public float verticalDublicatingHeight = -367162369;

		public float verticalDublicatingStep = 1908845755;

		public LayerMask raycastFilter;

		public List<MLPLight> excludedLights = new List<MLPLight>();

		public LayerMask layerMask = (LayerMask)(1);

		public int firstCollisionLayer;

		public bool useMultithreading = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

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

		public bool placeProbesOnGeometryEdges = (byte)(1) != 0;

		public bool queryHitBackfaces;

		public float lastColorThreshold;

		public float lastLightIntensityThreshold;

		public float lastEquivalentVolumeFillingRate;

		public float lastUnlitVolumeFillingRate;

		public float lastFreeVolumeFillingRate;

		public float lastCornerProbesSpacing;

		public float lastDistanceFromGeometry;

		public bool debugMode;

		public float debugObjectScale = 1657413863;

		public BoundsDisplayMode boundsDisplayMode;

		public DebugPasses debugPass;

		public DrawModes drawMode;

		public bool debugShowLightIntensity;

		public bool showPreviewGrid;

		public bool nextStep;

		public bool cullByColor = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public bool forceSaveProbesOnShadingBorders = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public string dataPath;

		public string workPath;

		public bool workPathFound;

		public List<Vector3> localFinishedPositions = new List<Vector3>();

		public ComputeShader calculateVolumeFilling;

		public ComputeShader calculateProbeSpacing;

		public ComputeShader calculateDistanceFromGeometry;

		public MLPVolume currentVolume;

		public bool recalculationRequired;

		private List<Collider> lightColliders = new List<Collider>();

		private List<Collider> objectColliders = new List<Collider>();

		private List<MLPPointData> finalDebugAcceptedPoints = new List<MLPPointData>();

		private List<MLPPointData> finalDebugCulledPoints = new List<MLPPointData>();

		private List<GameObject> tempObjects = new List<GameObject>();

		private List<GameObject> temporarilyDisabledDynamicObjects = new List<GameObject>();

		private List<GameObject> staticObjectsWithoutCollider = new List<GameObject>();

		public List<GameObject> finalStaticGameObjectsList = new List<GameObject>();

		private GameObject combinedVolumeObject;

		private VolumeParameters currentEditingVolume;

		private Vector3 currentSelectedObjectLastPosition;

		private GameObject lastSelectedObject;

		public bool cancelCombination;

		public List<IEnumerator> passesToExecute = new List<IEnumerator>();

		public List<GameObject> staticObjects = new List<GameObject>();

		public List<MLPLight> lights = new List<MLPLight>();

		public List<MLPPointData> tmpSharedPointsArray = new List<MLPPointData>();

		public List<MLPPointData> tmpOutOfRangePoints = new List<MLPPointData>();

		public List<MLPPointData> tmpOutOfMaxHeightPoints = new List<MLPPointData>();

		public List<MLPPointData> tmpGeometryCollisionPoints = new List<MLPPointData>();

		public List<MLPPointData> tmpContrastOnOutOfRangePoints = new List<MLPPointData>();

		public List<MLPPointData> tmpContrastShadingBordersPoints = new List<MLPPointData>();

		public List<MLPPointData> tmpUnlitPoints = new List<MLPPointData>();

		public List<MLPPointData> tmpFreePoints = new List<MLPPointData>();

		public List<MLPPointData> tmpNearbyGeometryPoints = new List<MLPPointData>();

		public List<MLPPointData> tmpPointsNearGeometryIntersections = new List<MLPPointData>();

		public List<MLPPointData> tmpNearbyLightsPoints = new List<MLPPointData>();

		public List<MLPPointData> tmpEqualPoints = new List<MLPPointData>();

		public List<MLPPointData> debugCulledPoints = new List<MLPPointData>();

		public List<MLPPointData> debugAcceptedPoints = new List<MLPPointData>();

		public List<GameObject> subVolumesDivided = new List<GameObject>();

		public List<Vector3> points = new List<Vector3>();

		public List<VolumeParameters> innerVolumes = new List<VolumeParameters>();

		public List<VolumeParameters> subVolumesParameters = new List<VolumeParameters>();

		public List<MagicLightProbes> innerVolumesObjects = new List<MagicLightProbes>();

		public List<LayerMask> layerMasks = new List<LayerMask>();

		public List<Vector3> transformedPoints = new List<Vector3>();

		public string assetEditorPath;

		public MagicLightProbes parentVolume;

		public static bool operationalDataLost = (byte)(1) != 0;

		public bool localOperationalDataLost = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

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

		public bool restored = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public int currentVolumePart;

		public float eta;

		public bool changed;

		public bool redivideParts;

		public bool combinedVolumeError;

		public bool isInPrefab;

		public Vector3 prefabPosition;

		public GameObject prefabRoot;

		public MLPPrefab prefabConnectionObject;

		public string prefabRootName;

		public bool calculatedFromPrefab;

		public string prefabUID;

		private bool passesExecuting;

		private int totalProgressCounter;

		private int totalProgressFrameSkipper;

		private float startTime;

		private float endTime;

		private bool scenePreparing;

		public void CheckForNearContrast(MLPPointData pointForCheck)
		{
			switch (0)
			{
			}
			bool flag = (byte)(1) != 0;
			List<MLPPointData> list = new List<MLPPointData>();
			List<MLPPointData>.Enumerator enumerator = tmpSharedPointsArray.GetEnumerator();
			try
			{
				MLPPointData current = default;
				while (true)
				{
					IL_0096:
					int num = 2;
					while (true)
					{
						switch (num)
						{
						default:
							current = enumerator.Current;
							if (Vector3.Distance((current.position), (pointForCheck.position)) <= -1492999995)
							{
								num = 0;
								continue;
							}
							break;
						case 2:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0044;
							}
							num = 1;
							continue;
						case 0:
							list.Add(current);
							break;
						}
						goto IL_0096;
						continue;
						end_IL_0044:
						break;
					}
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			enumerator = list.GetEnumerator();
			try
			{
				MLPPointData current2 = default;
				while (true)
				{
					IL_0138:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								goto end_IL_010b;
							}
							num = 2;
							continue;
						case 3:
							flag = (byte)(0) != 0;
							goto end_IL_010b;
						case 1:
							if (!current2.contrastOnShadingArea)
							{
								num = 3;
								continue;
							}
							break;
						default:
							current2 = enumerator.Current;
							if (!current2.contrastOnOutOfRangeArea)
							{
								num = 1;
								continue;
							}
							break;
						}
						goto IL_0138;
						continue;
						end_IL_010b:
						break;
					}
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			if (flag)
			{
				switch (0)
				{
				}
				tmpSharedPointsArray.Add(pointForCheck);
			}
		}

		public bool UpdateProgress(int count, int period = 100)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					currentPassProgressFrameSkipper = 0;
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				}
				currentPassProgress = (float)currentPassProgressCounter / (float)count * -1148162845;
				currentPassProgressCounter = ExprUtility.Add((currentPassProgressCounter), (1));
				currentPassProgressFrameSkipper += 1;
				num = ((currentPassProgressFrameSkipper == period) ? 1 : 0);
			}
		}

		private bool UpdateTotalProgress(int count, int period = 100)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					totalProgressFrameSkipper = 0;
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				totalProgress = (float)totalProgressCounter / (float)count * -1148162845;
				totalProgressCounter += 1;
				totalProgressFrameSkipper += 1;
				num = ((totalProgressFrameSkipper == period) ? 2 : 1);
			}
		}
	}
}
