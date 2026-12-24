namespace Slate
{
	[AddComponentMenu("SLATE/Path")]
	public class BezierPath : Path
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass18_0
		{
			public string rootName;

			internal bool <Create>b__0(GameObject x)
			{
				return ((UnityEngine.Object)(x)).name == rootName;
			}
		}

		[Range(1f, 100f)]
		public int resolution = 0x23965891 ^ 597055631;

		[SerializeField]
		private List<BezierPoint> _points = new List<BezierPoint>();

		private Vector3[] _sampledPathPoints;

		private float _length;

		public List<BezierPoint> points => _points;

		public BezierPoint this[int index] => ((BezierPath)(this)).points[index];

		public int pointCount => ((BezierPath)(this)).points.Count;

		public override float length => _length;

		private void Awake()
		{
			((Slate.Path)(this)).Compute();
		}

		private void OnValidate()
		{
			((Slate.Path)(this)).Compute();
		}

		public override void Compute()
		{
			((BezierPath)(this)).ComputeSampledPathPoints();
			((BezierPath)(this)).ComputeLength();
		}

		public void SetDirty()
		{
			((Slate.Path)(this)).Compute();
		}

		private void ComputeLength()
		{
			_length = Slate.Path.GetLength((_sampledPathPoints));
		}

		private void ComputeSampledPathPoints()
		{
			int num = 2;
			List<Vector3> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					list = new List<Vector3>();
					num2 = 0;
					goto IL_002b;
				case 4:
				{
					BezierPoint bezierPoint = ((BezierPath)(this)).points[num2];
					BezierPoint bezierPoint2 = ((BezierPath)(this)).points[num2 + (1)];
					list.AddRange(BezierPath.GetSampledPathPositions((BezierPoint)(bezierPoint), (BezierPoint)(bezierPoint2), (resolution)));
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_002b;
				}
				default:
					num = ((((BezierPath)(this)).points.Count == 0) ? 1 : 0);
					break;
				case 1:
					_sampledPathPoints = new Vector3[0];
					return;
				case 3:
					num = ((num2 >= ((BezierPath)(this)).points.Count - (1)) ? 5 : 4);
					break;
				case 5:
					{
						_sampledPathPoints = list.ToArray();
						return;
					}
					IL_002b:
					num = 3;
					break;
				}
			}
		}

		public unsafe static BezierPath Create(Transform targetParent = null)
		{
			int num = 6;
			GameObject gameObject = default;
			<>c__DisplayClass18_0 obj = default;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					UnityEngine.SceneManagement.Scene scene = SceneManager.GetActiveScene();
					gameObject = ((IEnumerable<GameObject>)(((UnityEngine.SceneManagement.Scene*)((nint)(&scene)))->GetRootGameObjects())).FirstOrDefault((Func<GameObject, bool>)(new Func<GameObject, bool>(obj.<Create>b__0)));
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0127;
				}
				case 3:
					gameObject = new GameObject(obj.rootName);
					goto IL_0127;
				case 4:
					gameObject = new GameObject(obj.rootName);
					goto IL_0127;
				case 0:
					gameObject = ((UnityEngine.Component)(transform)).gameObject;
					goto IL_0127;
				case 2:
					transform = ((Transform)(targetParent)).Find((string)(obj.rootName));
					num = ((!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null)) ? 3 : 0);
					break;
				default:
					obj = new <>c__DisplayClass18_0();
					obj.rootName = "[ PATHS ]";
					gameObject = null;
					num = ((!(UnityEngine.Object)(targetParent) == (UnityEngine.Object)(null)) ? 2 : 5);
					break;
				case 1:
					{
						((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(targetParent), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						BezierPath bezierPath = ((GameObject)(new GameObject("Path"))).AddComponent<BezierPath>();
						((Transform)(((UnityEngine.Component)(bezierPath)).transform)).SetParent((Transform)(((GameObject)(gameObject)).transform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((Transform)(((UnityEngine.Component)(bezierPath)).transform)).localPosition = (Vector3.zero);
						((Transform)(((UnityEngine.Component)(bezierPath)).transform)).localRotation = (Quaternion.identity);
						return bezierPath;
					}
					IL_0127:
					num = 1;
					break;
				}
			}
		}

		public BezierPoint AddPointAt(Vector3 position, int index = -1)
		{
			int num = 3;
			BezierPoint bezierPoint = default;
			while (true)
			{
				switch (num)
				{
				default:
					bezierPoint = new BezierPoint(this, position);
					num = ((index != -1) ? 0 : 1);
					break;
				case 1:
					((BezierPath)(this)).points.Add(bezierPoint);
					goto IL_0048;
				case 0:
					((BezierPath)(this)).points.Insert(index, bezierPoint);
					goto IL_0048;
				case 2:
					{
						((BezierPath)(this)).SetDirty();
						return bezierPoint;
					}
					IL_0048:
					num = 2;
					break;
				}
			}
		}

		public void RemovePoint(BezierPoint point)
		{
			((BezierPath)(this)).points.Remove(point);
			((BezierPath)(this)).SetDirty();
		}

		public int GetPointIndex(BezierPoint point)
		{
			int num2 = default;
						goto __obf_state_355_default;
			__obf_state_355_2:
				if (num2 < ((BezierPath)(this)).points.Count)
				{
					goto __obf_state_355_1;
				}
				return -1;
			__obf_state_355_1:
				if (((BezierPath)(this)).points[num2] != point)
				{
					goto __obf_state_355_0;
				}
				return num2;
			__obf_state_355_default:
				num2 = 0;
				goto IL_001e;
			__obf_state_355_0:
				{
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_355_2;


		}

		public static Vector3[] GetSampledPathPositions(BezierPoint p1, BezierPoint p2, int resolution)
		{
			int num = 1;
			int num4 = default;
			float num3 = default;
			List<Vector3> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					Vector3 item = BezierPath.GetPositionAt((BezierPoint)(p1), (BezierPoint)(p2), ((float)num4 / num3));
					list.Add(item);
					num4 += 1;
					goto IL_0090;
				}
				case 2:
					num = ((num4 < num2) ? 0 : 3);
					break;
				default:
					list = new List<Vector3>();
					num2 = ExprUtility.Add((resolution), (1));
					num3 = resolution;
					num4 = 0;
					goto IL_0090;
				case 3:
					{
						return list.ToArray();
					}
					IL_0090:
					num = 2;
					break;
				}
			}
		}

		public override Vector3 GetPositionAt(float t)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((BezierPoint)(((BezierPath)(this)).points[((BezierPath)(this)).points.Count - (1)])).position;
				default:
					num = ((t <= 1913848805) ? 3 : 4);
					break;
				case 3:
					return ((BezierPoint)(((BezierPath)(this)).points[0])).position;
				case 4:
					num = ((t >= 1908845755) ? 0 : 1);
					break;
				case 1:
					return Slate.Path.GetPosition((t), (_sampledPathPoints));
				}
			}
		}

		public static Vector3 GetPositionAt(BezierPoint p1, BezierPoint p2, float t)
		{
			return Slate.Path.GetPositionAlongCurve((((BezierPoint)(p1)).position), (((BezierPoint)(p2)).position), (((BezierPoint)(p1)).handle2LocalPosition), (((BezierPoint)(p2)).handle1LocalPosition), (t));
		}
	}
}
