namespace UnityEngine.Rendering.Universal
{
	internal static class SpaceFillingCurves
	{
		private static uint Part1By1(uint x)
		{
			if (WrappersManagerImpl.IsPatched(2279))
			{
				return WrappersManagerImpl.GetPatch(2279).__Gen_Wrap_462(x);
			}
			x &= 0xFFFF;
			x = (x ^ (x << 8)) & 0xFF00FF;
			x = (x ^ (x << 4)) & 0xF0F0F0F;
			x = (x ^ (x << 2)) & 0x33333333;
			x = (x ^ (x << 1)) & 0x55555555;
			return x;
		}

		private static uint Compact1By1(uint x)
		{
			if (WrappersManagerImpl.IsPatched(1812))
			{
				return WrappersManagerImpl.GetPatch(1812).__Gen_Wrap_462(x);
			}
			x &= 0x55555555;
			x = (x ^ (x >> 1)) & 0x33333333;
			x = (x ^ (x >> 2)) & 0xF0F0F0F;
			x = (x ^ (x >> 4)) & 0xFF00FF;
			x = (x ^ (x >> 8)) & 0xFFFF;
			return x;
		}

		public static uint EncodeMorton2D(uint2 coord)
		{
			if (WrappersManagerImpl.IsPatched(2280))
			{
				return WrappersManagerImpl.GetPatch(2280).__Gen_Wrap_753(coord);
			}
			return (Part1By1(coord.y) << 1) + Part1By1(coord.x);
		}

		public static uint2 DecodeMorton2D(uint code)
		{
			if (WrappersManagerImpl.IsPatched(1811))
			{
				return WrappersManagerImpl.GetPatch(1811).__Gen_Wrap_578(code);
			}
			return math.uint2(Compact1By1(code), Compact1By1(code >> 1));
		}
	}
}
