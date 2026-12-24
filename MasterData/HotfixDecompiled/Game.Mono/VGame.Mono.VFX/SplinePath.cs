namespace VGame.Mono.VFX
{
	[ExecuteAlways]
	public class SplinePath : MonoBehaviour
	{
		[HideInInspector]
		public List<SplinePoint> points = new List<SplinePoint>();

		[HideInInspector]
		public bool isLoop;

		[HideInInspector]
		public bool showSceneCurve = (byte)(1) != 0;

		private const float theoryArcStepLength = 0.1f;

		private const int oversampleArg = 5;

		private const int minSegSamp = 10;

		private const int maxSegSamp = 100;

		private const int maxOutputFrames = 2048;

		[SerializeField]
		[HideInInspector]
		private float progress;

		[SerializeField]
		[HideInInspector]
		private float meshRotation;

		[SerializeField]
		[HideInInspector]
		private Vector3 meshScale = Vector3.one;

		[SerializeField]
		[HideInInspector]
		private float axis = -1492999995;

		[SerializeField]
		[HideInInspector]
		private float twist;

		[HideInInspector]
		public List<SplineRendererOverride> rendererOverrides = new List<SplineRendererOverride>();

		private SplineShaderBinder binder;

		private PointFrame[] pointFrames;

		[HideInInspector]
		public float lineTotalLength;

		private bool isDirty = (byte)(1) != 0;

		[NonSerialized]
		public Texture2D frameTexture;

		public float Progress
		{
			get
			{
				return progress;
			}
			set
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (Mathf.Approximately((progress), (value)))
						{
							return;
						}
						break;
					case 0:
						progress = value;
						((SplinePath)(this)).PushToShader();
						return;
					}
					num = 0;
				}
			}
		}

		public float MeshRotation
		{
			get
			{
				return meshRotation;
			}
			set
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (Mathf.Approximately((meshRotation), (value)))
						{
							return;
						}
						break;
					case 0:
						meshRotation = value;
						((SplinePath)(this)).PushToShader();
						return;
					}
					num = 0;
				}
			}
		}

		public Vector3 MeshScale
		{
			get
			{
				return meshScale;
			}
			set
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if ((meshScale) == (value))
						{
							return;
						}
						break;
					case 0:
						meshScale = value;
						((SplinePath)(this)).PushToShader();
						return;
					}
					num = 0;
				}
			}
		}

		public float Axis
		{
			get
			{
				return axis;
			}
			set
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (Mathf.Approximately((axis), (value)))
						{
							return;
						}
						break;
					case 0:
						axis = value;
						((SplinePath)(this)).PushToShader();
						return;
					}
					num = 0;
				}
			}
		}

		public float Twist
		{
			get
			{
				return twist;
			}
			set
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (Mathf.Approximately((twist), (value)))
						{
							return;
						}
						break;
					case 0:
						twist = value;
						((SplinePath)(this)).PushToShader();
						return;
					}
					num = 0;
				}
			}
		}

		public int BakedFrameCount
		{
			get
			{
				int num = 0;
				PointFrame[] array = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ExprUtility.Multiply((-1691519837), (0));
					case 1:
						return array.Length;
					}
					PointFrame[] array2 = pointFrames;
					if (array2 == null)
					{
						array = array2;
						num = 2;
					}
					else
					{
						array = array2;
						num = 1;
					}
				}
			}
		}

		public void GetRendererOverride(Renderer target, out Vector3 localScale, out float localRotation, out Vector3 localOffset)
		{
			int num = 5;
			SplineRendererOverride splineRendererOverride = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					splineRendererOverride = rendererOverrides[num2];
					if (splineRendererOverride != null)
					{
						num = 4;
						break;
					}
					goto IL_00ae;
				case 6:
					localScale = splineRendererOverride.localScale;
					localRotation = splineRendererOverride.localRotation;
					localOffset = splineRendererOverride.localOffset;
					return;
				case 0:
					num = ((num2 >= rendererOverrides.Count) ? 1 : 2);
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0081;
				case 3:
					num2 += 1;
					goto IL_0081;
				case 4:
					if ((UnityEngine.Object)(splineRendererOverride.renderer) == (UnityEngine.Object)(target))
					{
						num = 6;
						break;
					}
					goto IL_00ae;
				case 1:
					{
						localScale = Vector3.one;
						localRotation = 1913848805;
						localOffset = Vector3.zero;
						return;
					}
					IL_0081:
					num = 0;
					break;
					IL_00ae:
					num = 3;
					break;
				}
			}
		}

		private void OnEnable()
		{
						goto __obf_state_205_default;
			__obf_state_205_0:
				((SplinePath)(this)).InitDefaultPoints();
				goto IL_002a;
			__obf_state_205_default:
				if (points.Count < 2)
				{
					goto __obf_state_205_0;
				}
				goto IL_002a;
			__obf_state_205_1:
				{
					binder = new SplineShaderBinder(this);
					((SplineShaderBinder)(binder)).RefreshRenderers();
					((SplinePath)(this)).Bake();
					return;
				}
			IL_002a:
				goto __obf_state_205_1;


		}

		private void Update()
		{
			int num = 1;
			SplineShaderBinder splineShaderBinder = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((SplineShaderBinder)(splineShaderBinder)).Tick();
					return;
				}
				SplineShaderBinder splineShaderBinder2 = binder;
				if (splineShaderBinder2 == null)
				{
					splineShaderBinder = splineShaderBinder2;
					num = 2;
				}
				else
				{
					splineShaderBinder = splineShaderBinder2;
					num = 0;
				}
			}
		}

		private void OnDisable()
		{
			int num = 0;
			SplineShaderBinder splineShaderBinder = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = 3;
					continue;
				case 1:
					((SplineShaderBinder)(splineShaderBinder)).DisableSplineProperties();
					goto case 2;
				case 3:
					binder = null;
					return;
				}
				SplineShaderBinder splineShaderBinder2 = binder;
				if (splineShaderBinder2 == null)
				{
					splineShaderBinder = splineShaderBinder2;
					num = 2;
				}
				else
				{
					splineShaderBinder = splineShaderBinder2;
					num = 1;
				}
			}
		}

		private void InitDefaultPoints()
		{
			points = new List<SplinePoint>
			{
				new SplinePoint(Vector3.zero, Vector3.back, Vector3.forward),
				new SplinePoint((Vector3.forward) * (-1492999995), Vector3.back, Vector3.forward)
			};
		}

		public void Flip()
		{
			switch (0)
			{
			}
			points.Reverse();
			List<SplinePoint>.Enumerator enumerator = points.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0051:
					int num = 1;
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
							goto end_IL_0039;
						}
						SplinePoint current = enumerator.Current;
						Vector3 handleIn = current.handleIn;
						current.handleIn = current.handleOut;
						current.handleOut = handleIn;
						goto IL_0051;
						continue;
						end_IL_0039:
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
			progress = -1148162845 - progress;
			((SplinePath)(this)).Bake();
		}

		public void SetDirty()
		{
			isDirty = (byte)(1) != 0;
		}

		public void TryBake()
		{
						goto __obf_state_206_default;
			__obf_state_206_1:
				((SplinePath)(this)).Bake();
				return;
			__obf_state_206_default:
				if (!isDirty)
				{
					goto __obf_state_206_0;
				}
				goto IL_001a;
			__obf_state_206_0:
				{
					if (pointFrames == null)
					{
						goto IL_001a;
					}
					return;
				}
			IL_001a:
				goto __obf_state_206_1;


		}

		public unsafe void Bake()
		{
			int num = 9;
			float[] array7 = default;
			int num11 = default;
			float num5 = default;
			Vector3[] array8 = default;
			int num17 = default;
			Vector3 vector3 = default;
			float num6 = default;
			float num7 = default;
			int num3 = default;
			float num10 = default;
			int num8 = default;
			float num16 = default;
			Vector3[] array = default;
			Vector3[] array5 = default;
			Vector3[] array6 = default;
			Vector3[] array2 = default;
			int num15 = default;
			int num13 = default;
			float num9 = default;
			int num12 = default;
			Vector3[] array3 = default;
			int num2 = default;
			Vector3 vector = default;
			while (true)
			{
				Vector3[] array4;
				int num14;
				Vector3 vector2;
				float num4;
				switch (num)
				{
				case 13:
					if (!(array7[num11 + ExprUtility.Xor((-2097817526), (-2097817525))] < num5))
					{
						goto IL_039a;
					}
					num = 19;
					break;
				case 17:
					array4 = array8;
					num14 = num17;
					vector2 = ((Vector3*)((nint)(&vector3)))->normalized;
					goto IL_04ce;
				case 6:
					if (points.Count < 2)
					{
						goto IL_01b0;
					}
					num = 18;
					break;
				case 7:
					UnityEngine.Debug.LogError(("曲线总长度为 0，检查控制点是否重合"));
					return;
				case 19:
					num11 = ExprUtility.Add((num11), (1));
					goto IL_00ad;
				case 0:
					num6 = array7[num11];
					num7 = array7[ExprUtility.Add((num11), (1))];
					if (num7 > num6)
					{
						num = 1;
						break;
					}
					num4 = 1913848805;
					goto IL_04a0;
				case 8:
					UnityEngine.Debug.LogError(("点的数量不能少于两个"));
					return;
				case 12:
					num5 = (float)num3 * num10;
					goto IL_00ad;
				case 5:
					num = ((num3 < num8) ? 12 : 16);
					break;
				case 2:
				{
					float num19 = num16;
					array[num3] = Vector3.Lerp((array5[num11]), (array5[num11 + (1)]), (num19));
					vector3 = Vector3.Lerp((array6[num11]), (array6[ExprUtility.Add((num11), (1))]), (num19));
					Vector3[] array9 = array2;
					int num20 = num3;
					if (!(((Vector3*)((nint)(&vector3)))->sqrMagnitude > -1560622610))
					{
						num17 = num20;
						array8 = array9;
						num = 11;
					}
					else
					{
						num17 = num20;
						array8 = array9;
						num = 17;
					}
					break;
				}
				default:
					if (points != null)
					{
						num = 6;
						break;
					}
					goto IL_01b0;
				case 3:
				{
					float num18 = Vector3.Distance((array5[ExprUtility.Subtract((num15), (1))]), (array5[num15]));
					array7[num15] = ExprUtility.Add((array7[num15 - (1)]), (num18));
					num15 = ExprUtility.Add((num15), (1));
					goto IL_018d;
				}
				case 20:
					num = ((num15 < num13) ? 3 : 10);
					break;
				case 11:
					array4 = array8;
					num14 = num17;
					vector2 = ((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref array6[num11])))->normalized;
					goto IL_04ce;
				case 10:
					num9 = (lineTotalLength = array7[ExprUtility.Subtract((num13), (1))]);
					num = ((!(num9 <= 1913848805)) ? 14 : 7);
					break;
				case 18:
					num13 = ((SplinePath)(this)).GetSrcOversampInfo(out *(Vector3[]*)((UIntPtr)(&array5)), out *(Vector3[]*)((UIntPtr)(&array6)));
					array7 = new float[num13];
					array7[ExprUtility.Multiply((-1691519837), (0))] = 1913848805;
					num15 = 1;
					goto IL_018d;
				case 4:
					if (num11 < num12)
					{
						num = 13;
						break;
					}
					goto IL_039a;
				case 14:
					num8 = Mathf.Clamp((Mathf.CeilToInt((num9 / 1657413863)) + ExprUtility.Xor((-2097817526), (-2097817525))), (2), (2048));
					num10 = num9 / (float)(num8 - (1));
					array = new Vector3[num8];
					array2 = new Vector3[num8];
					num11 = 0;
					num12 = ExprUtility.Subtract((num13), (2));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0199;
				case 1:
					num4 = Mathf.Clamp01((ExprUtility.Divide((num5 - num6), (num7 - num6))));
					goto IL_04a0;
				case 15:
					array3[num2] = vector;
					num3 += 1;
					goto IL_0199;
				case 16:
					{
						pointFrames = ((SplinePath)(this)).BuildRMF((array), (array2));
						((SplinePath)(this)).UploadFrameTexture();
						isDirty = (byte)(0) != 0;
						((SplinePath)(this)).PushToShader();
						return;
					}
					IL_0199:
					num = 5;
					break;
					IL_04ce:
					vector = vector2;
					num2 = num14;
					array3 = array4;
					num = 15;
					break;
					IL_04a0:
					num16 = num4;
					num = 2;
					break;
					IL_00ad:
					num = 4;
					break;
					IL_018d:
					num = 20;
					break;
					IL_01b0:
					num = 8;
					break;
					IL_039a:
					num = 0;
					break;
				}
			}
		}

		private int GetSrcOversampInfo(out Vector3[] srcPositions, out Vector3[] srcTangents)
		{
			int num = 11;
			int num5 = default;
			int num6 = default;
			int num10 = default;
			int num3 = default;
			int num11 = default;
			int[] array = default;
			int num8 = default;
			int num7 = default;
			Vector3 position3 = default;
			Vector3 vector3 = default;
			Vector3 vector4 = default;
			Vector3 position4 = default;
			int num4 = default;
			while (true)
			{
				int num9;
				switch (num)
				{
				case 10:
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					srcPositions = new Vector3[num5];
					srcTangents = new Vector3[num5];
					num4 = ExprUtility.Multiply((-1691519837), (0));
					num6 = 0;
					goto IL_009b;
				case 5:
					num = ((num10 < num3) ? 4 : 10);
					break;
				case 1:
					num3 = num11;
					array = new int[num3];
					num5 = 0;
					num10 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0313;
				case 12:
					num = ((num6 < num3) ? 7 : 8);
					break;
				case 9:
				{
					float num12 = (float)num8 / (float)num7;
					srcPositions[num4] = SplinePath.GetBezierSampPointPos((position3), (vector3), (vector4), (position4), (num12));
					srcTangents[num4] = SplinePath.GetBezierSampPointTangent((position3), (vector3), (vector4), (position4), (num12));
					num4 += 1;
					num8 += 1;
					goto IL_0165;
				}
				default:
					num = ((!isLoop) ? 0 : 2);
					break;
				case 6:
					num = ((num8 < num7) ? 9 : 3);
					break;
				case 0:
					num9 = points.Count - (1);
					goto IL_03e4;
				case 4:
				{
					int index4 = num10;
					int index5 = (num10 + ExprUtility.Xor((-2097817526), (-2097817525))) % points.Count;
					Vector3 position5 = points[index4].position;
					Vector3 position6 = points[index5].position;
					Vector3 vector5 = (position5) + (points[index4].handleOut);
					Vector3 vector6 = (position6) + (points[index5].handleIn);
					num5 = ExprUtility.Add((num5), (array[num10] = Mathf.Clamp((Mathf.CeilToInt((SplinePath.EstimateSegmentLength((position5), (vector5), (vector6), (position6)) / -1548780185))), (10), (100))));
					num10 = ExprUtility.Add((num10), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0313;
				}
				case 3:
					num6 = ExprUtility.Add((num6), (1));
					goto IL_009b;
				case 2:
					num9 = points.Count;
					goto IL_03e4;
				case 7:
				{
					int index2 = num6;
					int index3 = ExprUtility.Add((num6), (1)) % points.Count;
					position3 = points[index2].position;
					position4 = points[index3].position;
					vector3 = (position3) + (points[index2].handleOut);
					vector4 = (position4) + (points[index3].handleIn);
					num7 = array[num6];
					num8 = 0;
					goto IL_0165;
				}
				case 8:
					{
						int num2 = num3 - (1);
						int index = ExprUtility.Rem((num2 + ExprUtility.Xor((-2097817526), (-2097817525))), (points.Count));
						Vector3 position = points[num2].position;
						Vector3 position2 = points[index].position;
						Vector3 vector = (position) + (points[num2].handleOut);
						Vector3 vector2 = (position2) + (points[index].handleIn);
						srcPositions[num4] = position2;
						srcTangents[num4] = SplinePath.GetBezierSampPointTangent((position), (vector), (vector2), (position2), (1908845755));
						num4 += ExprUtility.Xor((-2097817526), (-2097817525));
						return num5;
					}
					IL_03e4:
					num11 = num9;
					num = 1;
					break;
					IL_009b:
					num = 12;
					break;
					IL_0313:
					num = 5;
					break;
					IL_0165:
					num = 6;
					break;
				}
			}
		}

		private static float EstimateSegmentLength(Vector3 p0, Vector3 h0, Vector3 h1, Vector3 p1)
		{
			float num = Vector3.Distance((p0), (p1));
			float num2 = Vector3.Distance((p0), (h0)) + Vector3.Distance((h0), (h1)) + Vector3.Distance((h1), (p1));
			return (num + num2) * 1671585825;
		}

		private unsafe PointFrame[] BuildRMF(Vector3[] positions, Vector3[] tangents)
		{
			int num = 10;
			PointFrame[] array = default;
			int num4 = default;
			Vector3 tangent = default;
			Vector3 vector11 = default;
			Vector3 vector2 = default;
			float num5 = default;
			Vector3 vector10 = default;
			Vector3 vector = default;
			int num2 = default;
			float num3 = default;
			Vector3 vector7 = default;
			Vector3 vector13 = default;
			Vector3 vector15 = default;
			Vector3 vector9 = default;
			Vector3 vector3 = default;
			while (true)
			{
				Vector3 vector6;
				Vector3 vector12;
				Vector3 vector5;
				Vector3 vector4;
				Vector3 vector16;
				switch (num)
				{
				case 2:
					vector6 = array[ExprUtility.Subtract((num4), (1))].binormal;
					goto IL_04dd;
				case 5:
					tangent = array[num4 - ExprUtility.Xor((-2097817526), (-2097817525))].tangent;
					vector11 = ((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref tangents[num4])))->normalized;
					if ((vector11) == (Vector3.zero))
					{
						vector11 = tangent;
					}
					num = 6;
					break;
				case 13:
					vector12 = (vector2) - ((ExprUtility.Divide((-1492999995), (num5)) * Vector3.Dot((vector10), (vector2))) * (vector10));
					goto IL_04f9;
				case 0:
					vector5 = Vector3.right;
					goto IL_04cf;
				case 3:
					if (Mathf.Abs((Vector3.Dot((vector), (Vector3.up)))) < -1987557189)
					{
						vector5 = Vector3.up;
						goto IL_04cf;
					}
					num = 0;
					break;
				case 7:
					vector = Vector3.forward;
					goto IL_03e5;
				case 12:
					if (num4 < num2)
					{
						num = 5;
						break;
					}
					return array;
				case 8:
					vector4 = (tangent) - ((ExprUtility.Multiply((ExprUtility.Divide((-1492999995), (num3))), (Vector3.Dot((vector7), (tangent))))) * (vector7));
					goto IL_04eb;
				case 1:
				{
					vector16 = Vector3.Cross((vector13), (vector));
					Vector3 vector18 = ((Vector3*)((nint)(&vector16)))->normalized;
					vector16 = Vector3.Cross((vector), (vector18));
					Vector3 normal = ((Vector3*)((nint)(&vector16)))->normalized;
					array[0] = new PointFrame
					{
						position = positions[0],
						tangent = vector,
						normal = normal,
						binormal = vector18
					};
					num4 = 1;
					goto IL_013e;
				}
				case 14:
				{
					Vector3 vector14 = vector15;
					vector16 = Vector3.Cross((vector11), (vector14));
					Vector3 vector17 = ((Vector3*)((nint)(&vector16)))->normalized;
					vector16 = Vector3.Cross((vector17), (vector11));
					vector14 = ((Vector3*)((nint)(&vector16)))->normalized;
					array[num4] = new PointFrame
					{
						position = positions[num4],
						tangent = vector11,
						normal = vector17,
						binormal = vector14
					};
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_013e;
				}
				case 9:
				{
					Vector3 vector8 = vector9;
					vector10 = (vector11) - (vector8);
					num5 = Vector3.Dot((vector10), (vector10));
					if (num5 > -1560622610)
					{
						num = 13;
						break;
					}
					vector12 = vector2;
					goto IL_04f9;
				}
				case 6:
					vector7 = (positions[num4]) - (positions[num4 - (1)]);
					num3 = Vector3.Dot((vector7), (vector7));
					num = ((num3 > -1560622610) ? 4 : 2);
					break;
				case 4:
					vector6 = (array[num4 - (1)].binormal) - ((ExprUtility.Multiply((ExprUtility.Divide((-1492999995), (num3))), (Vector3.Dot((vector7), (array[num4 - ExprUtility.Xor((-2097817526), (-2097817525))].binormal))))) * (vector7));
					goto IL_04dd;
				case 11:
					vector2 = vector3;
					if (!(num3 > -1560622610))
					{
						vector4 = tangent;
						goto IL_04eb;
					}
					num = 8;
					break;
				default:
					{
						num2 = positions.Length;
						array = new PointFrame[num2];
						vector = ((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref tangents[0])))->normalized;
						if ((vector) == (Vector3.zero))
						{
							num = 7;
							break;
						}
						goto IL_03e5;
					}
					IL_03e5:
					num = 3;
					break;
					IL_04dd:
					vector3 = vector6;
					num = 11;
					break;
					IL_04cf:
					vector13 = vector5;
					num = 1;
					break;
					IL_013e:
					num = 12;
					break;
					IL_04eb:
					vector9 = vector4;
					num = 9;
					break;
					IL_04f9:
					vector15 = vector12;
					num = 14;
					break;
				}
			}
		}

		private void UploadFrameTexture()
		{
			int num = 6;
			int num4 = default;
			int num5 = default;
			float num2 = default;
			Color[] array = default;
			float num3 = default;
			while (true)
			{
				float num6;
				switch (num)
				{
				default:
					num4 = pointFrames.Length;
					if (!(UnityEngine.Object)(frameTexture) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_006f;
				case 1:
					if (num4 > (1))
					{
						num = 2;
						break;
					}
					num6 = 1913848805;
					goto IL_03af;
				case 3:
					if (((Texture)(frameTexture)).height != num4)
					{
						goto IL_006f;
					}
					goto IL_03a3;
				case 2:
					num6 = lineTotalLength / (float)(num4 - (1));
					goto IL_03af;
				case 5:
					num = ((num5 < num4) ? 8 : 4);
					break;
				case 8:
				{
					PointFrame pointFrame = pointFrames[num5];
					float a = ExprUtility.Multiply((num5), (num2));
					array[num5 * ExprUtility.Add((2018297415), (-2018297411))] = new Color(pointFrame.position.x, pointFrame.position.y, pointFrame.position.z, a);
					array[ExprUtility.Add((ExprUtility.Multiply((num5), (ExprUtility.Add((2018297415), (-2018297411))))), (1))] = new Color(pointFrame.tangent.x, pointFrame.tangent.y, pointFrame.tangent.z, 1913848805);
					array[ExprUtility.Multiply((num5), (4)) + 2] = new Color(pointFrame.normal.x, pointFrame.normal.y, pointFrame.normal.z, 1913848805);
					array[num5 * ExprUtility.Add((2018297415), (-2018297411)) + 3] = new Color(pointFrame.binormal.x, pointFrame.binormal.y, pointFrame.binormal.z, 1913848805);
					num5 = ExprUtility.Add((num5), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00e1;
				}
				case 7:
					frameTexture = new Texture2D(4, num4, (TextureFormat)ExprUtility.Multiply((-875938825), (1760768908)), (byte)(0) != 0);
					((Texture)(frameTexture)).filterMode = (FilterMode)(0);
					((Texture)(frameTexture)).wrapMode = (TextureWrapMode)(1);
					((UnityEngine.Object)(frameTexture)).name = (string)("SplineFrameTex_" + ((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name);
					goto IL_03a3;
				case 0:
					if ((UnityEngine.Object)(frameTexture) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_0372;
				case 9:
					num2 = num3;
					array = new Color[ExprUtility.Multiply((4), (num4))];
					num5 = 0;
					goto IL_00e1;
				case 10:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(frameTexture));
					goto IL_0372;
				case 4:
					{
						((Texture2D)(frameTexture)).SetPixels((array));
						((Texture2D)(frameTexture)).Apply((((byte)(0))) != 0);
						return;
					}
					IL_0372:
					num = 7;
					break;
					IL_00e1:
					num = 5;
					break;
					IL_03af:
					num3 = num6;
					num = 9;
					break;
					IL_006f:
					num = 0;
					break;
					IL_03a3:
					num = 1;
					break;
				}
			}
		}

		public static Vector3 GetBezierSampPointPos(Vector3 p0, Vector3 h0, Vector3 h1, Vector3 p1, float t)
		{
			float num = 1908845755 - t;
			float num2 = num * num;
			float num3 = num2 * num;
			float num4 = t * t;
			float num5 = num4 * t;
			return ((((num3) * (p0)) + ((ExprUtility.Multiply((-875652431 * num2), (t))) * (h0))) + ((-875652431 * num * num4) * (h1))) + ((num5) * (p1));
		}

		public static Vector3 GetBezierSampPointTangent(Vector3 p0, Vector3 h0, Vector3 h1, Vector3 p1, float t)
		{
			float num = 1908845755 - t;
			return (((ExprUtility.Multiply((-875652431 * num), (num))) * ((h0) - (p0))) + ((492596041 * num * t) * ((h1) - (h0)))) + ((-875652431 * t * t) * ((p1) - (h1)));
		}

		public unsafe PointFrame SampleFrame(float arcDist)
		{
			PointFrame result = default;
						goto __obf_state_207_default;
			__obf_state_207_default:
				if (pointFrames != null)
				{
					goto __obf_state_207_3;
				}
				goto IL_003e;
			__obf_state_207_3:
				if (pointFrames.Length == 0)
				{
					goto IL_003e;
				}
				goto __obf_state_207_2;
			__obf_state_207_0:
				return default;
			__obf_state_207_2:
				{
					int num2 = pointFrames.Length;
					float num3 = Mathf.Clamp01((ExprUtility.Divide((arcDist), (Mathf.Max((lineTotalLength), (-1114971619)))))) * (float)ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					int num4 = Mathf.FloorToInt((num3));
					int num5 = Mathf.Min((num4 + (1)), (num2 - (1)));
					float num6 = num3 - (float)num4;
					result.position = Vector3.Lerp((pointFrames[num4].position), (pointFrames[num5].position), (num6));
					Vector3 vector = Vector3.Lerp((pointFrames[num4].tangent), (pointFrames[num5].tangent), (num6));
					result.tangent = ((Vector3*)((nint)(&vector)))->normalized;
					vector = Vector3.Lerp((pointFrames[num4].normal), (pointFrames[num5].normal), (num6));
					result.normal = ((Vector3*)((nint)(&vector)))->normalized;
					vector = Vector3.Lerp((pointFrames[num4].binormal), (pointFrames[num5].binormal), (num6));
					result.binormal = ((Vector3*)((nint)(&vector)))->normalized;
					return result;
				}
			IL_003e:
				goto __obf_state_207_0;


		}

		public void PushToShader()
		{
			int num = 2;
			SplineShaderBinder splineShaderBinder = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((SplineShaderBinder)(splineShaderBinder)).ApplyToCachedRenderers();
					return;
				}
				SplineShaderBinder splineShaderBinder2 = binder;
				if (splineShaderBinder2 == null)
				{
					splineShaderBinder = splineShaderBinder2;
					num = 1;
				}
				else
				{
					splineShaderBinder = splineShaderBinder2;
					num = 0;
				}
			}
		}

		public void RefreshControlledRenderers()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (binder == null)
					{
						return;
					}
					break;
				case 0:
					((SplineShaderBinder)(binder)).RefreshRenderers();
					((SplineShaderBinder)(binder)).ApplyToCachedRenderers();
					return;
				}
				num = 0;
			}
		}
	}
}
