namespace Unity.Mathematics
{
	[Serializable]
	[Il2CppEagerStaticClassConstruction]
	[DebuggerTypeProxy(typeof(DebuggerProxy))]
	public struct half3 : IEquatable<half3>, IFormattable
	{
		internal sealed class DebuggerProxy
		{
			public half x;

			public half y;

			public half z;

			public DebuggerProxy(half3 v)
			{
				x = v.x;
				y = v.y;
				z = v.z;
			}
		}

		public half x;

		public half y;

		public half z;

		public static readonly half3 zero;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 xxxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(x, x, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 xxxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(x, x, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 xxxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(x, x, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 xxyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(x, x, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 xxyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(x, x, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 xxyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(x, x, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 xxzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(x, x, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 xxzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(x, x, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 xxzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(x, x, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 xyxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(x, y, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 xyxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(x, y, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 xyxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(x, y, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 xyyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(x, y, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 xyyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(x, y, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 xyyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(x, y, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 xyzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(x, y, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 xyzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(x, y, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 xyzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(x, y, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 xzxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(x, z, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 xzxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(x, z, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 xzxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(x, z, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 xzyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(x, z, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 xzyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(x, z, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 xzyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(x, z, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 xzzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(x, z, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 xzzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(x, z, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 xzzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(x, z, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 yxxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(y, x, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 yxxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(y, x, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 yxxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(y, x, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 yxyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(y, x, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 yxyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(y, x, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 yxyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(y, x, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 yxzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(y, x, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 yxzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(y, x, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 yxzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(y, x, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 yyxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(y, y, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 yyxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(y, y, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 yyxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(y, y, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 yyyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(y, y, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 yyyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(y, y, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 yyyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(y, y, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 yyzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(y, y, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 yyzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(y, y, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 yyzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(y, y, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 yzxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(y, z, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 yzxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(y, z, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 yzxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(y, z, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 yzyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(y, z, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 yzyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(y, z, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 yzyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(y, z, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 yzzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(y, z, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 yzzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(y, z, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 yzzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(y, z, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 zxxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(z, x, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 zxxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(z, x, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 zxxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(z, x, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 zxyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(z, x, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 zxyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(z, x, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 zxyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(z, x, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 zxzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(z, x, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 zxzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(z, x, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 zxzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(z, x, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 zyxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(z, y, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 zyxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(z, y, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 zyxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(z, y, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 zyyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(z, y, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 zyyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(z, y, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 zyyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(z, y, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 zyzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(z, y, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 zyzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(z, y, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 zyzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(z, y, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 zzxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(z, z, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 zzxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(z, z, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 zzxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(z, z, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 zzyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(z, z, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 zzyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(z, z, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 zzyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(z, z, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 zzzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(z, z, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 zzzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(z, z, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half4 zzzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half4(z, z, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half3 xxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half3(x, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half3 xxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half3(x, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half3 xxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half3(x, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half3 xyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half3(x, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half3 xyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half3(x, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half3 xyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half3(x, y, z);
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
		public half3 xzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half3(x, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half3 xzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half3(x, z, y);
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
		public half3 xzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half3(x, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half3 yxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half3(y, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half3 yxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half3(y, x, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half3 yxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half3(y, x, z);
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
		public half3 yyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half3(y, y, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half3 yyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half3(y, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half3 yyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half3(y, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half3 yzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half3(y, z, x);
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
		public half3 yzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half3(y, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half3 yzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half3(y, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half3 zxx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half3(z, x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half3 zxy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half3(z, x, y);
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
		public half3 zxz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half3(z, x, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half3 zyx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half3(z, y, x);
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
		public half3 zyy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half3(z, y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half3 zyz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half3(z, y, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half3 zzx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half3(z, z, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half3 zzy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half3(z, z, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half3 zzz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half3(z, z, z);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half2 xx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half2(x, x);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half2 xy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half2(x, y);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				x = value.x;
				y = value.y;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half2 xz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half2(x, z);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				x = value.x;
				z = value.y;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half2 yx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half2(y, x);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				y = value.x;
				x = value.y;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half2 yy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half2(y, y);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half2 yz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half2(y, z);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				y = value.x;
				z = value.y;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half2 zx
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half2(z, x);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				z = value.x;
				x = value.y;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half2 zy
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half2(z, y);
			}
			[MethodImpl((MethodImplOptions)256)]
			set
			{
				z = value.x;
				y = value.y;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public half2 zz
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return new half2(z, z);
			}
		}

		public unsafe half this[int index]
		{
			get
			{
				fixed (half3* ptr = &this)
				{
					return ((half*)ptr)[index];
				}
			}
			set
			{
				fixed (half* ptr = &x)
				{
					ptr[index] = value;
				}
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public half3(half x, half y, half z)
		{
			this.x = x;
			this.y = y;
			this.z = z;
		}

		[MethodImpl((MethodImplOptions)256)]
		public half3(half x, half2 yz)
		{
			this.x = x;
			y = yz.x;
			z = yz.y;
		}

		[MethodImpl((MethodImplOptions)256)]
		public half3(half2 xy, half z)
		{
			x = xy.x;
			y = xy.y;
			this.z = z;
		}

		[MethodImpl((MethodImplOptions)256)]
		public half3(half3 xyz)
		{
			x = xyz.x;
			y = xyz.y;
			z = xyz.z;
		}

		[MethodImpl((MethodImplOptions)256)]
		public half3(half v)
		{
			x = v;
			y = v;
			z = v;
		}

		[MethodImpl((MethodImplOptions)256)]
		public half3(float v)
		{
			x = (half)v;
			y = (half)v;
			z = (half)v;
		}

		[MethodImpl((MethodImplOptions)256)]
		public half3(float3 v)
		{
			x = (half)v.x;
			y = (half)v.y;
			z = (half)v.z;
		}

		[MethodImpl((MethodImplOptions)256)]
		public half3(double v)
		{
			x = (half)v;
			y = (half)v;
			z = (half)v;
		}

		[MethodImpl((MethodImplOptions)256)]
		public half3(double3 v)
		{
			x = (half)v.x;
			y = (half)v.y;
			z = (half)v.z;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static implicit operator half3(half v)
		{
			return new half3(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static explicit operator half3(float v)
		{
			return new half3(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static explicit operator half3(float3 v)
		{
			return new half3(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static explicit operator half3(double v)
		{
			return new half3(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static explicit operator half3(double3 v)
		{
			return new half3(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator ==(half3 lhs, half3 rhs)
		{
			return new bool3(lhs.x == rhs.x, lhs.y == rhs.y, lhs.z == rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator ==(half3 lhs, half rhs)
		{
			return new bool3(lhs.x == rhs, lhs.y == rhs, lhs.z == rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator ==(half lhs, half3 rhs)
		{
			return new bool3(lhs == rhs.x, lhs == rhs.y, lhs == rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator !=(half3 lhs, half3 rhs)
		{
			return new bool3(lhs.x != rhs.x, lhs.y != rhs.y, lhs.z != rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator !=(half3 lhs, half rhs)
		{
			return new bool3(lhs.x != rhs, lhs.y != rhs, lhs.z != rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3 operator !=(half lhs, half3 rhs)
		{
			return new bool3(lhs != rhs.x, lhs != rhs.y, lhs != rhs.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Equals(half3 rhs)
		{
			if (x == rhs.x && y == rhs.y)
			{
				return z == rhs.z;
			}
			return false;
		}

		public override bool Equals(object o)
		{
			if (o is half3 rhs)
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
			return $"half3({x}, {y}, {z})";
		}

		[MethodImpl((MethodImplOptions)256)]
		public string ToString(string format, IFormatProvider formatProvider)
		{
			return $"half3({x.ToString(format, formatProvider)}, {y.ToString(format, formatProvider)}, {z.ToString(format, formatProvider)})";
		}
	}
}
