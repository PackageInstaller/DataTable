namespace UnityEngine.Rendering.Universal.LibTessDotNet
{
	internal static class Geom
	{
		public static bool IsWindingInside(WindingRule rule, int n)
		{
			if (WrappersManagerImpl.IsPatched(928))
			{
				return WrappersManagerImpl.GetPatch(928).__Gen_Wrap_358(rule, n);
			}
			switch (rule)
			{
			case WindingRule.EvenOdd:
				return (n & 1) == 1;
			case WindingRule.NonZero:
				return n != 0;
			case WindingRule.Positive:
				return n > 0;
			case WindingRule.Negative:
				return n < 0;
			case WindingRule.AbsGeqTwo:
				if (n < 2)
				{
					return n <= -2;
				}
				return true;
			default:
				throw new Exception("Wrong winding rule");
			}
		}

		public static bool VertCCW(MeshUtils.Vertex u, MeshUtils.Vertex v, MeshUtils.Vertex w)
		{
			if (WrappersManagerImpl.IsPatched(961))
			{
				return WrappersManagerImpl.GetPatch(961).__Gen_Wrap_128(u, v, w);
			}
			return u._s * (v._t - w._t) + v._s * (w._t - u._t) + w._s * (u._t - v._t) >= 0f;
		}

		public static bool VertEq(MeshUtils.Vertex lhs, MeshUtils.Vertex rhs)
		{
			if (WrappersManagerImpl.IsPatched(904))
			{
				return WrappersManagerImpl.GetPatch(904).__Gen_Wrap_129(lhs, rhs);
			}
			if (lhs._s == rhs._s)
			{
				return lhs._t == rhs._t;
			}
			return false;
		}

		public static bool VertLeq(MeshUtils.Vertex lhs, MeshUtils.Vertex rhs)
		{
			if (WrappersManagerImpl.IsPatched(909))
			{
				return WrappersManagerImpl.GetPatch(909).__Gen_Wrap_129(lhs, rhs);
			}
			if (!(lhs._s < rhs._s))
			{
				if (lhs._s == rhs._s)
				{
					return lhs._t <= rhs._t;
				}
				return false;
			}
			return true;
		}

		public static float EdgeEval(MeshUtils.Vertex u, MeshUtils.Vertex v, MeshUtils.Vertex w)
		{
			if (WrappersManagerImpl.IsPatched(915))
			{
				return WrappersManagerImpl.GetPatch(915).__Gen_Wrap_353(u, v, w);
			}
			float num = v._s - u._s;
			float num2 = w._s - v._s;
			if (num + num2 > 0f)
			{
				if (num < num2)
				{
					return v._t - u._t + (u._t - w._t) * (num / (num + num2));
				}
				return v._t - w._t + (w._t - u._t) * (num2 / (num + num2));
			}
			return 0f;
		}

		public static float EdgeSign(MeshUtils.Vertex u, MeshUtils.Vertex v, MeshUtils.Vertex w)
		{
			if (WrappersManagerImpl.IsPatched(914))
			{
				return WrappersManagerImpl.GetPatch(914).__Gen_Wrap_353(u, v, w);
			}
			float num = v._s - u._s;
			float num2 = w._s - v._s;
			if (num + num2 > 0f)
			{
				return (v._t - w._t) * num + (v._t - u._t) * num2;
			}
			return 0f;
		}

		public static bool TransLeq(MeshUtils.Vertex lhs, MeshUtils.Vertex rhs)
		{
			if (WrappersManagerImpl.IsPatched(938))
			{
				return WrappersManagerImpl.GetPatch(938).__Gen_Wrap_129(lhs, rhs);
			}
			if (!(lhs._t < rhs._t))
			{
				if (lhs._t == rhs._t)
				{
					return lhs._s <= rhs._s;
				}
				return false;
			}
			return true;
		}

		public static float TransEval(MeshUtils.Vertex u, MeshUtils.Vertex v, MeshUtils.Vertex w)
		{
			if (WrappersManagerImpl.IsPatched(939))
			{
				return WrappersManagerImpl.GetPatch(939).__Gen_Wrap_353(u, v, w);
			}
			float num = v._t - u._t;
			float num2 = w._t - v._t;
			if (num + num2 > 0f)
			{
				if (num < num2)
				{
					return v._s - u._s + (u._s - w._s) * (num / (num + num2));
				}
				return v._s - w._s + (w._s - u._s) * (num2 / (num + num2));
			}
			return 0f;
		}

		public static float TransSign(MeshUtils.Vertex u, MeshUtils.Vertex v, MeshUtils.Vertex w)
		{
			if (WrappersManagerImpl.IsPatched(940))
			{
				return WrappersManagerImpl.GetPatch(940).__Gen_Wrap_353(u, v, w);
			}
			float num = v._t - u._t;
			float num2 = w._t - v._t;
			if (num + num2 > 0f)
			{
				return (v._s - w._s) * num + (v._s - u._s) * num2;
			}
			return 0f;
		}

		public static bool EdgeGoesLeft(MeshUtils.Edge e)
		{
			if (WrappersManagerImpl.IsPatched(955))
			{
				return WrappersManagerImpl.GetPatch(955).__Gen_Wrap_0(e);
			}
			return VertLeq(e._Dst, e._Org);
		}

		public static bool EdgeGoesRight(MeshUtils.Edge e)
		{
			if (WrappersManagerImpl.IsPatched(956))
			{
				return WrappersManagerImpl.GetPatch(956).__Gen_Wrap_0(e);
			}
			return VertLeq(e._Org, e._Dst);
		}

		public static float VertL1dist(MeshUtils.Vertex u, MeshUtils.Vertex v)
		{
			if (WrappersManagerImpl.IsPatched(948))
			{
				return WrappersManagerImpl.GetPatch(948).__Gen_Wrap_337(u, v);
			}
			return Math.Abs(u._s - v._s) + Math.Abs(u._t - v._t);
		}

		public static void AddWinding(MeshUtils.Edge eDst, MeshUtils.Edge eSrc)
		{
			if (WrappersManagerImpl.IsPatched(911))
			{
				WrappersManagerImpl.GetPatch(911).__Gen_Wrap_38(eDst, eSrc);
				return;
			}
			eDst._winding += eSrc._winding;
			eDst._Sym._winding += eSrc._Sym._winding;
		}

		public static float Interpolate(float a, float x, float b, float y)
		{
			if (WrappersManagerImpl.IsPatched(937))
			{
				return WrappersManagerImpl.GetPatch(937).__Gen_Wrap_360(a, x, b, y);
			}
			if (a < 0f)
			{
				a = 0f;
			}
			if (b < 0f)
			{
				b = 0f;
			}
			if (!(a <= b))
			{
				return y + (x - y) * (b / (a + b));
			}
			if (b != 0f)
			{
				return x + (y - x) * (a / (a + b));
			}
			return (x + y) / 2f;
		}

		private static void Swap(ref MeshUtils.Vertex a, ref MeshUtils.Vertex b)
		{
			if (WrappersManagerImpl.IsPatched(936))
			{
				WrappersManagerImpl.GetPatch(936).__Gen_Wrap_359(ref a, ref b);
				return;
			}
			MeshUtils.Vertex vertex = a;
			a = b;
			b = vertex;
		}

		public static void EdgeIntersect(MeshUtils.Vertex o1, MeshUtils.Vertex d1, MeshUtils.Vertex o2, MeshUtils.Vertex d2, MeshUtils.Vertex v)
		{
			if (WrappersManagerImpl.IsPatched(935))
			{
				WrappersManagerImpl.GetPatch(935).__Gen_Wrap_361(o1, d1, o2, d2, v);
				return;
			}
			if (!VertLeq(o1, d1))
			{
				Swap(ref o1, ref d1);
			}
			if (!VertLeq(o2, d2))
			{
				Swap(ref o2, ref d2);
			}
			if (!VertLeq(o1, o2))
			{
				Swap(ref o1, ref o2);
				Swap(ref d1, ref d2);
			}
			if (!VertLeq(o2, d1))
			{
				v._s = (o2._s + d1._s) / 2f;
			}
			else if (VertLeq(d1, d2))
			{
				float num = EdgeEval(o1, o2, d1);
				float num2 = EdgeEval(o2, d1, d2);
				if (num + num2 < 0f)
				{
					num = 0f - num;
					num2 = 0f - num2;
				}
				v._s = Interpolate(num, o2._s, num2, d1._s);
			}
			else
			{
				float num3 = EdgeSign(o1, o2, d1);
				float num4 = 0f - EdgeSign(o1, d2, d1);
				if (num3 + num4 < 0f)
				{
					num3 = 0f - num3;
					num4 = 0f - num4;
				}
				v._s = Interpolate(num3, o2._s, num4, d2._s);
			}
			if (!TransLeq(o1, d1))
			{
				Swap(ref o1, ref d1);
			}
			if (!TransLeq(o2, d2))
			{
				Swap(ref o2, ref d2);
			}
			if (!TransLeq(o1, o2))
			{
				Swap(ref o1, ref o2);
				Swap(ref d1, ref d2);
			}
			if (!TransLeq(o2, d1))
			{
				v._t = (o2._t + d1._t) / 2f;
			}
			else if (TransLeq(d1, d2))
			{
				float num5 = TransEval(o1, o2, d1);
				float num6 = TransEval(o2, d1, d2);
				if (num5 + num6 < 0f)
				{
					num5 = 0f - num5;
					num6 = 0f - num6;
				}
				v._t = Interpolate(num5, o2._t, num6, d1._t);
			}
			else
			{
				float num7 = TransSign(o1, o2, d1);
				float num8 = 0f - TransSign(o1, d2, d1);
				if (num7 + num8 < 0f)
				{
					num7 = 0f - num7;
					num8 = 0f - num8;
				}
				v._t = Interpolate(num7, o2._t, num8, d2._t);
			}
		}
	}
}
