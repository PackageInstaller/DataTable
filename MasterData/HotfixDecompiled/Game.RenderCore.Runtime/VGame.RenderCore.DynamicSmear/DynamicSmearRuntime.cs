namespace VGame.RenderCore.DynamicSmear
{
	public sealed class DynamicSmearRuntime : IDisposable
	{
		internal sealed class Entry
		{
			public Renderer renderer;

			public SkinnedMeshRenderer skin;

			public MeshFilter meshFilter;

			public DynamicSmearBinding.MeshBinding bind;

			public Material[] materials;

			public Vector4[] slots;

			public MaterialPropertyBlock[] saved;

			public Vector4 layout;

			public uint originalLayer;
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Predicate<PlayerLoopSystem> <>9__88_0;

			internal bool <PatchLoop>b__88_0(PlayerLoopSystem s)
			{
				return s.type == typeof(DynamicSmearRuntime);
			}
		}

		internal static readonly List<DynamicSmearRuntime> Active = new List<DynamicSmearRuntime>();

		internal const uint RenderingLayer = 2147483648u;

		private const int Regions = 16;

		private const int Actors = 32;

		private const int MaxRenderers = 48;

		private const float TeleportDistance = 5f;

		private static readonly int dataId = Shader.PropertyToID("_SmearData");

		private static readonly int runtimeId = Shader.PropertyToID("_SmearRuntime");

		private static readonly int layoutId = Shader.PropertyToID("_SmearLayout");

		private static readonly int slotId = Shader.PropertyToID("_SmearSlot");

		private static readonly int otherDataTex2Id = Shader.PropertyToID("_OtherDataTex2");

		private static readonly ShaderTagId lightModeTag = new ShaderTagId("LightMode");

		private static readonly ShaderTagId motionDataTag = new ShaderTagId("DynamicSmearData");

		private static readonly bool[] actorUsed = new bool[32];

		private static readonly MaterialPropertyBlock block = new MaterialPropertyBlock();

		private static readonly List<Material> materialScratch = new List<Material>();

		private static readonly ProfilerMarker marker = new ProfilerMarker("DynamicSmear.Advance");

		private static bool loopInstalled;

		private readonly UnityEngine.Object context;

		private readonly List<Entry> entries = new List<Entry>();

		private readonly DynamicSmearRegionSettings[] settings = new DynamicSmearRegionSettings[16];

		private Transform root;

		private DynamicSmearBinding binding;

		private DynamicSmearProfile profile;

		private Renderer[] source;

		private Transform[] bones;

		private Color[] current;

		private Color[] pixels;

		private int width;

		private int slot = -1;

		private int regionCount;

		private int bindingRevision;

		private int profileRevision;

		private Texture2D texture;

		private Vector3 rootPosition;

		private float time;

		private bool initialized;

		private bool textureDirty;

		private bool hasRegions;

		public static bool QualityEnabled { get; internal set; } = true;

		public float Weight { get; set; } = 1908845755;

		internal int HistoryRevision { get; private set; }

		internal int ActorSlot => ExprUtility.Add((slot), (1));

		internal int Layers { get; private set; }

		internal float TimeSeconds => time;

		internal DynamicSmearProfile Profile => profile;

		internal bool SceneColor => ((DynamicSmearStrokeSettings)(profile.stroke)).ColorOn;

		public DynamicSmearRuntime(UnityEngine.Object context)
		{
			this.context = context;
		}

		internal bool IsVisible(bool highQuality)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((DynamicSmearStrokeSettings)(profile.stroke)).ColorOn;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					if (((DynamicSmearStrokeSettings)(profile.stroke)).LineOn)
					{
						num = 3;
					}
					else
					{
						num = ((!highQuality) ? 1 : 0);
					}
					break;
				case 3:
					return (byte)(1) != 0;
				default:
					num = ((!hasRegions) ? 2 : 5);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public void Sync(Transform root, DynamicSmearBinding binding, DynamicSmearProfile profile, Renderer[] renderers)
		{
			int num = 14;
			DynamicSmearRuntime dynamicSmearRuntime2 = default;
			bool flag = default;
			int num3 = default;
			bool flag2 = default;
			DynamicSmearRuntime dynamicSmearRuntime = default;
			int num2 = default;
			while (true)
			{
				DynamicSmearRuntime dynamicSmearRuntime3;
				int num4;
				int num5;
				switch (num)
				{
				case 17:
					((DynamicSmearRuntime)(this)).ApplyBlocks();
					return;
				case 3:
					dynamicSmearRuntime3 = dynamicSmearRuntime2;
					num4 = binding.editRevision;
					goto IL_02ff;
				case 15:
					num5 = ((bindingRevision == binding.editRevision) ? 1 : 0);
					goto IL_02d9;
				case 4:
					num5 = 1;
					goto IL_02d9;
				case 8:
					if ((UnityEngine.Object)(binding) == (UnityEngine.Object)(this.binding))
					{
						num = 19;
						break;
					}
					goto IL_022d;
				case 0:
					if (!((DynamicSmearRuntime)(this)).BindRenderers())
					{
						return;
					}
					num = 17;
					break;
				case 6:
					flag = (byte)num3 != 0;
					if (flag)
					{
						num = 7;
						break;
					}
					goto IL_02c3;
				case 9:
					if (renderers == source)
					{
						return;
					}
					goto IL_02c3;
				case 7:
					if ((UnityEngine.Object)(profile) == (UnityEngine.Object)(this.profile))
					{
						num = 9;
						break;
					}
					goto IL_02c3;
				case 19:
					num = ((UnityEngine.Object)(binding) == (UnityEngine.Object)(null) ? 4 : 15);
					break;
				case 12:
					dynamicSmearRuntime3 = dynamicSmearRuntime2;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02ff;
				default:
					if ((UnityEngine.Object)(root) == (UnityEngine.Object)(this.root))
					{
						num = 8;
						break;
					}
					goto IL_022d;
				case 16:
					if (initialized)
					{
						num = 18;
						break;
					}
					goto IL_0163;
				case 2:
					this.profile = profile;
					if (!((DynamicSmearRuntime)(this)).ValidateProfile())
					{
						return;
					}
					num = 1;
					break;
				case 11:
					flag2 = ((renderers == source) ? 1 : 0) == 0;
					source = renderers;
					if (flag)
					{
						num = 16;
						break;
					}
					goto IL_0163;
				case 1:
					profileRevision = profile.editRevision;
					((DynamicSmearRuntime)(this)).Reset();
					((DynamicSmearRuntime)(this)).Select();
					((DynamicSmearRuntime)(this)).Upload();
					goto IL_027e;
				case 18:
					if ((UnityEngine.Object)(profile) != (UnityEngine.Object)(this.profile))
					{
						num = 2;
						break;
					}
					goto IL_027e;
				case 5:
					num5 = 0;
					goto IL_02d9;
				case 10:
					((DynamicSmearRuntime)(this)).Release();
					this.root = root;
					this.binding = binding;
					this.profile = profile;
					if (!(UnityEngine.Object)(binding) != (UnityEngine.Object)(null))
					{
						dynamicSmearRuntime2 = this;
						num = 12;
					}
					else
					{
						dynamicSmearRuntime2 = this;
						num = 3;
					}
					break;
				case 13:
					{
						dynamicSmearRuntime.bindingRevision = num2;
						((DynamicSmearRuntime)(this)).Start();
						return;
					}
					IL_02c3:
					num = 11;
					break;
					IL_027e:
					if (!flag2)
					{
						return;
					}
					num = 0;
					break;
					IL_02ff:
					num2 = num4;
					dynamicSmearRuntime = dynamicSmearRuntime3;
					num = 13;
					break;
					IL_0163:
					num = 10;
					break;
					IL_022d:
					num = 5;
					break;
					IL_02d9:
					num3 = num5;
					num = 6;
					break;
				}
			}
		}

		private static bool HasMotionPass(Material material)
		{
			int num = 6;
			Shader shader = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 8:
					num = ((((Shader)(shader)).FindPassTagValue((num3), (num2), (lightModeTag))) == (motionDataTag) ? 4 : 0);
					break;
				case 7:
					num3 += 1;
					goto IL_0181;
				case 1:
					num = ((num3 < ((Shader)(shader)).subshaderCount) ? 10 : 9);
					break;
				default:
					num = ((((Material)(material)).FindPass((string)("SmearMotionData")) >= ExprUtility.Multiply((-1691519837), (0))) ? 3 : 2);
					break;
				case 4:
					return (byte)(1) != 0;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00ed;
				case 2:
					shader = ((Material)(material)).shader;
					num3 = 0;
					goto IL_0181;
				case 5:
					num = ((num2 >= ((Shader)(shader)).GetPassCountInSubshader((num3))) ? 7 : 8);
					break;
				case 10:
					num2 = 0;
					goto IL_00ed;
				case 9:
					{
						return (byte)(0) != 0;
					}
					IL_00ed:
					num = 5;
					break;
					IL_0181:
					num = 1;
					break;
				}
			}
		}

		private bool Fail(string message)
		{
			UnityEngine.Debug.LogWarning(("[DynamicSmear] " + message), (UnityEngine.Object)(context));
			((DynamicSmearRuntime)(this)).Release();
			return (byte)(0) != 0;
		}

		private bool ValidateProfile()
		{
			int num = 7;
			int num2 = default;
			int num3 = default;
			DynamicSmearBinding.Region[] regions = default;
			DynamicSmearRegionSettings dynamicSmearRegionSettings = default;
			DynamicSmearRegionSettings[] regions2 = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0184;
				case 2:
					num3 += 1;
					goto IL_00c7;
				case 10:
					num = ((!(regions[num2].name == dynamicSmearRegionSettings.region)) ? 8 : 11);
					break;
				case 13:
					return ((DynamicSmearRuntime)(this)).Fail((string)("预设区域不在绑定资产中: " + dynamicSmearRegionSettings.region));
				case 0:
					return ((DynamicSmearRuntime)(this)).Fail((string)("请先在速度线中指定效果预设和作用部位绑定。"));
				case 14:
					dynamicSmearRegionSettings = regions2[num3];
					flag = (byte)(0) != 0;
					regions = binding.regions;
					num2 = 0;
					goto IL_0184;
				case 4:
					num = ((profile.regions.Length != 0) ? 3 : 6);
					break;
				case 6:
					return ((DynamicSmearRuntime)(this)).Fail((string)("预设需要配置至少一个区域。"));
				case 1:
					if (!(UnityEngine.Object)(binding) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0087;
				case 5:
					num = ((num3 < regions2.Length) ? 14 : 9);
					break;
				default:
					if (!(UnityEngine.Object)(profile) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0087;
				case 3:
					regions2 = profile.regions;
					num3 = 0;
					goto IL_00c7;
				case 11:
					flag = (byte)(1) != 0;
					goto IL_0076;
				case 12:
					if (num2 < regions.Length)
					{
						num = 10;
						break;
					}
					goto IL_0076;
				case 9:
					{
						return (byte)(1) != 0;
					}
					IL_00c7:
					num = 5;
					break;
					IL_0076:
					num = (flag ? 2 : 13);
					break;
					IL_0087:
					num = 0;
					break;
					IL_0184:
					num = 12;
					break;
				}
			}
		}

		private void Start()
		{
			int num = 13;
			int num2 = default;
			Transform[] array2 = default;
			int num4 = default;
			Transform[] array3 = default;
			int num5 = default;
			Transform transform2 = default;
			while (true)
			{
				Transform[] array;
				int num3;
				Transform transform;
				switch (num)
				{
				case 2:
					((DynamicSmearRuntime)(this)).Fail((string)("骨骼映射失效: " + binding.bonePaths[num2]));
					return;
				case 12:
				{
					regionCount = binding.regions.Length;
					bindingRevision = binding.editRevision;
					profileRevision = profile.editRevision;
					rootPosition = ((Transform)(root)).position;
					current = new Color[bones.Length * 3];
					width = Mathf.Max((16), (bones.Length));
					pixels = new Color[width * ExprUtility.Add((2018297415), (-2018297411))];
					Texture2D texture2D = new Texture2D(width, ExprUtility.Add((2018297415), (-2018297411)), (TextureFormat)(20), (byte)(0) != 0, (byte)(1) != 0);
					((UnityEngine.Object)(texture2D)).name = (string)("DynamicSmear Runtime");
					((Texture)(texture2D)).filterMode = (FilterMode)(ExprUtility.Multiply((-1691519837), (0)));
					((Texture)(texture2D)).wrapMode = (TextureWrapMode)(1);
					((UnityEngine.Object)(texture2D)).hideFlags = (HideFlags)(61);
					texture = texture2D;
					initialized = (byte)(1) != 0;
					textureDirty = (byte)(1) != 0;
					int num6 = ((DynamicSmearRuntime)(this)).HistoryRevision + ExprUtility.Xor((-2097817526), (-2097817525));
					((DynamicSmearRuntime)(this)).HistoryRevision = (num6);
					if (!((DynamicSmearRuntime)(this)).BindRenderers())
					{
						return;
					}
					num = 11;
					break;
				}
				case 10:
					num = ((num2 < bones.Length) ? 18 : 12);
					break;
				case 11:
					((DynamicSmearRuntime)(this)).ResetPoses();
					((DynamicSmearRuntime)(this)).Select();
					((DynamicSmearRuntime)(this)).Upload();
					((DynamicSmearRuntime)(this)).ApplyBlocks();
					Active.Add(this);
					if (Active.Count == (1))
					{
						num = 6;
						break;
					}
					goto IL_0262;
				case 14:
					array = array2;
					num3 = num4;
					transform = root;
					goto IL_0533;
				default:
					if (((DynamicSmearRuntime)(this)).ValidateProfile())
					{
						num = 7;
						break;
					}
					return;
				case 1:
					((DynamicSmearRuntime)(this)).Fail((string)("超过 32 套活动速度线骨架预算。"));
					return;
				case 15:
					if (Application.isPlaying)
					{
						DynamicSmearRuntime.InstallLoop();
					}
					return;
				case 17:
					num = (((DynamicSmearBinding)(binding)).IsBakeCurrent ? 8 : 9);
					break;
				case 18:
				{
					Transform[] array4 = bones;
					int num7 = num2;
					if (!(binding.bonePaths[num2] == ""))
					{
						num4 = num7;
						array2 = array4;
						num = 5;
					}
					else
					{
						num4 = num7;
						array2 = array4;
						num = 14;
					}
					break;
				}
				case 9:
					((DynamicSmearRuntime)(this)).Fail((string)("部位设置或烘焙格式已变化，请重新应用部位设置。"));
					return;
				case 8:
					slot = Array.IndexOf(actorUsed, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
					num = ((slot >= ExprUtility.Multiply((-1691519837), (0))) ? 16 : 1);
					break;
				case 0:
					num = ((!(UnityEngine.Object)(array3[num5] = transform2) == (UnityEngine.Object)(null)) ? 3 : 2);
					break;
				case 7:
					num = (SystemInfo.SupportsTextureFormat((TextureFormat)(20)) ? 17 : 4);
					break;
				case 16:
					actorUsed[slot] = (byte)(1) != 0;
					bones = new Transform[binding.bonePaths.Length];
					num2 = 0;
					goto IL_0257;
				case 5:
					array = array2;
					num3 = num4;
					transform = ((Transform)(root)).Find((string)(binding.bonePaths[num2]));
					goto IL_0533;
				case 4:
					((DynamicSmearRuntime)(this)).Fail((string)("当前设备不支持速度线所需的浮点数据纹理。"));
					return;
				case 3:
					num2 += 1;
					goto IL_0257;
				case 6:
					{
						DynamicSmearRenderFeature.SetSmearActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						goto IL_0262;
					}
					IL_0257:
					num = 10;
					break;
					IL_0533:
					transform2 = transform;
					num5 = num3;
					array3 = array;
					num = 0;
					break;
					IL_0262:
					num = 15;
					break;
				}
			}
		}

		private bool BindRenderers()
		{
			int num = 5;
			Renderer renderer = default;
			Renderer[] array = default;
			int num2 = default;
			Material material = default;
			int num3 = default;
			Entry entry2 = default;
			Entry entry4 = default;
			object meshFilter = default;
			Entry entry5 = default;
			Entry entry6 = default;
			SkinnedMeshRenderer skinnedMeshRenderer = default;
			Transform[] array2 = default;
			DynamicSmearBinding.MeshBinding meshBinding = default;
			while (true)
			{
				Entry entry8;
				Entry entry9;
				Renderer renderer2;
				switch (num)
				{
				case 2:
					renderer = array[num2];
					if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_04be;
				case 3:
					entries.Add(new Entry
					{
						renderer = renderer,
						materials = materialScratch.ToArray()
					});
					goto IL_04be;
				case 7:
					if (source.Length != 0)
					{
						num = 12;
						break;
					}
					goto IL_01a8;
				case 6:
					return ((DynamicSmearRuntime)(this)).Fail((string)("未取得角色当前 LOD 的 Renderer。"));
				case 0:
					if (!(renderer is SkinnedMeshRenderer))
					{
						num = 4;
						break;
					}
					goto IL_00e2;
				case 12:
					array = source;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_059b;
				case 10:
					return ((DynamicSmearRuntime)(this)).Fail((string)("速度线依赖原始 VertexID，不支持静态合批: " + ((UnityEngine.Object)(renderer)).name));
				case 8:
					num = ((!((Renderer)(renderer)).isPartOfStaticBatch) ? 1 : 10);
					break;
				case 4:
					if (renderer is MeshRenderer)
					{
						goto IL_00e2;
					}
					goto IL_04be;
				case 9:
					if (!(UnityEngine.Object)(DynamicSmearBinding.SharedMesh((Renderer)(renderer))) == (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_04be;
				case 11:
					((Renderer)(renderer)).GetSharedMaterials((List<Material>)(materialScratch));
					num = ((!DynamicSmearBinding.UsesSmearData((IList<Material>)(materialScratch))) ? 3 : 8);
					break;
				default:
					((DynamicSmearRuntime)(this)).ReleaseEntries();
					if (source != null)
					{
						num = 7;
						break;
					}
					goto IL_01a8;
				case 1:
					{
						List<Material>.Enumerator enumerator = materialScratch.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0248:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 3:
										return ((DynamicSmearRuntime)(this)).Fail((string)("Shader 缺少 SmearMotionData Pass: " + ((UnityEngine.Object)(((Material)(material)).shader)).name));
									case 1:
										if (!DynamicSmearRuntime.HasMotionPass((Material)(material)))
										{
											num = 3;
											continue;
										}
										break;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_021d;
									default:
										material = enumerator.Current;
										if (DynamicSmearBinding.UsesSmearData((Material)(material)))
										{
											num = 1;
											continue;
										}
										break;
									}
									goto IL_0248;
									continue;
									end_IL_021d:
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
						num = 17;
						goto IL_02fc;
					}
					IL_01a8:
					num = 6;
					break;
					IL_059b:
					num = 16;
					goto IL_02fc;
					IL_01cc:
					num = 2;
					break;
					IL_04be:
					num = 5;
					goto IL_02fc;
					IL_02fc:
					while (true)
					{
						Entry entry;
						Entry entry3;
						object obj;
						switch (num)
						{
						case 2:
							num3 += 1;
							goto IL_04e2;
						case 16:
							break;
						case 10:
							goto IL_037b;
						case 12:
							goto IL_0388;
						case 0:
							return ((DynamicSmearRuntime)(this)).Fail((string)("当前 LOD 超过 48 个 Renderer 预算。"));
						case 3:
							goto IL_03c2;
						case 8:
							goto IL_0406;
						case 18:
							goto IL_0427;
						case 19:
							return ((DynamicSmearRuntime)(this)).Fail((string)("Mesh / LOD 绑定缺失或失效，请重新应用部位设置: " + ((UnityEngine.Object)(renderer)).name));
						case 14:
							entry = entry2;
							entry3 = entry4;
							obj = null;
							goto IL_0714;
						case 9:
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_04e2;
						case 11:
							goto IL_04ee;
						case 6:
							return ((DynamicSmearRuntime)(this)).Fail((string)("骨骼数组长度变化: " + ((UnityEngine.Object)(renderer)).name));
						default:
							goto IL_055c;
						case 1:
							goto IL_057c;
						case 7:
							return (byte)(1) != 0;
						case 15:
							return ((DynamicSmearRuntime)(this)).Fail((string)("骨骼数组顺序变化: " + ((UnityEngine.Object)(renderer)).name));
						case 4:
							entry = entry2;
							entry3 = entry4;
							obj = ((UnityEngine.Component)(renderer)).GetComponent<MeshFilter>();
							goto IL_0714;
						case 13:
							goto end_IL_02fc;
						case 5:
							goto IL_06d5;
							IL_0714:
							meshFilter = obj;
							entry5 = entry3;
							entry6 = entry;
							num = 13;
							continue;
							IL_04e2:
							num = 10;
							continue;
						}
						if (num2 >= array.Length)
						{
							num = 7;
							continue;
						}
						goto IL_01cc;
						IL_057c:
						skinnedMeshRenderer = renderer as SkinnedMeshRenderer;
						if ((UnityEngine.Object)(skinnedMeshRenderer) != (UnityEngine.Object)(null))
						{
							num = 8;
							continue;
						}
						goto IL_03fa;
						IL_0406:
						array2 = ((SkinnedMeshRenderer)(skinnedMeshRenderer)).bones;
						num = ((array2.Length != meshBinding.bones.Length) ? 6 : 9);
						continue;
						IL_055c:
						meshBinding = ((DynamicSmearBinding)(binding)).Find((Renderer)(renderer), (Transform)(root));
						if (meshBinding != null)
						{
							num = 18;
							continue;
						}
						goto IL_0523;
						IL_03c2:
						Entry entry7 = new Entry
						{
							renderer = renderer,
							skin = skinnedMeshRenderer
						};
						if (!(UnityEngine.Object)(skinnedMeshRenderer) == (UnityEngine.Object)(null))
						{
							entry4 = entry7;
							entry2 = entry7;
							num = 14;
						}
						else
						{
							entry4 = entry7;
							entry2 = entry7;
							num = 4;
						}
						continue;
						IL_04ee:
						num = ((entries.Count < ExprUtility.Xor((2107430259), (2107430211))) ? 1 : 0);
						continue;
						IL_037b:
						if (num3 >= array2.Length)
						{
							goto IL_03fa;
						}
						num = 12;
						continue;
						IL_03fa:
						num = 3;
						continue;
						IL_0427:
						if (!(UnityEngine.Object)(meshBinding.data) == (UnityEngine.Object)(null))
						{
							num = 11;
							continue;
						}
						goto IL_0523;
						IL_0523:
						num = 19;
						continue;
						IL_0388:
						num = ((!(UnityEngine.Object)(array2[num3]) != (UnityEngine.Object)(bones[meshBinding.bones[num3]])) ? 2 : 15);
						continue;
						end_IL_02fc:
						break;
					}
					entry8 = entry6;
					entry5.meshFilter = (MeshFilter)meshFilter;
					entry8.bind = meshBinding;
					entry8.materials = materialScratch.ToArray();
					entry8.originalLayer = ((Renderer)(renderer)).renderingLayerMask;
					entry8.layout = new Vector4(((DynamicSmearBinding.MeshBinding)(meshBinding)).PlaneRows, 1908845755, ((DynamicSmearRuntime)(this)).ActorSlot, 1913848805);
					entry9 = entry8;
					((DynamicSmearRuntime)(this)).CaptureSlots((DynamicSmearRuntime.Entry)(entry9));
					renderer2 = renderer;
					((Renderer)(renderer2)).renderingLayerMask = (((Renderer)(renderer2)).renderingLayerMask | (uint)-2147483648);
					((DynamicSmearRuntime)(this)).Layers = (((DynamicSmearRuntime)(this)).Layers | ((1) << (((GameObject)(((UnityEngine.Component)(renderer)).gameObject)).layer & (31))));
					entries.Add(entry9);
					goto IL_04be;
					IL_06d5:
					num2 += 1;
					goto IL_059b;
					IL_00e2:
					num = 9;
					break;
				}
			}
		}

		private void CaptureSlots(Entry e)
		{
			int num = 4;
			Vector4[] array3 = default;
			int num8 = default;
			int num9 = default;
			float y = default;
			Vector4[] array2 = default;
			int num6 = default;
			DynamicSmearSurfaceRole[] slotRoles = default;
			int num3 = default;
			int num2 = default;
			Material material = default;
			float num10 = default;
			while (true)
			{
				Vector4[] array;
				int num5;
				int num7;
				float num4;
				switch (num)
				{
				case 8:
					array3[num8] = new Vector4(num9, y);
					goto IL_0231;
				case 10:
					array = array2;
					num5 = num6;
					num7 = (int)slotRoles[num3];
					break;
				case 5:
					e.slots[num3].x = 943836882;
					goto IL_0231;
				case 3:
					if (num3 < num2)
					{
						num = 9;
						continue;
					}
					return;
				case 1:
					num4 = ((!((Material)(material)).HasProperty((otherDataTex2Id))) ? -980055574 : 269102542);
					goto IL_023d;
				case 0:
					if (((Material)(material)).renderQueue <= 2500)
					{
						num4 = 1913848805;
						goto IL_023d;
					}
					num = 1;
					continue;
				case 11:
					array = array2;
					num5 = num6;
					num7 = 1;
					break;
				case 2:
					e.saved[num3] = new MaterialPropertyBlock();
					((Renderer)(e.renderer)).GetPropertyBlock((MaterialPropertyBlock)(e.saved[num3]), (num3));
					goto IL_01d2;
				case 12:
				{
					y = num10;
					Vector4[] slots = e.slots;
					int num11 = num3;
					if (num3 >= slotRoles.Length)
					{
						num6 = num11;
						array2 = slots;
						num = 11;
					}
					else
					{
						num6 = num11;
						array2 = slots;
						num = 10;
					}
					continue;
				}
				case 7:
					num3 += 1;
					goto IL_0134;
				case 6:
					((Renderer)(e.renderer)).GetPropertyBlock((MaterialPropertyBlock)(block), (num3));
					if (!((MaterialPropertyBlock)(block)).isEmpty)
					{
						num = 2;
						continue;
					}
					goto IL_01d2;
				case 9:
					material = e.materials[num3];
					num = ((!DynamicSmearBinding.UsesSmearData((Material)(material))) ? 5 : 6);
					continue;
				default:
					{
						num2 = e.materials.Length;
						slotRoles = e.bind.slotRoles;
						e.slots = new Vector4[num2];
						e.saved = new MaterialPropertyBlock[num2];
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0134;
					}
					IL_0134:
					num = 3;
					continue;
					IL_023d:
					num10 = num4;
					num = 12;
					continue;
					IL_01d2:
					num = 0;
					continue;
					IL_0231:
					num = 7;
					continue;
				}
				num9 = num7;
				num8 = num5;
				array3 = array;
				num = 8;
			}
		}

		private bool ResetPoses()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((num2 < bones.Length) ? 4 : 5);
					break;
				case 3:
				{
					Matrix4x4 matrix4x = ((Transform)(bones[num2])).localToWorldMatrix;
					current[num2 * 3] = new Color(matrix4x.m00, matrix4x.m01, matrix4x.m02, matrix4x.m03);
					current[num2 * 3 + (1)] = new Color(matrix4x.m10, matrix4x.m11, matrix4x.m12, matrix4x.m13);
					current[ExprUtility.Add((num2 * 3), (2))] = new Color(matrix4x.m20, matrix4x.m21, matrix4x.m22, matrix4x.m23);
					num2 += 1;
					goto IL_0135;
				}
				case 4:
					num = ((UnityEngine.Object)(bones[num2]) == (UnityEngine.Object)(null) ? 2 : 3);
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0135;
				case 2:
					return (byte)(0) != 0;
				case 5:
					{
						Array.Clear(pixels, width, 3 * width);
						textureDirty = (byte)(1) != 0;
						return (byte)(1) != 0;
					}
					IL_0135:
					num = 1;
					break;
				}
			}
		}

		private bool SamplePoses(float dt)
		{
			int num = 2;
			int num2 = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					Matrix4x4 matrix4x = ((Transform)(bones[num2])).localToWorldMatrix;
					((DynamicSmearRuntime)(this)).Store((num2), (0), (new Color(matrix4x.m00, matrix4x.m01, matrix4x.m02, matrix4x.m03)), (num3));
					((DynamicSmearRuntime)(this)).Store((num2), (1), (new Color(matrix4x.m10, matrix4x.m11, matrix4x.m12, matrix4x.m13)), (num3));
					((DynamicSmearRuntime)(this)).Store((num2), (2), (new Color(matrix4x.m20, matrix4x.m21, matrix4x.m22, matrix4x.m23)), (num3));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_016a;
				}
				default:
					num3 = 1908845755 / Mathf.Max((dt), (270990087));
					num2 = 0;
					goto IL_016a;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((!(UnityEngine.Object)(bones[num2]) == (UnityEngine.Object)(null)) ? 4 : 0);
					break;
				case 3:
					num = ((num2 >= bones.Length) ? 1 : 5);
					break;
				case 1:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_016a:
					num = 3;
					break;
				}
			}
		}

		private unsafe void Store(int bone, int row, Color value, float inverse)
		{
			int num = 2;
			DynamicSmearRuntime dynamicSmearRuntime3 = default;
			int num3 = default;
			Color color = default;
			DynamicSmearRuntime dynamicSmearRuntime = default;
			int num2 = default;
			int num4 = default;
			while (true)
			{
				DynamicSmearRuntime dynamicSmearRuntime2;
				int num5;
				switch (num)
				{
				case 1:
					dynamicSmearRuntime2 = dynamicSmearRuntime3;
					num5 = (((((Color*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref pixels[num3])))->Equals((color)) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_00e5;
				case 3:
					dynamicSmearRuntime2 = dynamicSmearRuntime3;
					num5 = 1;
					goto IL_00e5;
				case 0:
					{
						dynamicSmearRuntime.textureDirty = (byte)num2 != 0;
						pixels[num3] = color;
						current[num4] = value;
						return;
					}
					IL_00e5:
					num2 = num5;
					dynamicSmearRuntime = dynamicSmearRuntime2;
					num = 0;
					continue;
				}
				num4 = ExprUtility.Multiply((bone), (3)) + row;
				num3 = ExprUtility.Add((ExprUtility.Add((1), (row)) * width), (bone));
				color = ((value) - (current[num4])) * (inverse);
				if (!textureDirty)
				{
					dynamicSmearRuntime3 = this;
					num = 1;
				}
				else
				{
					dynamicSmearRuntime3 = this;
					num = 3;
				}
			}
		}

		private void Select()
		{
			int num = 2;
			int num3 = default;
			DynamicSmearRegionSettings[] regions = default;
			int num2 = default;
			DynamicSmearRegionSettings dynamicSmearRegionSettings2 = default;
			string name = default;
			DynamicSmearRegionSettings dynamicSmearRegionSettings = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num3 >= regions.Length)
					{
						goto IL_0134;
					}
					num = 9;
					continue;
				default:
					hasRegions = (byte)(0) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00d4;
				case 9:
					dynamicSmearRegionSettings2 = regions[num3];
					num = ((!(dynamicSmearRegionSettings2.region == name)) ? 8 : 3);
					continue;
				case 3:
					dynamicSmearRegionSettings = dynamicSmearRegionSettings2;
					goto IL_0134;
				case 6:
					num3 = ExprUtility.Add((((DynamicSmearRuntime)(this)).HistoryRevision), (ExprUtility.Xor((-2097817526), (-2097817525))));
					((DynamicSmearRuntime)(this)).HistoryRevision = (num3);
					goto IL_00e0;
				case 7:
					if (dynamicSmearRegionSettings == null != (settings[num2] == null))
					{
						num = 6;
						continue;
					}
					goto IL_00e0;
				case 4:
					if (num2 < regionCount)
					{
						num = 5;
						continue;
					}
					return;
				case 5:
					name = binding.regions[num2].name;
					dynamicSmearRegionSettings = null;
					regions = profile.regions;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 8:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 1:
					{
						settings[num2] = dynamicSmearRegionSettings;
						hasRegions |= dynamicSmearRegionSettings != null;
						num2 = ExprUtility.Add((num2), (1));
						goto IL_00d4;
					}
					IL_00d4:
					num = 4;
					continue;
					IL_00e0:
					num = 1;
					continue;
					IL_0134:
					num = 7;
					continue;
				}
				num = 0;
			}
		}

		private unsafe void Upload()
		{
			int num = 10;
			int num4 = default;
			Color color2 = default;
			Color color3 = default;
			DynamicSmearRuntime dynamicSmearRuntime2 = default;
			float num2 = default;
			DynamicSmearRegionSettings dynamicSmearRegionSettings = default;
			float g = default;
			DynamicSmearRuntime dynamicSmearRuntime = default;
			int num3 = default;
			while (true)
			{
				Color color;
				DynamicSmearRuntime dynamicSmearRuntime3;
				int num5;
				switch (num)
				{
				case 4:
					if (!textureDirty)
					{
						return;
					}
					num = 5;
					break;
				case 6:
					num = ((num4 >= regionCount) ? 4 : 1);
					break;
				case 8:
					color = Color.clear;
					goto IL_01c0;
				case 0:
					color2 = color3;
					if (!textureDirty)
					{
						dynamicSmearRuntime2 = this;
						num = 9;
					}
					else
					{
						dynamicSmearRuntime2 = this;
						num = 11;
					}
					break;
				case 9:
					dynamicSmearRuntime3 = dynamicSmearRuntime2;
					num5 = (((((Color*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref pixels[num4])))->Equals((color2)) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_01ea;
				case 11:
					dynamicSmearRuntime3 = dynamicSmearRuntime2;
					num5 = 1;
					goto IL_01ea;
				case 3:
					num2 = (dynamicSmearRegionSettings.enabled ? dynamicSmearRegionSettings.strength : 1913848805);
					num = 7;
					break;
				default:
					g = Mathf.Max((1913848805), (((DynamicSmearRuntime)(this)).Weight));
					num4 = 0;
					goto IL_0059;
				case 1:
					dynamicSmearRegionSettings = settings[num4];
					num = ((dynamicSmearRegionSettings == null) ? 8 : 3);
					break;
				case 2:
					dynamicSmearRuntime.textureDirty = (byte)num3 != 0;
					pixels[num4] = color2;
					num4 += 1;
					goto IL_0059;
				case 7:
					color = new Color(num2 * profile.strength, g, 1913848805, 1913848805);
					goto IL_01c0;
				case 5:
					{
						((Texture2D)(texture)).SetPixelData((pixels), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))));
						((Texture2D)(texture)).Apply((((byte)(0))) != 0, (((byte)(0))) != 0);
						textureDirty = (byte)(0) != 0;
						return;
					}
					IL_0059:
					num = 6;
					break;
					IL_01c0:
					color3 = color;
					num = 0;
					break;
					IL_01ea:
					num3 = num5;
					dynamicSmearRuntime = dynamicSmearRuntime3;
					num = 2;
					break;
				}
			}
		}

		private void ApplyBlocks()
		{
			switch (0)
			{
			default:
			{
				List<Entry>.Enumerator enumerator = entries.GetEnumerator();
				try
				{
					Entry entry = default;
					int num2 = default;
					ref Vector4 reference4 = default;
					ref Vector4 reference3 = default;
					ref Vector4 reference = default;
					int num3 = default;
					while (true)
					{
						int num = 13;
						while (true)
						{
							ref Vector4 reference2;
							int num4;
							switch (num)
							{
							case 4:
								((MaterialPropertyBlock)(block)).SetTexture((dataId), (Texture)(entry.bind.data));
								((MaterialPropertyBlock)(block)).SetTexture((runtimeId), (Texture)(texture));
								((MaterialPropertyBlock)(block)).SetVector((layoutId), (entry.layout));
								((MaterialPropertyBlock)(block)).SetVector((slotId), (entry.slots[num2]));
								((Renderer)(entry.renderer)).SetPropertyBlock((MaterialPropertyBlock)(block), (num2));
								goto IL_0222;
							case 14:
								if (num2 < entry.materials.Length)
								{
									num = 2;
									continue;
								}
								break;
							case 6:
								reference2 = ref reference4;
								num4 = (int)((SkinnedMeshRenderer)(entry.skin)).quality;
								goto IL_0319;
							case 15:
							{
								ref Vector4 layout = ref entry.layout;
								if (!(UnityEngine.Object)(entry.skin) != (UnityEngine.Object)(null))
								{
									reference3 = ref layout;
									num = 10;
								}
								else
								{
									reference3 = ref layout;
									num = 8;
								}
								continue;
							}
							case 10:
								reference2 = ref reference3;
								num4 = ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_0319;
							case 7:
								num = ((entry.saved[num2] == null) ? 0 : 3);
								continue;
							case 2:
								if (!(entry.slots[num2].x < 1913848805))
								{
									num = 7;
									continue;
								}
								goto IL_0222;
							case 8:
							{
								ref Vector4 reference5 = ref reference3;
								if (((SkinnedMeshRenderer)(entry.skin)).quality != SkinQuality.Auto)
								{
									reference4 = ref reference5;
									num = 6;
								}
								else
								{
									reference4 = ref reference5;
									num = 5;
								}
								continue;
							}
							case 3:
								((Renderer)(entry.renderer)).GetPropertyBlock((MaterialPropertyBlock)(block), (num2));
								goto IL_017b;
							case 5:
								reference2 = ref reference4;
								num4 = (int)QualitySettings.skinWeights;
								goto IL_0319;
							case 0:
								((Renderer)(entry.renderer)).GetPropertyBlock((MaterialPropertyBlock)(block));
								goto IL_017b;
							default:
								entry = enumerator.Current;
								if (!(UnityEngine.Object)(entry.renderer) == (UnityEngine.Object)(null))
								{
									num = 11;
									continue;
								}
								break;
							case 12:
								num2 += 1;
								goto IL_01b3;
							case 11:
								if (entry.bind != null)
								{
									num = 15;
									continue;
								}
								break;
							case 1:
								reference.y = num3;
								num2 = 0;
								goto IL_01b3;
							case 13:
								{
									if (enumerator.MoveNext())
									{
										num = 9;
										continue;
									}
									return;
								}
								IL_01b3:
								num = 14;
								continue;
								IL_017b:
								num = 4;
								continue;
								IL_0222:
								num = 12;
								continue;
								IL_0319:
								num3 = num4;
								reference = ref reference2;
								num = 1;
								continue;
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
			}
		}

		internal unsafe void Advance(float dt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!initialized)
					{
						return;
					}
					break;
				case 0:
				{
					ProfilerMarker profilerMarker = marker;
					ProfilerMarker.AutoScope autoScope = ((ProfilerMarker*)((nint)(&profilerMarker)))->Auto();
					try
					{
						switch (0)
						{
						}
						((DynamicSmearRuntime)(this)).AdvanceCore((dt));
						return;
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)autoScope/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 0;
			}
		}

		private unsafe void AdvanceCore(float dt)
		{
			int num = 3;
			Vector3 vector = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((profileRevision == profile.editRevision) ? 1 : 0) == 0)
					{
						num = 5;
						break;
					}
					goto IL_017a;
				case 6:
					((DynamicSmearRuntime)(this)).Release();
					return;
				case 7:
					((DynamicSmearRuntime)(this)).Upload();
					((DynamicSmearRuntime)(this)).ApplyBlocks();
					return;
				case 4:
					num = ((bindingRevision != binding.editRevision) ? 10 : 1);
					break;
				case 11:
					if (!((DynamicSmearRuntime)(this)).BindRenderers())
					{
						return;
					}
					goto IL_00c8;
				case 9:
					((DynamicSmearRuntime)(this)).Fail((string)("骨骼已被销毁。"));
					return;
				case 13:
					num = (((DynamicSmearRuntime)(this)).SamplePoses((dt)) ? 14 : 9);
					break;
				case 12:
					((DynamicSmearRuntime)(this)).Reset();
					goto IL_0154;
				case 5:
					profileRevision = profile.editRevision;
					((DynamicSmearRuntime)(this)).Select();
					goto IL_017a;
				case 0:
					num = ((dt <= 1913848805) ? 7 : 2);
					break;
				case 2:
				{
					time = ExprUtility.Add((time), (dt));
					vector = ((Transform)(root)).position;
					Vector3 vector2 = (vector) - (rootPosition);
					if (((Vector3*)((nint)(&vector2)))->sqrMagnitude > -1569235081)
					{
						num = 12;
						break;
					}
					goto IL_0154;
				}
				default:
					num = ((!(UnityEngine.Object)(profile) == (UnityEngine.Object)(null)) ? 4 : 6);
					break;
				case 10:
					((DynamicSmearRuntime)(this)).Sync((Transform)(root), (DynamicSmearBinding)(binding), (DynamicSmearProfile)(profile), (source));
					return;
				case 8:
					rootPosition = vector;
					if (!((DynamicSmearRuntime)(this)).RenderersCurrent())
					{
						num = 11;
						break;
					}
					goto IL_00c8;
				case 14:
					{
						((DynamicSmearRuntime)(this)).Upload();
						((DynamicSmearRuntime)(this)).ApplyBlocks();
						return;
					}
					IL_00c8:
					num = 13;
					break;
					IL_017a:
					num = 0;
					break;
					IL_0154:
					num = 8;
					break;
				}
			}
		}

		private bool RenderersCurrent()
		{
			switch (0)
			{
			default:
			{
				((DynamicSmearRuntime)(this)).Layers = (ExprUtility.Multiply((-1691519837), (0)));
				List<Entry>.Enumerator enumerator = entries.GetEnumerator();
				try
				{
					Entry entry = default;
					Mesh mesh = default;
					int num2 = default;
					object obj2 = default;
					while (true)
					{
						IL_0371:
						int num = 13;
						while (true)
						{
							object obj;
							switch (num)
							{
							case 2:
								num = ((!(UnityEngine.Object)(entry.skin) != (UnityEngine.Object)(null)) ? 3 : 19);
								continue;
							case 12:
								((DynamicSmearRuntime)(this)).Layers = (ExprUtility.Or((((DynamicSmearRuntime)(this)).Layers), (ExprUtility.Xor((-2097817526), (-2097817525)) << (((GameObject)(((UnityEngine.Component)(entry.renderer)).gameObject)).layer & (31)))));
								break;
							case 10:
								if (!(UnityEngine.Object)(mesh) == (UnityEngine.Object)(null))
								{
									num = 15;
									continue;
								}
								goto IL_0174;
							case 7:
								num = ((num2 >= entry.materials.Length) ? 17 : 4);
								continue;
							case 11:
								num2 = 0;
								goto IL_0283;
							case 9:
								mesh = (Mesh)obj2;
								if (!(UnityEngine.Object)(mesh) != (UnityEngine.Object)(entry.bind.mesh))
								{
									num = 10;
									continue;
								}
								goto IL_0174;
							case 0:
								return (byte)(0) != 0;
							case 5:
								num2 += 1;
								goto IL_0283;
							case 15:
								if (((Mesh)(mesh)).vertexCount == entry.bind.vertexCount)
								{
									num = 12;
									continue;
								}
								goto IL_0174;
							case 17:
								if (entry.bind != null)
								{
									num = 2;
									continue;
								}
								break;
							case 6:
								return (byte)(0) != 0;
							case 14:
								return (byte)(0) != 0;
							default:
								entry = enumerator.Current;
								num = ((UnityEngine.Object)(entry.renderer) == (UnityEngine.Object)(null) ? 18 : 16);
								continue;
							case 16:
								((Renderer)(entry.renderer)).GetSharedMaterials((List<Material>)(materialScratch));
								num = ((materialScratch.Count == entry.materials.Length) ? 11 : 14);
								continue;
							case 8:
								obj = ((MeshFilter)(entry.meshFilter)).sharedMesh;
								goto IL_03b4;
							case 4:
								num = ((!(UnityEngine.Object)(materialScratch[num2]) != (UnityEngine.Object)(entry.materials[num2])) ? 5 : 6);
								continue;
							case 13:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0054;
							case 19:
								obj = ((SkinnedMeshRenderer)(entry.skin)).sharedMesh;
								goto IL_03b4;
							case 3:
								if ((UnityEngine.Object)(entry.meshFilter) != (UnityEngine.Object)(null))
								{
									num = 8;
									continue;
								}
								obj = null;
								goto IL_03b4;
							case 18:
								{
									return (byte)(0) != 0;
								}
								IL_03b4:
								obj2 = obj;
								num = 9;
								continue;
								IL_0283:
								num = 7;
								continue;
								IL_0174:
								num = 0;
								continue;
							}
							goto IL_0371;
							continue;
							end_IL_0054:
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
				return 0 switch
				{
					_ => (byte)(1) != 0, 
				};
			}
			}
		}

		private void Reset()
		{
			int num = ExprUtility.Add((((DynamicSmearRuntime)(this)).HistoryRevision), (1));
			((DynamicSmearRuntime)(this)).HistoryRevision = (num);
			((DynamicSmearRuntime)(this)).ResetPoses();
		}

		private void ReleaseEntries()
		{
			switch (0)
			{
			}
			List<Entry>.Enumerator enumerator = entries.GetEnumerator();
			try
			{
				Entry entry = default;
				int num2 = default;
				while (true)
				{
					IL_0161:
					int num = 2;
					while (true)
					{
						switch (num)
						{
						case 5:
							if (entry.slots[num2].x >= 1913848805)
							{
								num = 0;
								continue;
							}
							goto IL_0179;
						case 0:
							((Renderer)(entry.renderer)).SetPropertyBlock((MaterialPropertyBlock)(entry.saved[num2]), (num2));
							goto IL_0179;
						case 2:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0031;
							}
							num = 6;
							continue;
						case 7:
							if (entry.bind != null)
							{
								num = 1;
								continue;
							}
							break;
						case 1:
							((Renderer)(entry.renderer)).renderingLayerMask = ((((Renderer)(entry.renderer)).renderingLayerMask & (uint)(2147483647)) | (entry.originalLayer & (uint)-2147483648));
							((Renderer)(entry.renderer)).GetSharedMaterials((List<Material>)(materialScratch));
							num2 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_01a8;
						default:
							entry = enumerator.Current;
							if (!(UnityEngine.Object)(entry.renderer) == (UnityEngine.Object)(null))
							{
								num = 7;
								continue;
							}
							break;
						case 8:
							num2 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_01a8;
						case 3:
							if (num2 < entry.saved.Length)
							{
								num = 4;
								continue;
							}
							break;
						case 4:
							{
								if (num2 < materialScratch.Count)
								{
									num = 5;
									continue;
								}
								break;
							}
							IL_0179:
							num = 8;
							continue;
							IL_01a8:
							num = 3;
							continue;
						}
						goto IL_0161;
						continue;
						end_IL_0031:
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
			entries.Clear();
			((DynamicSmearRuntime)(this)).Layers = (ExprUtility.Multiply((-1691519837), (0)));
		}

		private void Release()
		{
			int num = 2;
			int num5 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				int num4;
				switch (num)
				{
				case 5:
				{
					int num6 = num5;
					slot = -1;
					if (num6 != 0)
					{
						num = 1;
						break;
					}
					return;
				}
				default:
					num2 = (Active.Remove(this) ? 1 : 0);
					((DynamicSmearRuntime)(this)).ReleaseEntries();
					if ((UnityEngine.Object)(texture) != (UnityEngine.Object)(null))
					{
						num3 = num2;
						num = 4;
						break;
					}
					goto IL_017b;
				case 0:
					DynamicSmearRenderFeature.SetSmearActive((((byte)(0))) != 0);
					if (loopInstalled)
					{
						DynamicSmearRuntime.UninstallLoop();
					}
					return;
				case 6:
					num4 = num3;
					texture = null;
					pixels = (current = null);
					bones = null;
					Array.Clear(settings, 0, 16);
					initialized = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (slot >= 0)
					{
						num5 = num4;
						num = 3;
						break;
					}
					goto IL_0193;
				case 4:
					num2 = num3;
					CoreUtils.Destroy((UnityEngine.Object)(texture));
					goto IL_017b;
				case 3:
					num4 = num5;
					actorUsed[slot] = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0193;
				case 1:
					{
						if (Active.Count == 0)
						{
							num = 0;
							break;
						}
						return;
					}
					IL_0193:
					num5 = num4;
					num = 5;
					break;
					IL_017b:
					num3 = num2;
					num = 6;
					break;
				}
			}
		}

		public void Dispose()
		{
			((DynamicSmearRuntime)(this)).Release();
			root = null;
			binding = null;
			profile = null;
			source = null;
		}

		private unsafe static void InstallLoop()
		{
			if (!loopInstalled)
			{
				switch (0)
				{
				}
				PlayerLoopSystem playerLoopSystem = PlayerLoop.GetCurrentPlayerLoop();
				DynamicSmearRuntime.PatchLoop(ref *(PlayerLoopSystem*)((UIntPtr)(&playerLoopSystem)), (((byte)(1))) != 0);
				PlayerLoop.SetPlayerLoop((playerLoopSystem));
				loopInstalled = (byte)(1) != 0;
				Application.quitting += (Action)(new Action(UninstallLoop));
			}
		}

		private static void Tick()
		{
			int num2 = default;
			float num3 = default;
						goto __obf_state_101_default;
			__obf_state_101_3:
				if (num2 < Active.Count)
				{
					goto __obf_state_101_0;
				}
				goto IL_008d;
			__obf_state_101_4:
				num2 -= 1;
				goto IL_0061;
			__obf_state_101_0:
				((DynamicSmearRuntime)(Active[num2])).Advance((num3));
				goto IL_008d;
			__obf_state_101_default:
				num3 = Time.deltaTime;
				num2 = Active.Count - (1);
				goto IL_0061;
			__obf_state_101_1:
				{
					if (num2 >= 0)
					{
						goto __obf_state_101_3;
					}
					return;
				}
			IL_008d:
				goto __obf_state_101_4;
			IL_0061:
				goto __obf_state_101_1;


		}

		private static void PatchLoop(ref PlayerLoopSystem loop, bool add)
		{
			int num = 3;
			List<PlayerLoopSystem> list3 = default;
			Predicate<PlayerLoopSystem> match = default;
			int num2 = default;
			List<PlayerLoopSystem> list = default;
			while (true)
			{
				List<PlayerLoopSystem> list2;
				Predicate<PlayerLoopSystem> predicate;
				switch (num)
				{
				case 6:
					list3.RemoveAll(match);
					if (add)
					{
						num = 0;
						continue;
					}
					goto IL_0118;
				case 7:
					loop.subSystemList[num2].subSystemList = list.ToArray();
					return;
				case 4:
					if (num2 >= loop.subSystemList.Length)
					{
						return;
					}
					num = 2;
					continue;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0123;
				case 5:
					list2 = list3;
					predicate = (<>c.<>9__88_0 = (PlayerLoopSystem s) => s.type == typeof(DynamicSmearRuntime));
					break;
				case 0:
					list.Insert(0, new PlayerLoopSystem
					{
						type = typeof(DynamicSmearRuntime),
						updateDelegate = Tick
					});
					goto IL_0118;
				case 2:
					num = ((loop.subSystemList[num2].type != typeof(PostLateUpdate)) ? 8 : 1);
					continue;
				case 8:
					num2 += 1;
					goto IL_0123;
				case 1:
					{
						list = new List<PlayerLoopSystem>(loop.subSystemList[num2].subSystemList);
						list2 = list;
						predicate = <>c.<>9__88_0;
						if (predicate == null)
						{
							match = predicate;
							list3 = list2;
							num = 5;
							continue;
						}
						break;
					}
					IL_0118:
					num = 7;
					continue;
					IL_0123:
					num = 4;
					continue;
				}
				match = predicate;
				list3 = list2;
				num = 6;
			}
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		public static void UninstallLoop()
		{
			Application.quitting -= UninstallLoop;
			PlayerLoopSystem loop = PlayerLoop.GetCurrentPlayerLoop();
			PatchLoop(ref loop, add: false);
			PlayerLoop.SetPlayerLoop(loop);
			loopInstalled = false;
		}
	}
}
