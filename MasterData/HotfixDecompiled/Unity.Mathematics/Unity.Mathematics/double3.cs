namespace Unity.Mathematics
{
	[Serializable]
	[Il2CppEagerStaticClassConstruction]
	[DebuggerTypeProxy(typeof(DebuggerProxy))]
	public struct double3 : IEquatable<double3>, IFormattable
	{
		internal sealed class DebuggerProxy
		{
			public double x;

			public double y;

			public double z;

			public DebuggerProxy(double3 v)
			{
				x = v.x;
				y = v.y;
				z = v.z;
			}
		}

		public double x;

		public double y;

		public double z;

		public static readonly double3 zero;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 xxxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(x, x, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 xxxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(x, x, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 xxxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(x, x, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 xxyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(x, x, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 xxyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(x, x, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 xxyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(x, x, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 xxzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(x, x, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 xxzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(x, x, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 xxzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(x, x, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 xyxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(x, y, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 xyxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(x, y, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 xyxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(x, y, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 xyyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(x, y, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 xyyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(x, y, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 xyyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(x, y, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 xyzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(x, y, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 xyzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(x, y, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 xyzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(x, y, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 xzxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(x, z, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 xzxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(x, z, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 xzxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(x, z, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 xzyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(x, z, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 xzyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(x, z, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 xzyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(x, z, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 xzzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(x, z, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 xzzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(x, z, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 xzzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(x, z, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 yxxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(y, x, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 yxxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(y, x, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 yxxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(y, x, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 yxyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(y, x, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 yxyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(y, x, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 yxyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(y, x, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 yxzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(y, x, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 yxzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(y, x, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 yxzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(y, x, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 yyxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(y, y, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 yyxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(y, y, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 yyxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(y, y, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 yyyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(y, y, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 yyyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(y, y, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 yyyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(y, y, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 yyzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(y, y, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 yyzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(y, y, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 yyzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(y, y, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 yzxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(y, z, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 yzxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(y, z, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 yzxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(y, z, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 yzyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(y, z, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 yzyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(y, z, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 yzyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(y, z, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 yzzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(y, z, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 yzzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(y, z, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 yzzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(y, z, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 zxxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(z, x, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 zxxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(z, x, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 zxxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(z, x, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 zxyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(z, x, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 zxyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(z, x, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 zxyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(z, x, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 zxzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(z, x, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 zxzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(z, x, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 zxzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(z, x, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 zyxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(z, y, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 zyxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(z, y, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 zyxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(z, y, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 zyyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(z, y, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 zyyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(z, y, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 zyyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(z, y, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 zyzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(z, y, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 zyzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(z, y, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 zyzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(z, y, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 zzxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(z, z, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 zzxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(z, z, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 zzxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(z, z, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 zzyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(z, z, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 zzyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(z, z, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 zzyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(z, z, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 zzzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(z, z, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 zzzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(z, z, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double4 zzzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double4(z, z, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double3 xxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double3(x, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double3 xxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double3(x, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double3 xxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double3(x, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double3 xyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double3(x, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double3 xyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double3(x, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double3 xyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double3(x, y, z);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				x = value.x;
				y = value.y;
				z = value.z;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double3 xzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double3(x, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double3 xzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double3(x, z, y);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				x = value.x;
				z = value.y;
				y = value.z;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double3 xzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double3(x, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double3 yxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double3(y, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double3 yxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double3(y, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double3 yxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double3(y, x, z);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				y = value.x;
				x = value.y;
				z = value.z;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double3 yyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double3(y, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double3 yyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double3(y, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double3 yyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double3(y, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double3 yzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double3(y, z, x);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				y = value.x;
				z = value.y;
				x = value.z;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double3 yzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double3(y, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double3 yzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double3(y, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double3 zxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double3(z, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double3 zxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double3(z, x, y);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				z = value.x;
				x = value.y;
				y = value.z;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double3 zxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double3(z, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double3 zyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double3(z, y, x);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				z = value.x;
				y = value.y;
				x = value.z;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double3 zyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double3(z, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double3 zyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double3(z, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double3 zzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double3(z, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double3 zzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double3(z, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double3 zzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double3(z, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double2 xx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double2(x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double2 xy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double2(x, y);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				x = value.x;
				y = value.y;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double2 xz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double2(x, z);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				x = value.x;
				z = value.y;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double2 yx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double2(y, x);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				y = value.x;
				x = value.y;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double2 yy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double2(y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double2 yz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double2(y, z);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				y = value.x;
				z = value.y;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double2 zx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double2(z, x);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				z = value.x;
				x = value.y;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double2 zy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double2(z, y);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				z = value.x;
				y = value.y;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public double2 zz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new double2(z, z);
			}
		}

		public unsafe double this[int index]
		{
			get
			{
				fixed (double3* ptr = &this)
				{
					return ((double*)ptr)[index];
				}
			}
			set
			{
				fixed (double* ptr = &x)
				{
					ptr[index] = value;
				}
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public double3(double x, double y, double z)
		{
			this.x = x;
			this.y = y;
			this.z = z;
		}

		[MethodImpl((MethodImplOptions)256)]
		public double3(double x, double2 yz)
		{
			this.x = x;
			y = yz.x;
			z = yz.y;
		}

		[MethodImpl((MethodImplOptions)256)]
		public double3(double2 xy, double z)
		{
			x = xy.x;
			y = xy.y;
			this.z = z;
		}

		[MethodImpl((MethodImplOptions)256)]
		public double3(double3 xyz)
		{
			x = xyz.x;
			y = xyz.y;
			z = xyz.z;
		}

		[MethodImpl((MethodImplOptions)256)]
		public double3(double v)
		{
			x = v;
			y = v;
			z = v;
		}

		[MethodImpl((MethodImplOptions)256)]
		public double3(bool v)
		{
			x = (v ? 1.0 : 0.0);
			y = (v ? 1.0 : 0.0);
			z = (v ? 1.0 : 0.0);
		}

		[MethodImpl((MethodImplOptions)256)]
		public double3(bool3 v)
		{
			x = (v.x ? 1.0 : 0.0);
			y = (v.y ? 1.0 : 0.0);
			z = (v.z ? 1.0 : 0.0);
		}

		[MethodImpl((MethodImplOptions)256)]
		public double3(int v)
		{
			x = v;
			y = v;
			z = v;
		}

		[MethodImpl((MethodImplOptions)256)]
		public double3(int3 v)
		{
			x = v.x;
			y = v.y;
			z = v.z;
		}

		[MethodImpl((MethodImplOptions)256)]
		public double3(uint v)
		{
			x = v;
			y = v;
			z = v;
		}

		[MethodImpl((MethodImplOptions)256)]
		public double3(uint3 v)
		{
			x = v.x;
			y = v.y;
			z = v.z;
		}

		[MethodImpl((MethodImplOptions)256)]
		public double3(half v)
		{
			x = v;
			y = v;
			z = v;
		}

		[MethodImpl((MethodImplOptions)256)]
		public double3(half3 v)
		{
			x = v.x;
			y = v.y;
			z = v.z;
		}

		[MethodImpl((MethodImplOptions)256)]
		public double3(float v)
		{
			x = v;
			y = v;
			z = v;
		}

		[MethodImpl((MethodImplOptions)256)]
		public double3(float3 v)
		{
			x = v.x;
			y = v.y;
			z = v.z;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static implicit operator double3(double v)
		{
			return new double3(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static explicit operator double3(bool v)
		{
			return new double3(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static explicit operator double3(bool3 v)
		{
			return new double3(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static implicit operator double3(int v)
		{
			return new double3(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static implicit operator double3(int3 v)
		{
			return new double3(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static implicit operator double3(uint v)
		{
			return new double3(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static implicit operator double3(uint3 v)
		{
			return new double3(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static implicit operator double3(half v)
		{
			return new double3(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static implicit operator double3(half3 v)
		{
			return new double3(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static implicit operator double3(float v)
		{
			return new double3(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static implicit operator double3(float3 v)
		{
			return new double3(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static double3 operator *(double3 lhs, double3 rhs)
		{
			return new double3(lhs.x * rhs.x, lhs.y * rhs.y, lhs.z * rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static double3 operator *(double3 lhs, double rhs)
		{
			return new double3(lhs.x * rhs, lhs.y * rhs, lhs.z * rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static double3 operator *(double lhs, double3 rhs)
		{
			return new double3(lhs * rhs.x, lhs * rhs.y, lhs * rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static double3 operator +(double3 lhs, double3 rhs)
		{
			return new double3(lhs.x + rhs.x, lhs.y + rhs.y, lhs.z + rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static double3 operator +(double3 lhs, double rhs)
		{
			return new double3(lhs.x + rhs, lhs.y + rhs, lhs.z + rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static double3 operator +(double lhs, double3 rhs)
		{
			return new double3(lhs + rhs.x, lhs + rhs.y, lhs + rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static double3 operator -(double3 lhs, double3 rhs)
		{
			return new double3(lhs.x - rhs.x, lhs.y - rhs.y, lhs.z - rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static double3 operator -(double3 lhs, double rhs)
		{
			return new double3(lhs.x - rhs, lhs.y - rhs, lhs.z - rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static double3 operator -(double lhs, double3 rhs)
		{
			return new double3(lhs - rhs.x, lhs - rhs.y, lhs - rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static double3 operator /(double3 lhs, double3 rhs)
		{
			return new double3(lhs.x / rhs.x, lhs.y / rhs.y, lhs.z / rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static double3 operator /(double3 lhs, double rhs)
		{
			return new double3(lhs.x / rhs, lhs.y / rhs, lhs.z / rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static double3 operator /(double lhs, double3 rhs)
		{
			return new double3(lhs / rhs.x, lhs / rhs.y, lhs / rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static double3 operator %(double3 lhs, double3 rhs)
		{
			return new double3(lhs.x % rhs.x, lhs.y % rhs.y, lhs.z % rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static double3 operator %(double3 lhs, double rhs)
		{
			return new double3(lhs.x % rhs, lhs.y % rhs, lhs.z % rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static double3 operator %(double lhs, double3 rhs)
		{
			return new double3(lhs % rhs.x, lhs % rhs.y, lhs % rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static double3 operator ++(double3 val)
		{
			return new double3(++val.x, ++val.y, ++val.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static double3 operator --(double3 val)
		{
			return new double3(--val.x, --val.y, --val.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator <(double3 lhs, double3 rhs)
		{
			return new bool3(lhs.x < rhs.x, lhs.y < rhs.y, lhs.z < rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator <(double3 lhs, double rhs)
		{
			return new bool3(lhs.x < rhs, lhs.y < rhs, lhs.z < rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator <(double lhs, double3 rhs)
		{
			return new bool3(lhs < rhs.x, lhs < rhs.y, lhs < rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator <=(double3 lhs, double3 rhs)
		{
			return new bool3(lhs.x <= rhs.x, lhs.y <= rhs.y, lhs.z <= rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator <=(double3 lhs, double rhs)
		{
			return new bool3(lhs.x <= rhs, lhs.y <= rhs, lhs.z <= rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator <=(double lhs, double3 rhs)
		{
			return new bool3(lhs <= rhs.x, lhs <= rhs.y, lhs <= rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator >(double3 lhs, double3 rhs)
		{
			return new bool3(lhs.x > rhs.x, lhs.y > rhs.y, lhs.z > rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator >(double3 lhs, double rhs)
		{
			return new bool3(lhs.x > rhs, lhs.y > rhs, lhs.z > rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator >(double lhs, double3 rhs)
		{
			return new bool3(lhs > rhs.x, lhs > rhs.y, lhs > rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator >=(double3 lhs, double3 rhs)
		{
			return new bool3(lhs.x >= rhs.x, lhs.y >= rhs.y, lhs.z >= rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator >=(double3 lhs, double rhs)
		{
			return new bool3(lhs.x >= rhs, lhs.y >= rhs, lhs.z >= rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator >=(double lhs, double3 rhs)
		{
			return new bool3(lhs >= rhs.x, lhs >= rhs.y, lhs >= rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static double3 operator -(double3 val)
		{
			return new double3(0.0 - val.x, 0.0 - val.y, 0.0 - val.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static double3 operator +(double3 val)
		{
			return new double3(val.x, val.y, val.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator ==(double3 lhs, double3 rhs)
		{
			return new bool3(lhs.x == rhs.x, lhs.y == rhs.y, lhs.z == rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator ==(double3 lhs, double rhs)
		{
			return new bool3(lhs.x == rhs, lhs.y == rhs, lhs.z == rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator ==(double lhs, double3 rhs)
		{
			return new bool3(lhs == rhs.x, lhs == rhs.y, lhs == rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator !=(double3 lhs, double3 rhs)
		{
			return new bool3(lhs.x != rhs.x, lhs.y != rhs.y, lhs.z != rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator !=(double3 lhs, double rhs)
		{
			return new bool3(lhs.x != rhs, lhs.y != rhs, lhs.z != rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator !=(double lhs, double3 rhs)
		{
			return new bool3(lhs != rhs.x, lhs != rhs.y, lhs != rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Equals(double3 rhs)
		{
			if (x == rhs.x && y == rhs.y)
			{
				return z == rhs.z;
			}
			return false;
		}

		public override bool Equals(object o)
		{
			if (o is double3 rhs)
			{
				return Equals(rhs);
			}
			return false;
		}

		[MethodImpl((MethodImplOptions)256)]
		public override int GetHashCode()
		{
			return (int)math.hash(this);
		}

		[MethodImpl((MethodImplOptions)256)]
		public override string ToString()
		{
			return $"double3({x}, {y}, {z})";
		}

		[MethodImpl((MethodImplOptions)256)]
		public string ToString(string format, IFormatProvider formatProvider)
		{
			return $"double3({x.ToString(format, formatProvider)}, {y.ToString(format, formatProvider)}, {z.ToString(format, formatProvider)})";
		}
	}
}
