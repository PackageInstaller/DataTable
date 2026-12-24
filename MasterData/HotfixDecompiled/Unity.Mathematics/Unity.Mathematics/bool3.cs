namespace Unity.Mathematics
{
	[Serializable]
	[Il2CppEagerStaticClassConstruction]
	[DebuggerTypeProxy(typeof(DebuggerProxy))]
	public struct bool3 : IEquatable<bool3>
	{
		internal sealed class DebuggerProxy
		{
			public bool x;

			public bool y;

			public bool z;

			public DebuggerProxy(bool3 v)
			{
				x = v.x;
				y = v.y;
				z = v.z;
			}
		}

		[MarshalAs(UnmanagedType.U1)]
		public bool x;

		[MarshalAs(UnmanagedType.U1)]
		public bool y;

		[MarshalAs(UnmanagedType.U1)]
		public bool z;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 xxxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(x, x, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 xxxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(x, x, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 xxxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(x, x, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 xxyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(x, x, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 xxyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(x, x, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 xxyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(x, x, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 xxzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(x, x, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 xxzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(x, x, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 xxzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(x, x, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 xyxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(x, y, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 xyxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(x, y, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 xyxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(x, y, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 xyyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(x, y, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 xyyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(x, y, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 xyyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(x, y, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 xyzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(x, y, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 xyzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(x, y, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 xyzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(x, y, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 xzxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(x, z, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 xzxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(x, z, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 xzxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(x, z, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 xzyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(x, z, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 xzyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(x, z, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 xzyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(x, z, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 xzzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(x, z, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 xzzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(x, z, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 xzzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(x, z, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 yxxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(y, x, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 yxxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(y, x, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 yxxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(y, x, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 yxyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(y, x, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 yxyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(y, x, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 yxyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(y, x, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 yxzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(y, x, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 yxzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(y, x, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 yxzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(y, x, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 yyxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(y, y, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 yyxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(y, y, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 yyxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(y, y, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 yyyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(y, y, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 yyyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(y, y, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 yyyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(y, y, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 yyzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(y, y, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 yyzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(y, y, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 yyzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(y, y, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 yzxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(y, z, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 yzxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(y, z, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 yzxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(y, z, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 yzyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(y, z, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 yzyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(y, z, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 yzyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(y, z, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 yzzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(y, z, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 yzzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(y, z, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 yzzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(y, z, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 zxxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(z, x, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 zxxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(z, x, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 zxxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(z, x, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 zxyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(z, x, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 zxyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(z, x, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 zxyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(z, x, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 zxzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(z, x, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 zxzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(z, x, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 zxzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(z, x, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 zyxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(z, y, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 zyxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(z, y, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 zyxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(z, y, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 zyyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(z, y, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 zyyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(z, y, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 zyyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(z, y, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 zyzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(z, y, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 zyzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(z, y, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 zyzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(z, y, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 zzxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(z, z, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 zzxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(z, z, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 zzxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(z, z, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 zzyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(z, z, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 zzyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(z, z, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 zzyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(z, z, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 zzzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(z, z, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 zzzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(z, z, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool4 zzzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool4(z, z, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool3 xxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool3(x, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool3 xxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool3(x, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool3 xxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool3(x, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool3 xyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool3(x, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool3 xyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool3(x, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool3 xyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool3(x, y, z);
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
		public bool3 xzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool3(x, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool3 xzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool3(x, z, y);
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
		public bool3 xzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool3(x, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool3 yxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool3(y, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool3 yxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool3(y, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool3 yxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool3(y, x, z);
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
		public bool3 yyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool3(y, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool3 yyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool3(y, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool3 yyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool3(y, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool3 yzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool3(y, z, x);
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
		public bool3 yzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool3(y, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool3 yzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool3(y, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool3 zxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool3(z, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool3 zxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool3(z, x, y);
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
		public bool3 zxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool3(z, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool3 zyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool3(z, y, x);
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
		public bool3 zyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool3(z, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool3 zyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool3(z, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool3 zzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool3(z, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool3 zzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool3(z, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool3 zzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool3(z, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool2 xx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool2(x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool2 xy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool2(x, y);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				x = value.x;
				y = value.y;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool2 xz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool2(x, z);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				x = value.x;
				z = value.y;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool2 yx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool2(y, x);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				y = value.x;
				x = value.y;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool2 yy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool2(y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool2 yz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool2(y, z);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				y = value.x;
				z = value.y;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool2 zx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool2(z, x);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				z = value.x;
				x = value.y;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool2 zy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool2(z, y);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				z = value.x;
				y = value.y;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool2 zz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new bool2(z, z);
			}
		}

		public unsafe bool this[int index]
		{
			get
			{
				fixed (bool3* ptr = &this)
				{
					return ((bool*)ptr)[index];
				}
			}
			set
			{
				fixed (bool* ptr = &x)
				{
					ptr[index] = value;
				}
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool3(bool x, bool y, bool z)
		{
			this.x = x;
			this.y = y;
			this.z = z;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool3(bool x, bool2 yz)
		{
			this.x = x;
			y = yz.x;
			z = yz.y;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool3(bool2 xy, bool z)
		{
			x = xy.x;
			y = xy.y;
			this.z = z;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool3(bool3 xyz)
		{
			x = xyz.x;
			y = xyz.y;
			z = xyz.z;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool3(bool v)
		{
			x = v;
			y = v;
			z = v;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static implicit operator bool3(bool v)
		{
			return new bool3(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator ==(bool3 lhs, bool3 rhs)
		{
			return new bool3(lhs.x == rhs.x, lhs.y == rhs.y, lhs.z == rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator ==(bool3 lhs, bool rhs)
		{
			return new bool3(lhs.x == rhs, lhs.y == rhs, lhs.z == rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator ==(bool lhs, bool3 rhs)
		{
			return new bool3(lhs == rhs.x, lhs == rhs.y, lhs == rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator !=(bool3 lhs, bool3 rhs)
		{
			return new bool3(lhs.x != rhs.x, lhs.y != rhs.y, lhs.z != rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator !=(bool3 lhs, bool rhs)
		{
			return new bool3(lhs.x != rhs, lhs.y != rhs, lhs.z != rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator !=(bool lhs, bool3 rhs)
		{
			return new bool3(lhs != rhs.x, lhs != rhs.y, lhs != rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator !(bool3 val)
		{
			return new bool3(!val.x, !val.y, !val.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator &(bool3 lhs, bool3 rhs)
		{
			return new bool3(lhs.x & rhs.x, lhs.y & rhs.y, lhs.z & rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator &(bool3 lhs, bool rhs)
		{
			return new bool3(lhs.x & rhs, lhs.y & rhs, lhs.z & rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator &(bool lhs, bool3 rhs)
		{
			return new bool3(lhs & rhs.x, lhs & rhs.y, lhs & rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator |(bool3 lhs, bool3 rhs)
		{
			return new bool3(lhs.x | rhs.x, lhs.y | rhs.y, lhs.z | rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator |(bool3 lhs, bool rhs)
		{
			return new bool3(lhs.x | rhs, lhs.y | rhs, lhs.z | rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator |(bool lhs, bool3 rhs)
		{
			return new bool3(lhs | rhs.x, lhs | rhs.y, lhs | rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator ^(bool3 lhs, bool3 rhs)
		{
			return new bool3(lhs.x ^ rhs.x, lhs.y ^ rhs.y, lhs.z ^ rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator ^(bool3 lhs, bool rhs)
		{
			return new bool3(lhs.x ^ rhs, lhs.y ^ rhs, lhs.z ^ rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator ^(bool lhs, bool3 rhs)
		{
			return new bool3(lhs ^ rhs.x, lhs ^ rhs.y, lhs ^ rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Equals(bool3 rhs)
		{
			if (x == rhs.x && y == rhs.y)
			{
				return z == rhs.z;
			}
			return false;
		}

		public override bool Equals(object o)
		{
			if (o is bool3 rhs)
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
			return $"bool3({x}, {y}, {z})";
		}
	}
}
