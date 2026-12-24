namespace VGame.TranslucentImage
{
	public static class RectUtils
	{
		internal static bool ApproximateEqual01(Rect a, Rect b)
		{
			if (QuickApproximate01(a.x, b.x) && QuickApproximate01(a.y, b.y) && QuickApproximate01(a.width, b.width))
			{
				return QuickApproximate01(a.height, b.height);
			}
			return false;
		}

		private static bool QuickApproximate01(float a, float b)
		{
			return Mathf.Abs(b - a) < 5.9604645E-08f;
		}

		public static Rect Intersect(Rect a, Rect b)
		{
			float num = Mathf.Max(a.xMin, b.xMin);
			float num2 = Mathf.Min(a.xMax, b.xMax);
			float num3 = Mathf.Max(a.yMin, b.yMin);
			float num4 = Mathf.Min(a.yMax, b.yMax);
			if (num < num2 && num3 < num4)
			{
				return new Rect(num, num3, num2 - num, num4 - num3);
			}
			return Rect.zero;
		}

		public static Rect Crop(Rect src, Rect cropRegion)
		{
			Rect result = src;
			result.x += cropRegion.x * result.width;
			result.y += cropRegion.y * result.height;
			result.width *= cropRegion.width;
			result.height *= cropRegion.height;
			return result;
		}

		public static Vector4 ToMinMaxVector(Rect rect)
		{
			return new Vector4(rect.xMin, rect.yMin, rect.xMax, rect.yMax);
		}

		public static Vector4 ToVector4(Rect rect)
		{
			return new Vector4(rect.xMin, rect.yMin, rect.width, rect.height);
		}

		public static Rect Expand(Rect rect, Vector2 padding)
		{
			return new Rect(rect.x - padding.x, rect.y - padding.y, rect.width + 2f * padding.x, rect.height + 2f * padding.y);
		}
	}
}
