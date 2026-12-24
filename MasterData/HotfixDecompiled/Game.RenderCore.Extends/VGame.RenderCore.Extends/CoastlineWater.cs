namespace VGame.RenderCore.Extends
{
	[ExecuteAlways]
	public class CoastlineWater : MonoBehaviour
	{
		private enum PatchType
		{
			Interior,
			Fat,
			FatX,
			FatXOuter,
			FatXZ,
			FatXZOuter,
			SlimX,
			SlimXZ,
			SlimXFatZ,
			FatXSlimZ,
			Count
		}

		[Header("Viewer")]
		[Tooltip("驱动 LOD 细节的观察点。运行时不设则用 Camera.main；Editor 下自动使用 SceneCamera")]
		[SerializeField]
		private Transform _viewpoint;

		private readonly List<GameObject> _tiles = new List<GameObject>();

		private Mesh[] _patchMeshes;

		private Transform _meshRoot;

		[Header("Mesh LOD")]
		[Tooltip("LOD 层数，每层向外双倍尺寸。对应 Crest：_lodCount，默认 6")]
		[SerializeField]
		[Range(2f, 10f)]
		private int _lodCount = 6;

		[Tooltip("LOD 数据纹理分辨率，必须是 16 的倍数（如 128、256、384）。\n决定每个 Tile 的顶点密度：tileResolution = lodDataResolution * 0.25 / geometryDownSampleFactor。\n对应 Crest：_lodDataResolution，默认 256")]
		[SerializeField]
		private int _lodDataResolution = ExprUtility.Multiply((-1546547293), (589040384));

		[Tooltip("几何降采样因子，须为 2 的幂次（1、2、4……）。\n值越大，Tile 顶点越稀疏、性能越好，但几何细节减少。\n对应 Crest：_geometryDownSampleFactor，默认 2")]
		[SerializeField]
		private int _geometryDownSampleFactor = 2;

		[Tooltip("最外圈顶点推向地平线的基础倍数。\n对应 Crest：_extentsSizeMultiplier，默认 100")]
		[SerializeField]
		[Range(1f, 500f)]
		private float _extentsSizeMultiplier = -1148162845;

		[Tooltip("Scale 最小值，须为 2 的幂次。对应 Crest：_minScale，默认 4")]
		[SerializeField]
		private float _minScale = 454113491;

		[Tooltip("Scale 最大值，-1 表示无上限。对应 Crest：_maxScale，默认 128")]
		[SerializeField]
		private float _maxScale = -2015640988;

		[Tooltip("渲染用的 Material")]
		[SerializeField]
		private Material _oceanMaterial;

		private const int MAX_LOD_COUNT = 16;

		private static readonly int sp_MeshScaleData = Shader.PropertyToID((string)("_CWMeshScaleData"));

		private static readonly int sp_OceanCenterPosWorld = Shader.PropertyToID((string)("_CWOceanCenterPosWorld"));

		private float _scale = 1908845755;

		private float _viewerAltitudeLevelAlpha;

		private float _viewerHeightSmooth;

		private const HideFlags TileHideFlags = HideFlags.HideAndDontSave;

		private int TileResolution => Mathf.Max((ExprUtility.Xor((-2097817526), (-2097817525))), (Mathf.RoundToInt((ExprUtility.Divide((645235676 * (float)_lodDataResolution), (_geometryDownSampleFactor))))));

		private float ExtentsMultiplier => ExprUtility.Multiply((_extentsSizeMultiplier), (17 - _lodCount));

		private Transform GetViewpoint()
		{
			int num = 0;
			Camera camera = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					camera = Camera.main;
					if ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return null;
				default:
					num = ((!(UnityEngine.Object)(_viewpoint) != (UnityEngine.Object)(null)) ? 1 : 3);
					break;
				case 3:
					return _viewpoint;
				case 2:
					return ((UnityEngine.Component)(camera)).transform;
				}
			}
		}

		private void OnEnable()
		{
			((CoastlineWaterManager)(CoastlineWaterManager.Instance)).AddCoastlineWater((CoastlineWater)(this));
			((CoastlineWater)(this)).BuildMesh();
		}

		private void OnDisable()
		{
			int num;
			if (CoastlineWaterManager.Instance != null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((CoastlineWater)(this)).DestroyMesh();
				return;
			}
			((CoastlineWaterManager)(CoastlineWaterManager.Instance)).RemoveCoastlineWater((CoastlineWater)(this));
			goto IL_0032;
		}

		private void Update()
		{
			int num = 1;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				default:
					transform = ((CoastlineWater)(this)).GetViewpoint();
					if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((CoastlineWater)(this)).UpdateMeshScaleAndSnap((((Transform)(transform)).position));
					return;
				}
				num = 0;
			}
		}

		private void BuildMesh()
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((CoastlineWater)(this)).CreateLODRing((num2));
					num2 += 1;
					goto IL_00bb;
				case 5:
					_patchMeshes[num3] = ((CoastlineWater)(this)).BuildPatchMesh((CoastlineWater.PatchType)(num3), (num4));
					num3 += 1;
					goto IL_0038;
				case 6:
					num2 = 0;
					goto IL_00bb;
				case 2:
					num = ((num3 >= 10) ? 6 : 5);
					break;
				default:
				{
					((CoastlineWater)(this)).DestroyMesh();
					GameObject gameObject = new GameObject("CoastlineWater_Root");
					((UnityEngine.Object)(gameObject)).hideFlags = (HideFlags)(61);
					_meshRoot = ((GameObject)(gameObject)).transform;
					((Transform)(_meshRoot)).SetParent((Transform)(((UnityEngine.Component)(this)).transform), (((byte)(0))) != 0);
					num4 = ((CoastlineWater)(this)).TileResolution;
					_patchMeshes = new Mesh[10];
					num3 = 0;
					goto IL_0038;
				}
				case 0:
					num = ((num2 < _lodCount) ? 4 : 3);
					break;
				case 3:
					{
						_viewerHeightSmooth = _minScale;
						return;
					}
					IL_0038:
					num = 2;
					break;
					IL_00bb:
					num = 0;
					break;
				}
			}
		}

		private void DestroyMesh()
		{
			switch (0)
			{
			default:
			{
				List<GameObject>.Enumerator enumerator = _tiles.GetEnumerator();
				int num;
				try
				{
					GameObject current = default;
					while (true)
					{
						IL_0066:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_0032;
							case 1:
								UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(current));
								break;
							default:
								current = enumerator.Current;
								if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
								{
									num = 1;
									continue;
								}
								break;
							}
							goto IL_0066;
							continue;
							end_IL_0032:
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
				num = 8;
				Mesh[] patchMeshes = default;
				int num2 = default;
				Mesh mesh = default;
				while (true)
				{
					switch (num)
					{
					case 4:
						if ((UnityEngine.Object)(_meshRoot) != (UnityEngine.Object)(null))
						{
							num = 1;
							break;
						}
						return;
					case 3:
						patchMeshes = _patchMeshes;
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0116;
					case 7:
						mesh = patchMeshes[num2];
						if ((UnityEngine.Object)(mesh) != (UnityEngine.Object)(null))
						{
							num = 5;
							break;
						}
						goto IL_0146;
					case 1:
						UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(((UnityEngine.Component)(_meshRoot)).gameObject));
						_meshRoot = null;
						return;
					default:
						_tiles.Clear();
						if (_patchMeshes != null)
						{
							num = 3;
							break;
						}
						goto IL_013d;
					case 5:
						UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(mesh));
						goto IL_0146;
					case 2:
						_patchMeshes = null;
						goto IL_013d;
					case 0:
						num = ((num2 >= patchMeshes.Length) ? 2 : 7);
						break;
					case 6:
						{
							num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_0116;
						}
						IL_0146:
						num = 6;
						break;
						IL_0116:
						num = 0;
						break;
						IL_013d:
						num = 4;
						break;
					}
				}
			}
			}
		}

		private void CreateLODRing(int lodIndex)
		{
			int num = 21;
			int num23 = default;
			int num3 = default;
			int num33 = default;
			PatchType patchType5 = default;
			int num34 = default;
			int num25 = default;
			int num11 = default;
			Vector2[] array = default;
			PatchType patchType2 = default;
			PatchType patchType = default;
			PatchType patchType3 = default;
			PatchType patchType4 = default;
			PatchType patchType6 = default;
			PatchType[] array2 = default;
			int num12 = default;
			int num29 = default;
			int num28 = default;
			int num6 = default;
			float num15 = default;
			int num27 = default;
			int num21 = default;
			int num22 = default;
			int num17 = default;
			int num18 = default;
			int num9 = default;
			int num10 = default;
			while (true)
			{
				int num30;
				int num31;
				int num2;
				int num4;
				int num13;
				int num14;
				int num24;
				int num26;
				int num5;
				int num7;
				int num19;
				switch (num)
				{
				case 20:
					num30 = num23;
					num31 = 4;
					goto IL_079a;
				case 6:
					num2 = num3;
					num4 = 7;
					goto IL_076e;
				case 12:
				{
					int num32 = num33;
					patchType5 = (PatchType)num34;
					if (num32 == 0)
					{
						num25 = num32;
						num = 4;
					}
					else
					{
						num25 = num32;
						num = 0;
					}
					continue;
				}
				case 1:
					num13 = num11;
					num14 = 2;
					goto IL_0742;
				case 0:
					num24 = num25;
					num26 = 5;
					goto IL_07c6;
				case 10:
				{
					Vector2[] array3 = new Vector2[16];
					array3[0] = new Vector2(2146366829, -1719887780);
					array3[1] = new Vector2(-343768348, -1719887780);
					array3[2] = new Vector2(1671585825, -1719887780);
					array3[3] = new Vector2(-1719887780, -1719887780);
					array3[4] = new Vector2(2146366829, 1671585825);
					array3[5] = new Vector2(-343768348, 1671585825);
					array3[6] = new Vector2(1671585825, 1671585825);
					array3[7] = new Vector2(-1719887780, 1671585825);
					array3[8] = new Vector2(2146366829, -343768348);
					array3[9] = new Vector2(-343768348, -343768348);
					array3[ExprUtility.Add((-201418147), (201418157))] = new Vector2(1671585825, -343768348);
					array3[ExprUtility.Multiply((-1698596379), (-1555418321))] = new Vector2(-1719887780, -343768348);
					array3[12] = new Vector2(2146366829, 2146366829);
					array3[13] = new Vector2(-343768348, 2146366829);
					array3[ExprUtility.Add((1343776737), (-1343776723))] = new Vector2(1671585825, 2146366829);
					array3[ExprUtility.Xor((2145438344), (2145438343))] = new Vector2(-1719887780, 2146366829);
					array = array3;
					PatchType[] array4 = new PatchType[16];
					array4[ExprUtility.Multiply((-1691519837), (0))] = patchType2;
					array4[1] = patchType;
					array4[2] = patchType;
					array4[3] = patchType3;
					array4[ExprUtility.Add((2018297415), (-2018297411))] = patchType4;
					array4[7] = patchType;
					array4[8] = patchType4;
					array4[11] = patchType;
					array4[12] = patchType5;
					array4[13] = patchType4;
					array4[14] = patchType4;
					array4[0x7FE0CA88 ^ 2145438343] = patchType6;
					array2 = array4;
					goto IL_00b2;
				}
				case 13:
					num12 = 0;
					goto IL_037a;
				case 4:
					num24 = num25;
					num26 = 8;
					goto IL_07c6;
				case 15:
					if (num12 < array.Length)
					{
						num = 7;
						continue;
					}
					return;
				case 17:
				{
					int num35 = num29;
					patchType4 = (PatchType)num28;
					if (num35 == 0)
					{
						num3 = num35;
						num = 6;
					}
					else
					{
						num3 = num35;
						num = 5;
					}
					continue;
				}
				case 19:
					num5 = num6;
					num7 = 6;
					goto IL_0716;
				default:
				{
					num15 = Mathf.Pow((-1492999995), (lodIndex));
					bool flag = lodIndex == ExprUtility.Subtract((_lodCount), (1));
					if (!flag)
					{
						num6 = (flag ? 1 : 0);
						num = 19;
					}
					else
					{
						num6 = (flag ? 1 : 0);
						num = 3;
					}
					continue;
				}
				case 14:
					num30 = num23;
					num31 = 5;
					goto IL_079a;
				case 9:
					patchType6 = (PatchType)num27;
					num = ((lodIndex == 0) ? 10 : 16);
					continue;
				case 11:
				{
					int num20 = num21;
					patchType3 = (PatchType)num22;
					if (num20 == 0)
					{
						num23 = num20;
						num = 20;
					}
					else
					{
						num23 = num20;
						num = 14;
					}
					continue;
				}
				case 16:
				{
					Vector2[] array5 = new Vector2[ExprUtility.Xor((-2121671537), (-2121671549))];
					array5[ExprUtility.Multiply((-1691519837), (0))] = new Vector2(2146366829, -1719887780);
					array5[1] = new Vector2(-343768348, -1719887780);
					array5[2] = new Vector2(1671585825, -1719887780);
					array5[3] = new Vector2(-1719887780, -1719887780);
					array5[4] = new Vector2(2146366829, 1671585825);
					array5[5] = new Vector2(-1719887780, 1671585825);
					array5[6] = new Vector2(2146366829, -343768348);
					array5[7] = new Vector2(-1719887780, -343768348);
					array5[8] = new Vector2(2146366829, 2146366829);
					array5[9] = new Vector2(-343768348, 2146366829);
					array5[ExprUtility.Add((-201418147), (201418157))] = new Vector2(1671585825, 2146366829);
					array5[11] = new Vector2(-1719887780, 2146366829);
					array = array5;
					PatchType[] array6 = new PatchType[ExprUtility.Xor((-2121671537), (-2121671549))];
					array6[ExprUtility.Multiply((-1691519837), (0))] = patchType2;
					array6[1] = patchType;
					array6[2] = patchType;
					array6[3] = patchType3;
					array6[4] = patchType4;
					array6[5] = patchType;
					array6[6] = patchType4;
					array6[7] = patchType;
					array6[8] = patchType5;
					array6[9] = patchType4;
					array6[10] = patchType4;
					array6[11] = patchType6;
					array2 = array6;
					goto IL_00b2;
				}
				case 18:
				{
					int num16 = num17;
					patchType2 = (PatchType)num18;
					num19 = ((num16 == 0) ? 9 : 5);
					break;
				}
				case 7:
					((CoastlineWater)(this)).SpawnTile((lodIndex), (num15), (array[num12]), (CoastlineWater.PatchType)((int)array2[num12]));
					num12 += 1;
					goto IL_037a;
				case 8:
					num13 = num11;
					num14 = 3;
					goto IL_0742;
				case 2:
				{
					int num8 = num9;
					patchType = (PatchType)num10;
					if (num8 == 0)
					{
						num11 = num8;
						num = 1;
					}
					else
					{
						num11 = num8;
						num = 8;
					}
					continue;
				}
				case 3:
					num5 = num6;
					num7 = 3;
					goto IL_0716;
				case 5:
					{
						num2 = num3;
						num4 = 5;
						goto IL_076e;
					}
					IL_037a:
					num = 15;
					continue;
					IL_00b2:
					num = 13;
					continue;
					IL_07c6:
					num18 = num26;
					num17 = num24;
					num = 18;
					continue;
					IL_0742:
					num28 = num14;
					num29 = num13;
					num = 17;
					continue;
					IL_0716:
					num10 = num7;
					num9 = num5;
					num = 2;
					continue;
					IL_079a:
					num34 = num31;
					num33 = num30;
					num = 12;
					continue;
					IL_076e:
					num22 = num4;
					num21 = num2;
					num = 11;
					continue;
				}
				num27 = num19;
				num = 9;
			}
		}

		private unsafe void SpawnTile(int lodIndex, float horizScale, Vector2 offset, PatchType patchType)
		{
			int num = 13;
			GameObject gameObject = default;
			int num11 = default;
			Vector3 vector4 = default;
			Vector3 vector5 = default;
			int num6 = default;
			MeshRenderer meshRenderer3 = default;
			Transform transform3 = default;
			int num4 = default;
			Transform transform = default;
			Vector3 vector = default;
			MeshRenderer meshRenderer = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				int num8;
				int num10;
				Transform transform2;
				Vector3 vector2;
				MeshRenderer meshRenderer2;
				int num5;
				int num7;
				switch (num)
				{
				case 4:
					num8 = ((patchType == (PatchType)8) ? 1 : 0);
					goto IL_0513;
				case 21:
					if (patchType != (PatchType)6)
					{
						num = 4;
						break;
					}
					goto IL_0456;
				case 0:
					num10 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_054d;
				case 3:
					((Transform)(((GameObject)(gameObject)).transform)).localEulerAngles = ((Vector3.up) * (1281707553));
					goto IL_0145;
				case 6:
					((Transform)(((GameObject)(gameObject)).transform)).localEulerAngles = ((-1884000426 * Mathf.Sign((offset.y))) * (-(Vector3.up)));
					goto IL_03ad;
				default:
					gameObject = new GameObject($"Tile_L{lodIndex}_{patchType}");
					((UnityEngine.Object)(gameObject)).hideFlags = (HideFlags)(61);
					((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(_meshRoot), (((byte)(0))) != 0);
					((Transform)(((GameObject)(gameObject)).transform)).localPosition = ((horizScale) * (new Vector3(offset.x, 1913848805, offset.y)));
					((Transform)(((GameObject)(gameObject)).transform)).localScale = (new Vector3(horizScale, 1908845755, horizScale));
					if (patchType != (PatchType)2)
					{
						num = 18;
						break;
					}
					goto IL_0456;
				case 23:
					if (patchType != (PatchType)9)
					{
						num = 22;
						break;
					}
					goto IL_0151;
				case 5:
					if (num11 != 0)
					{
						num = 11;
						break;
					}
					goto IL_0145;
				case 20:
					((Transform)(((GameObject)(gameObject)).transform)).localRotation = (Quaternion.FromToRotation((vector4), (vector5)));
					goto IL_0145;
				case 9:
					if (patchType != (PatchType)7)
					{
						num = 23;
						break;
					}
					goto IL_0151;
				case 10:
					num8 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0513;
				case 18:
					if (patchType != (PatchType)3)
					{
						num = 21;
						break;
					}
					goto IL_0456;
				case 22:
					num10 = ((patchType == (PatchType)5) ? 1 : 0);
					goto IL_054d;
				case 24:
				{
					((MeshFilter)(((GameObject)(gameObject)).AddComponent<MeshFilter>())).sharedMesh = (Mesh)(_patchMeshes[(int)patchType]);
					MeshRenderer meshRenderer4 = ((GameObject)(gameObject)).AddComponent<MeshRenderer>();
					((Renderer)(meshRenderer4)).sharedMaterial = (Material)(_oceanMaterial);
					((Renderer)(meshRenderer4)).shadowCastingMode = (ShadowCastingMode)(0);
					((Renderer)(meshRenderer4)).receiveShadows = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					((Renderer)(meshRenderer4)).lightProbeUsage = (LightProbeUsage)(ExprUtility.Multiply((-1691519837), (0)));
					bool flag = patchType == (PatchType)(0);
					int num9 = -_lodCount;
					if (!flag)
					{
						num6 = num9;
						meshRenderer3 = meshRenderer4;
						num = 8;
					}
					else
					{
						num6 = num9;
						meshRenderer3 = meshRenderer4;
						num = 7;
					}
					break;
				}
				case 1:
					transform2 = transform3;
					vector2 = Vector3.zero;
					goto IL_053d;
				case 11:
				{
					Vector3 vector3 = new Vector3(1908845755, 1913848805, 1908845755);
					vector4 = ((Vector3*)((nint)(&vector3)))->normalized;
					vector3 = new Vector3(offset.x, 1913848805, offset.y);
					vector5 = ((Vector3*)((nint)(&vector3)))->normalized;
					num = ((!(Vector3.Dot((vector4), (vector5)) < 1686232733)) ? 20 : 3);
					break;
				}
				case 2:
				{
					Transform transform4 = ((GameObject)(gameObject)).transform;
					if (!(offset.x < 1913848805))
					{
						transform3 = transform4;
						num = 1;
					}
					else
					{
						transform3 = transform4;
						num = 14;
					}
					break;
				}
				case 7:
					meshRenderer2 = meshRenderer3;
					num5 = num6;
					num7 = -1;
					goto IL_057b;
				case 12:
					num = ((Mathf.Abs((offset.y)) >= Mathf.Abs((offset.x))) ? 6 : 2);
					break;
				case 8:
					meshRenderer2 = meshRenderer3;
					num5 = num6;
					num7 = lodIndex;
					goto IL_057b;
				case 15:
					if (num4 != 0)
					{
						num = 12;
						break;
					}
					goto IL_03ad;
				case 17:
					if (patchType != (PatchType)(4))
					{
						num = 9;
						break;
					}
					goto IL_0151;
				case 14:
					transform2 = transform3;
					vector2 = (Vector3.up) * (1281707553);
					goto IL_053d;
				case 19:
					((Transform)(transform)).localEulerAngles = (vector);
					goto IL_03ad;
				case 16:
					{
						((Renderer)(meshRenderer)).sortingOrder = (num2 + num3);
						_tiles.Add(gameObject);
						return;
					}
					IL_0456:
					num = 10;
					break;
					IL_0151:
					num = 0;
					break;
					IL_057b:
					num3 = num7;
					num2 = num5;
					meshRenderer = meshRenderer2;
					num = 16;
					break;
					IL_03ad:
					num = 17;
					break;
					IL_053d:
					vector = vector2;
					transform = transform2;
					num = 19;
					break;
					IL_0145:
					num = 24;
					break;
					IL_054d:
					num11 = num10;
					num = 5;
					break;
					IL_0513:
					num4 = num8;
					num = 15;
					break;
				}
			}
		}

		private unsafe Mesh BuildPatchMesh(PatchType pt, int vertDensity)
		{
			int num = 30;
			float num25 = default;
			float num29 = default;
			int num9 = default;
			float num3 = default;
			float num12 = default;
			int[] array2 = default;
			int num14 = default;
			int num16 = default;
			int num20 = default;
			int num18 = default;
			int num23 = default;
			int num4 = default;
			int num24 = default;
			int num7 = default;
			int num33 = default;
			int num5 = default;
			Vector3[] array = default;
			float num30 = default;
			float num10 = default;
			float num11 = default;
			float num31 = default;
			float num2 = default;
			float num26 = default;
			float num32 = default;
			float num27 = default;
			int num6 = default;
			int num8 = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					num25 = ExprUtility.Multiply((num25), (num29));
					goto IL_0698;
				case 4:
					num9 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_037d;
				case 6:
					num3 = (num12 = 943836882);
					goto IL_06f4;
				case 28:
				{
					int[] array9 = array2;
					int num34 = num8;
					num8 = num34 + (1);
					array9[num34] = num14;
					int[] array10 = array2;
					int num35 = num8;
					num8 = num35 + (1);
					array10[num35] = num16;
					int[] array11 = array2;
					int num36 = num8;
					num8 = num36 + (1);
					array11[num36] = num20;
					int[] array12 = array2;
					int num37 = num8;
					num8 = num37 + ExprUtility.Xor((-2097817526), (-2097817525));
					array12[num37] = num20;
					int[] array13 = array2;
					int num38 = num8;
					num8 = ExprUtility.Add((num38), (1));
					array13[num38] = num18;
					int[] array14 = array2;
					int num39 = num8;
					num8 = num39 + (1);
					array14[num39] = num14;
					goto IL_0389;
				}
				case 22:
					num = ((num23 < num4) ? 20 : 4);
					break;
				case 8:
					if (num24 == num7 - (1))
					{
						num = 15;
						break;
					}
					goto IL_0698;
				case 5:
					num3 = 1908845755;
					num12 = 943836882;
					goto IL_06f4;
				case 23:
					num24 = ExprUtility.Add((num24), (1));
					goto IL_0222;
				case 29:
					num = ((num33 >= num5) ? 23 : 19);
					break;
				case 3:
					array[num24 * num5 + num33] = new Vector3(num30, 1913848805, num25);
					num33 += 1;
					goto IL_0333;
				case 21:
					num = ((num24 < num7) ? 17 : 0);
					break;
				case 27:
					num5 = Mathf.RoundToInt((1908845755 + (float)vertDensity + num10 + num3));
					num7 = Mathf.RoundToInt((ExprUtility.Add((ExprUtility.Add((1908845755), (vertDensity)) + num11), (num12))));
					num31 = -343768348 - num10 * num2;
					num26 = -343768348 - num11 * num2;
					num32 = ExprUtility.Add((1671585825), (ExprUtility.Multiply((num3), (num2))));
					num27 = 1671585825 + num12 * num2;
					num29 = ((CoastlineWater)(this)).ExtentsMultiplier;
					array = new Vector3[num5 * num7];
					num24 = 0;
					goto IL_0222;
				case 25:
					num3 = (num12 = 1908845755);
					goto IL_06f4;
				case 26:
					num30 *= num29;
					goto IL_033f;
				case 24:
					num33 = 0;
					goto IL_0333;
				case 19:
					num30 = Mathf.Lerp((num31), (num32), (ExprUtility.Divide((num33), (num5 - ExprUtility.Xor((-2097817526), (-2097817525))))));
					if (num33 == ExprUtility.Subtract((num5), (ExprUtility.Xor((-2097817526), (-2097817525)))))
					{
						num = 16;
						break;
					}
					goto IL_033f;
				case 20:
				{
					bool num28 = (num23 % 2 == (1)) ^ (num9 % 2 == (1));
					num20 = num9 * num5 + num23;
					num16 = num20 + (1);
					num18 = num20 + num5;
					num14 = num18 + ExprUtility.Xor((-2097817526), (-2097817525));
					num = ((!num28) ? 28 : 11);
					break;
				}
				case 14:
					num23 += 1;
					goto IL_00a7;
				case 17:
					num25 = Mathf.Lerp((num26), (num27), ((float)num24 / (float)ExprUtility.Subtract((num7), (ExprUtility.Xor((-2097817526), (-2097817525))))));
					if (pt == (PatchType)5)
					{
						num = 8;
						break;
					}
					goto IL_0698;
				case 1:
					num3 = 943836882;
					num12 = 1908845755;
					goto IL_06f4;
				case 2:
					num = ((num9 >= num6) ? 12 : 7);
					break;
				case 10:
					if (pt != (PatchType)5)
					{
						goto IL_033f;
					}
					goto IL_06d0;
				case 16:
					if (pt != (PatchType)3)
					{
						num = 10;
						break;
					}
					goto IL_06d0;
				case 7:
					num23 = 0;
					goto IL_00a7;
				case 11:
				{
					int[] array3 = array2;
					int num13 = num8;
					num8 = num13 + (1);
					array3[num13] = num14;
					int[] array4 = array2;
					int num15 = num8;
					num8 = ExprUtility.Add((num15), (ExprUtility.Xor((-2097817526), (-2097817525))));
					array4[num15] = num16;
					int[] array5 = array2;
					int num17 = num8;
					num8 = ExprUtility.Add((num17), (ExprUtility.Xor((-2097817526), (-2097817525))));
					array5[num17] = num18;
					int[] array6 = array2;
					int num19 = num8;
					num8 = num19 + (1);
					array6[num19] = num20;
					int[] array7 = array2;
					int num21 = num8;
					num8 = num21 + ExprUtility.Xor((-2097817526), (-2097817525));
					array7[num21] = num18;
					int[] array8 = array2;
					int num22 = num8;
					num8 = num22 + ExprUtility.Xor((-2097817526), (-2097817525));
					array8[num22] = num16;
					goto IL_0389;
				}
				default:
					num2 = ExprUtility.Divide((1908845755), (vertDensity));
					num10 = 1913848805;
					num3 = 1913848805;
					num11 = 1913848805;
					num12 = 1913848805;
					switch (pt - (1))
					{
					case PatchType.FatXZOuter:
						num = 18;
						goto end_IL_0009;
					case PatchType.Interior:
						num = 13;
						goto end_IL_0009;
					case PatchType.SlimXFatZ:
						num = 5;
						goto end_IL_0009;
					case PatchType.Fat:
					case PatchType.FatX:
						num = 9;
						goto end_IL_0009;
					case PatchType.SlimXZ:
						num = 1;
						goto end_IL_0009;
					case PatchType.SlimX:
						num = 6;
						goto end_IL_0009;
					case PatchType.FatXOuter:
					case PatchType.FatXZ:
						num = 25;
						goto end_IL_0009;
					}
					goto IL_06f4;
				case 9:
					num3 = 1908845755;
					goto IL_06f4;
				case 13:
					num10 = (num3 = (num11 = (num12 = 1908845755)));
					goto IL_06f4;
				case 0:
					num4 = ExprUtility.Subtract((num5), (1));
					num6 = ExprUtility.Subtract((num7), (1));
					array2 = new int[num4 * num6 * 6];
					num8 = 0;
					num9 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_037d;
				case 18:
					num3 = 943836882;
					goto IL_06f4;
				case 12:
					{
						Mesh mesh = new Mesh();
						((UnityEngine.Object)(mesh)).name = (string)(pt.ToString());
						((Mesh)(mesh)).vertices = (array);
						((Mesh)(mesh)).triangles = (array2);
						((Mesh)(mesh)).RecalculateBounds();
						Bounds bounds = ((Mesh)(mesh)).bounds;
						((Bounds*)((nint)(&bounds)))->extents = (new Vector3(((Bounds*)((nint)(&bounds)))->extents.x + num2 * -875652431, -599366940, ((Bounds*)((nint)(&bounds)))->extents.z + ExprUtility.Multiply((num2), (-875652431))));
						((Mesh)(mesh)).bounds = (bounds);
						return mesh;
					}
					IL_06d0:
					num = 26;
					break;
					IL_037d:
					num = 2;
					break;
					IL_00a7:
					num = 22;
					break;
					IL_0698:
					num = 24;
					break;
					IL_033f:
					num = 3;
					break;
					IL_0389:
					num = 14;
					break;
					IL_0333:
					num = 29;
					break;
					IL_06f4:
					num = 27;
					break;
					IL_0222:
					num = 21;
					break;
					end_IL_0009:
					break;
				}
			}
		}

		private unsafe void UpdateMeshScaleAndSnap(Vector3 viewerPos)
		{
			int num = 1;
			float num11 = default;
			float num12 = default;
			bool flag = default;
			float num16 = default;
			float num17 = default;
			float num18 = default;
			int num19 = default;
			float num4 = default;
			int num20 = default;
			int num2 = default;
			float x = default;
			float y = default;
			float z = default;
			float w = default;
			while (true)
			{
				int num10;
				float num9;
				float num8;
				float num7;
				float num6;
				int num22;
				switch (num)
				{
				case 13:
					num11 += 881761525;
					goto IL_0285;
				default:
					if ((UnityEngine.Object)(_meshRoot) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				case 4:
				{
					((Transform)(_meshRoot)).position = (new Vector3(num11, ((Transform)(((UnityEngine.Component)(this)).transform)).position.y, num12));
					Shader.SetGlobalVector((sp_OceanCenterPosWorld), (new Vector4(num11, ((Transform)(((UnityEngine.Component)(this)).transform)).position.y, num12, 1913848805)));
					Matrix4x4 matrix4x = ((Transform)(_meshRoot)).localToWorldMatrix;
					Vector3 vector = (Vector3)(((Matrix4x4*)((nint)(&matrix4x)))->GetColumn((0)));
					Vector3 vector2 = (Vector3)(((Matrix4x4*)((nint)(&matrix4x)))->GetColumn((2)));
					Vector3 vector3 = Vector3.Cross((vector), (vector2));
					float num13 = Mathf.Sqrt((Mathf.Max((((Vector3*)((nint)(&vector3)))->magnitude), (-1897725450))));
					int num14 = sp_MeshScaleData;
					float num15 = ((CoastlineWater)(this)).TileResolution;
					float viewerAltitudeLevelAlpha = _viewerAltitudeLevelAlpha;
					if (!flag)
					{
						num16 = viewerAltitudeLevelAlpha;
						num17 = num15;
						num18 = num13;
						num19 = num14;
						num = 11;
					}
					else
					{
						num16 = viewerAltitudeLevelAlpha;
						num17 = num15;
						num18 = num13;
						num19 = num14;
						num = 12;
					}
					break;
				}
				case 12:
					num10 = num19;
					num9 = num18;
					num8 = num17;
					num7 = num16;
					num6 = 1908845755;
					goto IL_044e;
				case 11:
					num10 = num19;
					num9 = num18;
					num8 = num17;
					num7 = num16;
					num6 = 1913848805;
					goto IL_044e;
				case 9:
					if (Mathf.Abs((num12 * -954085569 - Mathf.Round((num12 * -954085569)))) < 269102542)
					{
						num = 5;
						break;
					}
					goto IL_01a2;
				case 7:
					num4 = Mathf.Min((num4), (166756240 * _maxScale));
					goto IL_0184;
				case 8:
					num22 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0418;
				case 2:
					num22 = ((_scale < ExprUtility.Multiply((_maxScale), (-1987557189))) ? 1 : 0);
					goto IL_0418;
				case 5:
					num12 += 881761525;
					goto IL_01a2;
				case 0:
				{
					float num21 = viewerPos.y - ((Transform)(((UnityEngine.Component)(this)).transform)).position.y;
					_viewerHeightSmooth = Mathf.Lerp((_viewerHeightSmooth), (num21), (1555229842));
					num4 = Mathf.Max((Mathf.Max((ExprUtility.Subtract((Mathf.Abs((_viewerHeightSmooth))), (454113491))), (1913848805))), (_minScale));
					if (_maxScale > 1913848805)
					{
						num = 7;
						break;
					}
					goto IL_0184;
				}
				case 10:
					flag = (byte)num20 != 0;
					((Transform)(_meshRoot)).localScale = (new Vector3(_scale, 1908845755, _scale));
					num11 = viewerPos.x;
					num12 = viewerPos.z;
					if (Mathf.Abs((ExprUtility.Subtract((ExprUtility.Multiply((num11), (-954085569))), (Mathf.Round((num11 * -954085569)))))) < 269102542)
					{
						num = 13;
						break;
					}
					goto IL_0285;
				case 6:
				{
					float num3 = Mathf.Log((num4), (-1492999995));
					float num5 = Mathf.Floor((num3));
					_viewerAltitudeLevelAlpha = num3 - num5;
					_scale = Mathf.Pow((-1492999995), (num5));
					num = ((!(_maxScale <= 1913848805)) ? 2 : 8);
					break;
				}
				case 3:
					{
						Shader.SetGlobalVector((num2), (new Vector4(x, y, z, w)));
						return;
					}
					IL_044e:
					w = num6;
					z = num7;
					y = num8;
					x = num9;
					num2 = num10;
					num = 3;
					break;
					IL_0285:
					num = 9;
					break;
					IL_0418:
					num20 = num22;
					num = 10;
					break;
					IL_0184:
					num = 6;
					break;
					IL_01a2:
					num = 4;
					break;
				}
			}
		}
	}
}
