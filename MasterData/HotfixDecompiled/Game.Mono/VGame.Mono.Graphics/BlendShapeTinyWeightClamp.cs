namespace VGame.Mono.Graphics
{
	[DefaultExecutionOrder(200000)]
	public sealed class BlendShapeTinyWeightClamp : MonoBehaviour
	{
		private enum ShapeKind : byte
		{
			Unknown,
			Probing,
			Driven,
			Static
		}

		private sealed class ShapeState
		{
			public Mesh Mesh;

			public ShapeKind[] Kinds;

			public float[] Saved;
		}

		public const int ExecutionOrder = 200000;

		private const float RefreshIntervalSeconds = 2f;

		private static BlendShapeTinyWeightClamp instance;

		private readonly List<SkinnedMeshRenderer> renderers = new List<SkinnedMeshRenderer>();

		private readonly List<SkinnedMeshRenderer> scratch = new List<SkinnedMeshRenderer>();

		private readonly Dictionary<SkinnedMeshRenderer, ShapeState> shapeStates = new Dictionary<SkinnedMeshRenderer, ShapeState>();

		private readonly List<SkinnedMeshRenderer> staleStates = new List<SkinnedMeshRenderer>();

		private Camera[] cameras = new Camera[8];

		private int cameraCount;

		private int cachedVersion = -1;

		private float nextRefreshTime;

		public static int LastClearedCount { get; private set; }

		public static int LastNearCount { get; private set; }

		public static int LastMidCount { get; private set; }

		public static int LastFarCount { get; private set; }

		public static void EnsureRunner()
		{
			if (!(UnityEngine.Object)(instance) != (UnityEngine.Object)(null) && Application.isPlaying)
			{
				GameObject gameObject = new GameObject("[BlendShapeTinyWeightClamp]");
				((UnityEngine.Object)(gameObject)).hideFlags = (HideFlags)(61);
				UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(gameObject));
				instance = ((GameObject)(gameObject)).AddComponent<BlendShapeTinyWeightClamp>();
			}
		}

		private void LateUpdate()
		{
			BlendShapeWeightDiagnostics.TickBeforeClamp();
			if (!BlendShapeOptimization.TinyWeightClampActive)
			{
				BlendShapeTinyWeightClamp.LastClearedCount = (0);
				BlendShapeTinyWeightClamp.LastFarCount = (0);
				BlendShapeTinyWeightClamp.LastMidCount = (0);
				BlendShapeTinyWeightClamp.LastNearCount = (0);
				return;
			}
			CharMaterialControllerManager charMaterialControllerManager = CharMaterialControllerManager.Instance;
			if (((CharMaterialControllerManager)(charMaterialControllerManager)).Version != cachedVersion || Time.unscaledTime >= nextRefreshTime)
			{
				((BlendShapeTinyWeightClamp)(this)).RefreshRenderers((CharMaterialControllerManager)(charMaterialControllerManager));
			}
			float tinyWeightThreshold = BlendShapeOptimization.TinyWeightThreshold;
			bool flag = BlendShapeOptimization.ScreenSizeLodEnabled && ((BlendShapeTinyWeightClamp)(this)).CollectCameras();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			for (int i = 0; i < renderers.Count; i++)
			{
				SkinnedMeshRenderer skinnedMeshRenderer = renderers[i];
				if ((UnityEngine.Object)(skinnedMeshRenderer) == (UnityEngine.Object)(null) || !((Renderer)(skinnedMeshRenderer)).enabled || !((GameObject)(((UnityEngine.Component)(skinnedMeshRenderer)).gameObject)).activeInHierarchy || (!((Renderer)(skinnedMeshRenderer)).isVisible && !((SkinnedMeshRenderer)(skinnedMeshRenderer)).updateWhenOffscreen))
				{
					continue;
				}
				Mesh mesh = ((SkinnedMeshRenderer)(skinnedMeshRenderer)).sharedMesh;
				if ((UnityEngine.Object)(mesh) == (UnityEngine.Object)(null))
				{
					continue;
				}
				float num5 = tinyWeightThreshold;
				if (flag)
				{
					float num6 = ((BlendShapeTinyWeightClamp)(this)).GetMaxScreenFraction((SkinnedMeshRenderer)(skinnedMeshRenderer));
					if (num6 < BlendShapeOptimization.FarScreenFraction)
					{
						num5 = Mathf.Max((num5), (BlendShapeOptimization.FarWeightThreshold));
						num4++;
					}
					else if (num6 < BlendShapeOptimization.MidScreenFraction)
					{
						num5 = Mathf.Max((num5), (BlendShapeOptimization.MidWeightThreshold));
						num3++;
					}
					else
					{
						num2++;
					}
				}
				int num7 = ((Mesh)(mesh)).blendShapeCount;
				ShapeState shapeState = ((BlendShapeTinyWeightClamp)(this)).GetShapeState((SkinnedMeshRenderer)(skinnedMeshRenderer), (Mesh)(mesh), (num7));
				for (int j = 0; j < num7; j++)
				{
					float num8 = ((SkinnedMeshRenderer)(skinnedMeshRenderer)).GetBlendShapeWeight((j));
					ShapeKind shapeKind = shapeState.Kinds[j];
					if (shapeKind == ShapeKind.Probing)
					{
						if (num8 == 0f)
						{
							num8 = shapeState.Saved[j];
							((SkinnedMeshRenderer)(skinnedMeshRenderer)).SetBlendShapeWeight((j), (num8));
							shapeKind = ShapeKind.Static;
						}
						else
						{
							shapeKind = ShapeKind.Driven;
						}
						shapeState.Kinds[j] = shapeKind;
					}
					if (num8 == 0f)
					{
						continue;
					}
					float num9 = Mathf.Abs((num8));
					if (num9 < tinyWeightThreshold)
					{
						((SkinnedMeshRenderer)(skinnedMeshRenderer)).SetBlendShapeWeight((j), (0f));
						num++;
					}
					else if (!(num9 >= num5) && shapeKind != ShapeKind.Static)
					{
						if (shapeKind == ShapeKind.Unknown)
						{
							shapeState.Saved[j] = num8;
							shapeState.Kinds[j] = ShapeKind.Probing;
						}
						((SkinnedMeshRenderer)(skinnedMeshRenderer)).SetBlendShapeWeight((j), (0f));
						num++;
					}
				}
			}
			BlendShapeTinyWeightClamp.LastClearedCount = (num);
			BlendShapeTinyWeightClamp.LastNearCount = (num2);
			BlendShapeTinyWeightClamp.LastMidCount = (num3);
			BlendShapeTinyWeightClamp.LastFarCount = (num4);
		}

		private ShapeState GetShapeState(SkinnedMeshRenderer smr, Mesh mesh, int count)
		{
			if (!shapeStates.TryGetValue(smr, out var value))
			{
				value = new ShapeState();
				shapeStates.Add(smr, value);
			}
			if ((UnityEngine.Object)(value.Mesh) != (UnityEngine.Object)(mesh) || value.Kinds == null || value.Kinds.Length != count)
			{
				value.Mesh = mesh;
				value.Kinds = new ShapeKind[count];
				value.Saved = new float[count];
			}
			return value;
		}

		private bool CollectCameras()
		{
			int num = Camera.allCamerasCount;
			if (num > cameras.Length)
			{
				cameras = new Camera[Mathf.NextPowerOfTwo((num))];
			}
			cameraCount = ((num > 0) ? Camera.GetAllCameras((cameras)) : 0);
			return cameraCount > 0;
		}

		private unsafe float GetMaxScreenFraction(SkinnedMeshRenderer smr)
		{
			Bounds bounds = ((Renderer)(smr)).bounds;
			Vector3 vector = ((Bounds*)((nint)(&bounds)))->center;
			Vector3 vector2 = ((Bounds*)((nint)(&bounds)))->extents;
			float num = ((Vector3*)((nint)(&vector2)))->magnitude;
			int num2 = 1 << ((GameObject)(((UnityEngine.Component)(smr)).gameObject)).layer;
			float num3 = 0f;
			for (int i = 0; i < cameraCount; i++)
			{
				Camera camera = cameras[i];
				if (!(UnityEngine.Object)(camera) == (UnityEngine.Object)(null) && !((Camera)(camera)).orthographic && (((Camera)(camera)).cullingMask & num2) != 0)
				{
					float num4 = Vector3.Distance((((Transform)(((UnityEngine.Component)(camera)).transform)).position), (vector)) - num;
					if (num4 <= 0.01f)
					{
						return 1f;
					}
					float num5 = num / (num4 * Mathf.Tan((((Camera)(camera)).fieldOfView * 0.5f * (MathF.PI / 180f))));
					if (num5 > num3)
					{
						num3 = num5;
					}
				}
			}
			if (!(num3 > 0f))
			{
				return 1f;
			}
			return num3;
		}

		private void RefreshRenderers(CharMaterialControllerManager manager)
		{
			cachedVersion = ((CharMaterialControllerManager)(manager)).Version;
			nextRefreshTime = Time.unscaledTime + 2f;
			renderers.Clear();
			List<CharMaterialController> list = ((CharMaterialControllerManager)(manager)).GetCharMaterialControllers();
			for (int i = 0; i < list.Count; i++)
			{
				CharMaterialController charMaterialController = list[i];
				if ((UnityEngine.Object)(charMaterialController) == (UnityEngine.Object)(null))
				{
					continue;
				}
				((UnityEngine.Component)(charMaterialController)).GetComponentsInChildren(((1)) != 0, (List<SkinnedMeshRenderer>)(scratch));
				for (int j = 0; j < scratch.Count; j++)
				{
					SkinnedMeshRenderer skinnedMeshRenderer = scratch[j];
					Mesh mesh = ((SkinnedMeshRenderer)(skinnedMeshRenderer)).sharedMesh;
					if ((UnityEngine.Object)(mesh) != (UnityEngine.Object)(null) && ((Mesh)(mesh)).blendShapeCount > 0)
					{
						renderers.Add(skinnedMeshRenderer);
					}
				}
			}
			scratch.Clear();
			foreach (SkinnedMeshRenderer key in shapeStates.Keys)
			{
				if ((UnityEngine.Object)(key) == (UnityEngine.Object)(null) || !renderers.Contains(key))
				{
					staleStates.Add(key);
				}
			}
			for (int k = 0; k < staleStates.Count; k++)
			{
				shapeStates.Remove(staleStates[k]);
			}
			staleStates.Clear();
		}

		private void OnDestroy()
		{
			if ((UnityEngine.Object)(instance) == (UnityEngine.Object)(this))
			{
				instance = null;
			}
		}
	}
}
