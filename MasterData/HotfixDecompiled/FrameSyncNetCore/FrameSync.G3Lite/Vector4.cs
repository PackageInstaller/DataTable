namespace FrameSync.G3Lite
{
	public struct Vector4 : IComparable<Vector4>, IEquatable<Vector4>
	{
		public float x;

		public float y;

		public float z;

		public float w;

		public static readonly Vector4 zero = new Vector4(0f, 0f, 0f, 0f);

		public static readonly Vector4 one = new Vector4(1f, 1f, 1f, 1f);

		public float this[int key]
		{
			get
			{
				float result;
				if (key >= 2)
				{
					result = ((key == 2) ? z : w);
				}
				else
				{
					result = ((key == 0) ? x : y);
				}
				return result;
			}
			set
			{
				if (key < 2)
				{
					if (key == 0)
					{
						x = value;
					}
					else
					{
						y = value;
					}
				}
				else if (key == 2)
				{
					z = value;
				}
				else
				{
					w = value;
				}
			}
		}

		public float LengthSquared => x * x + y * y + z * z + w * w;

		public float Length => (float)Math.Sqrt(LengthSquared);

		public float LengthL1 => Math.Abs(x) + Math.Abs(y) + Math.Abs(z) + Math.Abs(w);

		public Vector4 Normalized
		{
			get
			{
				float length = Length;
				if ((double)length > 2.220446049250313E-16)
				{
					float num = 1f / length;
					return new Vector4(x * num, y * num, z * num, w * num);
				}
				return zero;
			}
		}

		public bool IsNormalized => (double)Math.Abs(x * x + y * y + z * z + w * w - 1f) < 1E-08;

		public bool IsFinite
		{
			get
			{
				float f = x + y + z + w;
				return !float.IsNaN(f) && !float.IsInfinity(f);
			}
		}

		public Vector4(float f)
		{
			x = (y = (z = (w = f)));
		}

		public Vector4(float x, float y, float z, float w)
		{
			this.x = x;
			this.y = y;
			this.z = z;
			this.w = w;
		}

		public Vector4(float[] v2)
		{
			x = v2[0];
			y = v2[1];
			z = v2[2];
			w = v2[3];
		}

		public Vector4(Vector4 copy)
		{
			x = copy.x;
			y = copy.y;
			z = copy.z;
			w = copy.w;
		}

		public float Normalize(float epsilon = 1.1920929E-07f)
		{
			float num = Length;
			if (num > epsilon)
			{
				float num2 = 1f / num;
				x *= num2;
				y *= num2;
				z *= num2;
				w *= num2;
			}
			else
			{
				num = 0f;
				x = (y = (z = (w = 0f)));
			}
			return num;
		}

		public void Round(int nDecimals)
		{
			x = (float)Math.Round(x, nDecimals);
			y = (float)Math.Round(y, nDecimals);
			z = (float)Math.Round(z, nDecimals);
			w = (float)Math.Round(w, nDecimals);
		}

		public float Dot(Vector4 v2)
		{
			return x * v2.x + y * v2.y + z * v2.z + w * v2.w;
		}

		public float Dot(ref Vector4 v2)
		{
			return x * v2.x + y * v2.y + z * v2.z + w * v2.w;
		}

		public static float Dot(Vector4 v1, Vector4 v2)
		{
			return v1.Dot(v2);
		}

		public float AngleD(Vector4 v2)
		{
			float num = MathUtil.Clamp(Dot(v2), -1f, 1f);
			return (float)Math.Acos(num) * 57.29578f;
		}

		public static float AngleD(Vector4 v1, Vector4 v2)
		{
			return v1.AngleD(v2);
		}

		public float AngleR(Vector4 v2)
		{
			float num = MathUtil.Clamp(Dot(v2), -1f, 1f);
			return (float)Math.Acos(num);
		}

		public static float AngleR(Vector4 v1, Vector4 v2)
		{
			return v1.AngleR(v2);
		}

		public float DistanceSquared(Vector4 v2)
		{
			float num = v2.x - x;
			float num2 = v2.y - y;
			float num3 = v2.z - z;
			float num4 = v2.w - w;
			return num * num + num2 * num2 + num3 * num3 + num4 * num4;
		}

		public float DistanceSquared(ref Vector4 v2)
		{
			float num = v2.x - x;
			float num2 = v2.y - y;
			float num3 = v2.z - z;
			float num4 = v2.w - w;
			return num * num + num2 * num2 + num3 * num3 + num4 * num4;
		}

		public float Distance(Vector4 v2)
		{
			float num = v2.x - x;
			float num2 = v2.y - y;
			float num3 = v2.z - z;
			float num4 = v2.w - w;
			return (float)Math.Sqrt(num * num + num2 * num2 + num3 * num3 + num4 * num4);
		}

		public float Distance(ref Vector4 v2)
		{
			float num = v2.x - x;
			float num2 = v2.y - y;
			float num3 = v2.z - z;
			float num4 = v2.w - w;
			return (float)Math.Sqrt(num * num + num2 * num2 + num3 * num3 + num4 * num4);
		}

		public static Vector4 operator -(Vector4 v)
		{
			return new Vector4(0f - v.x, 0f - v.y, 0f - v.z, 0f - v.w);
		}

		public static Vector4 operator *(float f, Vector4 v)
		{
			return new Vector4(f * v.x, f * v.y, f * v.z, f * v.w);
		}

		public static Vector4 operator *(Vector4 v, float f)
		{
			return new Vector4(f * v.x, f * v.y, f * v.z, f * v.w);
		}

		public static Vector4 operator /(Vector4 v, float f)
		{
			return new Vector4(v.x / f, v.y / f, v.z / f, v.w / f);
		}

		public static Vector4 operator /(float f, Vector4 v)
		{
			return new Vector4(f / v.x, f / v.y, f / v.z, f / v.w);
		}

		public static Vector4 operator *(Vector4 a, Vector4 b)
		{
			return new Vector4(a.x * b.x, a.y * b.y, a.z * b.z, a.w * b.w);
		}

		public static Vector4 operator /(Vector4 a, Vector4 b)
		{
			return new Vector4(a.x / b.x, a.y / b.y, a.z / b.z, a.w / b.w);
		}

		public static Vector4 operator +(Vector4 v0, Vector4 v1)
		{
			return new Vector4(v0.x + v1.x, v0.y + v1.y, v0.z + v1.z, v0.w + v1.w);
		}

		public static Vector4 operator +(Vector4 v0, float f)
		{
			return new Vector4(v0.x + f, v0.y + f, v0.z + f, v0.w + f);
		}

		public static Vector4 operator -(Vector4 v0, Vector4 v1)
		{
			return new Vector4(v0.x - v1.x, v0.y - v1.y, v0.z - v1.z, v0.w - v1.w);
		}

		public static Vector4 operator -(Vector4 v0, float f)
		{
			return new Vector4(v0.x - f, v0.y - f, v0.z - f, v0.w - f);
		}

		public static bool operator ==(Vector4 a, Vector4 b)
		{
			return a.x == b.x && a.y == b.y && a.z == b.z && a.w == b.w;
		}

		public static bool operator !=(Vector4 a, Vector4 b)
		{
			return a.x != b.x || a.y != b.y || a.z != b.z || a.w != b.w;
		}

		public override bool Equals(object obj)
		{
			return this == (Vector4)obj;
		}

		public override int GetHashCode()
		{
			int num = -2128831035;
			num = (num * 16777619) ^ x.GetHashCode();
			num = (num * 16777619) ^ y.GetHashCode();
			num = (num * 16777619) ^ z.GetHashCode();
			return (num * 16777619) ^ w.GetHashCode();
		}

		public int CompareTo(Vector4 other)
		{
			if (x != other.x)
			{
				return (!(x < other.x)) ? 1 : (-1);
			}
			if (y != other.y)
			{
				return (!(y < other.y)) ? 1 : (-1);
			}
			if (z != other.z)
			{
				return (!(z < other.z)) ? 1 : (-1);
			}
			if (w != other.w)
			{
				return (!(w < other.w)) ? 1 : (-1);
			}
			return 0;
		}

		public bool Equals(Vector4 other)
		{
			return x == other.x && y == other.y && z == other.z && w == other.w;
		}

		public bool EpsilonEqual(Vector4 v2, float epsilon)
		{
			return Math.Abs(x - v2.x) <= epsilon && Math.Abs(y - v2.y) <= epsilon && Math.Abs(z - v2.z) <= epsilon && Math.Abs(w - v2.w) <= epsilon;
		}

		public static implicit operator Vector4(Vector3 v)
		{
			return new Vector4(v.x, v.y, v.z, 0f);
		}

		public static implicit operator Vector3(Vector4 v)
		{
			return new Vector3(v.x, v.y, v.z);
		}

		public static implicit operator Vector4(Vector2 v)
		{
			return new Vector4(v.x, v.y, 0f, 0f);
		}

		public static implicit operator Vector2(Vector4 v)
		{
			return new Vector2(v.x, v.y);
		}

		public override string ToString()
		{
			return $"{x:F8} {y:F8} {z:F8} {w:F8}";
		}

		public string ToString(string fmt)
		{
			return $"{x.ToString(fmt)} {y.ToString(fmt)} {z.ToString(fmt)} {w.ToString(fmt)}";
		}
	}
}
