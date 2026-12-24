namespace Game.Base.DataStructure.Algorithms
{
	public static class InsertionSort
	{
		public static void Sort<T, TComparer>(IList<T> list) where TComparer : struct, IComparer<T>
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Add((-686335194), (789883991))));
			}
			int count = list.Count;
			TComparer val = default;
			for (int num = 1; num < count; num = ExprUtility.Add((num), (1)))
			{
				T val2 = list[num];
				int num2 = num - (1);
				while (num2 >= ExprUtility.Multiply((-1691519837), (0)) && val.Compare(list[num2], val2) > 0)
				{
					int index = num2 + (1);
					T value = list[num2];
					if (TraceRt.On)
					{
						TraceRt.WS((722764688 ^ 0x25523B27));
					}
					list[index] = value;
					num2 -= 1;
				}
				int index2 = num2 + (1);
				if (TraceRt.On)
				{
					TraceRt.WS((89435347));
				}
				list[index2] = val2;
			}
		}
	}
}
