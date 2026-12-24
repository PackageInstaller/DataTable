namespace UnityEngine.Rendering.Universal.LibTessDotNet
{
	internal struct Vec3
	{
		public static readonly Vec3 Zero;

		public float X;

		public float Y;

		public float Z;

		public float this[int index]
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(897))
				{
					return WrappersManagerImpl.GetPatch(897).__Gen_Wrap_350(ref this, index);
				}
				return index switch
				{
					0 => X, 
					1 => Y, 
					2 => Z, 
					_ => throw new IndexOutOfRangeException(), 
				};
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(896))
				{
					WrappersManagerImpl.GetPatch(896).__Gen_Wrap_348(ref this, index, value);
					return;
				}
				switch (index)
				{
				case 0:
					X = value;
					break;
				case 1:
					Y = value;
					break;
				case 2:
					Z = value;
					break;
				default:
					throw new IndexOutOfRangeException();
				}
			}
		}

		public static void Sub(ref Vec3 lhs, ref Vec3 rhs, out Vec3 result)
		{
			if (WrappersManagerImpl.IsPatched(894))
			{
				WrappersManagerImpl.GetPatch(894).__Gen_Wrap_346(ref lhs, ref rhs, out result);
				return;
			}
			result.X = lhs.X - rhs.X;
			result.Y = lhs.Y - rhs.Y;
			result.Z = lhs.Z - rhs.Z;
		}

		public static void Neg(ref Vec3 v)
		{
			if (WrappersManagerImpl.IsPatched(901))
			{
				WrappersManagerImpl.GetPatch(901).__Gen_Wrap_352(ref v);
				return;
			}
			v.X = 0f - v.X;
			v.Y = 0f - v.Y;
			v.Z = 0f - v.Z;
		}

		public static void Dot(ref Vec3 u, ref Vec3 v, out float dot)
		{
			if (WrappersManagerImpl.IsPatched(898))
			{
				WrappersManagerImpl.GetPatch(898).__Gen_Wrap_351(ref u, ref v, out dot);
			}
			else
			{
				dot = u.X * v.X + u.Y * v.Y + u.Z * v.Z;
			}
		}

		public static void Normalize(ref Vec3 v)
		{
			if (WrappersManagerImpl.IsPatched(2893))
			{
				WrappersManagerImpl.GetPatch(2893).__Gen_Wrap_352(ref v);
				return;
			}
			float num = v.X * v.X + v.Y * v.Y + v.Z * v.Z;
			num = 1f / (float)Math.Sqrt(num);
			v.X *= num;
			v.Y *= num;
			v.Z *= num;
		}

		public static int LongAxis(ref Vec3 v)
		{
			if (WrappersManagerImpl.IsPatched(895))
			{
				return WrappersManagerImpl.GetPatch(895).__Gen_Wrap_347(ref v);
			}
			int num = 0;
			if (Math.Abs(v.Y) > Math.Abs(v.X))
			{
				num = 1;
			}
			if (Math.Abs(v.Z) > Math.Abs((num == 0) ? v.X : v.Y))
			{
				num = 2;
			}
			return num;
		}

		public override string ToString()
		{
			if (WrappersManagerImpl.IsPatched(2894))
			{
				return WrappersManagerImpl.GetPatch(2894).__Gen_Wrap_914(ref this);
			}
			return $"{X}, {Y}, {Z}";
		}

		public string <>iFixBaseProxy_ToString()
		{
			return base.ToString();
		}
	}
}
