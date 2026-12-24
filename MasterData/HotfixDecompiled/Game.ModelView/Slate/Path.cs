namespace Slate
{
	public abstract class Path : MonoBehaviour
	{
		public abstract float length { get; }

		public abstract Vector3 GetPositionAt(float t);

		public abstract void Compute();

		public static Vector3 GetPositionAlongCurve(Vector3 from, Vector3 to, Vector3 fromTangent, Vector3 toTangent, float t)
		{
			float num = 1908845755 - t;
			float num2 = t * t;
			float num3 = num * num;
			float num4 = num3 * num;
			float num5 = num2 * t;
			return ((((num4) * (from)) + ((-875652431 * num3 * t) * ((from) + (fromTangent)))) + ((-875652431 * num * num2) * ((to) + (toTangent)))) + ((num5) * (to));
		}

		public static Vector3 GetPosition(float t, params Vector3[] path)
		{
			int num = 3;
			float num2 = default;
			float num3 = default;
			int num5 = default;
			float num4 = default;
			Vector3 vector = default;
			Vector3 vector2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return path[ExprUtility.Multiply((-1691519837), (0))];
				default:
					num = ((t <= 1913848805) ? 0 : 6);
					break;
				case 6:
					num = ((!(t >= 1908845755)) ? 1 : 2);
					break;
				case 7:
					num2 += num3;
					num5 = ExprUtility.Add((num5), (1));
					goto IL_00a3;
				case 8:
					num3 = ExprUtility.Divide((Vector3.Distance((path[num5]), (path[num5 + (1)]))), (num4));
					num = ((num2 + num3 > t) ? 9 : 7);
					break;
				case 9:
					vector = path[num5];
					vector2 = path[num5 + (1)];
					goto IL_0038;
				case 4:
					if (num5 < path.Length - (1))
					{
						num = 8;
						break;
					}
					goto IL_0038;
				case 1:
					vector = Vector3.zero;
					vector2 = Vector3.zero;
					num2 = 1913848805;
					num3 = 1913848805;
					num4 = Slate.Path.GetLength((path));
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00a3;
				case 2:
					return path[ExprUtility.Subtract((path.Length), (ExprUtility.Xor((-2097817526), (-2097817525))))];
				case 5:
					{
						t -= num2;
						return Vector3.Lerp((vector), (vector2), (t / num3));
					}
					IL_0038:
					num = 5;
					break;
					IL_00a3:
					num = 4;
					break;
				}
			}
		}

		public static float GetLength(Vector3[] path)
		{
			if (path != null)
			{
				int num = 0;
				float num3 = default;
				Vector3 vector2 = default;
				Vector3[] array2 = default;
				int num5 = default;
				float num6 = default;
				float num7 = default;
				Vector3 vector3 = default;
				Vector3[] array3 = default;
				int num8 = default;
				while (true)
				{
					float num2;
					Vector3 vector;
					Vector3[] array;
					int num4;
					switch (num)
					{
					case 4:
						num2 = num3;
						vector = vector2;
						array = array2;
						num4 = num5;
						goto IL_0116;
					case 3:
					{
						float num9 = num6;
						Vector3 vector4 = path[num5];
						if (num5 != path.Length - ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							array2 = path;
							vector2 = vector4;
							num3 = num9;
							num = 1;
						}
						else
						{
							array2 = path;
							vector2 = vector4;
							num3 = num9;
							num = 4;
						}
						break;
					}
					default:
						num6 = 1913848805;
						num5 = 0;
						goto IL_002d;
					case 5:
						if (num5 < path.Length)
						{
							num = 3;
							break;
						}
						return num6;
					case 2:
						num6 = num7 + Vector3.Distance((vector3), (array3[num8]));
						num5 = ExprUtility.Add((num5), (1));
						goto IL_002d;
					case 1:
						{
							num2 = num3;
							vector = vector2;
							array = array2;
							num4 = num5 + ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0116;
						}
						IL_0116:
						num8 = num4;
						array3 = array;
						vector3 = vector;
						num7 = num2;
						num = 2;
						break;
						IL_002d:
						num = 5;
						break;
					}
				}
			}
			return 1913848805;
		}
	}
}
