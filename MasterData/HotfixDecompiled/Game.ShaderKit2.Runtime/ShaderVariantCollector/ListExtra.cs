namespace ShaderVariantCollector
{
	public static class ListExtra
	{
		public static int FindIndex<T, C>(this IList<T> list, C ctx, Func<T, C, bool> match)
		{
			int i = 0;
			for (int count = list.Count; i < count; i++)
			{
				if (match(list[i], ctx))
				{
					return i;
				}
			}
			return -1;
		}

		public static int RemoveAllEx<T, C>(List<T> list, C ctx, Func<T, C, bool> match)
		{
			int count = list.Count;
			int num = 0;
			for (int i = 0; i < count; i++)
			{
				if (!match(list[i], ctx))
				{
					continue;
				}
				int num2 = i++;
				for (; i < count; i++)
				{
					if (!match(list[i], ctx))
					{
						list[num2++] = list[i];
					}
				}
				num = count - num2;
				list.RemoveRange(num2, num);
				break;
			}
			return num;
		}

		public static int RemoveAll<T, C>(this List<T> list, C ctx, Func<T, C, bool> match)
		{
			return RemoveAllEx(list, ctx, match);
		}
	}
}
