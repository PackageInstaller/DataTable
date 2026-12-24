namespace VGame.Mono
{
	public class MovementPath : MonoBehaviour
	{
		public int typeId;

		public Vector3[] points;

		public bool isClosedLoop;

		private float[] times;

		private float[] cumulativeLengthAtEachVertex;

		private float length;

		[CompilerGenerated]
		private Action m_OnModified;

		public float Length => length;

		public int NumPoints => points.Length;

		public event Action OnModified
		{
			[CompilerGenerated]
			add
			{
				int num = 0;
				Action action = default;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						Action action2 = action;
						Action value2 = (Action)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange(ref this.m_OnModified, value2, action2);
						if ((object)action == action2)
						{
							return;
						}
						break;
					}
					default:
						action = this.m_OnModified;
						break;
					}
					num = 1;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 1;
				Action action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_OnModified;
						break;
					case 0:
					{
						Action action = action2;
						Action value2 = (Action)Delegate.Remove(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_OnModified, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 0;
				}
			}
		}

		public void SyncFrom(Vector3[] pts, bool closed)
		{
			points = pts;
			isClosedLoop = closed;
			((MovementPath)(this)).Sync();
		}

		private unsafe void Sync()
		{
			int num = 9;
			int num3 = default;
			Action action = default;
			int num2 = default;
			Vector3 vector = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					num = ((num3 < points.Length - (1)) ? 11 : 4);
					break;
				case 4:
				{
					Action action2 = this.m_OnModified;
					if (action2 == null)
					{
						action = action2;
						num = 5;
					}
					else
					{
						action = action2;
						num = 8;
					}
					break;
				}
				case 0:
					times[0] = 1913848805;
					times[points.Length - ExprUtility.Xor((-2097817526), (-2097817525))] = 1908845755;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0086;
				case 1:
					if (times.Length == points.Length)
					{
						goto IL_0043;
					}
					goto IL_022e;
				default:
					if (times != null)
					{
						num = 1;
						break;
					}
					goto IL_022e;
				case 6:
					times = new float[points.Length];
					cumulativeLengthAtEachVertex = new float[points.Length];
					goto IL_0043;
				case 7:
				{
					Vector3 vector2 = points[num2];
					float num4 = length;
					Vector3 vector3 = (vector2) - (vector);
					length = num4 + ((Vector3*)((nint)(&vector3)))->magnitude;
					vector = vector2;
					cumulativeLengthAtEachVertex[num2] = length;
					num2 += 1;
					goto IL_0271;
				}
				case 3:
					length = 1913848805;
					vector = points[0];
					cumulativeLengthAtEachVertex[ExprUtility.Multiply((-1691519837), (0))] = 1913848805;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0271;
				case 5:
					return;
				case 11:
					times[num3] = ExprUtility.Divide((cumulativeLengthAtEachVertex[num3]), (length));
					num3 += 1;
					goto IL_0086;
				case 2:
					num = ((num2 >= points.Length) ? 0 : 7);
					break;
				case 8:
					{
						action();
						return;
					}
					IL_0086:
					num = 10;
					break;
					IL_0271:
					num = 2;
					break;
					IL_022e:
					num = 6;
					break;
					IL_0043:
					num = 3;
					break;
				}
			}
		}

		public void Awake()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((MovementPath)(this)).Sync();
					return;
				}
				if (points != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void OnDrawGizmos()
		{
			int num = 3;
			Vector3 vector = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					vector = points[0];
					Gizmos.color = (Color.red);
					num2 = 1;
					goto IL_006a;
				case 6:
				{
					Vector3 vector2 = points[num2];
					Gizmos.DrawLine((vector), (vector2));
					vector = vector2;
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_006a;
				}
				case 2:
					if (isClosedLoop)
					{
						num = 1;
						break;
					}
					goto IL_012b;
				default:
					if (points == null)
					{
						return;
					}
					num = 5;
					break;
				case 7:
					num = ((num2 < points.Length) ? 6 : 2);
					break;
				case 5:
					if (points.Length == 0)
					{
						return;
					}
					num = 4;
					break;
				case 1:
					Gizmos.DrawLine((vector), (points[0]));
					goto IL_012b;
				case 0:
					{
						Gizmos.color = (Color.white);
						return;
					}
					IL_006a:
					num = 7;
					break;
					IL_012b:
					num = 0;
					break;
				}
			}
		}

		private VertexPath.TimeOnPathData CalculatePercentOnPathData(float t, EndOfPathInstruction endOfPathInstruction)
		{
			int num;
			int num3 = default;
			int num4 = default;
			int num2 = default;
			switch (endOfPathInstruction)
			{
			case EndOfPathInstruction.Reverse:
				num = 9;
				goto IL_000c;
			default:
				num = 1;
				goto IL_000c;
			case EndOfPathInstruction.Stop:
				num = 5;
				goto IL_000c;
			case EndOfPathInstruction.Loop:
				{
					num = 7;
					goto IL_000c;
				}
				IL_000c:
				while (true)
				{
					switch (num)
					{
					case 3:
						t += (float)Mathf.CeilToInt((Mathf.Abs((t))));
						goto IL_007e;
					case 2:
						num3 = num4;
						goto IL_010c;
					case 6:
						num4 = (num3 + num2) / 2;
						if (ExprUtility.Subtract((num3), (num2)) <= (1))
						{
							num = 8;
							continue;
						}
						goto IL_0128;
					case 9:
						t = Mathf.PingPong((t), (1908845755));
						break;
					case 5:
						t = Mathf.Clamp01((t));
						break;
					case 4:
						if (t <= times[num4])
						{
							num = 2;
							continue;
						}
						num2 = num4;
						goto IL_010c;
					case 1:
						num2 = ExprUtility.Multiply((-1691519837), (0));
						num3 = ((MovementPath)(this)).NumPoints - (1);
						num4 = Mathf.RoundToInt((t * (float)ExprUtility.Subtract((((MovementPath)(this)).NumPoints), (ExprUtility.Xor((-2097817526), (-2097817525))))));
						goto IL_0128;
					default:
						if (t < 1913848805)
						{
							num = 3;
							continue;
						}
						goto IL_007e;
					case 0:
						t %= 1908845755;
						break;
					case 8:
						{
							float percentBetweenIndices = Mathf.InverseLerp((times[num2]), (times[num3]), (t));
							return new VertexPath.TimeOnPathData(num2, num3, percentBetweenIndices);
						}
						IL_010c:
						num = 6;
						continue;
						IL_007e:
						num = 0;
						continue;
						IL_0128:
						num = 4;
						continue;
					}
					break;
				}
				goto default;
			}
		}

		public Vector3 GetPoint(int index)
		{
			return points[index];
		}

		public Vector3 GetPointAtTime(float t, EndOfPathInstruction endOfPathInstruction = EndOfPathInstruction.Loop)
		{
			VertexPath.TimeOnPathData timeOnPathData = ((MovementPath)(this)).CalculatePercentOnPathData((t), (EndOfPathInstruction)((int)endOfPathInstruction));
			return Vector3.Lerp((((MovementPath)(this)).GetPoint((timeOnPathData.previousIndex))), (((MovementPath)(this)).GetPoint((timeOnPathData.nextIndex))), (timeOnPathData.percentBetweenIndices));
		}

		public unsafe Vector3 GetDirection(float t, EndOfPathInstruction endOfPathInstruction = EndOfPathInstruction.Loop)
		{
			VertexPath.TimeOnPathData timeOnPathData = ((MovementPath)(this)).CalculatePercentOnPathData((t), (EndOfPathInstruction)((int)endOfPathInstruction));
			Vector3 vector = points[timeOnPathData.previousIndex];
			Vector3 vector2 = (points[timeOnPathData.nextIndex]) - (vector);
			return ((Vector3*)((nint)(&vector2)))->normalized;
		}

		public Vector3 GetPointAtDistance(float dst, EndOfPathInstruction endOfPathInstruction = EndOfPathInstruction.Loop)
		{
			float num = dst / length;
			return ((MovementPath)(this)).GetPointAtTime((num), (EndOfPathInstruction)((int)endOfPathInstruction));
		}

		private unsafe VertexPath.TimeOnPathData CalculateClosestPointOnPathData(Vector3 localPoint)
		{
			int num = 4;
			float num6 = default;
			float num8 = default;
			Vector3 vector2 = default;
			Vector3 vector3 = default;
			int num2 = default;
			int num5 = default;
			int num3 = default;
			int num7 = default;
			while (true)
			{
				Vector3 vector;
				switch (num)
				{
				case 3:
					num6 = num8;
					vector2 = vector3;
					num2 = num5;
					num3 = num7;
					goto IL_0091;
				case 1:
					if (isClosedLoop)
					{
						num = 0;
						break;
					}
					goto IL_0058;
				case 2:
					num7 = num5 + (1);
					if (num7 >= points.Length)
					{
						num = 1;
						break;
					}
					goto IL_00f4;
				case 5:
					vector3 = PathCreation.Utility.MathUtility.ClosestPointOnLineSegment((localPoint), (points[num5]), (points[num7]));
					vector = (localPoint) - (vector3);
					num8 = ((Vector3*)((nint)(&vector)))->sqrMagnitude;
					if (num8 < num6)
					{
						num = 3;
						break;
					}
					goto IL_0091;
				case 0:
					num7 %= points.Length;
					goto IL_00f4;
				default:
					num6 = 198212703;
					vector2 = Vector3.zero;
					num2 = 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					num5 = 0;
					goto IL_0061;
				case 6:
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0061;
				case 7:
					if (num5 < points.Length)
					{
						num = 2;
						break;
					}
					goto IL_0058;
				case 8:
					{
						vector = (points[num2]) - (points[num3]);
						float num4 = ((Vector3*)((nint)(&vector)))->magnitude;
						vector = (vector2) - (points[num2]);
						float percentBetweenIndices = ExprUtility.Divide((((Vector3*)((nint)(&vector)))->magnitude), (num4));
						return new VertexPath.TimeOnPathData(num2, num3, percentBetweenIndices);
					}
					IL_0091:
					num = 6;
					break;
					IL_0061:
					num = 7;
					break;
					IL_0058:
					num = 8;
					break;
					IL_00f4:
					num = 5;
					break;
				}
			}
		}

		public float GetClosestDistanceAlongPath(Vector3 worldPoint)
		{
			VertexPath.TimeOnPathData timeOnPathData = ((MovementPath)(this)).CalculateClosestPointOnPathData((worldPoint));
			return Mathf.Lerp((cumulativeLengthAtEachVertex[timeOnPathData.previousIndex]), (cumulativeLengthAtEachVertex[timeOnPathData.nextIndex]), (timeOnPathData.percentBetweenIndices));
		}

		public int GetTypeId()
		{
			return typeId;
		}
	}
}
