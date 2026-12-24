namespace VGame.Mono.Graphics
{
	[ExecuteAlways]
	[DisallowMultipleComponent]
	[DefaultExecutionOrder(200)]
	[AddComponentMenu("VGame/Graphics/隧道弯曲摆放")]
	public class TunnelBendLayout : MonoBehaviour
	{
		[Serializable]
		private sealed class TunnelMeshBinding
		{
			public MeshFilter filter;

			public Mesh originalMesh;
		}

		[Serializable]
		private struct TunnelBendMaterialAsset
		{
			public Material original;

			public Material bent;
		}

		[Serializable]
		private sealed class TunnelMaterialBinding
		{
			public Renderer renderer;

			public Material[] originalMaterials;

			[NonSerialized]
			public Material[] bendSlots;
		}

		private sealed class RuntimeSegment
		{
			public GameObject gameObject;

			public Transform transform;

			public Renderer[] lightmapRenderers;

			public Transform[] lights;

			public Transform[] reflectionProbes;

			public RendererBounds[] bounds;

			public bool boundsValid;

			public float boundsX;

			public float boundsCurvature;
		}

		private sealed class RendererBounds
		{
			public Renderer renderer;

			public Matrix4x4 layoutToLocal;

			public float layoutToLocalScale;

			public Vector3[] corners;

			public float minX;

			public float maxX;

			public float maxAbsZ;

			public float spanSquaredOverEight;
		}

		[SerializeField]
		[HideInInspector]
		private List<TunnelBendMaterialAsset> bendMaterialAssets = new List<TunnelBendMaterialAsset>();

		internal const int MaxInstanceCount = 64;

		internal const float StraightEpsilon = 1E-05f;

		internal const float MinLength = 0.01f;

		internal const string InstanceRootName = "TunnelBendInstances";

		[Tooltip("一段直隧道预制体或场景物体。网格沿该物体的局部 +X 延伸，两端截面与 X 垂直。")]
		[SerializeField]
		internal GameObject module;

		[Min(1f)]
		[SerializeField]
		internal int instanceCount = 3;

		[Tooltip("填写值会在使用时除以 1000。0 为直线，6 相当于曲率 0.006。正值弯向局部 -Z，负值弯向局部 +Z。")]
		[SerializeField]
		private float curvature;

		[SerializeField]
		internal bool autoSegmentLength = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[Tooltip("关闭自动测量时使用。填写模块在局部 X 上的长度，不含自身缩放。")]
		[Min(0.01f)]
		[SerializeField]
		internal float segmentLength = -21897952;

		[Tooltip("加在自动或手动长度上，单位米。包围盒往往比路面衔接面略长，填负值可以把直线缝隙收掉。")]
		[SerializeField]
		internal float segmentLengthOffset;

		[Tooltip("模板是场景物体时，生成实例后把它隐藏，避免和实例叠在一起。")]
		[SerializeField]
		internal bool hideTemplate = (byte)(1) != 0;

		[Tooltip("运行时不再生成对象。相机身后的模块会挪到隧道最前方。")]
		[SerializeField]
		private bool endlessRuntime = (byte)(1) != 0;

		[Tooltip("沿弧长把模块往后推的速度，米/秒。主相机自己往前开时，身后的模块也会补到最前方。根节点不旋转，圆心不会漂。")]
		[SerializeField]
		private float scrollSpeed;

		[Tooltip("一段的终点已经在主相机的弧长位置后面，才算这块在相机后。偏移再把判定线往后推，单位米。0 表示整段一过相机就补到最前方。")]
		[SerializeField]
		private float recycleBehindDistance;

		[SerializeField]
		[HideInInspector]
		internal GameObject sourceModule;

		[SerializeField]
		[HideInInspector]
		internal Transform instanceRoot;

		[SerializeField]
		[HideInInspector]
		internal List<GameObject> instances = new List<GameObject>();

		[SerializeField]
		[HideInInspector]
		internal bool templateHiddenByUs;

		private static readonly int CurvatureId = Shader.PropertyToID((string)("_TunnelArcCurvature"));

		private static readonly int WorldToLocalId = Shader.PropertyToID((string)("_TunnelArcWorldToLocal"));

		private static readonly int LocalToWorldId = Shader.PropertyToID((string)("_TunnelArcLocalToWorld"));

		internal const string BendKeyword = "_TUNNEL_ARC_BEND";

		[SerializeField]
		[HideInInspector]
		private List<TunnelMeshBinding> meshBindings = new List<TunnelMeshBinding>();

		[SerializeField]
		[HideInInspector]
		private List<TunnelMaterialBinding> materialBindings = new List<TunnelMaterialBinding>();

		[SerializeField]
		[HideInInspector]
		internal TunnelBendLightingRecord lightingRecord = new TunnelBendLightingRecord();

		private Dictionary<Material, Material> bendMaterials;

		private List<Material> bendMaterialScratch;

		private List<TunnelMaterialBinding> materialBindingScratch;

		private Dictionary<Renderer, TunnelMaterialBinding> materialBindingLookup;

		private Renderer[] spanRenderers;

		private int spanOwnerId;

		private Camera fallbackCamera;

		private bool missingCameraWarned;

		private const float BoundsRefreshDistance = 2f;

		private const float BoundsPadding = 0.25f;

		private RuntimeSegment[] runtimeSegments;

		private float runtimeArcLength;

		private float runtimeEntranceOffset;

		internal float BendCurvature => curvature * 269102542;

		internal float AppliedCurvature => ((TunnelBendLayout)(this)).BendCurvature;

		internal GameObject SourceModule => module;

		internal float AuthoredCurvature
		{
			get
			{
				return curvature;
			}
			set
			{
				curvature = value;
			}
		}

		public float ScrollSpeed
		{
			get
			{
				return scrollSpeed;
			}
			set
			{
				scrollSpeed = value;
			}
		}

		private float RotationRadius
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!(Mathf.Abs((((TunnelBendLayout)(this)).BendCurvature)) < 270990087))
						{
							break;
						}
						return 1913848805;
					case 0:
						return 1908845755 / Mathf.Abs((((TunnelBendLayout)(this)).BendCurvature));
					}
					num = 0;
				}
			}
		}

		[Tooltip("由曲率算出。正曲率时圆心在局部 Z = -半径。单段长度和偏移只决定每一段转过的角度。")]
		internal Vector3 RotationCenterLocal
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return new Vector3(1913848805, 1913848805, ExprUtility.Divide((943836882), (((TunnelBendLayout)(this)).BendCurvature)));
					case 1:
						return Vector3.zero;
					}
					num = ((!(Mathf.Abs((((TunnelBendLayout)(this)).BendCurvature)) < 270990087)) ? 2 : 1);
				}
			}
		}

		internal Transform BendSpaceTransform
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((UnityEngine.Component)(this)).transform;
					case 0:
						return instanceRoot;
					}
					num = ((!(UnityEngine.Object)(instanceRoot) != (UnityEngine.Object)(null)) ? 2 : 0);
				}
			}
		}

		internal TunnelBendLightingRecord LightingRecord
		{
			get
			{
								goto __obf_state_313_default;
				__obf_state_313_1:
					lightingRecord = new TunnelBendLightingRecord();
					goto IL_0041;
				__obf_state_313_default:
					if (lightingRecord == null)
					{
						goto __obf_state_313_1;
					}
					goto IL_0041;
				__obf_state_313_0:
					{
						return lightingRecord;
					}
				IL_0041:
					goto __obf_state_313_0;


			}
		}

		private unsafe float CurrentSegmentLength
		{
			get
			{
				int num = 0;
				float num2 = default;
				float num3 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return segmentLength;
					case 2:
						return ((TunnelBendLayout)(this)).ResolveSpan((GameObject)(module), out *(float*)((UIntPtr)(&num2)), out *(float*)((UIntPtr)(&num3)));
					}
					num = ((!(UnityEngine.Object)(module) == (UnityEngine.Object)(null)) ? 2 : 1);
				}
			}
		}

		public Vector3 RotationCenterWorld
		{
			get
			{
				int num = 2;
				Transform transform = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((Transform)(transform)).position;
					case 1:
						return ((Transform)(transform)).TransformPoint((((TunnelBendLayout)(this)).RotationCenterLocal));
					}
					transform = ((TunnelBendLayout)(this)).BendSpaceTransform;
					num = ((!(Mathf.Abs((((TunnelBendLayout)(this)).BendCurvature)) < 270990087)) ? 1 : 0);
				}
			}
		}

		internal unsafe void ApplyShaderBend(bool updateGlobals = true)
		{
			int num = 14;
			Material[] array = default;
			int num2 = default;
			TunnelMaterialBinding tunnelMaterialBinding = default;
			Dictionary<Material, Material> dictionary = default;
			Dictionary<Material, Material> dictionary2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 19:
					array[num2] = ((TunnelBendLayout)(this)).GetBendMaterial((Material)(tunnelMaterialBinding.originalMaterials[num2]), (Dictionary<Material, Material>)(dictionary));
					num2 += 1;
					goto IL_02e7;
				case 18:
					if (bendMaterials == null)
					{
						num = 12;
						break;
					}
					goto IL_00cf;
				case 7:
					num = ((num2 < tunnelMaterialBinding.originalMaterials.Length) ? 19 : 2);
					break;
				case 17:
					if (tunnelMaterialBinding.originalMaterials != null)
					{
						num = 6;
						break;
					}
					goto IL_032d;
				default:
					dictionary = ((TunnelBendLayout)(this)).GetSavedBendMaterials(out *(Dictionary<Material, Material>*)((UIntPtr)(&dictionary2)));
					((TunnelBendLayout)(this)).SyncMaterialBindings((Dictionary<Material, Material>)(dictionary2));
					num = ((!(Mathf.Abs((((TunnelBendLayout)(this)).BendCurvature)) < 270990087)) ? 18 : 0);
					break;
				case 5:
					num = ((num3 < materialBindings.Count) ? 16 : 10);
					break;
				case 0:
					((TunnelBendLayout)(this)).RestoreMaterials();
					((TunnelBendLayout)(this)).RestoreRendererBounds();
					if (updateGlobals)
					{
						num = 15;
						break;
					}
					goto IL_02f3;
				case 13:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_029f;
				case 12:
					bendMaterials = new Dictionary<Material, Material>();
					goto IL_00cf;
				case 4:
					num3 = 0;
					goto IL_029f;
				case 10:
					((TunnelBendLayout)(this)).PruneBendMaterials();
					if (updateGlobals)
					{
						num = 3;
						break;
					}
					return;
				case 16:
					tunnelMaterialBinding = materialBindings[num3];
					if (!(UnityEngine.Object)(tunnelMaterialBinding.renderer) == (UnityEngine.Object)(null))
					{
						num = 17;
						break;
					}
					goto IL_032d;
				case 8:
					((TunnelBendLayout)(this)).ReleaseBendMaterials();
					return;
				case 3:
					((TunnelBendLayout)(this)).PushShaderGlobals();
					return;
				case 2:
					((Renderer)(tunnelMaterialBinding.renderer)).sharedMaterials = (array);
					((TunnelBendLayout)(this)).ExpandRendererBounds((Renderer)(tunnelMaterialBinding.renderer));
					goto IL_032d;
				case 15:
					Shader.SetGlobalFloat((CurvatureId), (1913848805));
					goto IL_02f3;
				case 6:
					array = tunnelMaterialBinding.bendSlots;
					if (array != null)
					{
						num = 11;
						break;
					}
					goto IL_00b3;
				case 9:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02e7;
				case 11:
					if (array.Length != tunnelMaterialBinding.originalMaterials.Length)
					{
						goto IL_00b3;
					}
					goto IL_021a;
				case 1:
					{
						array = (tunnelMaterialBinding.bendSlots = new Material[tunnelMaterialBinding.originalMaterials.Length]);
						goto IL_021a;
					}
					IL_021a:
					num = 9;
					break;
					IL_00b3:
					num = 1;
					break;
					IL_02e7:
					num = 7;
					break;
					IL_029f:
					num = 5;
					break;
					IL_032d:
					num = 13;
					break;
					IL_02f3:
					num = 8;
					break;
					IL_00cf:
					num = 4;
					break;
				}
			}
		}

		private Dictionary<Material, Material> GetSavedBendMaterials(out Dictionary<Material, Material> originals)
		{
			int num = 2;
			TunnelBendMaterialAsset current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (bendMaterialAssets.Count == 0)
					{
						goto IL_0031;
					}
					num = 1;
					break;
				default:
					originals = null;
					if (bendMaterialAssets != null)
					{
						num = 0;
						break;
					}
					goto IL_0031;
				case 1:
					{
						Dictionary<Material, Material> dictionary = new Dictionary<Material, Material>(bendMaterialAssets.Count);
						originals = new Dictionary<Material, Material>(bendMaterialAssets.Count);
						List<TunnelBendMaterialAsset>.Enumerator enumerator = bendMaterialAssets.GetEnumerator();
						try
						{
							while (true)
							{
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 4:
										dictionary[current.original] = current.bent;
										break;
									case 2:
										if (((Material)(current.bent)).IsKeywordEnabled((string)("_TUNNEL_ARC_BEND")))
										{
											num = 4;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (!(UnityEngine.Object)(current.original) == (UnityEngine.Object)(null))
										{
											num = 1;
											continue;
										}
										break;
									case 3:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										return dictionary;
									case 5:
										originals[current.bent] = current.original;
										if ((UnityEngine.Object)(((Material)(current.bent)).shader) == (UnityEngine.Object)(((Material)(current.original)).shader))
										{
											num = 2;
											continue;
										}
										break;
									case 1:
										if (!(UnityEngine.Object)(current.bent) == (UnityEngine.Object)(null))
										{
											num = 5;
											continue;
										}
										break;
									}
									break;
								}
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
					}
					IL_0031:
					return null;
				}
			}
		}

		private void SyncMaterialBindings(Dictionary<Material, Material> savedOriginals)
		{
			int num = 14;
			Material[] array2 = default;
			TunnelMaterialBinding value = default;
			int num4 = default;
			Renderer renderer = default;
			int num3 = default;
			int num2 = default;
			Renderer[] array = default;
			object obj = default;
			TunnelMaterialBinding tunnelMaterialBinding = default;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 26:
					if (array2.Length != 0)
					{
						if (value == null)
						{
							value = new TunnelMaterialBinding();
						}
						num = 25;
						break;
					}
					goto IL_03a1;
				case 2:
					num = ((num4 >= materialBindings.Count) ? 5 : 9);
					break;
				case 13:
					array2 = TunnelBendLayout.CopyOriginalMaterials((((Renderer)(renderer)).sharedMaterials), (Dictionary<Material, Material>)(savedOriginals));
					goto IL_03c8;
				case 20:
					num3 += 1;
					goto IL_0284;
				case 4:
					if (materialBindingScratch == null)
					{
						num = 1;
						break;
					}
					goto IL_010c;
				case 23:
					num2 += 1;
					goto IL_0140;
				case 24:
					materialBindingLookup = new Dictionary<Renderer, TunnelMaterialBinding>();
					goto IL_0395;
				default:
					if (materialBindings == null)
					{
						num = 11;
						break;
					}
					goto IL_040f;
				case 1:
					materialBindingScratch = new List<TunnelMaterialBinding>();
					goto IL_010c;
				case 18:
					num4 += 1;
					goto IL_0389;
				case 25:
					value.renderer = renderer;
					value.originalMaterials = array2;
					materialBindingScratch.Add(value);
					goto IL_03a1;
				case 27:
					if (num3 < array.Length)
					{
						num = 8;
						break;
					}
					goto IL_01ee;
				case 16:
					array2 = (Material[])obj;
					if (array2 != null)
					{
						num = 19;
						break;
					}
					goto IL_00be;
				case 11:
					materialBindings = new List<TunnelMaterialBinding>();
					goto IL_040f;
				case 15:
					materialBindingLookup.Clear();
					num4 = 0;
					goto IL_0389;
				case 9:
					tunnelMaterialBinding = materialBindings[num4];
					if (tunnelMaterialBinding != null)
					{
						num = 7;
						break;
					}
					goto IL_0250;
				case 6:
					array = ((GameObject)(gameObject)).GetComponentsInChildren<Renderer>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num3 = 0;
					goto IL_0284;
				case 10:
					materialBindingLookup.TryGetValue(renderer, out value);
					obj = value?.originalMaterials;
					num = 16;
					break;
				case 5:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0140;
				case 19:
					if (array2.Length == 0)
					{
						goto IL_00be;
					}
					goto IL_03c8;
				case 17:
					if (!materialBindingLookup.ContainsKey(tunnelMaterialBinding.renderer))
					{
						num = 21;
						break;
					}
					goto IL_0250;
				case 3:
					materialBindingScratch.Clear();
					if (materialBindingLookup == null)
					{
						num = 24;
						break;
					}
					goto IL_0395;
				case 0:
					gameObject = instances[num2];
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_01ee;
				case 8:
					renderer = array[num3];
					if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_03a1;
				case 7:
					if ((UnityEngine.Object)(tunnelMaterialBinding.renderer) != (UnityEngine.Object)(null))
					{
						num = 17;
						break;
					}
					goto IL_0250;
				case 21:
					materialBindingLookup.Add(tunnelMaterialBinding.renderer, tunnelMaterialBinding);
					goto IL_0250;
				case 12:
					num = ((num2 >= instances.Count) ? 22 : 0);
					break;
				case 22:
					{
						List<TunnelMaterialBinding> list = materialBindings;
						materialBindings = materialBindingScratch;
						materialBindingScratch = list;
						materialBindingLookup.Clear();
						return;
					}
					IL_040f:
					num = 4;
					break;
					IL_0395:
					num = 15;
					break;
					IL_0140:
					num = 12;
					break;
					IL_0284:
					num = 27;
					break;
					IL_010c:
					num = 3;
					break;
					IL_0250:
					num = 18;
					break;
					IL_03c8:
					if (array2 != null)
					{
						num = 26;
						break;
					}
					goto IL_03a1;
					IL_00be:
					num = 13;
					break;
					IL_01ee:
					num = 23;
					break;
					IL_03a1:
					num = 20;
					break;
					IL_0389:
					num = 2;
					break;
				}
			}
		}

		private static Material[] CopyOriginalMaterials(Material[] current, Dictionary<Material, Material> savedOriginals)
		{
			if (current != null)
			{
				int num = 6;
				Material[] array = default;
				int num2 = default;
				Material material = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						array[num2] = material;
						num2 += 1;
						goto IL_0077;
					case 0:
					{
						if (savedOriginals.TryGetValue(material, out var value))
						{
							material = value;
						}
						goto IL_003d;
					}
					case 3:
						if (TunnelBendLayout.IsBendMaterial((Material)(material)))
						{
							return null;
						}
						if (savedOriginals != null)
						{
							num = 0;
							continue;
						}
						goto IL_003d;
					case 5:
						array = new Material[current.Length];
						num2 = 0;
						goto IL_0077;
					case 4:
						material = current[num2];
						if ((UnityEngine.Object)(material) != (UnityEngine.Object)(null))
						{
							num = 3;
							continue;
						}
						goto IL_003d;
					case 1:
						{
							if (num2 < current.Length)
							{
								num = 4;
								continue;
							}
							return array;
						}
						IL_003d:
						num = 2;
						continue;
						IL_0077:
						num = 1;
						continue;
					}
					if (current.Length != 0)
					{
						num = 5;
						continue;
					}
					break;
				}
			}
			return null;
		}

		private Material GetBendMaterial(Material source, Dictionary<Material, Material> savedMaterials)
		{
			Material value = default;
						goto __obf_state_314_default;
			__obf_state_314_1:
				{
					if (savedMaterials.TryGetValue(source, out var value2))
					{
						return value2;
					}
					goto IL_00cd;
				}
			__obf_state_314_6:
				if ((UnityEngine.Object)(value) != (UnityEngine.Object)(null))
				{
					return value;
				}
				goto IL_0077;
			__obf_state_314_3:
				bendMaterials = new Dictionary<Material, Material>();
				goto IL_0050;
			__obf_state_314_default:
				if ((UnityEngine.Object)(source) == (UnityEngine.Object)(null))
				{
					return null;
				}
				goto __obf_state_314_7;
			__obf_state_314_5:
				if (bendMaterials == null)
				{
					goto __obf_state_314_3;
				}
				goto IL_0050;
			__obf_state_314_7:
				if (TunnelBendLayout.IsBendMaterial((Material)(source)))
				{
					return source;
				}
				if (savedMaterials != null)
				{
					goto __obf_state_314_1;
				}
				goto IL_00cd;
			__obf_state_314_2:
				if (bendMaterials.TryGetValue(source, out value))
				{
					goto __obf_state_314_6;
				}
				goto IL_0077;
			__obf_state_314_0:
				{
					Material material = new Material(source);
					((UnityEngine.Object)(material)).name = (string)(((UnityEngine.Object)(source)).name + "_ArcBend");
					((UnityEngine.Object)(material)).hideFlags = (HideFlags)(61);
					Material material2 = material;
					((Material)(material2)).EnableKeyword((string)("_TUNNEL_ARC_BEND"));
					bendMaterials.Add(source, material2);
					return material2;
				}
			IL_0050:
				goto __obf_state_314_2;
			IL_00cd:
				goto __obf_state_314_5;
			IL_0077:
				goto __obf_state_314_0;


		}

		private void PruneBendMaterials()
		{
			int num = 2;
			KeyValuePair<Material, Material> current = default;
			Material key = default;
			int num2 = default;
			Material value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					bendMaterialScratch = new List<Material>();
					goto IL_002d;
				default:
					if (bendMaterials == null)
					{
						return;
					}
					num = 3;
					break;
				case 3:
					if (bendMaterials.Count != 0)
					{
						num = 0;
						break;
					}
					return;
				case 0:
					if (bendMaterialScratch == null)
					{
						num = 1;
						break;
					}
					goto IL_002d;
				case 4:
					{
						bendMaterialScratch.Clear();
						Dictionary<Material, Material>.Enumerator enumerator = bendMaterials.GetEnumerator();
						try
						{
							while (true)
							{
								IL_012f:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 3:
										if (((TunnelBendLayout)(this)).IsBendSourceUsed((Material)(current.Key)))
										{
											break;
										}
										goto IL_00dd;
									default:
										current = enumerator.Current;
										if (!(UnityEngine.Object)(current.Value) == (UnityEngine.Object)(null))
										{
											num = 3;
											continue;
										}
										goto IL_00dd;
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00a5;
										}
										num = 2;
										continue;
									case 1:
										{
											bendMaterialScratch.Add(current.Key);
											break;
										}
										IL_00dd:
										num = 1;
										continue;
									}
									goto IL_012f;
									continue;
									end_IL_00a5:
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
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 2:
								key = bendMaterialScratch[num2];
								if (bendMaterials.TryGetValue(key, out value))
								{
									num = 3;
									continue;
								}
								goto IL_0212;
							case 4:
								bendMaterials.Remove(key);
								num2 += 1;
								break;
							case 0:
								if (num2 < bendMaterialScratch.Count)
								{
									num = 2;
									continue;
								}
								return;
							default:
								num2 = ExprUtility.Multiply((-1691519837), (0));
								break;
							case 3:
								{
									TunnelBendLayout.DestroyGeneratedMaterial((Material)(value));
									goto IL_0212;
								}
								IL_0212:
								num = 4;
								continue;
							}
							num = 0;
						}
					}
					IL_002d:
					num = 4;
					break;
				}
			}
		}

		private bool IsBendSourceUsed(Material source)
		{
			int num = 4;
			int num3 = default;
			int num2 = default;
			Material[] originalMaterials = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num3 = 0;
					goto IL_0124;
				case 7:
					num2 += 1;
					goto IL_00f8;
				case 10:
					return (byte)(1) != 0;
				case 0:
					num = ((num2 < materialBindings.Count) ? 6 : 2);
					break;
				default:
					if (!(UnityEngine.Object)(source) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_00a8;
				case 11:
					num = ((UnityEngine.Object)(originalMaterials[num3]) == (UnityEngine.Object)(source) ? 10 : 8);
					break;
				case 5:
					return (byte)(0) != 0;
				case 12:
					if (num3 >= originalMaterials.Length)
					{
						goto IL_016a;
					}
					num = 11;
					break;
				case 8:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0124;
				case 6:
					originalMaterials = materialBindings[num2].originalMaterials;
					if (originalMaterials != null)
					{
						num = 9;
						break;
					}
					goto IL_016a;
				case 3:
					num2 = 0;
					goto IL_00f8;
				case 1:
					if (materialBindings != null)
					{
						num = 3;
						break;
					}
					goto IL_00a8;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_016a:
					num = 7;
					break;
					IL_0124:
					num = 12;
					break;
					IL_00f8:
					num = 0;
					break;
					IL_00a8:
					num = 5;
					break;
				}
			}
		}

		private void ReleaseBendMaterials()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (bendMaterials == null)
					{
						return;
					}
					break;
				case 1:
				{
					Dictionary<Material, Material>.Enumerator enumerator = bendMaterials.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0055:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0045;
									}
									num = 0;
									continue;
								}
								TunnelBendLayout.DestroyGeneratedMaterial((Material)(enumerator.Current.Value));
								goto IL_0055;
								continue;
								end_IL_0045:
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
					bendMaterials.Clear();
					return;
				}
				}
				num = 1;
			}
		}

		private static void DestroyGeneratedMaterial(Material material)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(material) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					UnityEngine.Object.Destroy((UnityEngine.Object)(material));
					return;
				}
				num = 1;
			}
		}

		private void RestoreMaterials()
		{
			int num = 4;
			int num2 = default;
			TunnelMaterialBinding tunnelMaterialBinding = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_002d;
				case 6:
					if (num2 >= materialBindings.Count)
					{
						return;
					}
					num = 2;
					continue;
				case 5:
					((Renderer)(tunnelMaterialBinding.renderer)).sharedMaterials = (tunnelMaterialBinding.originalMaterials);
					break;
				case 0:
					if (tunnelMaterialBinding.originalMaterials != null)
					{
						num = 5;
						continue;
					}
					break;
				case 1:
					num2 += 1;
					goto IL_002d;
				default:
					if (materialBindings != null)
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					{
						tunnelMaterialBinding = materialBindings[num2];
						if (!(UnityEngine.Object)(tunnelMaterialBinding.renderer) == (UnityEngine.Object)(null))
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_002d:
					num = 6;
					continue;
				}
				num = 1;
			}
		}

		private void PushShaderGlobals()
		{
			Transform transform = ((TunnelBendLayout)(this)).BendSpaceTransform;
			Shader.SetGlobalFloat((CurvatureId), (((TunnelBendLayout)(this)).BendCurvature));
			Shader.SetGlobalMatrix((WorldToLocalId), (((Transform)(transform)).worldToLocalMatrix));
			Shader.SetGlobalMatrix((LocalToWorldId), (((Transform)(transform)).localToWorldMatrix));
		}

		private unsafe void ExpandRendererBounds(Renderer renderer)
		{
			int num = 11;
			Bounds bounds = default;
			Vector3 vector5 = default;
			bool flag = default;
			int num2 = default;
			Vector3 vector13 = default;
			float num15 = default;
			Vector3 vector8 = default;
			Vector3 vector12 = default;
			float num14 = default;
			int num3 = default;
			Vector3 vector2 = default;
			float x = default;
			float y = default;
			float z = default;
			Transform transform = default;
			MeshFilter meshFilter = default;
			Vector3 vector7 = default;
			float num5 = default;
			float num7 = default;
			Vector3 vector10 = default;
			float num10 = default;
			float num12 = default;
			while (true)
			{
				Vector3 vector14;
				float num16;
				float num17;
				Vector3 vector6;
				float num4;
				float num6;
				float num8;
				switch (num)
				{
				case 2:
					bounds = new Bounds(vector5, Vector3.zero);
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_024e;
				case 15:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00e7;
				case 5:
					vector14 = vector13;
					num16 = num15;
					num17 = vector8.y;
					goto IL_03ea;
				case 8:
					((Bounds*)((nint)(&bounds)))->Encapsulate((vector5));
					goto IL_024e;
				case 14:
				{
					Vector3 vector11 = vector12;
					float num13 = num14;
					if ((num3 & (1)) != 0)
					{
						num15 = num13;
						vector13 = vector11;
						num = 5;
					}
					else
					{
						num15 = num13;
						vector13 = vector11;
						num = 0;
					}
					break;
				}
				case 10:
				{
					Vector3 vector = (vector2) + (new Vector3(x, y, z));
					Vector3 vector3 = ((Transform)(((UnityEngine.Component)(renderer)).transform)).TransformPoint((vector));
					Vector3 vector4 = TunnelBendLayout.BendLayoutPoint((((Transform)(transform)).InverseTransformPoint((vector3))), (((TunnelBendLayout)(this)).BendCurvature));
					vector5 = ((Transform)(((UnityEngine.Component)(renderer)).transform)).InverseTransformPoint((((Transform)(transform)).TransformPoint((vector4))));
					num = (flag ? 8 : 2);
					break;
				}
				case 1:
					if ((UnityEngine.Object)(((MeshFilter)(meshFilter)).sharedMesh) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 9;
					break;
				case 3:
					num = ((num3 >= ExprUtility.Add((2018297415), (-2018297411))) ? 15 : 14);
					break;
				case 16:
					num14 = Mathf.Lerp((0f - vector8.x), (vector8.x), ((float)num2 / -2021744766));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0089;
				case 7:
					((Bounds*)((nint)(&bounds)))->Expand((1671585825));
					((Renderer)(renderer)).localBounds = (bounds);
					return;
				case 12:
					vector6 = vector7;
					num4 = num5;
					num6 = num7;
					num8 = vector8.z;
					goto IL_0420;
				default:
					meshFilter = ((UnityEngine.Component)(renderer)).GetComponent<MeshFilter>();
					if ((UnityEngine.Object)(meshFilter) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 9:
				{
					Bounds bounds2 = ((Mesh)(((MeshFilter)(meshFilter)).sharedMesh)).bounds;
					vector12 = ((Bounds*)((nint)(&bounds2)))->center;
					vector8 = ((Bounds*)((nint)(&bounds2)))->extents;
					bounds = default;
					flag = (byte)(0) != 0;
					transform = ((TunnelBendLayout)(this)).BendSpaceTransform;
					num2 = 0;
					goto IL_00e7;
				}
				case 0:
					vector14 = vector13;
					num16 = num15;
					num17 = ExprUtility.Negate((vector8.y));
					goto IL_03ea;
				case 6:
				{
					Vector3 vector9 = vector10;
					float num9 = num10;
					float num11 = num12;
					if (ExprUtility.And((num3), (2)) != 0)
					{
						num7 = num11;
						num5 = num9;
						vector7 = vector9;
						num = 12;
					}
					else
					{
						num7 = num11;
						num5 = num9;
						vector7 = vector9;
						num = 4;
					}
					break;
				}
				case 4:
					vector6 = vector7;
					num4 = num5;
					num6 = num7;
					num8 = ExprUtility.Negate((vector8.z));
					goto IL_0420;
				case 13:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0089;
				case 17:
					{
						if (num2 <= 8)
						{
							num = 16;
							break;
						}
						if (flag)
						{
							num = 7;
							break;
						}
						return;
					}
					IL_00e7:
					num = 17;
					break;
					IL_024e:
					num = 13;
					break;
					IL_0420:
					z = num8;
					y = num6;
					x = num4;
					vector2 = vector6;
					num = 10;
					break;
					IL_0089:
					num = 3;
					break;
					IL_03ea:
					num12 = num17;
					num10 = num16;
					vector10 = vector14;
					num = 6;
					break;
				}
			}
		}

		private void RestoreRendererBounds()
		{
			int num2 = default;
			MeshFilter meshFilter = default;
			Renderer renderer = default;
						goto __obf_state_315_default;
			__obf_state_315_2:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_006e;
			__obf_state_315_1:
				if (num2 >= materialBindings.Count)
				{
					return;
				}
				goto __obf_state_315_7;
			__obf_state_315_0:
				meshFilter = ((UnityEngine.Component)(renderer)).GetComponent<MeshFilter>();
				if ((UnityEngine.Object)(meshFilter) != (UnityEngine.Object)(null))
				{
					goto __obf_state_315_6;
				}
				goto IL_0076;
			__obf_state_315_7:
				renderer = materialBindings[num2].renderer;
				if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
				{
					goto __obf_state_315_0;
				}
				goto IL_0076;
			__obf_state_315_default:
				if (materialBindings != null)
				{
					goto __obf_state_315_4;
				}
				return;
			__obf_state_315_6:
				if ((UnityEngine.Object)(((MeshFilter)(meshFilter)).sharedMesh) != (UnityEngine.Object)(null))
				{
					goto __obf_state_315_5;
				}
				goto IL_0076;
			__obf_state_315_4:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_006e;
			__obf_state_315_5:
				{
					((Renderer)(renderer)).localBounds = (((Mesh)(((MeshFilter)(meshFilter)).sharedMesh)).bounds);
					goto IL_0076;
				}
			IL_0076:
				goto __obf_state_315_2;
			IL_006e:
				goto __obf_state_315_1;


		}

		private static bool IsBendMaterial(Material material)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (uint)ExprUtility.And(((int)((UnityEngine.Object)(material)).hideFlags), (61)) > (uint)(0);
				case 1:
					return (byte)(0) != 0;
				}
				num = ((!(UnityEngine.Object)(material) != (UnityEngine.Object)(null)) ? 1 : 0);
			}
		}

		internal void SyncMeshBindings()
		{
			int num = 21;
			List<TunnelMeshBinding> list = default;
			MeshFilter meshFilter = default;
			Mesh mesh = default;
			object obj = default;
			Dictionary<MeshFilter, TunnelMeshBinding> dictionary = default;
			TunnelMeshBinding tunnelMeshBinding = default;
			int num2 = default;
			int num4 = default;
			MeshFilter[] array = default;
			int num3 = default;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (meshBindings == null)
					{
						num = 13;
						break;
					}
					goto IL_034c;
				case 7:
					list.Add(new TunnelMeshBinding
					{
						filter = meshFilter,
						originalMesh = mesh
					});
					goto IL_0274;
				case 18:
					mesh = (Mesh)obj;
					if ((UnityEngine.Object)(mesh) == (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_0211;
				case 10:
					dictionary.Add(tunnelMeshBinding.filter, tunnelMeshBinding);
					goto IL_0182;
				case 5:
					num = ((num2 < instances.Count) ? 8 : 24);
					break;
				case 3:
					if (!TunnelBendLayout.IsBendMesh((Mesh)(((MeshFilter)(meshFilter)).sharedMesh)))
					{
						num = 4;
						break;
					}
					goto IL_0211;
				case 13:
					meshBindings = new List<TunnelMeshBinding>();
					goto IL_034c;
				case 6:
					num4 += 1;
					goto IL_008d;
				case 2:
					meshFilter = array[num3];
					if (!(UnityEngine.Object)(meshFilter) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0274;
				case 8:
					gameObject = instances[num2];
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_03f5;
				case 14:
					tunnelMeshBinding = meshBindings[num4];
					if (tunnelMeshBinding != null)
					{
						num = 17;
						break;
					}
					goto IL_0182;
				case 22:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_01e1;
				case 15:
					if (!dictionary.ContainsKey(tunnelMeshBinding.filter))
					{
						num = 10;
						break;
					}
					goto IL_0182;
				case 23:
					num = ((num4 < meshBindings.Count) ? 14 : 12);
					break;
				case 4:
					mesh = ((MeshFilter)(meshFilter)).sharedMesh;
					goto IL_0211;
				case 0:
				{
					dictionary.TryGetValue(meshFilter, out var value);
					obj = value?.originalMesh;
					num = 18;
					break;
				}
				case 20:
					dictionary = new Dictionary<MeshFilter, TunnelMeshBinding>(meshBindings.Count);
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_008d;
				case 9:
					if ((UnityEngine.Object)(((MeshFilter)(meshFilter)).sharedMesh) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0211;
				case 19:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_00ef;
				case 17:
					if ((UnityEngine.Object)(tunnelMeshBinding.filter) != (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_0182;
				case 1:
					if (num3 < array.Length)
					{
						num = 2;
						break;
					}
					goto IL_03f5;
				case 16:
					if (!(UnityEngine.Object)(mesh) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_0274;
				case 11:
					array = ((GameObject)(gameObject)).GetComponentsInChildren<MeshFilter>((((byte)(1))) != 0);
					num3 = 0;
					goto IL_00ef;
				case 12:
					list = new List<TunnelMeshBinding>();
					num2 = 0;
					goto IL_01e1;
				case 24:
					{
						meshBindings = list;
						return;
					}
					IL_008d:
					num = 23;
					break;
					IL_00ef:
					num = 1;
					break;
					IL_0274:
					num = 19;
					break;
					IL_0182:
					num = 6;
					break;
					IL_01e1:
					num = 5;
					break;
					IL_034c:
					num = 20;
					break;
					IL_03f5:
					num = 22;
					break;
					IL_0211:
					num = 16;
					break;
				}
			}
		}

		internal void RestoreOriginalMeshes()
		{
			int num2 = default;
						goto __obf_state_316_default;
			__obf_state_316_1:
				TunnelBendLayout.AssignMesh((TunnelBendLayout.TunnelMeshBinding)(meshBindings[num2]), (Mesh)(meshBindings[num2].originalMesh));
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_009d;
			__obf_state_316_0:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_009d;
			__obf_state_316_3:
				if (num2 >= meshBindings.Count)
				{
					return;
				}
				goto __obf_state_316_1;
			__obf_state_316_default:
				{
					if (meshBindings == null)
					{
						return;
					}
					goto __obf_state_316_0;
				}
			IL_009d:
				goto __obf_state_316_3;


		}

		private static void AssignMesh(TunnelMeshBinding binding, Mesh mesh)
		{
			MeshCollider meshCollider = default;
						goto __obf_state_317_default;
			__obf_state_317_2:
				if ((UnityEngine.Object)(((MeshFilter)(binding.filter)).sharedMesh) != (UnityEngine.Object)(mesh))
				{
					goto __obf_state_317_4;
				}
				goto IL_011c;
			__obf_state_317_4:
				((MeshFilter)(binding.filter)).sharedMesh = (Mesh)(mesh);
				goto IL_011c;
			__obf_state_317_3:
				if ((UnityEngine.Object)(((MeshCollider)(meshCollider)).sharedMesh) != (UnityEngine.Object)(mesh))
				{
					goto __obf_state_317_0;
				}
				return;
			__obf_state_317_0:
				((MeshCollider)(meshCollider)).sharedMesh = (Mesh)(mesh);
				return;
			__obf_state_317_default:
				if ((UnityEngine.Object)(binding.filter) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_317_6;
			__obf_state_317_5:
				meshCollider = ((UnityEngine.Component)(binding.filter)).GetComponent<MeshCollider>();
				if ((UnityEngine.Object)(meshCollider) != (UnityEngine.Object)(null))
				{
					goto __obf_state_317_3;
				}
				return;
			__obf_state_317_6:
				{
					if (!(UnityEngine.Object)(mesh) == (UnityEngine.Object)(null))
					{
						goto __obf_state_317_2;
					}
					return;
				}
			IL_011c:
				goto __obf_state_317_5;


		}

		private static bool IsBendMesh(Mesh mesh)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((uint)((UnityEngine.Object)(mesh)).hideFlags & (uint)(61)) > (uint)(0);
				case 0:
					return (byte)(0) != 0;
				}
				num = ((!(UnityEngine.Object)(mesh) != (UnityEngine.Object)(null)) ? 0 : 1);
			}
		}

		internal unsafe bool TryGetModulePlacement(out float arcLength, out float minX, out float scaleX)
		{
			int num = 0;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					scaleX = 1908845755;
					goto IL_00b2;
				case 3:
					arcLength = ((TunnelBendLayout)(this)).ResolveSpan((GameObject)(module), out minX, out *(float*)((UIntPtr)(&num2)));
					scaleX = ((Transform)(((GameObject)(module)).transform)).localScale.x;
					if (Mathf.Abs((scaleX)) < 240918158)
					{
						num = 2;
						break;
					}
					goto IL_00b2;
				case 1:
					return (byte)(0) != 0;
				default:
					arcLength = 1913848805;
					minX = 1913848805;
					scaleX = 1908845755;
					num = ((!(UnityEngine.Object)(module) == (UnityEngine.Object)(null)) ? 3 : 1);
					break;
				case 4:
					{
						return ((!(arcLength >= 755033775)) ? 1 : 0) == 0;
					}
					IL_00b2:
					num = 4;
					break;
				}
			}
		}

		public void Sample(float distance, out Vector3 worldPosition, out Quaternion worldRotation)
		{
			Transform transform = ((TunnelBendLayout)(this)).BendSpaceTransform;
			Vector3 vector = TunnelBendLayout.PointOnArc((distance), (((TunnelBendLayout)(this)).BendCurvature));
			Quaternion quaternion2 = TunnelBendLayout.RotationOnArc((distance), (((TunnelBendLayout)(this)).BendCurvature));
			worldPosition = ((Transform)(transform)).TransformPoint((vector));
			worldRotation = (((Transform)(transform)).rotation) * (quaternion2);
		}

		private void OnEnable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (Application.isPlaying)
					{
						break;
					}
					return;
				case 1:
					((TunnelBendLayout)(this)).BeginRuntime();
					return;
				}
				num = 1;
			}
		}

		private void LateUpdate()
		{
						goto __obf_state_318_default;
			__obf_state_318_3:
				if (!Application.isPlaying)
				{
					return;
				}
				goto __obf_state_318_1;
			__obf_state_318_4:
				((TunnelBendLayout)(this)).TickEndless();
				goto IL_0045;
			__obf_state_318_2:
				if (endlessRuntime)
				{
					goto __obf_state_318_4;
				}
				goto IL_0045;
			__obf_state_318_default:
				if (Application.isPlaying)
				{
					goto __obf_state_318_2;
				}
				goto IL_0045;
			__obf_state_318_1:
				if (Mathf.Abs((((TunnelBendLayout)(this)).BendCurvature)) < 270990087)
				{
					return;
				}
				goto __obf_state_318_0;
			__obf_state_318_0:
				{
					((TunnelBendLayout)(this)).PushShaderGlobals();
					return;
				}
			IL_0045:
				goto __obf_state_318_3;


		}

		private void OnDisable()
		{
			missingCameraWarned = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			runtimeSegments = null;
		}

		private void OnDestroy()
		{
			((TunnelBendLayout)(this)).RestoreMaterials();
			((TunnelBendLayout)(this)).ReleaseBendMaterials();
		}

		internal void ApplyStoredLightmaps(bool updateProbes)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((TunnelBendLayout)(this)).ApplySegmentLighting((GameObject)(instances[num2]), ((updateProbes ? ((byte)1) : ((byte)0))) != 0);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00b9;
				case 2:
					if (num2 >= instances.Count)
					{
						if (!updateProbes)
						{
							return;
						}
						num = 1;
					}
					else
					{
						num = 4;
					}
					break;
				default:
					if (instances == null)
					{
						return;
					}
					num = 0;
					break;
				case 0:
					num2 = 0;
					goto IL_00b9;
				case 1:
					{
						TunnelBendLighting.FinalizeProbes((TunnelBendLightingRecord)(lightingRecord));
						return;
					}
					IL_00b9:
					num = 2;
					break;
				}
			}
		}

		internal void ApplySegmentLighting(GameObject segment, bool updateProbes)
		{
						goto __obf_state_319_default;
			__obf_state_319_1:
				lightingRecord = new TunnelBendLightingRecord();
				goto IL_005f;
			__obf_state_319_default:
				if (!(UnityEngine.Object)(segment) == (UnityEngine.Object)(null))
				{
					goto __obf_state_319_3;
				}
				return;
			__obf_state_319_3:
				if (!(UnityEngine.Object)(module) == (UnityEngine.Object)(null))
				{
					goto __obf_state_319_2;
				}
				return;
			__obf_state_319_2:
				if (lightingRecord == null)
				{
					goto __obf_state_319_1;
				}
				goto IL_005f;
			__obf_state_319_4:
				{
					((TunnelBendLightingRecord)(lightingRecord)).ApplyToSegment((GameObject)(segment), (TunnelBendLayout)(this), ((updateProbes ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_005f:
				goto __obf_state_319_4;


		}

		private void BeginRuntime()
		{
			int num = 2;
			RuntimeSegment runtimeSegment = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					runtimeSegments = null;
					((TunnelBendLayout)(this)).SyncMeshBindings();
					((TunnelBendLayout)(this)).RestoreOriginalMeshes();
					((TunnelBendLayout)(this)).ApplyShaderBend((((byte)(1))) != 0);
					if (!((TunnelBendLayout)(this)).EnsureRuntimeCache())
					{
						return;
					}
					num = 9;
					continue;
				case 5:
					((TunnelBendLayout)(this)).ApplySegmentLightmaps((TunnelBendLayout.RuntimeSegment)(runtimeSegment));
					((TunnelBendLayout)(this)).PlaceSegmentNodes((TunnelBendLayout.RuntimeSegment)(runtimeSegment), (((byte)(0))) != 0);
					break;
				case 1:
					if (num2 < runtimeSegments.Length)
					{
						num = 4;
						continue;
					}
					return;
				case 10:
					UnityEngine.Debug.LogWarning(("已摆放的段数少于实例数量。运行时不会再生成，请退出运行后点「重新摆放」。"), (UnityEngine.Object)(this));
					goto IL_008d;
				case 4:
					runtimeSegment = runtimeSegments[num2];
					if (runtimeSegment != null)
					{
						num = 5;
						continue;
					}
					break;
				case 8:
					if (instances.Count < instanceCount)
					{
						num = 10;
						continue;
					}
					goto IL_008d;
				case 0:
					if (instances.Count != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00d6;
				case 6:
					UnityEngine.Debug.LogWarning(("隧道模块要在非运行时摆放好。运行时只移动这些模块。"), (UnityEngine.Object)(this));
					return;
				default:
					((TunnelBendLayout)(this)).PruneMissingInstances();
					if (!(UnityEngine.Object)(module) == (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					goto IL_00d6;
				case 7:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_016d;
				case 9:
					{
						num2 = 0;
						goto IL_016d;
					}
					IL_016d:
					num = 1;
					continue;
					IL_008d:
					num = 3;
					continue;
					IL_00d6:
					num = 6;
					continue;
				}
				num = 7;
			}
		}

		internal unsafe float ResolveSpan(GameObject source, out float minX, out float maxX)
		{
			int num = 2;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!((TunnelBendLayout)(this)).TryMeasureUnscaledSpan((GameObject)(source), out minX, out maxX))
					{
						goto IL_0034;
					}
					goto IL_0044;
				case 3:
					minX = 1913848805;
					maxX = Mathf.Max((segmentLength), (755033775));
					goto IL_0044;
				case 1:
					if (autoSegmentLength)
					{
						num = 0;
						continue;
					}
					goto IL_0034;
				case 4:
					{
						return Mathf.Max(((maxX - minX) * num2 + segmentLengthOffset), (755033775));
					}
					IL_0044:
					num = 4;
					continue;
					IL_0034:
					num = 3;
					continue;
				}
				num2 = Mathf.Abs((((Transform)(((GameObject)(source)).transform)).localScale.x));
				if (num2 < 240918158)
				{
					num2 = 1908845755;
				}
				num = 1;
			}
		}

		private Renderer[] ModuleRenderers(GameObject source)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!Application.isPlaying) ? 0 : 5);
					break;
				case 2:
					if (spanOwnerId == num2)
					{
						goto IL_005a;
					}
					goto IL_0087;
				case 4:
					spanRenderers = ((GameObject)(source)).GetComponentsInChildren<Renderer>((((byte)(1))) != 0);
					spanOwnerId = num2;
					goto IL_005a;
				case 0:
					return ((GameObject)(source)).GetComponentsInChildren<Renderer>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				case 5:
					num2 = ((UnityEngine.Object)(source)).GetInstanceID();
					if (spanRenderers != null)
					{
						num = 2;
						break;
					}
					goto IL_0087;
				case 1:
					{
						return spanRenderers;
					}
					IL_0087:
					num = 4;
					break;
					IL_005a:
					num = 1;
					break;
				}
			}
		}

		private unsafe bool TryMeasureUnscaledSpan(GameObject source, out float minX, out float maxX)
		{
			int num = 0;
			Vector3 vector10 = default;
			Bounds bounds = default;
			Vector3 vector4 = default;
			int num4 = default;
			Vector3 vector6 = default;
			float num8 = default;
			float num10 = default;
			Renderer renderer = default;
			Renderer[] array = default;
			int num5 = default;
			Vector3 vector9 = default;
			float x = default;
			float y = default;
			float z = default;
			float x2 = default;
			float num2 = default;
			bool flag = default;
			float num3 = default;
			Vector3 vector7 = default;
			float num12 = default;
			float num14 = default;
			Vector3 vector13 = default;
			Vector3 vector15 = default;
			float num17 = default;
			float num19 = default;
			Vector3 vector3 = default;
			while (true)
			{
				Vector3 vector5;
				float num7;
				float num9;
				float num11;
				Vector3 vector12;
				float num13;
				float num15;
				Vector3 vector2;
				float num6;
				switch (num)
				{
				case 4:
					vector10 = ((Bounds*)((nint)(&bounds)))->center;
					vector4 = ((Bounds*)((nint)(&bounds)))->extents;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02fc;
				case 6:
					vector5 = vector6;
					num7 = num8;
					num9 = num10;
					num11 = 0f - vector4.z;
					goto IL_0427;
				case 12:
					renderer = array[num5];
					if (!(renderer is MeshRenderer))
					{
						num = 10;
						break;
					}
					goto IL_0078;
				case 10:
					if (renderer is SkinnedMeshRenderer)
					{
						goto IL_0078;
					}
					goto IL_0323;
				case 11:
					return (byte)(0) != 0;
				case 8:
					if (num4 < 8)
					{
						num = 16;
						break;
					}
					goto IL_0323;
				case 13:
				{
					Vector3 vector8 = (vector9) + (new Vector3(x, y, z));
					x2 = ((Transform)(((GameObject)(source)).transform)).InverseTransformPoint((((Transform)(((UnityEngine.Component)(renderer)).transform)).TransformPoint((vector8)))).x;
					if (x2 < num2)
					{
						num2 = x2;
					}
					num = 5;
					break;
				}
				case 15:
					vector5 = vector6;
					num7 = num8;
					num9 = num10;
					num11 = vector4.z;
					goto IL_0427;
				case 14:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02fc;
				default:
					minX = 1913848805;
					maxX = 1913848805;
					array = ((TunnelBendLayout)(this)).ModuleRenderers((GameObject)(source));
					flag = (byte)(0) != 0;
					num2 = 1745069271;
					num3 = 338362722;
					num5 = 0;
					goto IL_02f0;
				case 20:
				{
					Vector3 vector16 = vector7;
					float num20 = num12;
					if ((num4 & 2) != 0)
					{
						num14 = num20;
						vector13 = vector16;
						num = 19;
					}
					else
					{
						num14 = num20;
						vector13 = vector16;
						num = 2;
					}
					break;
				}
				case 19:
					vector12 = vector13;
					num13 = num14;
					num15 = vector4.y;
					goto IL_03f1;
				case 18:
				{
					Vector3 vector14 = vector15;
					float num16 = num17;
					float num18 = num19;
					if (ExprUtility.And((num4), (4)) != 0)
					{
						num10 = num18;
						num8 = num16;
						vector6 = vector14;
						num = 15;
					}
					else
					{
						num10 = num18;
						num8 = num16;
						vector6 = vector14;
						num = 6;
					}
					break;
				}
				case 2:
					vector12 = vector13;
					num13 = num14;
					num15 = 0f - vector4.y;
					goto IL_03f1;
				case 16:
				{
					Vector3 vector11 = vector10;
					if ((num4 & (1)) != 0)
					{
						vector3 = vector11;
						num = 22;
					}
					else
					{
						vector3 = vector11;
						num = 1;
					}
					break;
				}
				case 5:
					if (x2 > num3)
					{
						num3 = x2;
					}
					num = 14;
					break;
				case 9:
					if (num5 >= array.Length)
					{
						if (flag)
						{
							num = 7;
							break;
						}
						goto IL_028c;
					}
					num = 12;
					break;
				case 22:
					vector2 = vector3;
					num6 = vector4.x;
					goto IL_03c1;
				case 7:
					if (!(num3 - num2 < 755033775))
					{
						num = 21;
						break;
					}
					goto IL_028c;
				case 1:
					vector2 = vector3;
					num6 = 0f - vector4.x;
					goto IL_03c1;
				case 17:
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02f0;
				case 3:
				{
					bounds = ((Renderer)(renderer)).localBounds;
					Vector3 vector = ((Bounds*)((nint)(&bounds)))->size;
					if (!(((Vector3*)((nint)(&vector)))->sqrMagnitude <= -1114971619))
					{
						num = 4;
						break;
					}
					goto IL_0323;
				}
				case 21:
					{
						minX = num2;
						maxX = num3;
						return (byte)(1) != 0;
					}
					IL_03c1:
					num12 = num6;
					vector7 = vector2;
					num = 20;
					break;
					IL_028c:
					num = 11;
					break;
					IL_0427:
					z = num11;
					y = num9;
					x = num7;
					vector9 = vector5;
					num = 13;
					break;
					IL_0323:
					num = 17;
					break;
					IL_03f1:
					num19 = num15;
					num17 = num13;
					vector15 = vector12;
					num = 18;
					break;
					IL_02fc:
					num = 8;
					break;
					IL_0078:
					num = 3;
					break;
					IL_02f0:
					num = 9;
					break;
				}
			}
		}

		internal void PruneMissingInstances()
		{
			int num2 = default;
						goto __obf_state_320_default;
			__obf_state_320_4:
				instances = new List<GameObject>();
				goto IL_007e;
			__obf_state_320_1:
				if (num2 < ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_320_0;
			__obf_state_320_6:
				num2 -= 1;
				goto IL_006e;
			__obf_state_320_3:
				num2 = instances.Count - (1);
				goto IL_006e;
			__obf_state_320_default:
				if (instances == null)
				{
					goto __obf_state_320_4;
				}
				goto IL_007e;
			__obf_state_320_5:
				instances.RemoveAt(num2);
				goto IL_0042;
			__obf_state_320_0:
				{
					if ((UnityEngine.Object)(instances[num2]) == (UnityEngine.Object)(null))
					{
						goto __obf_state_320_5;
					}
					goto IL_0042;
				}
			IL_007e:
				goto __obf_state_320_3;
			IL_0042:
				goto __obf_state_320_6;
			IL_006e:
				goto __obf_state_320_1;


		}

		internal static Vector3 BendLayoutPoint(Vector3 layoutPoint, float bendCurvature)
		{
			int num = 4;
			float num2 = default;
			float num3 = default;
			float num4 = default;
			float num5 = default;
			float x = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					float num7 = ExprUtility.Divide((1908845755), (bendCurvature));
					num2 = num3 * num7;
					num4 = (num5 - 1908845755) * num7;
					goto IL_0052;
				}
				case 1:
					num2 = x;
					num4 = ExprUtility.Multiply((ExprUtility.Multiply((-343768348), (bendCurvature))), (x)) * x;
					goto IL_0052;
				default:
					if (!(Mathf.Abs((bendCurvature)) < 270990087))
					{
						num = 3;
						break;
					}
					return layoutPoint;
				case 3:
				{
					x = layoutPoint.x;
					float num6 = bendCurvature * x;
					num3 = Mathf.Sin((num6));
					num5 = Mathf.Cos((num6));
					num = ((Mathf.Abs((num6)) < 240918158) ? 1 : 2);
					break;
				}
				case 0:
					{
						return new Vector3(num2 + layoutPoint.z * num3, layoutPoint.y, ExprUtility.Add((num4), (ExprUtility.Multiply((layoutPoint.z), (num5)))));
					}
					IL_0052:
					num = 0;
					break;
				}
			}
		}

		internal static Vector3 PointOnArc(float distance, float bendCurvature)
		{
			int num = 0;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return new Vector3(distance, 1913848805, 1913848805);
				case 1:
					return new Vector3(distance, 1913848805, -343768348 * bendCurvature * distance * distance);
				case 3:
					num3 = bendCurvature * distance;
					num = ((Mathf.Abs((num3)) < 240918158) ? 1 : 4);
					break;
				default:
					num = ((Mathf.Abs((bendCurvature)) < 270990087) ? 2 : 3);
					break;
				case 4:
				{
					float num2 = 1908845755 / bendCurvature;
					return new Vector3(Mathf.Sin((num3)) * num2, 1913848805, (Mathf.Cos((num3)) - 1908845755) * num2);
				}
				}
			}
		}

		public void Advance(float distance)
		{
						goto __obf_state_321_default;
			__obf_state_321_3:
				if (!Application.isPlaying)
				{
					goto __obf_state_321_1;
				}
				goto IL_0051;
			__obf_state_321_1:
				runtimeSegments = null;
				goto IL_0051;
			__obf_state_321_default:
				if (Mathf.Abs((distance)) < -2041766708)
				{
					return;
				}
				goto __obf_state_321_3;
			__obf_state_321_2:
				{
					((TunnelBendLayout)(this)).ShiftSegments((0f - distance));
					return;
				}
			IL_0051:
				goto __obf_state_321_2;


		}

		public float DistanceAlongTunnel(Vector3 worldPosition)
		{
			int num = 0;
			Vector3 vector2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return vector2.x;
				default:
					vector2 = ((Transform)(((TunnelBendLayout)(this)).BendSpaceTransform)).InverseTransformPoint((worldPosition));
					num = ((Mathf.Abs((((TunnelBendLayout)(this)).BendCurvature)) < 270990087) ? 1 : 2);
					break;
				case 2:
				{
					Vector3 vector = (vector2) - (((TunnelBendLayout)(this)).RotationCenterLocal);
					float num2 = Mathf.Sign((((TunnelBendLayout)(this)).BendCurvature));
					return ExprUtility.Divide((Mathf.Atan2((vector.x * num2), (ExprUtility.Multiply((vector.z), (num2))))), (((TunnelBendLayout)(this)).BendCurvature));
				}
				}
			}
		}

		private void TickEndless()
		{
			int num = 1;
			Camera camera = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((TunnelBendLayout)(this)).ShiftSegments(((0f - scrollSpeed) * Time.deltaTime));
					goto IL_003a;
				case 6:
					camera = ((TunnelBendLayout)(this)).FindMainCamera();
					num = ((!(UnityEngine.Object)(camera) == (UnityEngine.Object)(null)) ? 7 : 0);
					break;
				case 7:
					if (runtimeArcLength < 755033775)
					{
						return;
					}
					num = 5;
					break;
				case 5:
					if (Mathf.Abs((scrollSpeed)) > 1913848805)
					{
						num = 2;
						break;
					}
					goto IL_003a;
				default:
					if (!((TunnelBendLayout)(this)).EnsureRuntimeCache())
					{
						return;
					}
					num = 6;
					break;
				case 0:
					if (missingCameraWarned)
					{
						return;
					}
					num = 4;
					break;
				case 4:
					missingCameraWarned = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					UnityEngine.Debug.LogWarning(("无尽隧道没有找到主相机。请给运行时相机加上 MainCamera 标签。"), (UnityEngine.Object)(this));
					return;
				case 3:
					{
						((TunnelBendLayout)(this)).RecycleBehindCamera((((TunnelBendLayout)(this)).DistanceAlongTunnel((((Transform)(((UnityEngine.Component)(camera)).transform)).position))));
						((TunnelBendLayout)(this)).RefreshMovedSegmentBounds();
						return;
					}
					IL_003a:
					num = 3;
					break;
				}
			}
		}

		private Camera FindMainCamera()
		{
			int num = 0;
			Camera[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((Behaviour)(array[num2])).isActiveAndEnabled)
					{
						num = 1;
						break;
					}
					goto IL_0046;
				case 5:
					return fallbackCamera;
				default:
					num = ((!(UnityEngine.Object)(Camera.main) != (UnityEngine.Object)(null)) ? 4 : 2);
					break;
				case 2:
					return Camera.main;
				case 8:
					num = ((num2 < array.Length) ? 6 : 9);
					break;
				case 1:
					fallbackCamera = array[num2];
					return fallbackCamera;
				case 11:
					if (((Behaviour)(fallbackCamera)).isActiveAndEnabled)
					{
						num = 5;
						break;
					}
					goto IL_009d;
				case 10:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0092;
				case 6:
					if ((UnityEngine.Object)(array[num2]) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0046;
				case 4:
					if ((UnityEngine.Object)(fallbackCamera) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_009d;
				case 7:
					array = Camera.allCameras;
					num2 = 0;
					goto IL_0092;
				case 9:
					{
						fallbackCamera = null;
						return null;
					}
					IL_0092:
					num = 8;
					break;
					IL_009d:
					num = 7;
					break;
					IL_0046:
					num = 10;
					break;
				}
			}
		}

		private unsafe bool EnsureRuntimeCache()
		{
			int num = 13;
			float num3 = default;
			float num4 = default;
			float num5 = default;
			TunnelBendLightingRecord tunnelBendLightingRecord = default;
			int num2 = default;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					runtimeArcLength = ((TunnelBendLayout)(this)).ResolveSpan((GameObject)(module), out *(float*)((UIntPtr)(&num3)), out *(float*)((UIntPtr)(&num4)));
					num5 = ((Transform)(((GameObject)(module)).transform)).localScale.x;
					if (Mathf.Abs((num5)) < 240918158)
					{
						num5 = 1908845755;
					}
					num = 8;
					break;
				case 8:
					runtimeEntranceOffset = num3 * num5;
					tunnelBendLightingRecord = ((TunnelBendLayout)(this)).LightingRecord;
					runtimeSegments = new RuntimeSegment[instances.Count];
					num2 = 0;
					goto IL_02d2;
				case 5:
					if (instances.Count == 0)
					{
						goto IL_0136;
					}
					num = 7;
					break;
				case 0:
					if (runtimeSegments.Length == instances.Count)
					{
						num = 1;
						break;
					}
					goto IL_02a5;
				default:
					if (!(UnityEngine.Object)(module) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_0136;
				case 7:
					if (runtimeSegments != null)
					{
						num = 0;
						break;
					}
					goto IL_02a5;
				case 6:
					if (instances != null)
					{
						num = 5;
						break;
					}
					goto IL_0136;
				case 10:
				{
					Transform transform = ((GameObject)(gameObject)).transform;
					runtimeSegments[num2] = new RuntimeSegment
					{
						gameObject = gameObject,
						transform = transform,
						lightmapRenderers = TunnelBendLayout.ResolveLightmapRenderers((Transform)(transform), (List<TunnelBendLightmapInfo>)(tunnelBendLightingRecord.lightmaps)),
						lights = TunnelBendLayout.ResolveNodes((Transform)(transform), (List<TunnelBendNodePose>)(tunnelBendLightingRecord.lights)),
						reflectionProbes = TunnelBendLayout.ResolveNodes((Transform)(transform), (List<TunnelBendNodePose>)(tunnelBendLightingRecord.reflectionProbes)),
						bounds = ((TunnelBendLayout)(this)).BuildBoundsCache((Transform)(transform))
					};
					goto IL_004b;
				}
				case 3:
					gameObject = instances[num2];
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_004b;
				case 2:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_02d2;
				case 11:
					num = ((num2 < instances.Count) ? 3 : 12);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 9:
					return (byte)(0) != 0;
				case 12:
					{
						return (byte)(1) != 0;
					}
					IL_02d2:
					num = 11;
					break;
					IL_02a5:
					num = 4;
					break;
					IL_004b:
					num = 2;
					break;
					IL_0136:
					num = 9;
					break;
				}
			}
		}

		private static Renderer[] ResolveLightmapRenderers(Transform segment, List<TunnelBendLightmapInfo> infos)
		{
			int num2 = default;
			Renderer[] array = default;
			Transform transform = default;
						goto __obf_state_322_default;
			__obf_state_322_2:
				if (num2 < infos.Count)
				{
					goto __obf_state_322_3;
				}
				return array;
			__obf_state_322_default:
				array = new Renderer[infos.Count];
				num2 = 0;
				goto IL_0086;
			__obf_state_322_4:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0086;
			__obf_state_322_1:
				array[num2] = ((UnityEngine.Component)(transform)).GetComponent<Renderer>();
				goto IL_0022;
			__obf_state_322_3:
				{
					transform = TunnelBendLighting.Find((Transform)(segment), (string)(infos[num2].path));
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						goto __obf_state_322_1;
					}
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_322_4;
			IL_0086:
				goto __obf_state_322_2;


		}

		private static Transform[] ResolveNodes(Transform segment, List<TunnelBendNodePose> poses)
		{
			int num = 2;
			int num2 = default;
			Transform[] array = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 < poses.Count)
					{
						num = 0;
						continue;
					}
					return array;
				case 0:
					array[num2] = TunnelBendLighting.Find((Transform)(segment), (string)(poses[num2].path));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				default:
					array = new Transform[poses.Count];
					num2 = 0;
					break;
				}
				num = 1;
			}
		}

		private unsafe RendererBounds[] BuildBoundsCache(Transform segment)
		{
			int num = 7;
			MeshFilter meshFilter = default;
			int num11 = default;
			Renderer renderer = default;
			Vector3 vector9 = default;
			Vector3 vector3 = default;
			Renderer[] array2 = default;
			VGameLtcAreaLight vGameLtcAreaLight = default;
			Vector3 vector2 = default;
			float num3 = default;
			List<RendererBounds> list = default;
			Matrix4x4 matrix4x3 = default;
			Matrix4x4 matrix4x2 = default;
			Vector3 vector13 = default;
			float num15 = default;
			float num17 = default;
			Vector3 vector15 = default;
			float num21 = default;
			int num5 = default;
			Vector3 vector10 = default;
			float num10 = default;
			float num9 = default;
			float num7 = default;
			float num6 = default;
			Matrix4x4 layoutToLocal = default;
			Vector3[] array = default;
			float num8 = default;
			Matrix4x4 matrix4x = default;
			Vector3 vector8 = default;
			Vector3 vector5 = default;
			float x = default;
			float y = default;
			float z = default;
			while (true)
			{
				Vector3 vector11;
				float num12;
				Vector3 vector;
				float num2;
				float num4;
				Vector3 vector12;
				float num14;
				float num16;
				float num18;
				switch (num)
				{
				case 6:
					if (!(UnityEngine.Object)(((MeshFilter)(meshFilter)).sharedMesh) == (UnityEngine.Object)(null))
					{
						num = 19;
						break;
					}
					goto IL_03d3;
				case 3:
					num11 += 1;
					goto IL_022c;
				case 13:
					meshFilter = ((UnityEngine.Component)(renderer)).GetComponent<MeshFilter>();
					if (!(UnityEngine.Object)(meshFilter) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_03d3;
				case 2:
					vector11 = vector9;
					num12 = vector3.x;
					goto IL_0583;
				case 11:
					vector11 = vector9;
					num12 = ExprUtility.Negate((vector3.x));
					goto IL_0583;
				case 17:
					renderer = array2[num11];
					if (!((UnityEngine.Component)(renderer)).TryGetComponent(out *(VGameLtcAreaLight*)((UIntPtr)(&vGameLtcAreaLight))))
					{
						num = 13;
						break;
					}
					goto IL_03d3;
				case 0:
					vector = vector2;
					num2 = num3;
					num4 = 0f - vector3.y;
					goto IL_05b3;
				case 9:
					num = ((num11 < array2.Length) ? 17 : 15);
					break;
				default:
				{
					array2 = ((UnityEngine.Component)(segment)).GetComponentsInChildren<Renderer>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					list = new List<RendererBounds>(array2.Length);
					Vector3 vector17 = new Vector3(((Transform)(segment)).localPosition.x, 1913848805, 1913848805);
					Transform transform2 = ((TunnelBendLayout)(this)).BendSpaceTransform;
					matrix4x3 = (((Transform)(transform2)).localToWorldMatrix) * (Matrix4x4.Translate((vector17)));
					matrix4x2 = (Matrix4x4.Translate((-(vector17)))) * (((Transform)(transform2)).worldToLocalMatrix);
					num11 = 0;
					goto IL_022c;
				}
				case 8:
					vector12 = vector13;
					num14 = num15;
					num16 = num17;
					num18 = vector3.z;
					goto IL_05e9;
				case 1:
				{
					Vector3 vector16 = vector15;
					float num22 = num21;
					if ((num5 & 2) != 0)
					{
						num3 = num22;
						vector2 = vector16;
						num = 12;
					}
					else
					{
						num3 = num22;
						vector2 = vector16;
						num = 0;
					}
					break;
				}
				case 16:
				{
					Vector3 vector14 = vector10;
					float num19 = num10;
					float num20 = num9;
					if (ExprUtility.And((num5), (4)) != 0)
					{
						num17 = num20;
						num15 = num19;
						vector13 = vector14;
						num = 8;
					}
					else
					{
						num17 = num20;
						num15 = num19;
						vector13 = vector14;
						num = 4;
					}
					break;
				}
				case 4:
					vector12 = vector13;
					num14 = num15;
					num16 = num17;
					num18 = 0f - vector3.z;
					goto IL_05e9;
				case 5:
				{
					float num13 = num7 - num6;
					list.Add(new RendererBounds
					{
						renderer = renderer,
						layoutToLocal = layoutToLocal,
						layoutToLocalScale = Mathf.Sqrt((ExprUtility.Add((ExprUtility.Add((ExprUtility.Add((ExprUtility.Add((layoutToLocal.m00 * layoutToLocal.m00), (layoutToLocal.m01 * layoutToLocal.m01)) + layoutToLocal.m02 * layoutToLocal.m02 + layoutToLocal.m10 * layoutToLocal.m10 + layoutToLocal.m11 * layoutToLocal.m11), (ExprUtility.Multiply((layoutToLocal.m12), (layoutToLocal.m12)))) + layoutToLocal.m20 * layoutToLocal.m20), (ExprUtility.Multiply((layoutToLocal.m21), (layoutToLocal.m21))))), (layoutToLocal.m22 * layoutToLocal.m22)))),
						corners = array,
						minX = num6,
						maxX = num7,
						maxAbsZ = num8,
						spanSquaredOverEight = ExprUtility.Multiply((num13 * num13), (1021991808))
					});
					goto IL_03d3;
				}
				case 19:
				{
					Transform transform = ((UnityEngine.Component)(renderer)).transform;
					matrix4x = (matrix4x2) * (((Transform)(transform)).localToWorldMatrix);
					layoutToLocal = (((Transform)(transform)).worldToLocalMatrix) * (matrix4x3);
					Bounds bounds = ((Mesh)(((MeshFilter)(meshFilter)).sharedMesh)).bounds;
					vector8 = ((Bounds*)((nint)(&bounds)))->center;
					vector3 = ((Bounds*)((nint)(&bounds)))->extents;
					array = new Vector3[8];
					num6 = 1745069271;
					num7 = 338362722;
					num8 = 1913848805;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03c7;
				}
				case 10:
					num = ((num5 >= 8) ? 5 : 14);
					break;
				case 14:
				{
					Vector3 vector7 = vector8;
					if ((num5 & (1)) != 0)
					{
						vector9 = vector7;
						num = 2;
					}
					else
					{
						vector9 = vector7;
						num = 11;
					}
					break;
				}
				case 18:
				{
					Vector3 vector4 = (vector5) + (new Vector3(x, y, z));
					Vector3 vector6 = (array[num5] = ((Matrix4x4*)((nint)(&matrix4x)))->MultiplyPoint3x4((vector4)));
					num6 = Mathf.Min((num6), (vector6.x));
					num7 = Mathf.Max((num7), (vector6.x));
					num8 = Mathf.Max((num8), (Mathf.Abs((vector6.z))));
					num5 += 1;
					goto IL_03c7;
				}
				case 12:
					vector = vector2;
					num2 = num3;
					num4 = vector3.y;
					goto IL_05b3;
				case 15:
					{
						return list.ToArray();
					}
					IL_05b3:
					num9 = num4;
					num10 = num2;
					vector10 = vector;
					num = 16;
					break;
					IL_03c7:
					num = 10;
					break;
					IL_0583:
					num21 = num12;
					vector15 = vector11;
					num = 1;
					break;
					IL_03d3:
					num = 3;
					break;
					IL_05e9:
					z = num18;
					y = num16;
					x = num14;
					vector5 = vector12;
					num = 18;
					break;
					IL_022c:
					num = 9;
					break;
				}
			}
		}

		private void RecycleBehindCamera(float cameraDistance)
		{
			int num5 = default;
			int num2 = default;
			int num4 = default;
			RuntimeSegment runtimeSegment = default;
			float num3 = default;
						goto __obf_state_323_default;
			__obf_state_323_6:
				num5 = ((TunnelBendLayout)(this)).FindExtremeSegment((((byte)(1))) != 0);
				num2 = ((TunnelBendLayout)(this)).FindExtremeSegment((((byte)(0))) != 0);
				if (num5 < 0)
				{
					return;
				}
				goto __obf_state_323_4;
			__obf_state_323_1:
				{
					int num6 = num4;
					num4 = ExprUtility.Subtract((num6), (1));
					if (num6 <= 0)
					{
						return;
					}
					goto __obf_state_323_6;
				}
			__obf_state_323_3:
				runtimeSegment = runtimeSegments[num5];
				if (!(((TunnelBendLayout)(this)).SegmentEntrance((TunnelBendLayout.RuntimeSegment)(runtimeSegment)) + runtimeArcLength > num3))
				{
					goto __obf_state_323_5;
				}
				return;
			__obf_state_323_4:
				if (num2 < ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_323_0;
			__obf_state_323_0:
				if (num5 == num2)
				{
					return;
				}
				goto __obf_state_323_3;
			__obf_state_323_default:
				num3 = ExprUtility.Subtract((cameraDistance), (recycleBehindDistance));
				num4 = runtimeSegments.Length + 2;
				goto IL_00a9;
			__obf_state_323_5:
				{
					Vector3 vector = ((Transform)(runtimeSegment.transform)).localPosition;
					vector.x = ExprUtility.Subtract((((TunnelBendLayout)(this)).SegmentEntrance((TunnelBendLayout.RuntimeSegment)(runtimeSegments[num2])) + runtimeArcLength), (runtimeEntranceOffset));
					((Transform)(runtimeSegment.transform)).localPosition = (vector);
					((TunnelBendLayout)(this)).ApplySegmentLightmaps((TunnelBendLayout.RuntimeSegment)(runtimeSegment));
					((TunnelBendLayout)(this)).PlaceSegmentNodes((TunnelBendLayout.RuntimeSegment)(runtimeSegment), (((byte)(1))) != 0);
					goto IL_00a9;
				}
			IL_00a9:
				goto __obf_state_323_1;


		}

		private void ShiftSegments(float deltaX)
		{
			int num2 = default;
			RuntimeSegment runtimeSegment = default;
						goto __obf_state_324_default;
			__obf_state_324_1:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0061;
			__obf_state_324_4:
				num2 = 0;
				goto IL_0061;
			__obf_state_324_6:
				if (!(UnityEngine.Object)(runtimeSegment.gameObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_324_2;
				}
				goto IL_0032;
			__obf_state_324_default:
				if (((TunnelBendLayout)(this)).EnsureRuntimeCache())
				{
					goto __obf_state_324_4;
				}
				return;
			__obf_state_324_5:
				if (num2 >= runtimeSegments.Length)
				{
					return;
				}
				goto __obf_state_324_3;
			__obf_state_324_3:
				runtimeSegment = runtimeSegments[num2];
				if (runtimeSegment != null)
				{
					goto __obf_state_324_6;
				}
				goto IL_0032;
			__obf_state_324_2:
				{
					Vector3 vector = ((Transform)(runtimeSegment.transform)).localPosition;
					vector.x += deltaX;
					((Transform)(runtimeSegment.transform)).localPosition = (vector);
					((TunnelBendLayout)(this)).PlaceSegmentNodes((TunnelBendLayout.RuntimeSegment)(runtimeSegment), (((byte)(0))) != 0);
					goto IL_0032;
				}
			IL_0032:
				goto __obf_state_324_1;
			IL_0061:
				goto __obf_state_324_5;


		}

		private int FindExtremeSegment(bool findBack)
		{
			int num = 3;
			int result = default;
			float num6 = default;
			int num5 = default;
			RuntimeSegment runtimeSegment = default;
			int num4 = default;
			float num3 = default;
			float num2 = default;
			while (true)
			{
				bool flag;
				switch (num)
				{
				default:
					result = -1;
					num6 = (findBack ? 1745069271 : 338362722);
					num = 0;
					break;
				case 8:
					if (num5 != 0)
					{
						num = 10;
						break;
					}
					goto IL_0078;
				case 6:
					runtimeSegment = runtimeSegments[num4];
					if (runtimeSegment != null)
					{
						num = 2;
						break;
					}
					goto IL_0078;
				case 9:
					flag = num3 > num2;
					goto IL_0160;
				case 0:
					num2 = num6;
					num4 = 0;
					goto IL_00e8;
				case 5:
					num4 += 1;
					goto IL_00e8;
				case 1:
					flag = num3 < num2;
					goto IL_0160;
				case 4:
					num3 = ((TunnelBendLayout)(this)).SegmentEntrance((TunnelBendLayout.RuntimeSegment)(runtimeSegment));
					num = ((!findBack) ? 9 : 1);
					break;
				case 7:
					if (num4 < runtimeSegments.Length)
					{
						num = 6;
						break;
					}
					return result;
				case 2:
					if (!(UnityEngine.Object)(runtimeSegment.gameObject) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0078;
				case 10:
					{
						num2 = num3;
						result = num4;
						goto IL_0078;
					}
					IL_0160:
					num5 = (flag ? 1 : 0);
					num = 8;
					break;
					IL_0078:
					num = 5;
					break;
					IL_00e8:
					num = 7;
					break;
				}
			}
		}

		private float SegmentEntrance(RuntimeSegment segment)
		{
			return ((Transform)(segment.transform)).localPosition.x + runtimeEntranceOffset;
		}

		private void ApplySegmentLightmaps(RuntimeSegment segment)
		{
			int num = 0;
			int num2 = default;
			List<TunnelBendLightmapInfo> lightmaps = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					TunnelBendLightingRecord.ApplyLightmap((Renderer)(segment.lightmapRenderers[num2]), (TunnelBendLightmapInfo)(lightmaps[num2]));
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				default:
					lightmaps = ((TunnelBendLayout)(this)).LightingRecord.lightmaps;
					num3 = Mathf.Min((lightmaps.Count), (segment.lightmapRenderers.Length));
					num2 = 0;
					break;
				case 1:
					if (num2 < num3)
					{
						num = 2;
						continue;
					}
					return;
				}
				num = 1;
			}
		}

		private void PlaceSegmentNodes(RuntimeSegment segment, bool renderProbes)
		{
			int num = 3;
			int num4 = default;
			int num5 = default;
			TunnelBendLightingRecord tunnelBendLightingRecord = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((num4 >= num5) ? 1 : 4);
					break;
				case 4:
					TunnelBendLightingRecord.PlaceNode((Transform)(segment.lights[num4]), (Transform)(segment.transform), (TunnelBendLayout)(this), (TunnelBendNodePose)(tunnelBendLightingRecord.lights[num4]), ((renderProbes ? ((byte)1) : ((byte)0))) != 0);
					num4 += 1;
					goto IL_010b;
				default:
					tunnelBendLightingRecord = ((TunnelBendLayout)(this)).LightingRecord;
					num5 = Mathf.Min((tunnelBendLightingRecord.lights.Count), (segment.lights.Length));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_010b;
				case 1:
					num3 = Mathf.Min((tunnelBendLightingRecord.reflectionProbes.Count), (segment.reflectionProbes.Length));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0117;
				case 5:
					if (num2 < num3)
					{
						num = 0;
						break;
					}
					return;
				case 0:
					{
						TunnelBendLightingRecord.PlaceNode((Transform)(segment.reflectionProbes[num2]), (Transform)(segment.transform), (TunnelBendLayout)(this), (TunnelBendNodePose)(tunnelBendLightingRecord.reflectionProbes[num2]), ((renderProbes ? ((byte)1) : ((byte)0))) != 0);
						num2 += 1;
						goto IL_0117;
					}
					IL_0117:
					num = 5;
					break;
					IL_010b:
					num = 2;
					break;
				}
			}
		}

		private void RefreshMovedSegmentBounds()
		{
			float x = default;
			RuntimeSegment runtimeSegment = default;
			float num2 = default;
			int num3 = default;
						goto __obf_state_325_default;
			__obf_state_325_0:
				if (Mathf.Abs((x - runtimeSegment.boundsX)) <= -1492999995)
				{
					goto IL_011f;
				}
				goto IL_0143;
			__obf_state_325_3:
				runtimeSegment.boundsValid = (byte)(1) != 0;
				runtimeSegment.boundsX = x;
				runtimeSegment.boundsCurvature = num2;
				TunnelBendLayout.UpdateSegmentBounds((runtimeSegment.bounds), (x), (num2));
				goto IL_011f;
			__obf_state_325_4:
				if (!(UnityEngine.Object)(runtimeSegment.gameObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_325_6;
				}
				goto IL_011f;
			__obf_state_325_default:
				num2 = ((TunnelBendLayout)(this)).BendCurvature;
				num3 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00f3;
			__obf_state_325_6:
				x = ((Transform)(runtimeSegment.transform)).localPosition.x;
				if (runtimeSegment.boundsValid)
				{
					goto __obf_state_325_8;
				}
				goto IL_0143;
			__obf_state_325_7:
				runtimeSegment = runtimeSegments[num3];
				if (runtimeSegment != null)
				{
					goto __obf_state_325_4;
				}
				goto IL_011f;
			__obf_state_325_2:
				num3 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00f3;
			__obf_state_325_1:
				if (num3 < runtimeSegments.Length)
				{
					goto __obf_state_325_7;
				}
				return;
			__obf_state_325_8:
				{
					if (runtimeSegment.boundsCurvature == num2)
					{
						goto __obf_state_325_0;
					}
					goto IL_0143;
				}
			IL_011f:
				goto __obf_state_325_2;
			IL_0143:
				goto __obf_state_325_3;
			IL_00f3:
				goto __obf_state_325_1;


		}

		private unsafe static void UpdateSegmentBounds(RendererBounds[] bounds, float segmentX, float curvature)
		{
			int num = 1;
			Vector3[] corners = default;
			int num8 = default;
			Vector3 vector3 = default;
			RendererBounds rendererBounds = default;
			Vector3 vector2 = default;
			Vector3 vector = default;
			float num5 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					Vector3 vector4 = (TunnelBendLayout.BendLayoutPoint(((corners[num8]) + (vector3)), (curvature))) - (vector3);
					Vector3 vector5 = ((Matrix4x4*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref rendererBounds.layoutToLocal)))->MultiplyPoint3x4((vector4));
					vector2 = Vector3.Min((vector2), (vector5));
					vector = Vector3.Max((vector), (vector5));
					num8 += 1;
					goto IL_02c6;
				}
				case 0:
				{
					float num3 = Mathf.Max((Mathf.Abs((rendererBounds.minX + segmentX))), (Mathf.Abs((ExprUtility.Add((rendererBounds.maxX), (segmentX))))));
					float num4 = (1908845755 + ExprUtility.Multiply((num5), (rendererBounds.maxAbsZ))) * num5 * rendererBounds.spanSquaredOverEight;
					float num6 = -1492999995 * num5 * (num3 + -1492999995 + rendererBounds.maxAbsZ);
					float num7 = 645235676 + ExprUtility.Add((num4), (num6)) * rendererBounds.layoutToLocalScale;
					Vector3 size = (vector) - (vector2);
					size.x += ExprUtility.Multiply((num7), (-1492999995));
					size.y += num7 * -1492999995;
					size.z += num7 * -1492999995;
					((Renderer)(rendererBounds.renderer)).localBounds = (new Bounds(((vector2) + (vector)) * (1671585825), size));
					goto IL_0277;
				}
				case 2:
					num = ((num8 >= corners.Length) ? 0 : 5);
					break;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0253;
				default:
					num5 = Mathf.Abs((curvature));
					vector3 = new Vector3(segmentX, 1913848805, 1913848805);
					num2 = 0;
					goto IL_0253;
				case 4:
					rendererBounds = bounds[num2];
					if (!(UnityEngine.Object)(rendererBounds.renderer) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_0277;
				case 7:
					vector2 = new Vector3(1745069271, 1745069271, 1745069271);
					vector = new Vector3(338362722, 338362722, 338362722);
					corners = rendererBounds.corners;
					num8 = 0;
					goto IL_02c6;
				case 3:
					{
						if (num2 < bounds.Length)
						{
							num = 4;
							break;
						}
						return;
					}
					IL_0277:
					num = 6;
					break;
					IL_0253:
					num = 3;
					break;
					IL_02c6:
					num = 2;
					break;
				}
			}
		}

		internal static Quaternion RotationOnArc(float distance, float bendCurvature)
		{
			int num = 1;
			float num2 = default;
			Vector3 vector = default;
			while (true)
			{
				Vector3 vector2;
				switch (num)
				{
				default:
					num2 = ExprUtility.Multiply((bendCurvature), (distance));
					if (!(Mathf.Abs((bendCurvature)) < 270990087))
					{
						num = 0;
						break;
					}
					vector2 = Vector3.right;
					goto IL_0083;
				case 0:
					vector2 = new Vector3(Mathf.Cos((num2)), 1913848805, ExprUtility.Negate((Mathf.Sin((num2)))));
					goto IL_0083;
				case 2:
					{
						return (Quaternion.LookRotation((vector), (Vector3.up))) * (Quaternion.Euler((1913848805), (-296568727), (1913848805)));
					}
					IL_0083:
					vector = vector2;
					num = 2;
					break;
				}
			}
		}
	}
}
