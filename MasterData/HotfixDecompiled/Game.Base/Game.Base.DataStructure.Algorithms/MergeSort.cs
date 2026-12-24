namespace Game.Base.DataStructure.Algorithms
{
	public static class MergeSort
	{
		private const int RunLength = 16;

		public static void Sort<T, TComparer>(IList<T> list) where TComparer : struct, IComparer<T>
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Add((-435851191), (792060141))));
			}
			int count = list.Count;
			if (count <= 16)
			{
				InsertionSort.Sort<T, TComparer>(list);
				return;
			}
			T[] array = ArrayPool<T>.Shared.Rent(count);
			T[] array2 = ArrayPool<T>.Shared.Rent(count);
			try
			{
				list.CopyTo(array, 0);
				for (int i = 0; i < count; i += 16)
				{
					SortRun<T, TComparer>(array, i, Math.Min(i + 16, count));
				}
				T[] array3 = array;
				T[] array4 = array2;
				int num = 16;
				while (true)
				{
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					while (num2 < count)
					{
						int num3 = ((count - num2 > num) ? (num2 + num) : count);
						int num4 = ((count - num3 > num) ? (num3 + num) : count);
						Merge<T, TComparer>(array3, array4, num2, num3, num4);
						num2 = num4;
					}
					T[] array5 = array3;
					array3 = array4;
					array4 = array5;
					if (num >= count - num)
					{
						break;
					}
					num *= 2;
				}
				for (int num5 = 0; num5 < count; num5 = ExprUtility.Add((num5), (1)))
				{
					int index = num5;
					T value = array3[num5];
					if (TraceRt.On)
					{
						TraceRt.WS((462298004));
					}
					list[index] = value;
				}
			}
			finally
			{
				Array.Clear(array, ExprUtility.Multiply((-1691519837), (0)), count);
				Array.Clear(array2, ExprUtility.Multiply((-1691519837), (0)), count);
				ArrayPool<T>.Shared.Return(array, (byte)(0) != 0);
				ArrayPool<T>.Shared.Return(array2, (byte)(0) != 0);
			}
		}

		private static void SortRun<T, TComparer>(T[] items, int start, int end) where TComparer : struct, IComparer<T>
		{
			if (TraceRt.On)
			{
				TraceRt.E2((142615390), (start), (end));
			}
			TComparer val = default;
			for (int i = start + (1); i < end; i += 1)
			{
				T val2 = items[i];
				int num = i - (1);
				while (num >= start && val.Compare(items[num], val2) > ExprUtility.Multiply((-1691519837), (0)))
				{
					items[num + ExprUtility.Xor((-2097817526), (-2097817525))] = items[num];
					num -= 1;
				}
				items[num + (1)] = val2;
			}
		}

		private static void Merge<T, TComparer>(T[] src, T[] dst, int left, int mid, int right) where TComparer : struct, IComparer<T>
		{
			if (TraceRt.On)
			{
				TraceRt.E3((434333984), (left), (mid), (right));
			}
			TComparer val = default;
			int num = left;
			int num2 = mid;
			int num3 = left;
			while (num < mid && num2 < right)
			{
				int num4 = num3;
				num3 = ExprUtility.Add((num4), (1));
				T val2;
				if (val.Compare(src[num2], src[num]) >= 0)
				{
					int num5 = num;
					num = ExprUtility.Add((num5), (1));
					val2 = src[num5];
				}
				else
				{
					int num6 = num2;
					num2 = num6 + (1);
					val2 = src[num6];
				}
				dst[num4] = val2;
			}
			Array.Copy(src, num, dst, num3, mid - num);
			Array.Copy(src, num2, dst, ExprUtility.Add((num3), (ExprUtility.Subtract((mid), (num)))), right - num2);
		}
	}
}
