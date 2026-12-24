namespace VGame.Mono.Graphics
{
	[ExecuteInEditMode]
	public class GhostEffectController : MonoBehaviour
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Action<GameObject> <>9__55_1;

			internal void <CreateParticlePool>b__55_1(GameObject particle)
			{
				((GameObject)(particle)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			}

			internal Mesh <.cctor>b__91_0()
			{
				Mesh mesh = new Mesh();
				((UnityEngine.Object)(mesh)).name = (string)("Ghost Mesh");
				return mesh;
			}

			internal void <.cctor>b__91_1(Mesh m)
			{
				UnityEngine.Object.Destroy((UnityEngine.Object)(m));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass55_0
		{
			public GameObject prefab;

			internal GameObject <CreateParticlePool>b__0()
			{
				return UnityEngine.Object.Instantiate((GameObject)(prefab));
			}
		}

		public bool openGhost = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public float survivalTime = 1671585825;

		public float intervalTime = 1555229842;

		[Range(0f, 1f)]
		public float distanceThresholdNew = 269102542;

		[Space(20f)]
		[ColorUsage(true, true)]
		public Color ghostColor = Color.black;

		[Range(0.1f, 1f)]
		public float initialAlpha = 1671585825;

		[Range(0.1f, 1f)]
		public float initialDither = 2016692562;

		[Range(0f, 1f)]
		public float minDither = -1116974225;

		[Range(0f, 1f)]
		public float VFXIntensity = 1671585825;

		[ColorUsage(true, true)]
		public Color VFXFresnelColor = (new Color(1908845755, 1913848805, 1913848805)) * (-1492999995);

		[Range(0f, 1f)]
		public float VFXFresnelInt = 1908845755;

		[Range(1f, 20f)]
		public float VFXFresnelRange = -1492999995;

		public bool isEnableOffsetMode;

		public Vector3 posOffset = Vector3.zero;

		public bool isFollowCharacter = (byte)(1) != 0;

		public bool isForceBindCharacterBody;

		private bool tempIsFollowCharacter = (byte)(1) != 0;

		private Matrix4x4 followStartTransMatrix4X4;

		public bool interruptGenerate;

		public bool isDebugMode;

		private float _Time;

		private float _OffsetModeGenerateTime = 943836882;

		public SkinnedMeshRenderer[] skinnedMeshRendererList;

		private List<GhostEffectObj> ghostEffectList = new List<GhostEffectObj>();

		private Vector3 lastPos = Vector3.zero;

		private float totalDist;

		public List<SkinnedMeshRenderer> ignoreSkinnedMeshRendererList = new List<SkinnedMeshRenderer>();

		private Transform Lod2Transform;

		[PoolManualRelease("由 GhostEffectController 统一 Get/Release 维护")]
		public static VGame.Core.Pool.ObjectPool<Mesh> meshPool = new VGame.Core.Pool.ObjectPool<Mesh>(() =>
		{
			Mesh mesh = new Mesh();
			((UnityEngine.Object)(mesh)).name = (string)("Ghost Mesh");
			return mesh;
		}, null, null, (Mesh m) =>
		{
			UnityEngine.Object.Destroy((UnityEngine.Object)(m));
		});

		private bool hasInit;

		private List<GhostEffectObj> readyToReleaseList = new List<GhostEffectObj>();

		[Header("=== 粒子特效设置 ===")]
		public bool enableParticleEffect = (byte)(1) != 0;

		[PoolManualRelease("由 GhostEffectController 统一 Get/Release 维护")]
		private static VGame.Core.Pool.ObjectPool<GameObject> particlePool;

		private static AssetScopeBinder.LoaderLease particleLoader;

		private static int particlePoolUsers;

		private bool holdsParticlePool;

		private List<ParticleEffect> particleEffectList = new List<ParticleEffect>();

		private List<ParticleEffect> readyToReleaseParticleList = new List<ParticleEffect>();

		private static string GhostMatPath = "Mat/Ghost/{0}.mat";

		public bool UseTimeine;

		private string ShowTimeline = "Eff_Ghost_Default_Body";

		private string Mat_GhostNewName = "VGame_Effect_Ghost_New";

		[HideInInspector]
		public int ShowTimelineIndex;

		[HideInInspector]
		public int Mat_GhostNewIndex;

		private string BeHitedTimeline = "Eff_Ghost_Hit_Body";

		private string Mat_GhostBeHitName = "VGame_Effect_Ghost_BeHit";

		[HideInInspector]
		public int Mat_BeHitedIndex = 1;

		[HideInInspector]
		public int BeHitedTimelineIndex = 1;

		public Material ghostMaterial;

		public Material ghostMaterialNew;

		private int Pre_Mat_GhostNewIndex;

		private int Pre_Mat_BeHitedIndex;

		private int SampleAnimatorID;

		private int SampleAnimationClipId;

		private GhostEffectConfigs EffectConfig;

		private MaterialPropertyBlock AnimationRenderBlock;

		private Renderer AnimationRenderer;

		private GhostEffectInfo EffectTinelineInfo;

		private const string VirtualRendererName = "VirtualRenderer";

		private bool proxyCreatedRuntime;

		private Transform proxyTransform;

		private void Awake()
		{
			((GhostEffectController)(this)).Init();
		}

		private void OnEnable()
		{
			((GhostEffectController)(this)).Init();
			((GhostEffectController)(this)).ShowLod2((((byte)(1))) != 0);
		}

		private void OnDisable()
		{
			((GhostEffectController)(this)).ReleaseAllParticles();
			isEnableOffsetMode = (byte)(0) != 0;
			((GhostEffectController)(this)).ShowLod2((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private void Update()
		{
			int num = 8;
			while (true)
			{
				switch (num)
				{
				case 16:
					if (tempIsFollowCharacter != isFollowCharacter)
					{
						num = 13;
						break;
					}
					goto IL_0247;
				case 15:
					if (_OffsetModeGenerateTime != Time.realtimeSinceStartup)
					{
						num = 1;
						break;
					}
					goto IL_0115;
				case 0:
					if (skinnedMeshRendererList != null)
					{
						num = 4;
						break;
					}
					goto IL_0211;
				case 11:
					if ((UnityEngine.Object)(ghostMaterialNew) == (UnityEngine.Object)(null))
					{
						goto IL_0211;
					}
					num = 16;
					break;
				case 14:
					((GhostEffectController)(this)).CreateGhostEffect();
					totalDist = 1913848805;
					goto IL_01c8;
				case 9:
					if (ghostEffectList != null)
					{
						num = 0;
						break;
					}
					goto IL_0211;
				case 7:
					((GhostEffectController)(this)).UpdateParticleEffectList();
					return;
				case 12:
					totalDist += Vector3.Distance((lastPos), (((Transform)(((UnityEngine.Component)(this)).transform)).position));
					if (totalDist > distanceThresholdNew)
					{
						num = 5;
						break;
					}
					goto IL_01c8;
				case 3:
					if (!(UnityEngine.Object)(ghostMaterial) == (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_0211;
				case 4:
					if (skinnedMeshRendererList.Length != 0)
					{
						num = 3;
						break;
					}
					goto IL_0211;
				case 10:
					_Time += Time.deltaTime;
					num = ((!isEnableOffsetMode) ? 12 : 15);
					break;
				case 13:
					followStartTransMatrix4X4 = ((Transform)(((UnityEngine.Component)(this)).transform)).localToWorldMatrix;
					tempIsFollowCharacter = isFollowCharacter;
					goto IL_0247;
				default:
					if (openGhost)
					{
						num = 9;
						break;
					}
					goto IL_0211;
				case 6:
					lastPos = ((Transform)(((UnityEngine.Component)(this)).transform)).position;
					goto IL_0115;
				case 1:
					((GhostEffectController)(this)).CreateGhostEffect();
					_OffsetModeGenerateTime = Time.realtimeSinceStartup;
					goto IL_0115;
				case 5:
					if (!interruptGenerate)
					{
						num = 14;
						break;
					}
					goto IL_01c8;
				case 2:
					{
						((GhostEffectController)(this)).UpdateGhostEffect();
						((GhostEffectController)(this)).UpdateParticleEffectList();
						return;
					}
					IL_01c8:
					num = 6;
					break;
					IL_0115:
					num = 2;
					break;
					IL_0211:
					num = 7;
					break;
					IL_0247:
					num = 10;
					break;
				}
			}
		}

		private void Init()
		{
			int num = 7;
			List<SkinnedMeshRenderer> list = default;
			SkinnedMeshRenderer skinnedMeshRenderer = default;
			int num2 = default;
			SkinnedMeshRenderer[] array = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					list.Add(skinnedMeshRenderer);
					goto IL_00fc;
				case 4:
					list = ((IEnumerable<SkinnedMeshRenderer>)(((UnityEngine.Component)(((UnityEngine.Component)(this)).transform)).GetComponentsInChildren<SkinnedMeshRenderer>())).ToList();
					goto IL_0053;
				case 3:
					if (skinnedMeshRendererList != null)
					{
						num = 13;
						break;
					}
					goto IL_00a7;
				case 9:
					if ((UnityEngine.Object)(Lod2Transform) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_00d8;
				case 12:
					if (num2 < array.Length)
					{
						num = 10;
						break;
					}
					goto IL_0053;
				case 6:
					if ((UnityEngine.Object)(((Transform)(((UnityEngine.Component)(this)).transform)).parent) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_00d8;
				case 2:
					Lod2Transform = ((Transform)(((Transform)(((UnityEngine.Component)(this)).transform)).parent)).Find((string)("Mesh_Lod2"));
					if ((UnityEngine.Object)(Lod2Transform) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_00d8;
				case 8:
					list = new List<SkinnedMeshRenderer>();
					array = ((UnityEngine.Component)(Lod2Transform)).GetComponentsInChildren<SkinnedMeshRenderer>((((byte)(1))) != 0);
					num2 = 0;
					goto IL_0270;
				case 11:
					ghostEffectList = new List<GhostEffectObj>();
					goto IL_028c;
				case 10:
					skinnedMeshRenderer = array[num2];
					if (((GameObject)(((UnityEngine.Component)(skinnedMeshRenderer)).gameObject)).activeSelf)
					{
						num = 5;
						break;
					}
					goto IL_00fc;
				case 13:
					if (skinnedMeshRendererList.Length == 0)
					{
						goto IL_00a7;
					}
					goto IL_03d1;
				default:
					if (ghostEffectList == null)
					{
						num = 11;
						break;
					}
					goto IL_028c;
				case 14:
					list = null;
					num = ((UnityEngine.Object)(Lod2Transform) != (UnityEngine.Object)(null) ? 8 : 4);
					break;
				case 0:
					Log.LogWarning((string)("Mesh_Lod2 not Find"));
					goto IL_00d8;
				case 15:
					num2 += 1;
					goto IL_0270;
				case 1:
					{
						List<SkinnedMeshRenderer>.Enumerator enumerator = ignoreSkinnedMeshRendererList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_02d5:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_02ae;
									}
									SkinnedMeshRenderer current = enumerator.Current;
									list.Remove(current);
									goto IL_02d5;
									continue;
									end_IL_02ae:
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
						num = 4;
						goto IL_0326;
					}
					IL_0053:
					num = 1;
					break;
					IL_00d8:
					num = 3;
					break;
					IL_03d1:
					num = 2;
					goto IL_0326;
					IL_0326:
					while (true)
					{
						switch (num)
						{
						case 1:
							if ((UnityEngine.Object)(ghostMaterialNew) == (UnityEngine.Object)(null))
							{
								goto IL_03c5;
							}
							return;
						case 3:
							if (!(UnityEngine.Object)(ghostMaterial) == (UnityEngine.Object)(null))
							{
								num = 1;
								continue;
							}
							goto IL_03c5;
						case 0:
							((GhostEffectController)(this)).LoadConfig();
							((GhostEffectController)(this)).LoadGhostMaterial();
							hasInit = (byte)(1) != 0;
							return;
						case 2:
							{
								((GhostEffectController)(this)).InitParticleSystem();
								if (hasInit)
								{
									num = 3;
									continue;
								}
								goto IL_03c5;
							}
							IL_03c5:
							num = 0;
							continue;
						}
						break;
					}
					skinnedMeshRendererList = list.ToArray();
					goto IL_03d1;
					IL_00fc:
					num = 15;
					break;
					IL_028c:
					num = 9;
					break;
					IL_0270:
					num = 12;
					break;
					IL_00a7:
					num = 14;
					break;
				}
			}
		}

		private void RefreshGhostMaterial()
		{
						goto __obf_state_254_default;
			__obf_state_254_0:
				if (Pre_Mat_BeHitedIndex != Mat_BeHitedIndex)
				{
					goto IL_003a;
				}
				return;
			__obf_state_254_default:
				if (Pre_Mat_GhostNewIndex == Mat_GhostNewIndex)
				{
					goto __obf_state_254_0;
				}
				goto IL_003a;
			__obf_state_254_2:
				{
					((GhostEffectController)(this)).LoadGhostMaterial();
					return;
				}
			IL_003a:
				goto __obf_state_254_2;


		}

		private void LoadGhostMaterial()
		{
			string text = default;
			string text2 = default;
						goto __obf_state_255_default;
			__obf_state_255_3:
				if (string.IsNullOrEmpty(text))
				{
					goto IL_00af;
				}
				goto __obf_state_255_2;
			__obf_state_255_0:
				Log.LogWarning((string)(ZString.Format((string)("ghost mat index error. {0}, {1}, {2}"), (string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (Mat_GhostNewIndex), (Mat_BeHitedIndex))));
				return;
			__obf_state_255_default:
				text2 = ((GhostEffectController)(this)).GetGhostMatPathByIndex((Mat_GhostNewIndex));
				text = ((GhostEffectController)(this)).GetGhostMatPathByIndex((Mat_BeHitedIndex));
				if (!string.IsNullOrEmpty(text2))
				{
					goto __obf_state_255_3;
				}
				goto IL_00af;
			__obf_state_255_2:
				{
					ghostMaterial = ResManager.Load<Material>((string)(text), (UnityEngine.Component)(this));
					ghostMaterialNew = ResManager.Load<Material>((string)(text2), (UnityEngine.Component)(this));
					Pre_Mat_GhostNewIndex = Mat_GhostNewIndex;
					Pre_Mat_BeHitedIndex = Mat_BeHitedIndex;
					return;
				}
			IL_00af:
				goto __obf_state_255_0;


		}

		private void CreateGhostEffect()
		{
			int num = 1;
			Material material = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					GhostEffectObj ghostEffectObj = new GhostEffectObj(skinnedMeshRendererList, material, ((GhostEffectController)(this)).GetOffsetToMatrix(), initialAlpha, Time.realtimeSinceStartup, survivalTime, ((UnityEngine.Component)(this)).transform, isForceBindCharacterBody, posOffset, initialDither, minDither, this);
					ghostEffectObj.layer = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).layer;
					ghostEffectList.Add(ghostEffectObj);
					((GhostEffectController)(this)).CreateParticleEffect();
					return;
				}
				case 2:
					((GhostEffectController)(this)).OnCreateEffect();
					goto IL_00d9;
				case 5:
					_Time = 1913848805;
					((GhostEffectController)(this)).LoadConfig();
					((GhostEffectController)(this)).ShowLod2((((byte)(1))) != 0);
					((GhostEffectController)(this)).RefreshGhostMaterial();
					material = null;
					num = (isEnableOffsetMode ? 0 : 6);
					break;
				case 0:
					material = new Material(ghostMaterial);
					goto IL_00e4;
				case 3:
					if (UseTimeine)
					{
						num = 2;
						break;
					}
					goto IL_00d9;
				default:
					if (_Time >= intervalTime)
					{
						num = 5;
						break;
					}
					return;
				case 6:
					{
						material = new Material(ghostMaterialNew);
						goto IL_00e4;
					}
					IL_00e4:
					num = 3;
					break;
					IL_00d9:
					num = 4;
					break;
				}
			}
		}

		private Matrix4x4 GetOffsetToMatrix()
		{
			int num = 4;
			Matrix4x4 matrix4x4 = default;
			Matrix4x4 matrix4x = default;
			Matrix4x4 matrix4x2 = default;
			while (true)
			{
				Matrix4x4 matrix4x3;
				Matrix4x4 matrix4x5;
				switch (num)
				{
				default:
					num = ((posOffset) == (Vector3.zero) ? 5 : 1);
					break;
				case 7:
					return followStartTransMatrix4X4;
				case 1:
				{
					Matrix4x4 matrix4x6 = Matrix4x4.Translate((posOffset));
					if (!isFollowCharacter)
					{
						matrix4x4 = matrix4x6;
						num = 3;
					}
					else
					{
						matrix4x4 = matrix4x6;
						num = 6;
					}
					break;
				}
				case 3:
					matrix4x3 = matrix4x4;
					matrix4x5 = followStartTransMatrix4X4;
					goto IL_00f4;
				case 2:
					return ((Transform)(((UnityEngine.Component)(this)).transform)).localToWorldMatrix;
				case 6:
					matrix4x3 = matrix4x4;
					matrix4x5 = ((Transform)(((UnityEngine.Component)(this)).transform)).localToWorldMatrix;
					goto IL_00f4;
				case 5:
					num = (isFollowCharacter ? 2 : 7);
					break;
				case 0:
					{
						return (matrix4x) * (matrix4x2);
					}
					IL_00f4:
					matrix4x2 = matrix4x5;
					matrix4x = matrix4x3;
					num = 0;
					break;
				}
			}
		}

		private void UpdateGhostEffect()
		{
			int num = 3;
			int num2 = default;
			float num3 = default;
			GhostEffectObj ghostEffectObj = default;
			float num5 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_016a;
				default:
					num2 = 0;
					goto IL_016a;
				case 5:
					num = ((num2 < ghostEffectList.Count) ? 7 : 6);
					break;
				case 1:
					num3 = (ghostEffectObj.alpha = Mathf.Clamp01((ExprUtility.Subtract((1908845755), (num5 / ghostEffectObj.duration)))));
					num = ((!UseTimeine) ? 9 : 10);
					break;
				case 8:
					((GhostEffectObj)(ghostEffectObj)).DrawEffect();
					goto IL_00fb;
				case 4:
					readyToReleaseList.Add(ghostEffectObj);
					ghostEffectList.Remove(ghostEffectObj);
					goto IL_00fb;
				case 7:
					ghostEffectObj = ghostEffectList[num2];
					num5 = Time.realtimeSinceStartup - ghostEffectObj.startTime;
					if (!(num5 > ghostEffectObj.duration))
					{
						num = 2;
						break;
					}
					goto IL_0061;
				case 9:
				{
					ghostColor.a = ghostEffectObj.alpha;
					float num4 = ghostEffectObj.initialDither * Mathf.Clamp((1908845755 - ExprUtility.Divide((num5), (ghostEffectObj.duration))), (ghostEffectObj.minDither), (1908845755));
					((GhostEffectObj)(ghostEffectObj)).UpdateShow((ghostColor), (VFXIntensity), (VFXFresnelColor), (VFXFresnelInt), (VFXFresnelRange), (num4));
					goto IL_007b;
				}
				case 10:
					((GhostEffectObj)(ghostEffectObj)).UpdateShow((1908845755 - num3));
					goto IL_007b;
				case 2:
					if (!(ghostEffectObj.alpha <= 1913848805))
					{
						num = 1;
						break;
					}
					goto IL_0061;
				case 6:
					{
						List<GhostEffectObj>.Enumerator enumerator = readyToReleaseList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0269:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_023a;
									}
									((GhostEffectObj)(enumerator.Current)).Release();
									goto IL_0269;
									continue;
									end_IL_023a:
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
						readyToReleaseList.Clear();
						return;
					}
					IL_007b:
					num = 8;
					break;
					IL_0061:
					num = 4;
					break;
					IL_00fb:
					num = 0;
					break;
					IL_016a:
					num = 5;
					break;
				}
			}
		}

		public void Release()
		{
			switch (0)
			{
			}
			List<GhostEffectObj>.Enumerator enumerator = ghostEffectList.GetEnumerator();
			try
			{
				while (true)
				{
					IL_005e:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								goto end_IL_002e;
							}
							num = 1;
							continue;
						}
						((GhostEffectObj)(enumerator.Current)).Release();
						goto IL_005e;
						continue;
						end_IL_002e:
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
			ghostEffectList.Clear();
			((GhostEffectController)(this)).ReleaseAllParticles();
		}

		public void StopGhost()
		{
			((GhostEffectController)(this)).Release();
			openGhost = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		private void SetMaterialRenderingMode(Material material, RenderingMode renderingMode)
		{
			int num;
			switch (renderingMode)
			{
			case RenderingMode.Fade:
				num = 2;
				break;
			case RenderingMode.Transparent:
				num = 0;
				break;
			default:
				return;
			case RenderingMode.Opaque:
				num = 1;
				break;
			case RenderingMode.Cutout:
				num = 3;
				break;
			}
			switch (num)
			{
			case 3:
				((Material)(material)).SetInt((string)("_SrcBlend"), (1));
				((Material)(material)).SetInt((string)("_DstBlend"), (0));
				((Material)(material)).SetInt((string)("_ZWrite"), (ExprUtility.Xor((-2097817526), (-2097817525))));
				((Material)(material)).EnableKeyword((string)("_ALPHATEST_ON"));
				((Material)(material)).DisableKeyword((string)("_ALPHABLEND_ON"));
				((Material)(material)).DisableKeyword((string)("_ALPHAPREMULTIPLY_ON"));
				((Material)(material)).renderQueue = (2450);
				break;
			case 2:
				((Material)(material)).SetInt((string)("_SrcBlend"), (5));
				((Material)(material)).SetInt((string)("_DstBlend"), (10));
				((Material)(material)).SetInt((string)("_ZWrite"), (0));
				((Material)(material)).DisableKeyword((string)("_ALPHATEST_ON"));
				((Material)(material)).EnableKeyword((string)("_ALPHABLEND_ON"));
				((Material)(material)).DisableKeyword((string)("_ALPHAPREMULTIPLY_ON"));
				((Material)(material)).renderQueue = (3000);
				break;
			default:
				((Material)(material)).SetInt((string)("_SrcBlend"), (1));
				((Material)(material)).SetInt((string)("_DstBlend"), (0));
				((Material)(material)).SetInt((string)("_ZWrite"), (ExprUtility.Xor((-2097817526), (-2097817525))));
				((Material)(material)).DisableKeyword((string)("_ALPHATEST_ON"));
				((Material)(material)).DisableKeyword((string)("_ALPHABLEND_ON"));
				((Material)(material)).DisableKeyword((string)("_ALPHAPREMULTIPLY_ON"));
				((Material)(material)).renderQueue = (-1);
				break;
			case 0:
				((Material)(material)).SetInt((string)("_SrcBlend"), (1));
				((Material)(material)).SetInt((string)("_DstBlend"), (10));
				((Material)(material)).SetInt((string)("_ZWrite"), (0));
				((Material)(material)).DisableKeyword((string)("_ALPHATEST_ON"));
				((Material)(material)).DisableKeyword((string)("_ALPHABLEND_ON"));
				((Material)(material)).EnableKeyword((string)("_ALPHAPREMULTIPLY_ON"));
				((Material)(material)).renderQueue = (3000);
				break;
			}
		}

		public static void AddGhostEffect(GameObject target, GhostEffectShowData showData)
		{
			int num = 1;
			GhostEffectController ghostEffectController = default;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					ghostEffectController = ((UnityEngine.Component)(transform)).GetOrAddComponent<GhostEffectController>();
					((Behaviour)(ghostEffectController)).enabled = (((byte)(1))) != 0;
					ghostEffectController.openGhost = (byte)(1) != 0;
					ghostEffectController.ghostColor = showData.ghostColor;
					ghostEffectController.initialAlpha = showData.initialAlpha;
					ghostEffectController.initialDither = showData.initialDither;
					ghostEffectController.minDither = showData.minDither;
					ghostEffectController.survivalTime = showData.survivalTime;
					ghostEffectController.intervalTime = showData.intervalTime;
					if ((UnityEngine.Object)(showData.ghostMaterial) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					ghostEffectController.ghostMaterial = showData.ghostMaterial;
					return;
				case 0:
					transform = ((GameObject)(target)).transform;
					break;
				default:
					transform = ((Transform)(((GameObject)(target)).transform)).Find((string)("Mesh_Lod0"));
					if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					break;
				}
				num = 3;
			}
		}

		public static void RemoveGhostEffect(GameObject target)
		{
			int num = 1;
			GhostEffectController ghostEffectController = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((GhostEffectController)(ghostEffectController)).Release();
					ghostEffectController.openGhost = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((Behaviour)(ghostEffectController)).enabled = (((byte)(0))) != 0;
					return;
				}
				ghostEffectController = ((GameObject)(((GameObject)(target)).gameObject)).GetComponentInChildren<GhostEffectController>();
				if ((UnityEngine.Object)(ghostEffectController) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void ShowLod2(bool show)
		{
			SkinnedMeshRenderer[] array = default;
			int num2 = default;
						goto __obf_state_256_default;
			__obf_state_256_0:
				if (((GameObject)(((UnityEngine.Component)(Lod2Transform)).gameObject)).activeSelf == show)
				{
					return;
				}
				goto __obf_state_256_5;
			__obf_state_256_5:
				((GameObject)(((UnityEngine.Component)(Lod2Transform)).gameObject)).SetActive(((show ? ((byte)1) : ((byte)0))) != 0);
				array = skinnedMeshRendererList;
				num2 = 0;
				goto IL_007a;
			__obf_state_256_3:
				if (num2 >= array.Length)
				{
					return;
				}
				goto __obf_state_256_2;
			__obf_state_256_2:
				((Renderer)(array[num2])).enabled = ((((show ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0;
				num2 += 1;
				goto IL_007a;
			__obf_state_256_4:
				if (!UseTimeine)
				{
					return;
				}
				goto __obf_state_256_0;
			__obf_state_256_default:
				{
					if ((UnityEngine.Object)(Lod2Transform) == (UnityEngine.Object)(null))
					{
						return;
					}
					goto __obf_state_256_4;
				}
			IL_007a:
				goto __obf_state_256_3;


		}

		private void InitParticleSystem()
		{
						goto __obf_state_257_default;
			__obf_state_257_0:
				particleEffectList = new List<ParticleEffect>();
				goto IL_002b;
			__obf_state_257_1:
				if (readyToReleaseParticleList == null)
				{
					goto __obf_state_257_2;
				}
				return;
			__obf_state_257_default:
				if (particleEffectList == null)
				{
					goto __obf_state_257_0;
				}
				goto IL_002b;
			__obf_state_257_2:
				{
					readyToReleaseParticleList = new List<ParticleEffect>();
					return;
				}
			IL_002b:
				goto __obf_state_257_1;


		}

		private unsafe VGame.Core.Pool.ObjectPool<GameObject> CreateParticlePool()
		{
			int num = 4;
			<>c__DisplayClass55_0 obj2 = default;
			string text = default;
			Func<GameObject> func = default;
			object obj = default;
			Action<GameObject> actionOnRelease = default;
			ParticleSystem particleSystem = default;
			while (true)
			{
				Func<GameObject> func2;
				object obj3;
				Action<GameObject> action;
				switch (num)
				{
				default:
					obj2 = new <>c__DisplayClass55_0();
					if (!(UnityEngine.Object)(EffectConfig) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_00fd;
				case 6:
					obj2.prefab = ((ALoader)(particleLoader.Loader)).Load<GameObject>((string)(text));
					if (!(UnityEngine.Object)(obj2.prefab) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0142;
				case 10:
					text = "Effects/" + EffectConfig.EffectParticleList[ExprUtility.Multiply((-1691519837), (0))] + ".prefab";
					particleLoader = AssetScopeBinder.AcquireLoader((string)("ghost_particles"));
					if (!((AssetScopeBinder.LoaderLease*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref particleLoader)))->IsValid)
					{
						return null;
					}
					num = 6;
					break;
				case 0:
					if (EffectConfig.EffectParticleList != null)
					{
						num = 9;
						break;
					}
					goto IL_00fd;
				case 3:
					func2 = func;
					obj3 = obj;
					action = (<>c.<>9__55_1 = (GameObject particle) =>
					{
						((GameObject)(particle)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					});
					goto IL_023d;
				case 8:
					UnityEngine.Debug.LogError(("残影粒子资源缺少根 ParticleSystem 或加载失败: " + text));
					AssetScopeBinder.Release((particleLoader));
					particleLoader = default;
					return null;
				case 7:
					func2 = obj2.<CreateParticlePool>b__0;
					obj3 = null;
					action = <>c.<>9__55_1;
					if (action == null)
					{
						actionOnRelease = action;
						obj = obj3;
						func = func2;
						num = 3;
						break;
					}
					goto IL_023d;
				case 1:
					if (((GameObject)(obj2.prefab)).TryGetComponent(out *(ParticleSystem*)((UIntPtr)(&particleSystem))))
					{
						num = 7;
						break;
					}
					goto IL_0142;
				case 5:
					if (!string.IsNullOrEmpty(EffectConfig.EffectParticleList[0]))
					{
						num = 10;
						break;
					}
					goto IL_00fd;
				case 9:
					if (EffectConfig.EffectParticleList.Count != 0)
					{
						num = 5;
						break;
					}
					goto IL_00fd;
				case 2:
					{
						return new VGame.Core.Pool.ObjectPool<GameObject>(func, (Action<GameObject>)obj, actionOnRelease, DestroyPooledParticle);
					}
					IL_0142:
					num = 8;
					break;
					IL_023d:
					actionOnRelease = action;
					obj = obj3;
					func = func2;
					num = 2;
					break;
					IL_00fd:
					return null;
				}
			}
		}

		private static void DestroyPooledParticle(GameObject particle)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(particle) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					UnityEngine.Object.Destroy((UnityEngine.Object)(particle));
					return;
				}
				num = 1;
			}
		}

		private void ReleaseParticlePool()
		{
						goto __obf_state_258_default;
			__obf_state_258_0:
				holdsParticlePool = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				if ((particlePoolUsers -= 1) != 0)
				{
					return;
				}
				goto __obf_state_258_1;
			__obf_state_258_default:
				if (!holdsParticlePool)
				{
					return;
				}
				goto __obf_state_258_0;
			__obf_state_258_1:
				((VGame.Core.Pool.ObjectPool<GameObject>)(particlePool)).Clear();
				particlePool = null;
				AssetScopeBinder.Release((particleLoader));
				particleLoader = default;
				return;


		}

		public void ReleaseAllParticles()
		{
			switch (0)
			{
			}
			List<ParticleEffect>.Enumerator enumerator = particleEffectList.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0051:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								goto end_IL_002e;
							}
							num = 1;
							continue;
						}
						((ParticleEffect)(enumerator.Current)).Release();
						goto IL_0051;
						continue;
						end_IL_002e:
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
			particleEffectList.Clear();
			enumerator = readyToReleaseParticleList.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0109:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							goto end_IL_00d1;
						}
						((ParticleEffect)(enumerator.Current)).Release();
						goto IL_0109;
						continue;
						end_IL_00d1:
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
			readyToReleaseParticleList.Clear();
			((GhostEffectController)(this)).ReleaseParticlePool();
		}

		private unsafe void CreateParticleEffect()
		{
						goto __obf_state_259_default;
			__obf_state_259_default:
				if (!holdsParticlePool)
				{
					goto __obf_state_259_2;
				}
				goto IL_005f;
			__obf_state_259_0:
				particlePoolUsers += ExprUtility.Xor((-2097817526), (-2097817525));
				holdsParticlePool = (byte)(1) != 0;
				goto IL_005f;
			__obf_state_259_3:
				particlePool = ((GhostEffectController)(this)).CreateParticlePool();
				goto IL_00d2;
			__obf_state_259_2:
				{
					UnityEngine.SceneManagement.Scene scene = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).scene;
					if (!((UnityEngine.SceneManagement.Scene*)((nint)(&scene)))->IsValid())
					{
						return;
					}
					if (particlePool == null)
					{
						goto __obf_state_259_3;
					}
					goto IL_00d2;
				}
			__obf_state_259_1:
				{
					ParticleEffect item = new ParticleEffect(((GhostEffectController)(this)).GetOffsetToMatrix(), Time.realtimeSinceStartup, ((UnityEngine.Component)(this)).transform, isForceBindCharacterBody, posOffset, particlePool);
					particleEffectList.Add(item);
					return;
				}
			IL_00d2:
				if (particlePool == null)
				{
					return;
				}
				goto __obf_state_259_0;
			IL_005f:
				goto __obf_state_259_1;


		}

		private void UpdateParticleEffectList()
		{
			int num = 5;
			ParticleEffect particleEffect = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					particleEffect = particleEffectList[num2];
					num = ((!(ExprUtility.Subtract((Time.realtimeSinceStartup), (particleEffect.startTime)) > particleEffect.duration)) ? 6 : 3);
					break;
				case 3:
					readyToReleaseParticleList.Add(particleEffect);
					particleEffectList.Remove(particleEffect);
					goto IL_00b2;
				default:
					if (!holdsParticlePool)
					{
						return;
					}
					num = 1;
					break;
				case 6:
					((ParticleEffect)(particleEffect)).UpdateParticle();
					goto IL_00b2;
				case 4:
					num2 -= 1;
					goto IL_00bd;
				case 0:
					num = ((num2 >= 0) ? 2 : 7);
					break;
				case 1:
					num2 = particleEffectList.Count - (1);
					goto IL_00bd;
				case 7:
					{
						List<ParticleEffect>.Enumerator enumerator = readyToReleaseParticleList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0149:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_012f;
									}
									((ParticleEffect)(enumerator.Current)).Release();
									goto IL_0149;
									continue;
									end_IL_012f:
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
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								readyToReleaseParticleList.Clear();
								if (particleEffectList.Count == 0)
								{
									break;
								}
								return;
							case 1:
								((GhostEffectController)(this)).ReleaseParticlePool();
								return;
							}
							num = 1;
						}
					}
					IL_00b2:
					num = 4;
					break;
					IL_00bd:
					num = 0;
					break;
				}
			}
		}

		public string GetGhostMatPathByIndex(int matIndex)
		{
						goto __obf_state_260_default;
			__obf_state_260_0:
				if (matIndex >= 0)
				{
					goto __obf_state_260_3;
				}
				goto IL_005b;
			__obf_state_260_3:
				if (EffectConfig.EffectMatList.Count <= matIndex)
				{
					goto IL_005b;
				}
				goto __obf_state_260_2;
			__obf_state_260_default:
				if (!(UnityEngine.Object)(EffectConfig) == (UnityEngine.Object)(null))
				{
					goto __obf_state_260_0;
				}
				goto IL_005b;
			__obf_state_260_2:
				{
					return ZString.Format((string)(GhostMatPath), (string)(EffectConfig.EffectMatList[matIndex]));
				}
			IL_005b:
				return "";


		}

		private void OnCreateEffect()
		{
			int num = 9;
			string text = default;
			Transform transform = default;
			object obj2 = default;
			object obj5 = default;
			object obj4 = default;
			while (true)
			{
				object obj;
				object obj3;
				switch (num)
				{
				case 5:
					if (EffectConfig.EffectTimelineList.Count <= ShowTimelineIndex)
					{
						goto IL_0170;
					}
					num = 7;
					break;
				case 7:
					text = "";
					num = (isEnableOffsetMode ? 1 : 3);
					break;
				default:
					if (!(UnityEngine.Object)(EffectConfig) == (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_0170;
				case 6:
				{
					Transform transform2 = ((Transform)(((UnityEngine.Component)(this)).transform)).parent;
					if ((object)transform2 == null)
					{
						transform = transform2;
						obj2 = "{0} GhostEffect OnCreateEffect error, {1}, {2}";
						num = 0;
					}
					else
					{
						transform = transform2;
						obj2 = "{0} GhostEffect OnCreateEffect error, {1}, {2}";
						num = 2;
					}
					break;
				}
				case 8:
					Log.Error((string)(ZString.Format((string)(obj5), (string)(obj4), (BeHitedTimelineIndex), (ShowTimelineIndex))));
					return;
				case 10:
					if (EffectConfig.EffectTimelineList.Count > BeHitedTimelineIndex)
					{
						num = 5;
						break;
					}
					goto IL_0170;
				case 3:
					text = (ShowTimeline = EffectConfig.EffectTimelineList[ShowTimelineIndex]);
					goto IL_00ca;
				case 1:
					text = (BeHitedTimeline = EffectConfig.EffectTimelineList[BeHitedTimelineIndex]);
					goto IL_00ca;
				case 2:
					obj = obj2;
					obj3 = ((UnityEngine.Object)(transform)).name;
					goto IL_01a9;
				case 0:
					obj = obj2;
					obj3 = null;
					goto IL_01a9;
				case 4:
					{
						((GhostEffectController)(this)).LoadTimeline((string)(text));
						return;
					}
					IL_01a9:
					obj4 = obj3;
					obj5 = obj;
					num = 8;
					break;
					IL_00ca:
					num = 4;
					break;
					IL_0170:
					num = 6;
					break;
				}
			}
		}

		private void LoadConfig()
		{
						goto __obf_state_261_default;
			__obf_state_261_default:
				if ((UnityEngine.Object)(EffectConfig) == (UnityEngine.Object)(null))
				{
					goto __obf_state_261_1;
				}
				return;
			__obf_state_261_1:
				EffectConfig = GhostEffectConfigs.GetDefaultConfig((UnityEngine.Component)(this));
				if ((UnityEngine.Object)(EffectConfig) == (UnityEngine.Object)(null))
				{
					goto __obf_state_261_0;
				}
				return;
			__obf_state_261_0:
				UnityEngine.Debug.LogError(("LoadConfig failed."));
				return;


		}

		private void LoadTimeline(string timelineName)
		{
			int num = 1;
			TimelineAsset timelineAsset = default;
			AnimationClip animationClip = default;
			AnimationTrack animationTrack = default;
			Transform transform = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					UnityEngine.Debug.LogError((ZString.Format((string)("effectTimeline is null:{0}"), (string)(timelineName))));
					return;
				default:
					timelineAsset = null;
					timelineAsset = ResManager.Load<TimelineAsset>((string)(timelineName), (UnityEngine.Component)(this));
					num = ((!(UnityEngine.Object)(timelineAsset) == (UnityEngine.Object)(null)) ? 0 : 2);
					break;
				case 0:
				{
					using (IEnumerator<TrackAsset> enumerator = ((TimelineAsset)(timelineAsset)).GetOutputTracks().GetEnumerator())
					{
						while (true)
						{
							IL_00f7:
							num = 5;
							while (true)
							{
								switch (num)
								{
								case 4:
									SampleAnimationClipId = ((OptAnimationSampler)(OptAnimationSampler.Instance)).GetClipId((AnimationClip)(animationClip));
									goto end_IL_008b;
								case 5:
									if (!enumerator.MoveNext())
									{
										goto end_IL_008b;
									}
									num = 0;
									continue;
								case 1:
									((OptAnimationSampler)(OptAnimationSampler.Instance)).DisposeForClip((SampleAnimationClipId));
									goto IL_00df;
								default:
									animationTrack = enumerator.Current as AnimationTrack;
									if ((object)animationTrack != null)
									{
										num = 2;
										continue;
									}
									break;
								case 3:
									if (SampleAnimationClipId > 0)
									{
										num = 1;
										continue;
									}
									goto IL_00df;
								case 2:
									{
										animationClip = ((AnimationTrack)(animationTrack)).infiniteClip;
										if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
										{
											num = 3;
											continue;
										}
										break;
									}
									IL_00df:
									num = 4;
									continue;
								}
								goto IL_00f7;
								continue;
								end_IL_008b:
								break;
							}
							break;
						}
					}
					num = 11;
					while (true)
					{
						object obj2;
						switch (num)
						{
						case 4:
							if ((UnityEngine.Object)(Lod2Transform) != (UnityEngine.Object)(null))
							{
								num = 3;
								break;
							}
							goto IL_03c5;
						case 8:
							AnimationRenderer = ((GameObject)(((UnityEngine.Component)(transform)).gameObject)).AddComponent<SkinnedMeshRenderer>();
							goto IL_0354;
						case 10:
							UnityEngine.Debug.LogError(($"{timelineName} VirtualRenderer 代理节点创建失败 (Lod2Transform null: {(UnityEngine.Object)(Lod2Transform) == (UnityEngine.Object)(null)})"));
							return;
						case 5:
							proxyTransform = transform;
							AnimationRenderer = ((UnityEngine.Component)(transform)).GetComponent<Renderer>();
							if ((UnityEngine.Object)(AnimationRenderer) == (UnityEngine.Object)(null))
							{
								num = 8;
								break;
							}
							goto IL_0354;
						case 3:
						{
							GameObject gameObject = new GameObject("VirtualRenderer");
							((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(Lod2Transform), (((byte)(0))) != 0);
							((UnityEngine.Object)(gameObject)).hideFlags = (HideFlags)(ExprUtility.Add((582985239), (-582985187)));
							transform = ((GameObject)(gameObject)).transform;
							proxyCreatedRuntime = (byte)(1) != 0;
							goto IL_03c5;
						}
						case 0:
							obj2 = ((Transform)(Lod2Transform)).Find((string)("VirtualRenderer"));
							goto IL_0461;
						case 13:
							num = ((!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null)) ? 5 : 10);
							break;
						case 1:
						{
							Animator animator = GameObjectExt.GetOrAddComponent<Animator>((GameObject)(((UnityEngine.Component)(Lod2Transform)).gameObject));
							SampleAnimatorID = ((OptAnimationSampler)(OptAnimationSampler.Instance)).GetAnimatorId((Animator)(animator));
							goto IL_029a;
						}
						default:
							num = ((!EffectConfig.EffectCfgDict.TryGetValue(timelineName, out EffectTinelineInfo)) ? 12 : 6);
							break;
						case 6:
							if ((UnityEngine.Object)(Lod2Transform) == (UnityEngine.Object)(null))
							{
								obj2 = null;
								goto IL_0461;
							}
							num = 0;
							break;
						case 2:
							transform = (Transform)obj;
							if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
							{
								num = 4;
								break;
							}
							goto IL_03c5;
						case 7:
							if (SampleAnimatorID == 0)
							{
								num = 1;
								break;
							}
							goto IL_029a;
						case 12:
							UnityEngine.Debug.LogError((timelineName + " 缺少动画配置."));
							return;
						case 9:
							{
								((OptAnimationSampler)(OptAnimationSampler.Instance)).PrewarmClip((SampleAnimatorID), (SampleAnimationClipId));
								return;
							}
							IL_0461:
							obj = obj2;
							num = 2;
							break;
							IL_03c5:
							num = 13;
							break;
							IL_029a:
							num = 9;
							break;
							IL_0354:
							num = 7;
							break;
						}
					}
				}
				}
			}
		}

		public void UpdateEffect(Material useMat, float progress)
		{
			int num = 5;
			string key = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (EffectTinelineInfo == null)
					{
						return;
					}
					num = 3;
					break;
				case 1:
					if (!(UnityEngine.Object)(AnimationRenderer) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					return;
				case 3:
					if ((UnityEngine.Object)(((Renderer)(AnimationRenderer)).sharedMaterial) != (UnityEngine.Object)(useMat))
					{
						num = 2;
						break;
					}
					goto IL_0065;
				default:
					if ((UnityEngine.Object)(Lod2Transform) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 2:
					((Renderer)(AnimationRenderer)).sharedMaterial = (Material)(useMat);
					goto IL_0065;
				case 4:
					AnimationRenderBlock = new MaterialPropertyBlock();
					goto IL_00b1;
				case 0:
					((OptAnimationSampler)(OptAnimationSampler.Instance)).SampleAnimationClip((SampleAnimatorID), (SampleAnimationClipId), (progress), (1908845755));
					if (AnimationRenderBlock == null)
					{
						num = 4;
						break;
					}
					goto IL_00b1;
				case 7:
					{
						((Renderer)(AnimationRenderer)).GetPropertyBlock((MaterialPropertyBlock)(AnimationRenderBlock));
						Dictionary<string, EGhostPropertyType>.Enumerator enumerator = EffectTinelineInfo.ModifyPropertyDict.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 2:
										((Material)(useMat)).SetInt((string)(key), (((MaterialPropertyBlock)(AnimationRenderBlock)).GetInt((string)(key))));
										break;
									case 1:
										((Material)(useMat)).SetVector((string)(key), (((MaterialPropertyBlock)(AnimationRenderBlock)).GetVector((string)(key))));
										break;
									default:
									{
										KeyValuePair<string, EGhostPropertyType> current = enumerator.Current;
										key = current.Key;
										switch (current.Value)
										{
										case EGhostPropertyType.eVector:
											num = 1;
											continue;
										case EGhostPropertyType.eColor:
											num = 5;
											continue;
										case EGhostPropertyType.eFloat:
											num = 3;
											continue;
										case EGhostPropertyType.eInt:
											num = 2;
											continue;
										}
										break;
									}
									case 3:
										((Material)(useMat)).SetFloat((string)(key), (((MaterialPropertyBlock)(AnimationRenderBlock)).GetFloat((string)(key))));
										break;
									case 5:
										((Material)(useMat)).SetColor((string)(key), (((MaterialPropertyBlock)(AnimationRenderBlock)).GetColor((string)(key))));
										break;
									case 0:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 4;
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
					IL_0065:
					num = 0;
					break;
					IL_00b1:
					num = 7;
					break;
				}
			}
		}

		public void OnDestroy()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(proxyTransform)).gameObject));
					proxyTransform = null;
					proxyCreatedRuntime = (byte)(0) != 0;
					return;
				case 0:
					if ((UnityEngine.Object)(proxyTransform) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					return;
				}
				((GhostEffectController)(this)).Release();
				((OptAnimationSampler)(OptAnimationSampler.Instance)).DisposeForAnimator((SampleAnimatorID));
				if (proxyCreatedRuntime)
				{
					num = 0;
					continue;
				}
				return;
			}
		}
	}
}
