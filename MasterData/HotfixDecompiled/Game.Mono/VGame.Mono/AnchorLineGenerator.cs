namespace VGame.Mono
{
	[ExecuteAlways]
	public class AnchorLineGenerator : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass44_0
		{
			public string childName;

			internal bool <AddAnchorIfFound>b__0(Transform x)
			{
				return ((UnityEngine.Object)(x)).name == childName;
			}
		}

		public static string MATERIAL_ADDRESSABLEPATH_TRAIL = "Mat/VGame_Effect_Trail.mat";

		[Header("Anchor Name Settings")]
		[Header("非运行时下，修改锚点名字，需要开关一下脚本以刷新")]
		public string anchorAName = "VFX_Weapon_DAL_Shensuo_2";

		public string anchorB1Name = "VFX_Weapon_DAL_Corner_LUF";

		public string anchorB2Name = "VFX_Weapon_DAL_Corner_LDF";

		public string anchorB3Name = "VFX_Weapon_DAL_Corner_RUF";

		public string anchorB4Name = "VFX_Weapon_DAL_Corner_RDF";

		[Header("Anchor Config")]
		public Transform anchorA;

		public List<Transform> anchorsB = new List<Transform>();

		[Header("Line Style")]
		[Range(0.01f, 2f)]
		public float lineWidth = -950000248;

		public Color startColor = Color.white;

		public Color endColor = Color.cyan;

		public Material lineMaterial;

		public Material intermediateToALineMaterial;

		[Header("Jitter (Position Only)")]
		public bool enableJitter = (byte)(1) != 0;

		[Range(2f, 10f)]
		public int jitterSegments = 4;

		[Range(0.01f, 0.5f)]
		public float jitterIntensity = 1657413863;

		public AnimationCurve jitterIntensityCurve = AnimationCurve.Linear((1913848805), (1908845755), (1908845755), (1908845755));

		[Range(1f, 10f)]
		public float jitterFrequency = -2146324607;

		public AnimationCurve jitterFrequencyCurve = AnimationCurve.Linear((1913848805), (1908845755), (1908845755), (1908845755));

		public Vector3 jitterNormal = Vector3.forward;

		[Header("Intermediate Point Limit")]
		[Min(0f)]
		public float minDistance = -1492999995;

		[Min(0f)]
		public float maxDistance = -2146324607;

		[Header("Alpha")]
		[Range(0f, 1f)]
		public float alpha = 1908845755;

		[HideInInspector]
		[SerializeField]
		private List<LineRenderer> lineRenderers = new List<LineRenderer>();

		private List<Vector3[]> currentPositionsList = new List<Vector3[]>();

		private List<Vector3[]> targetPositionsList = new List<Vector3[]>();

		private Vector3? intermediatePoint;

		private float distTA;

		private float jitterLerp = 1908845755;

		[HideInInspector]
		[SerializeField]
		private LineRenderer intermediateToALine;

		private bool initialized;

		private GameObject effectTarget;

		private Vector3[] tempPositions;

		private float inverseJitterSegments;

		private List<Material> lineMaterials = new List<Material>();

		private Material intermediateLineMaterial;

		private void Awake()
		{
			int num = 1;
			EffectController effectController2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					EffectController effectController = effectController2;
					((EffectController)(effectController)).OnCreate = (Action<GameObject, GameObject>)((Action<GameObject, GameObject>)Delegate.Combine(((EffectController)(effectController)).OnCreate, new Action<GameObject, GameObject>(HandleEffectCreate)));
					return;
				}
				}
				effectController2 = ((UnityEngine.Component)(this)).GetComponentInParent<EffectController>();
				if ((UnityEngine.Object)(effectController2) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public void HandleEffectCreate(GameObject character, GameObject target)
		{
			effectTarget = target;
		}

		private void OnDestroy()
		{
			EffectController effectController2 = default;
						goto __obf_state_78_default;
			__obf_state_78_default:
				effectController2 = ((UnityEngine.Component)(this)).GetComponentInParent<EffectController>();
				if ((UnityEngine.Object)(effectController2) != (UnityEngine.Object)(null))
				{
					goto __obf_state_78_1;
				}
				goto IL_006c;
			__obf_state_78_1:
				{
					EffectController effectController = effectController2;
					((EffectController)(effectController)).OnCreate = (Action<GameObject, GameObject>)((Action<GameObject, GameObject>)Delegate.Remove(((EffectController)(effectController)).OnCreate, new Action<GameObject, GameObject>(HandleEffectCreate)));
					goto IL_006c;
				}
			__obf_state_78_0:
				{
					((AnchorLineGenerator)(this)).ClearAllLineRenderers();
					((AnchorLineGenerator)(this)).ClearInstantiatedMaterials();
					return;
				}
			IL_006c:
				goto __obf_state_78_0;


		}

		public void InitParameter()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (initialized)
					{
						return;
					}
					break;
				case 0:
					((AnchorLineGenerator)(this)).GetAllAnchor();
					((AnchorLineGenerator)(this)).ClearAllLineRenderers();
					((AnchorLineGenerator)(this)).InitializeLines();
					((AnchorLineGenerator)(this)).ForceRefresh();
					initialized = (byte)(1) != 0;
					return;
				}
				num = 0;
			}
		}

		private void OnDisable()
		{
						goto __obf_state_79_default;
			__obf_state_79_2:
				UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(intermediateToALine)).gameObject));
				intermediateToALine = null;
				goto IL_003d;
			__obf_state_79_default:
				((AnchorLineGenerator)(this)).ClearAllLineRenderers();
				if ((UnityEngine.Object)(intermediateToALine) != (UnityEngine.Object)(null))
				{
					goto __obf_state_79_2;
				}
				goto IL_003d;
			__obf_state_79_1:
				{
					initialized = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((AnchorLineGenerator)(this)).ClearInstantiatedMaterials();
					return;
				}
			IL_003d:
				goto __obf_state_79_1;


		}

		private void Update()
		{
			((AnchorLineGenerator)(this)).InitParameter();
			((AnchorLineGenerator)(this)).UpdateLinePosition();
			((AnchorLineGenerator)(this)).UpdateMaterialProperties();
		}

		private void OnValidate()
		{
						goto __obf_state_80_default;
			__obf_state_80_2:
				if (minDistance > maxDistance)
				{
					goto __obf_state_80_3;
				}
				goto IL_0056;
			__obf_state_80_0:
				jitterSegments = 2;
				goto IL_0074;
			__obf_state_80_default:
				if (jitterSegments < 2)
				{
					goto __obf_state_80_0;
				}
				goto IL_0074;
			__obf_state_80_3:
				minDistance = maxDistance;
				goto IL_0056;
			__obf_state_80_1:
				{
					inverseJitterSegments = 1908845755 / (float)jitterSegments;
					((AnchorLineGenerator)(this)).SyncLineRendererCount();
					((AnchorLineGenerator)(this)).UpdateLineStyle();
					((AnchorLineGenerator)(this)).ForceRefresh();
					((AnchorLineGenerator)(this)).UpdateMaterialProperties();
					return;
				}
			IL_0056:
				goto __obf_state_80_1;
			IL_0074:
				goto __obf_state_80_2;


		}

		private void GetAllAnchor()
		{
			int num = 3;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null) ? 4 : 2);
					break;
				case 1:
					transform = ((GameObject)(effectTarget)).transform;
					goto IL_0022;
				default:
					anchorsB.Clear();
					transform = ((Transform)(((Transform)(((Transform)(((UnityEngine.Component)(this)).transform)).parent)).parent)).parent;
					if ((UnityEngine.Object)(effectTarget) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0022;
				case 4:
					UnityEngine.Debug.LogError(("当前对象必须位于VFX_root层级下"));
					return;
				case 2:
					{
						List<Transform> list = ((IEnumerable<Transform>)(((GameObject)(((UnityEngine.Component)(((Transform)(transform)).parent)).gameObject)).GetComponentsInChildren<Transform>())).ToList();
						anchorA = list.Find((Transform x) => ((UnityEngine.Object)(x)).name == anchorAName);
						((AnchorLineGenerator)(this)).AddAnchorIfFound((List<Transform>)(list), (string)(anchorB1Name));
						((AnchorLineGenerator)(this)).AddAnchorIfFound((List<Transform>)(list), (string)(anchorB2Name));
						((AnchorLineGenerator)(this)).AddAnchorIfFound((List<Transform>)(list), (string)(anchorB3Name));
						((AnchorLineGenerator)(this)).AddAnchorIfFound((List<Transform>)(list), (string)(anchorB4Name));
						((AnchorLineGenerator)(this)).InitializeLines();
						((AnchorLineGenerator)(this)).ForceRefresh();
						return;
					}
					IL_0022:
					num = 0;
					break;
				}
			}
		}

		private void AddAnchorIfFound(List<Transform> allChildren, string childName)
		{
			int num = 2;
			Transform transform = default;
			<>c__DisplayClass44_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					anchorsB.Add(transform);
					return;
				case 0:
					Log.LogWarning((string)("未找到锚点对象: " + obj.childName));
					return;
				}
				obj = new <>c__DisplayClass44_0();
				obj.childName = childName;
				transform = allChildren.Find(obj.<AddAnchorIfFound>b__0);
				num = ((!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null)) ? 0 : 1);
			}
		}

		private void SyncLineRendererCount()
		{
			while (true)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 1:
						if (lineRenderers.Count <= anchorsB.Count)
						{
							goto IL_0081;
						}
						num = 3;
						continue;
					case 4:
						((AnchorLineGenerator)(this)).CreateLineRenderer();
						goto IL_0081;
					case 2:
						num = ((lineRenderers.Count < anchorsB.Count) ? 4 : 0);
						continue;
					case 0:
						{
							((AnchorLineGenerator)(this)).ResizePositionLists();
							return;
						}
						IL_0081:
						num = 2;
						continue;
					}
					break;
				}
				((AnchorLineGenerator)(this)).DestroyLineRenderer((ExprUtility.Subtract((lineRenderers.Count), (1))));
			}
		}

		private void InitializeLines()
		{
			((AnchorLineGenerator)(this)).SyncLineRendererCount();
			inverseJitterSegments = ExprUtility.Divide((1908845755), (jitterSegments));
			tempPositions = new Vector3[ExprUtility.Add((jitterSegments), (1))];
			((AnchorLineGenerator)(this)).InitializeInstantiatedMaterials();
			((AnchorLineGenerator)(this)).UpdateMaterialProperties();
		}

		private void CreateLineRenderer()
		{
			int num = 1;
			LineRenderer lineRenderer = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					GameObject gameObject = new GameObject($"LineRenderer_{lineRenderers.Count}");
					((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform));
					lineRenderer = ((GameObject)(gameObject)).AddComponent<LineRenderer>();
					((LineRenderer)(lineRenderer)).useWorldSpace = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					((AnchorLineGenerator)(this)).ApplyLineStyle((LineRenderer)(lineRenderer), (Material)(lineMaterial));
					((LineRenderer)(lineRenderer)).positionCount = (jitterSegments + (1));
					lineRenderers.Add(lineRenderer);
					currentPositionsList.Add(new Vector3[jitterSegments + (1)]);
					targetPositionsList.Add(new Vector3[ExprUtility.Add((jitterSegments), (ExprUtility.Xor((-2097817526), (-2097817525))))]);
					if ((UnityEngine.Object)(lineMaterial) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				}
				case 0:
				{
					Material material = new Material(lineMaterial);
					lineMaterials.Add(material);
					((Renderer)(lineRenderer)).sharedMaterial = (Material)(material);
					return;
				}
				}
				num = 0;
			}
		}

		private void DestroyLineRenderer(int index)
		{
						goto __obf_state_81_default;
			__obf_state_81_8:
				lineRenderers.RemoveAt(index);
				if (index < lineMaterials.Count)
				{
					goto __obf_state_81_6;
				}
				goto IL_0045;
			__obf_state_81_10:
				currentPositionsList.RemoveAt(index);
				goto IL_003d;
			__obf_state_81_6:
				if ((UnityEngine.Object)(lineMaterials[index]) != (UnityEngine.Object)(null))
				{
					goto __obf_state_81_3;
				}
				goto IL_0045;
			__obf_state_81_9:
				UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(lineRenderers[index])).gameObject));
				goto IL_0055;
			__obf_state_81_1:
				if (index < lineRenderers.Count)
				{
					goto __obf_state_81_5;
				}
				return;
			__obf_state_81_3:
				UnityEngine.Object.Destroy((UnityEngine.Object)(lineMaterials[index]));
				lineMaterials.RemoveAt(index);
				goto IL_0045;
			__obf_state_81_4:
				if (index < currentPositionsList.Count)
				{
					goto __obf_state_81_10;
				}
				goto IL_003d;
			__obf_state_81_2:
				targetPositionsList.RemoveAt(index);
				return;
			__obf_state_81_5:
				if ((UnityEngine.Object)(lineRenderers[index]) != (UnityEngine.Object)(null))
				{
					goto __obf_state_81_9;
				}
				goto IL_0055;
			__obf_state_81_7:
				if (index < targetPositionsList.Count)
				{
					goto __obf_state_81_2;
				}
				return;
			__obf_state_81_default:
				{
					if (index >= 0)
					{
						goto __obf_state_81_1;
					}
					return;
				}
			IL_0045:
				goto __obf_state_81_4;
			IL_003d:
				goto __obf_state_81_7;
			IL_0055:
				goto __obf_state_81_8;


		}

		private void ClearAllLineRenderers()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((AnchorLineGenerator)(this)).DestroyLineRenderer((num2));
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0022;
				case 1:
					((AnchorLineGenerator)(this)).ClearInstantiatedMaterials();
					if ((UnityEngine.Object)(intermediateLineMaterial) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				default:
					num2 = ExprUtility.Subtract((lineRenderers.Count), (1));
					goto IL_0022;
				case 3:
					UnityEngine.Object.Destroy((UnityEngine.Object)(intermediateLineMaterial));
					intermediateLineMaterial = null;
					return;
				case 2:
					{
						num = ((num2 >= 0) ? 0 : 1);
						break;
					}
					IL_0022:
					num = 2;
					break;
				}
			}
		}

		private void ClearInstantiatedMaterials()
		{
			switch (0)
			{
			}
			List<Material>.Enumerator enumerator = lineMaterials.GetEnumerator();
			try
			{
				Material current = default;
				while (true)
				{
					IL_0044:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (!enumerator.MoveNext())
							{
								goto end_IL_002e;
							}
							num = 0;
							continue;
						default:
							current = enumerator.Current;
							if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
							{
								num = 2;
								continue;
							}
							break;
						case 2:
							UnityEngine.Object.Destroy((UnityEngine.Object)(current));
							break;
						}
						goto IL_0044;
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
			lineMaterials.Clear();
		}

		private void ResizePositionLists()
		{
			while (true)
			{
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 5:
						if (currentPositionsList.Count <= 0)
						{
							goto IL_0063;
						}
						num = 3;
						continue;
					case 6:
						currentPositionsList.Add(new Vector3[jitterSegments + (1)]);
						goto IL_0063;
					case 1:
						if (targetPositionsList.Count < anchorsB.Count)
						{
							num = 0;
							continue;
						}
						return;
					case 7:
						if (currentPositionsList.Count > anchorsB.Count)
						{
							num = 5;
							continue;
						}
						goto IL_0063;
					case 9:
						if (targetPositionsList.Count > 0)
						{
							num = 8;
							continue;
						}
						goto IL_018f;
					case 0:
						targetPositionsList.Add(new Vector3[jitterSegments + (1)]);
						goto IL_018f;
					case 2:
						if (targetPositionsList.Count > anchorsB.Count)
						{
							num = 9;
							continue;
						}
						goto IL_018f;
					case 8:
						targetPositionsList.RemoveAt(targetPositionsList.Count - ExprUtility.Xor((-2097817526), (-2097817525)));
						goto IL_007b;
					case 4:
						{
							if (currentPositionsList.Count < anchorsB.Count)
							{
								num = 6;
								continue;
							}
							goto IL_007b;
						}
						IL_007b:
						num = 2;
						continue;
						IL_0063:
						num = 4;
						continue;
						IL_018f:
						num = 1;
						continue;
					}
					break;
				}
				currentPositionsList.RemoveAt(ExprUtility.Subtract((currentPositionsList.Count), (1)));
			}
		}

		private void InitializeInstantiatedMaterials()
		{
			Material material = default;
			while (true)
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 6:
						if ((UnityEngine.Object)(intermediateToALineMaterial) != (UnityEngine.Object)(null))
						{
							num = 2;
							continue;
						}
						return;
					default:
						if ((UnityEngine.Object)(lineMaterial) != (UnityEngine.Object)(null))
						{
							num = 0;
							continue;
						}
						break;
					case 2:
						if ((UnityEngine.Object)(intermediateLineMaterial) == (UnityEngine.Object)(null))
						{
							num = 1;
							continue;
						}
						return;
					case 1:
						intermediateLineMaterial = new Material(intermediateToALineMaterial);
						return;
					case 0:
						material = new Material(lineMaterial);
						lineMaterials.Add(material);
						if ((UnityEngine.Object)(lineRenderers[lineMaterials.Count - (1)]) != (UnityEngine.Object)(null))
						{
							num = 4;
							continue;
						}
						break;
					case 4:
						((Renderer)(lineRenderers[ExprUtility.Subtract((lineMaterials.Count), (1))])).sharedMaterial = (Material)(material);
						break;
					case 3:
						num = ((lineMaterials.Count < lineRenderers.Count) ? 5 : 6);
						continue;
					}
					break;
				}
			}
		}

		private void UpdateMaterialProperties()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Renderer)(intermediateToALine)).sharedMaterial = (Material)(intermediateLineMaterial);
					return;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01ec;
				case 1:
					if ((UnityEngine.Object)(lineRenderers[num2]) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_0061;
				case 9:
					if ((UnityEngine.Object)(intermediateToALine) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				case 4:
					((Material)(lineMaterials[num2])).SetFloat((string)("_AlphaCtrl"), (alpha));
					if ((UnityEngine.Object)(((Renderer)(lineRenderers[num2])).sharedMaterial) != (UnityEngine.Object)(lineMaterials[num2]))
					{
						num = 8;
						break;
					}
					goto IL_0061;
				case 2:
					num = ((num2 < lineRenderers.Count) ? 1 : 9);
					break;
				case 7:
					((Material)(intermediateLineMaterial)).SetFloat((string)("_AlphaCtrl"), (alpha));
					if ((UnityEngine.Object)(((Renderer)(intermediateToALine)).sharedMaterial) != (UnityEngine.Object)(intermediateLineMaterial))
					{
						num = 0;
						break;
					}
					return;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01ec;
				case 10:
					if ((UnityEngine.Object)(lineMaterials[num2]) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0061;
				case 11:
					if (num2 < lineMaterials.Count)
					{
						num = 10;
						break;
					}
					goto IL_0061;
				case 8:
					((Renderer)(lineRenderers[num2])).sharedMaterial = (Material)(lineMaterials[num2]);
					goto IL_0061;
				case 5:
					{
						if ((UnityEngine.Object)(intermediateLineMaterial) != (UnityEngine.Object)(null))
						{
							num = 7;
							break;
						}
						return;
					}
					IL_01ec:
					num = 2;
					break;
					IL_0061:
					num = 6;
					break;
				}
			}
		}

		private unsafe void CalculateCenterAndIntermediate()
		{
			int num = 0;
			Transform current = default;
			Vector3 vector5 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (anchorsB.Count == 0)
					{
						return;
					}
					num = 2;
					break;
				default:
					if ((UnityEngine.Object)(anchorA) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 2:
				{
					Vector3 vector = Vector3.zero;
					int num2 = 0;
					List<Transform>.Enumerator enumerator = anchorsB.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00fb:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									vector = (vector) + (((Transform)(current)).position);
									num2 += 1;
									break;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_0088;
								default:
									current = enumerator.Current;
									if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
									{
										num = 1;
										continue;
									}
									break;
								}
								goto IL_00fb;
								continue;
								end_IL_0088:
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
					num = 3;
					while (true)
					{
						Vector3 vector2;
						switch (num)
						{
						case 7:
							vector = vector5;
							distTA = Vector3.Distance((vector), (((Transform)(anchorA)).position));
							num = ((distTA <= minDistance) ? 0 : 5);
							break;
						case 5:
							num = ((!(distTA >= maxDistance)) ? 6 : 1);
							break;
						case 2:
							vector2 = (vector) / (num2);
							goto IL_02b0;
						default:
							num = ((num2 <= 0) ? 4 : 2);
							break;
						case 1:
						{
							jitterLerp = 1913848805;
							Vector3 vector3 = (((Transform)(anchorA)).position) - (vector);
							Vector3 vector4 = ((Vector3*)((nint)(&vector3)))->normalized;
							intermediatePoint = (vector) + ((vector4) * (maxDistance));
							return;
						}
						case 0:
							jitterLerp = 1908845755;
							intermediatePoint = null;
							return;
						case 4:
							vector2 = ((Transform)(anchorA)).position;
							goto IL_02b0;
						case 6:
							{
								jitterLerp = 1908845755 - (distTA - minDistance) / ExprUtility.Subtract((maxDistance), (minDistance));
								intermediatePoint = null;
								return;
							}
							IL_02b0:
							vector5 = vector2;
							num = 7;
							break;
						}
					}
				}
				}
			}
		}

		private void CalculateTargetPositions(int idx, Vector3 targetPos)
		{
			Vector3 vector = default;
			int num2 = default;
						goto __obf_state_82_default;
			__obf_state_82_default:
				if (idx < ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_82_1;
			__obf_state_82_1:
				if (idx >= anchorsB.Count)
				{
					return;
				}
				goto __obf_state_82_4;
			__obf_state_82_3:
				vector = ((Transform)(anchorsB[idx])).position;
				num2 = 0;
				goto IL_004b;
			__obf_state_82_0:
				{
					float num3 = (float)num2 * inverseJitterSegments;
					targetPositionsList[idx][num2] = Vector3.Lerp((vector), (targetPos), (num3));
					num2 += 1;
					goto IL_004b;
				}
			__obf_state_82_4:
				if ((UnityEngine.Object)(anchorsB[idx]) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_82_3;
			__obf_state_82_5:
				{
					if (num2 <= jitterSegments)
					{
						goto __obf_state_82_0;
					}
					return;
				}
			IL_004b:
				goto __obf_state_82_5;


		}

		private unsafe void ApplyJitterOffset(int idx)
		{
			int num = 8;
			int num3 = default;
			Vector3 vector5 = default;
			Vector3 vector2 = default;
			float num7 = default;
			float num6 = default;
			float num10 = default;
			float num5 = default;
			while (true)
			{
				float num8;
				Vector3 vector;
				switch (num)
				{
				case 4:
					if (num3 > jitterSegments)
					{
						return;
					}
					num = 7;
					continue;
				case 1:
				{
					Vector3 vector4 = (vector5) - (((Transform)(anchorsB[idx])).position);
					((Vector3*)((nint)(&vector4)))->Normalize();
					Vector3 vector6 = Vector3.Cross((vector4), (jitterNormal));
					vector2 = ((Vector3*)((nint)(&vector6)))->normalized;
					num7 = ExprUtility.Multiply((jitterIntensity), (jitterLerp));
					num3 = 0;
					goto IL_0049;
				}
				case 0:
					if (num3 != jitterSegments)
					{
						num8 = num6;
						break;
					}
					goto IL_0040;
				case 3:
				{
					Vector3? vector3 = intermediatePoint;
					if (!vector3.HasValue)
					{
						num = 2;
						continue;
					}
					vector = vector3.GetValueOrDefault();
					goto IL_0273;
				}
				case 5:
				{
					float num9 = num10;
					currentPositionsList[idx][num3] = (targetPositionsList[idx][num3]) + (((vector2) * (num5)) * (num9));
					num3 += 1;
					goto IL_0049;
				}
				case 2:
					vector = ((Transform)(anchorA)).position;
					goto IL_0273;
				case 6:
					num8 = num6 * 1671585825;
					break;
				default:
					if ((UnityEngine.Object)(anchorsB[idx]) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					continue;
				case 7:
					{
						float num2 = (float)num3 * inverseJitterSegments;
						float num4 = ExprUtility.Multiply((ExprUtility.Multiply((Time.time), (jitterFrequency))), (((AnimationCurve)(jitterFrequencyCurve)).Evaluate((num2)))) + (float)num3;
						num5 = ExprUtility.Subtract((Mathf.PerlinNoise((num4), (num4)) * -1492999995), (1908845755));
						num6 = num7 * ((AnimationCurve)(jitterIntensityCurve)).Evaluate((num2));
						if (num3 != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0040;
					}
					IL_0040:
					num = 6;
					continue;
					IL_0049:
					num = 4;
					continue;
					IL_0273:
					vector5 = vector;
					num = 1;
					continue;
				}
				num10 = num8;
				num = 5;
			}
		}

		private void ApplyLineStyle(LineRenderer lr, Material mat)
		{
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(lr) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((LineRenderer)(lr)).startWidth = (lineWidth);
					((LineRenderer)(lr)).endWidth = (lineWidth);
					((LineRenderer)(lr)).startColor = (startColor);
					((LineRenderer)(lr)).endColor = (endColor);
					return;
				}
				num = 0;
			}
		}

		private void UpdateLineStyle()
		{
			switch (0)
			{
			default:
			{
				List<LineRenderer>.Enumerator enumerator = lineRenderers.GetEnumerator();
				int num;
				try
				{
					LineRenderer current = default;
					while (true)
					{
						IL_0095:
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								((LineRenderer)(current)).startWidth = (lineWidth);
								((LineRenderer)(current)).endWidth = (lineWidth);
								((LineRenderer)(current)).startColor = (startColor);
								((LineRenderer)(current)).endColor = (endColor);
								break;
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_002e;
								}
								num = 1;
								continue;
							default:
								current = enumerator.Current;
								if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
								{
									num = 0;
									continue;
								}
								break;
							}
							goto IL_0095;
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
				num = 0;
								goto __obf_state_83_1;
				__obf_state_83_1:
					((LineRenderer)(intermediateToALine)).startWidth = (lineWidth);
					((LineRenderer)(intermediateToALine)).endWidth = (lineWidth);
					((LineRenderer)(intermediateToALine)).startColor = (startColor);
					((LineRenderer)(intermediateToALine)).endColor = (endColor);
					return;
				__obf_state_83_default:
					if ((UnityEngine.Object)(intermediateToALine) != (UnityEngine.Object)(null))
					{
						goto __obf_state_83_1;
					}
					return;


			}
			}
		}

		public void ForceRefresh()
		{
			int num = 7;
			AnchorLineGenerator anchorLineGenerator2 = default;
			int num4 = default;
			int num2 = default;
			AnchorLineGenerator anchorLineGenerator3 = default;
			int num5 = default;
			Vector3 vector2 = default;
			while (true)
			{
				AnchorLineGenerator anchorLineGenerator;
				int num3;
				Vector3 vector;
				switch (num)
				{
				case 4:
					anchorLineGenerator = anchorLineGenerator2;
					num3 = num4;
					vector = ((Transform)(anchorA)).position;
					goto IL_01b9;
				case 2:
					if (!(UnityEngine.Object)(anchorsB[num2]) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_017e;
				case 5:
					anchorLineGenerator = anchorLineGenerator2;
					num3 = num4;
					vector = Vector3.zero;
					goto IL_01b9;
				case 8:
					num = ((num2 < anchorsB.Count) ? 2 : 9);
					break;
				case 6:
				{
					int num6 = num2;
					if (!(UnityEngine.Object)(anchorA) != (UnityEngine.Object)(null))
					{
						num4 = num6;
						anchorLineGenerator2 = this;
						num = 5;
					}
					else
					{
						num4 = num6;
						anchorLineGenerator2 = this;
						num = 4;
					}
					break;
				}
				default:
					((AnchorLineGenerator)(this)).SyncLineRendererCount();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0189;
				case 0:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0189;
				case 3:
					((AnchorLineGenerator)(anchorLineGenerator3)).CalculateTargetPositions((num5), (vector2));
					if (num2 < lineRenderers.Count)
					{
						num = 1;
						break;
					}
					goto IL_017e;
				case 1:
					if ((UnityEngine.Object)(lineRenderers[num2]) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_017e;
				case 10:
					((LineRenderer)(lineRenderers[num2])).SetPositions((targetPositionsList[num2]));
					goto IL_017e;
				case 9:
					{
						((AnchorLineGenerator)(this)).UpdateMaterialProperties();
						return;
					}
					IL_0189:
					num = 8;
					break;
					IL_01b9:
					vector2 = vector;
					num5 = num3;
					anchorLineGenerator3 = anchorLineGenerator;
					num = 3;
					break;
					IL_017e:
					num = 0;
					break;
				}
			}
		}

		private void UpdateLinePosition()
		{
			int num = 9;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					((AnchorLineGenerator)(this)).CalculateCenterAndIntermediate();
					num = (intermediatePoint.HasValue ? 13 : 15);
					break;
				case 12:
					((AnchorLineGenerator)(this)).ApplyJitterOffset((num3));
					((LineRenderer)(lineRenderers[num3])).SetPositions((currentPositionsList[num3]));
					goto IL_00cd;
				case 14:
					((AnchorLineGenerator)(this)).CalculateTargetPositions((num2), (intermediatePoint.Value));
					((LineRenderer)(lineRenderers[num2])).SetPositions((targetPositionsList[num2]));
					goto IL_01d6;
				case 2:
					num = ((num2 >= anchorsB.Count) ? 11 : 17);
					break;
				case 8:
					if (anchorsB.Count == 0)
					{
						return;
					}
					num = 5;
					break;
				case 18:
					if (jitterLerp > 1913848805)
					{
						num = 12;
						break;
					}
					goto IL_02e9;
				case 17:
					if (!(UnityEngine.Object)(anchorsB[num2]) == (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					goto IL_01d6;
				case 5:
					if (lineRenderers.Count == 0)
					{
						return;
					}
					num = 7;
					break;
				case 1:
					if (!(UnityEngine.Object)(anchorsB[num3]) == (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_00cd;
				case 11:
					((AnchorLineGenerator)(this)).DrawIntermediateToALine();
					return;
				case 3:
					((LineRenderer)(lineRenderers[num3])).SetPositions((targetPositionsList[num3]));
					goto IL_00cd;
				case 4:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0140;
				case 10:
					((AnchorLineGenerator)(this)).CalculateTargetPositions((num3), (((Transform)(anchorA)).position));
					if (enableJitter)
					{
						num = 18;
						break;
					}
					goto IL_02e9;
				case 16:
					num = ((num3 >= anchorsB.Count) ? 6 : 1);
					break;
				case 15:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0140;
				case 0:
					num2 += 1;
					goto IL_015d;
				case 13:
					num2 = 0;
					goto IL_015d;
				default:
					if (!(UnityEngine.Object)(anchorA) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					return;
				case 6:
					{
						((AnchorLineGenerator)(this)).RemoveIntermediateToALine();
						return;
					}
					IL_02e9:
					num = 3;
					break;
					IL_015d:
					num = 2;
					break;
					IL_0140:
					num = 16;
					break;
					IL_00cd:
					num = 4;
					break;
					IL_01d6:
					num = 0;
					break;
				}
			}
		}

		private void DrawIntermediateToALine()
		{
						goto __obf_state_84_default;
			__obf_state_84_5:
				intermediateLineMaterial = new Material(intermediateToALineMaterial);
				((Renderer)(intermediateToALine)).sharedMaterial = (Material)(intermediateLineMaterial);
				goto IL_0082;
			__obf_state_84_3:
				if ((UnityEngine.Object)(anchorA) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_84_1;
			__obf_state_84_default:
				if (intermediatePoint.HasValue)
				{
					goto __obf_state_84_3;
				}
				return;
			__obf_state_84_2:
				{
					GameObject gameObject = new GameObject("IntermediateToALine");
					((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform));
					intermediateToALine = ((GameObject)(gameObject)).AddComponent<LineRenderer>();
					((LineRenderer)(intermediateToALine)).useWorldSpace = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					((AnchorLineGenerator)(this)).ApplyLineStyle((LineRenderer)(intermediateToALine), (Material)(intermediateToALineMaterial));
					((LineRenderer)(intermediateToALine)).positionCount = (2);
					if ((UnityEngine.Object)(intermediateToALineMaterial) != (UnityEngine.Object)(null))
					{
						goto __obf_state_84_5;
					}
					goto IL_0082;
				}
			__obf_state_84_1:
				if ((UnityEngine.Object)(intermediateToALine) == (UnityEngine.Object)(null))
				{
					goto __obf_state_84_2;
				}
				goto IL_0082;
			__obf_state_84_0:
				{
					tempPositions[ExprUtility.Multiply((-1691519837), (0))] = intermediatePoint.Value;
					tempPositions[ExprUtility.Xor((-2097817526), (-2097817525))] = ((Transform)(anchorA)).position;
					((LineRenderer)(intermediateToALine)).SetPositions((tempPositions));
					((Renderer)(intermediateToALine)).enabled = (((byte)(1))) != 0;
					return;
				}
			IL_0082:
				goto __obf_state_84_0;


		}

		private void RemoveIntermediateToALine()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Renderer)(intermediateToALine)).enabled = (((byte)(0))) != 0;
					return;
				}
				if ((UnityEngine.Object)(intermediateToALine) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}
	}
}
