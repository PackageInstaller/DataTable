namespace FrameSync.G3Lite
{
	public struct Quaternion : IComparable<Quaternion>, IEquatable<Quaternion>
	{
		public float x;

		public float y;

		public float z;

		public float w;

		public static readonly Quaternion Zero = new Quaternion(0f, 0f, 0f, 0f);

		public static readonly Quaternion Identity = new Quaternion(0f, 0f, 0f, 1f);

		public float this[int key]
		{
			get
			{
				return key switch
				{
					0 => x, 
					1 => y, 
					2 => z, 
					_ => w, 
				};
			}
			set
			{
				switch (key)
				{
				case 0:
					x = value;
					break;
				case 1:
					y = value;
					break;
				case 2:
					z = value;
					break;
				default:
					w = value;
					break;
				}
			}
		}

		public float LengthSquared => x * x + y * y + z * z + w * w;

		public float Length => (float)Math.Sqrt(x * x + y * y + z * z + w * w);

		public Quaternion Normalized
		{
			get
			{
				Quaternion result = new Quaternion(this);
				result.Normalize();
				return result;
			}
		}

		public Vector3 AxisX
		{
			get
			{
				float num = 2f * y;
				float num2 = 2f * z;
				float num3 = num * w;
				float num4 = num2 * w;
				float num5 = num * x;
				float num6 = num2 * x;
				float num7 = num * y;
				float num8 = num2 * z;
				return new Vector3(1f - (num7 + num8), num5 + num4, num6 - num3);
			}
		}

		public Vector3 AxisY
		{
			get
			{
				float num = 2f * x;
				float num2 = 2f * y;
				float num3 = 2f * z;
				float num4 = num * w;
				float num5 = num3 * w;
				float num6 = num * x;
				float num7 = num2 * x;
				float num8 = num3 * y;
				float num9 = num3 * z;
				return new Vector3(num7 - num5, 1f - (num6 + num9), num8 + num4);
			}
		}

		public Vector3 AxisZ
		{
			get
			{
				float num = 2f * x;
				float num2 = 2f * y;
				float num3 = 2f * z;
				float num4 = num * w;
				float num5 = num2 * w;
				float num6 = num * x;
				float num7 = num3 * x;
				float num8 = num2 * y;
				float num9 = num3 * y;
				return new Vector3(num7 + num5, num9 - num4, 1f - (num6 + num8));
			}
		}

		public Quaternion(float x, float y, float z, float w)
		{
			this.x = x;
			this.y = y;
			this.z = z;
			this.w = w;
		}

		public Quaternion(float[] v2)
		{
			x = v2[0];
			y = v2[1];
			z = v2[2];
			w = v2[3];
		}

		public Quaternion(Quaternion q2)
		{
			x = q2.x;
			y = q2.y;
			z = q2.z;
			w = q2.w;
		}

		public Quaternion(Vector3 axis, float AngleDeg)
		{
			x = (y = (z = 0f));
			w = 1f;
			SetAxisAngleD(axis, AngleDeg);
		}

		public Quaternion(Vector3 vFrom, Vector3 vTo)
		{
			x = (y = (z = 0f));
			w = 1f;
			SetFromTo(vFrom, vTo);
		}

		public Quaternion(Quaternion p, Quaternion q, float t)
		{
			x = (y = (z = 0f));
			w = 1f;
			SetToSlerp(p, q, t);
		}

		public Quaternion(Matrix3 mat)
		{
			x = (y = (z = 0f));
			w = 1f;
			SetFromRotationMatrix(mat);
		}

		public float Normalize(float epsilon = 0f)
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

		public float Dot(Quaternion q2)
		{
			return x * q2.x + y * q2.y + z * q2.z + w * q2.w;
		}

		public static Quaternion operator *(Quaternion a, Quaternion b)
		{
			float num = a.w * b.w - a.x * b.x - a.y * b.y - a.z * b.z;
			float num2 = a.w * b.x + a.x * b.w + a.y * b.z - a.z * b.y;
			float num3 = a.w * b.y + a.y * b.w + a.z * b.x - a.x * b.z;
			float num4 = a.w * b.z + a.z * b.w + a.x * b.y - a.y * b.x;
			return new Quaternion(num2, num3, num4, num);
		}

		public static Quaternion operator -(Quaternion q1, Quaternion q2)
		{
			return new Quaternion(q1.x - q2.x, q1.y - q2.y, q1.z - q2.z, q1.w - q2.w);
		}

		public static Vector3 operator *(Quaternion q, Vector3 v)
		{
			float num = 2f * q.x;
			float num2 = 2f * q.y;
			float num3 = 2f * q.z;
			float num4 = num * q.w;
			float num5 = num2 * q.w;
			float num6 = num3 * q.w;
			float num7 = num * q.x;
			float num8 = num2 * q.x;
			float num9 = num3 * q.x;
			float num10 = num2 * q.y;
			float num11 = num3 * q.y;
			float num12 = num3 * q.z;
			return new Vector3(v.x * (1f - (num10 + num12)) + v.y * (num8 - num6) + v.z * (num9 + num5), v.x * (num8 + num6) + v.y * (1f - (num7 + num12)) + v.z * (num11 - num4), v.x * (num9 - num5) + v.y * (num11 + num4) + v.z * (1f - (num7 + num10)));
		}

		public Vector3 InverseMultiply(ref Vector3 v)
		{
			float lengthSquared = LengthSquared;
			if (lengthSquared > 0f)
			{
				float num = 1f / lengthSquared;
				float num2 = (0f - x) * num;
				float num3 = (0f - y) * num;
				float num4 = (0f - z) * num;
				float num5 = w * num;
				float num6 = 2f * num2;
				float num7 = 2f * num3;
				float num8 = 2f * num4;
				float num9 = num6 * num5;
				float num10 = num7 * num5;
				float num11 = num8 * num5;
				float num12 = num6 * num2;
				float num13 = num7 * num2;
				float num14 = num8 * num2;
				float num15 = num7 * num3;
				float num16 = num8 * num3;
				float num17 = num8 * num4;
				return new Vector3(v.x * (1f - (num15 + num17)) + v.y * (num13 - num11) + v.z * (num14 + num10), v.x * (num13 + num11) + v.y * (1f - (num12 + num17)) + v.z * (num16 - num9), v.x * (num14 - num10) + v.y * (num16 + num9) + v.z * (1f - (num12 + num15)));
			}
			return Vector3.zero;
		}

		public Quaternion Inverse()
		{
			float lengthSquared = LengthSquared;
			if (lengthSquared > 0f)
			{
				float num = 1f / lengthSquared;
				return new Quaternion((0f - x) * num, (0f - y) * num, (0f - z) * num, w * num);
			}
			return Zero;
		}

		public static Quaternion Inverse(Quaternion q)
		{
			return q.Inverse();
		}

		public Matrix3 ToRotationMatrix()
		{
			float num = 2f * x;
			float num2 = 2f * y;
			float num3 = 2f * z;
			float num4 = num * w;
			float num5 = num2 * w;
			float num6 = num3 * w;
			float num7 = num * x;
			float num8 = num2 * x;
			float num9 = num3 * x;
			float num10 = num2 * y;
			float num11 = num3 * y;
			float num12 = num3 * z;
			Matrix3 zero = Matrix3.Zero;
			zero[0, 0] = 1f - (num10 + num12);
			zero[0, 1] = num8 - num6;
			zero[0, 2] = num9 + num5;
			zero[1, 0] = num8 + num6;
			zero[1, 1] = 1f - (num7 + num12);
			zero[1, 2] = num11 - num4;
			zero[2, 0] = num9 - num5;
			zero[2, 1] = num11 + num4;
			zero[2, 2] = 1f - (num7 + num10);
			return zero;
		}

		public void SetAxisAngleD(Vector3 axis, float AngleDeg)
		{
			double num = Math.PI / 180.0 * (double)AngleDeg;
			double num2 = 0.5 * num;
			double num3 = Math.Sin(num2);
			w = (float)Math.Cos(num2);
			x = (float)(num3 * (double)axis.x);
			y = (float)(num3 * (double)axis.y);
			z = (float)(num3 * (double)axis.z);
		}

		public static Quaternion AngleAxis(float angleDeg, Vector3 axis)
		{
			return new Quaternion(axis, angleDeg);
		}

		public static Quaternion AngleAxisRad(float angleRad, Vector3 axis)
		{
			return new Quaternion(axis, angleRad * 57.29578f);
		}

		public void SetFromTo(Vector3 vFrom, Vector3 vTo)
		{
			Vector3 normalized = vFrom.normalized;
			Vector3 normalized2 = vTo.normalized;
			Vector3 normalized3 = (normalized + normalized2).normalized;
			w = normalized.Dot(normalized3);
			if (w != 0f)
			{
				Vector3 vector = normalized.Cross(normalized3);
				x = vector.x;
				y = vector.y;
				z = vector.z;
			}
			else if (Math.Abs(normalized.x) >= Math.Abs(normalized.y))
			{
				float num = (float)(1.0 / Math.Sqrt(normalized.x * normalized.x + normalized.z * normalized.z));
				x = (0f - normalized.z) * num;
				y = 0f;
				z = normalized.x * num;
			}
			else
			{
				float num = (float)(1.0 / Math.Sqrt(normalized.y * normalized.y + normalized.z * normalized.z));
				x = 0f;
				y = normalized.z * num;
				z = (0f - normalized.y) * num;
			}
			Normalize();
		}

		public static Quaternion FromTo(Vector3 vFrom, Vector3 vTo)
		{
			return new Quaternion(vFrom, vTo);
		}

		public static Quaternion FromToConstrained(Vector3 vFrom, Vector3 vTo, Vector3 vAround)
		{
			float angleDeg = MathUtil.PlaneAngleSignedD(vFrom, vTo, vAround);
			return AngleAxis(angleDeg, vAround);
		}

		public void SetToSlerp(Quaternion p, Quaternion q, float t)
		{
			float num = p.Dot(q);
			float num2 = (float)Math.Acos(num);
			if ((double)Math.Abs(num2) >= 1E-08)
			{
				float num3 = (float)Math.Sin(num2);
				float num4 = 1f / num3;
				float num5 = t * num2;
				float num6 = (float)Math.Sin(num2 - num5) * num4;
				float num7 = (float)Math.Sin(num5) * num4;
				x = num6 * p.x + num7 * q.x;
				y = num6 * p.y + num7 * q.y;
				z = num6 * p.z + num7 * q.z;
				w = num6 * p.w + num7 * q.w;
			}
			else
			{
				x = p.x;
				y = p.y;
				z = p.z;
				w = p.w;
			}
		}

		public static Quaternion Slerp(Quaternion p, Quaternion q, float t)
		{
			return new Quaternion(p, q, t);
		}

		public void SetFromRotationMatrix(Matrix3 rot)
		{
			Index3 index = new Index3(1, 2, 0);
			float num = rot[0, 0] + rot[1, 1] + rot[2, 2];
			if (num > 0f)
			{
				float num2 = (float)Math.Sqrt(num + 1f);
				w = 0.5f * num2;
				num2 = 0.5f / num2;
				x = (rot[2, 1] - rot[1, 2]) * num2;
				y = (rot[0, 2] - rot[2, 0]) * num2;
				z = (rot[1, 0] - rot[0, 1]) * num2;
			}
			else
			{
				int num3 = 0;
				if (rot[1, 1] > rot[0, 0])
				{
					num3 = 1;
				}
				if (rot[2, 2] > rot[num3, num3])
				{
					num3 = 2;
				}
				int num4 = index[num3];
				int num5 = index[num4];
				float num2 = (float)Math.Sqrt(rot[num3, num3] - rot[num4, num4] - rot[num5, num5] + 1f);
				Vector3 vector = new Vector3(x, y, z);
				vector[num3] = 0.5f * num2;
				num2 = 0.5f / num2;
				w = (rot[num5, num4] - rot[num4, num5]) * num2;
				vector[num4] = (rot[num4, num3] + rot[num3, num4]) * num2;
				vector[num5] = (rot[num5, num3] + rot[num3, num5]) * num2;
				x = vector.x;
				y = vector.y;
				z = vector.z;
			}
			Normalize();
		}

		public static bool operator ==(Quaternion a, Quaternion b)
		{
			return a.x == b.x && a.y == b.y && a.z == b.z && a.w == b.w;
		}

		public static bool operator !=(Quaternion a, Quaternion b)
		{
			return a.x != b.x || a.y != b.y || a.z != b.z || a.w != b.w;
		}

		public override bool Equals(object obj)
		{
			return this == (Quaternion)obj;
		}

		public override int GetHashCode()
		{
			int num = -2128831035;
			num = (num * 16777619) ^ x.GetHashCode();
			num = (num * 16777619) ^ y.GetHashCode();
			num = (num * 16777619) ^ z.GetHashCode();
			return (num * 16777619) ^ w.GetHashCode();
		}

		public int CompareTo(Quaternion other)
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

		public bool Equals(Quaternion other)
		{
			return x == other.x && y == other.y && z == other.z && w == other.w;
		}

		public bool EpsilonEqual(Quaternion q2, float epsilon)
		{
			return Math.Abs(x - q2.x) <= epsilon && Math.Abs(y - q2.y) <= epsilon && Math.Abs(z - q2.z) <= epsilon && Math.Abs(w - q2.w) <= epsilon;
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
