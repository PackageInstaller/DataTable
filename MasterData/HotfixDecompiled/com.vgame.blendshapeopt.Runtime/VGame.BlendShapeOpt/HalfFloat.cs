namespace VGame.BlendShapeOpt
{
	public static class HalfFloat
	{
		public static ushort FromFloat(float value)
		{
			uint num = (uint)BitConverter.SingleToInt32Bits(value);
			uint num2 = (num >> 16) & 0x8000;
			int num3 = (int)(((num >> 23) & 0xFF) - 127 + 15);
			uint num4 = (num >> 13) & 0x3FF;
			if (num3 <= 0)
			{
				if (num3 < -10)
				{
					return (ushort)num2;
				}
				num4 = ((num & 0x7FFFFF) | 0x800000) >> 1 - num3 + 13;
				return (ushort)(num2 | num4);
			}
			if (num3 >= 31)
			{
				if (((num >> 23) & 0xFF) == 255 && (num & 0x7FFFFF) != 0)
				{
					return (ushort)(num2 | 0x7E00);
				}
				return (ushort)(num2 | 0x7C00);
			}
			return (ushort)(num2 | (uint)(num3 << 10) | num4);
		}

		public static float ToFloat(ushort half)
		{
			uint num = (uint)((half & 0x8000) << 16);
			int num2 = (half >> 10) & 0x1F;
			uint num3 = (uint)(half & 0x3FF);
			switch (num2)
			{
			case 0:
				if (num3 == 0)
				{
					return BitConverter.Int32BitsToSingle((int)num);
				}
				while ((num3 & 0x400) == 0)
				{
					num3 <<= 1;
					num2--;
				}
				num2++;
				num3 &= 0x3FF;
				break;
			case 31:
				return BitConverter.Int32BitsToSingle((int)(num | 0x7F800000 | (num3 << 13)));
			}
			return BitConverter.Int32BitsToSingle((int)(num | (uint)(num2 - 15 + 127 << 23) | (num3 << 13)));
		}

		public static void EncodeVector3(Vector3 v, out ushort x, out ushort y, out ushort z)
		{
			x = FromFloat(v.x);
			y = FromFloat(v.y);
			z = FromFloat(v.z);
		}

		public static Vector3 DecodeVector3(ushort x, ushort y, ushort z)
		{
			return new Vector3(ToFloat(x), ToFloat(y), ToFloat(z));
		}
	}
}
