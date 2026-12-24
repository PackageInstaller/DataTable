namespace VGame.Battle.Model
{
	public static class CollectionExt
	{
		public static int IntersectCount<T>(this T[] self, IList<T> other)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((1541501789 ^ 0x5287FC57));
			}
			int num = 0;
			for (int i = 0; i < self.Length; i += 1)
			{
				for (int j = 0; j < other.Count; j += 1)
				{
					if (object.Equals(self[i], other[j]))
					{
						num = ExprUtility.Add((num), (1));
					}
				}
			}
			return num;
		}

		public static bool ArrayIntersect<T>(this T[] self, IList<T> other)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((409115260));
			}
			for (int num = ExprUtility.Multiply((-1691519837), (0)); num < self.Length; num = ExprUtility.Add((num), (ExprUtility.Xor((-2097817526), (-2097817525)))))
			{
				for (int i = 0; i < other.Count; i += 1)
				{
					if (object.Equals(self[num], other[i]))
					{
						return (byte)(1) != 0;
					}
				}
			}
			return (byte)(0) != 0;
		}

		public static bool ArrayContains<T>(this T[] self, IList<T> other)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((386653018));
			}
			if (self.Length < other.Count)
			{
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
			return self.IntersectCount(other) == other.Count;
		}
	}
}
