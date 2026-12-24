namespace YIUIFramework
{
	public static class ListExt
	{
		public static Dictionary<TKey, TItem> ToDictionary<TKey, TItem>(this IList<TItem> list, Func<TItem, TKey> getKeyHandler)
		{
			if (list == null)
			{
				return EmptyValue<Dictionary<TKey, TItem>>.Value;
			}
			Dictionary<TKey, TItem> dictionary = new Dictionary<TKey, TItem>(list.Count);
			for (int i = 0; i < list.Count; i++)
			{
				dictionary[getKeyHandler(list[i])] = list[i];
			}
			return dictionary;
		}

		public static void OrderSelf<TSource, TKey>(this IList<TSource> source, Func<TSource, TKey> keySelector, bool isDescending = false)
		{
			IOrderedEnumerable<TSource> orderedEnumerable = ((!isDescending) ? source.OrderBy(keySelector) : source.OrderByDescending(keySelector));
			int num = 0;
			foreach (TSource item in orderedEnumerable)
			{
				source[num] = item;
				num++;
			}
		}

		public static T Pop<T>(this IList<T> list)
		{
			if (list.Count < 1)
			{
				return default;
			}
			int index = list.Count - 1;
			T result = list[index];
			list.RemoveAt(index);
			return result;
		}

		public static T Shift<T>(this IList<T> list)
		{
			if (list.Count < 1)
			{
				return default;
			}
			T result = list[0];
			list.RemoveAt(0);
			return result;
		}

		public static T[] Unshift<T>(this IList<T> inst, params T[] items)
		{
			int num = items.Length;
			T[] array = new T[num + inst.Count];
			for (int i = 0; i < num; i++)
			{
				array[i] = items[i];
			}
			for (int j = 0; j < inst.Count; j++)
			{
				array[num + j] = inst[j];
			}
			return array;
		}

		public static bool EqualsUInt(uint a, uint b)
		{
			if (WrappersManagerImpl.IsPatched(2370))
			{
				return WrappersManagerImpl.GetPatch(2370).__Gen_Wrap_424(a, b);
			}
			return a == b;
		}

		public static int IndexOf<T>(this IList<T> list, T value, int start = 0, int count = 0, Func<T, T, bool> equalsFun = null)
		{
			count = ((count < 1) ? list.Count : MathUtil.FixedByRange(count, 0, list.Count));
			if (equalsFun == null)
			{
				for (int i = start; i < count; i++)
				{
					if (list[i].Equals(value))
					{
						return i;
					}
				}
			}
			else
			{
				for (int j = start; j < count; j++)
				{
					if (equalsFun(list[j], value))
					{
						return j;
					}
				}
			}
			return -1;
		}

		[IDTag(1)]
		public static bool FastRemoveAt(this IList list, int index)
		{
			if (WrappersManagerImpl.IsPatched(2371))
			{
				return WrappersManagerImpl.GetPatch(2371).__Gen_Wrap_223(list, index);
			}
			int curMoveItemIndex;
			return list.FastRemoveAt(index, out curMoveItemIndex);
		}

		[IDTag(0)]
		public static bool FastRemoveAt(this IList list, int index, out int curMoveItemIndex)
		{
			if (WrappersManagerImpl.IsPatched(2372))
			{
				return WrappersManagerImpl.GetPatch(2372).__Gen_Wrap_425(list, index, out curMoveItemIndex);
			}
			int count = list.Count;
			if (count < 1 || index >= count)
			{
				curMoveItemIndex = -1;
				return false;
			}
			int num = count - 1;
			object value = list[num];
			list.RemoveAt(num);
			if (index != num)
			{
				list[index] = value;
				curMoveItemIndex = index;
			}
			else
			{
				curMoveItemIndex = -1;
			}
			return true;
		}

		public static bool FastRemove(this IList list, object item)
		{
			if (WrappersManagerImpl.IsPatched(2373))
			{
				return WrappersManagerImpl.GetPatch(2373).__Gen_Wrap_226(list, item);
			}
			int num = list.IndexOf(item);
			if (num < 0)
			{
				return false;
			}
			int curMoveItemIndex;
			return list.FastRemoveAt(num, out curMoveItemIndex);
		}

		public static bool VerifyIndex(this IList list, int index, object item)
		{
			if (WrappersManagerImpl.IsPatched(2374))
			{
				return WrappersManagerImpl.GetPatch(2374).__Gen_Wrap_426(list, index, item);
			}
			int count = list.Count;
			if (count < 1 || index >= count || index < 0)
			{
				return false;
			}
			return list[index] == item;
		}

		public static bool SafeSetValue<T>(this IList<T> list, int index, T value)
		{
			if (list == null || index < 0 || index >= list.Count)
			{
				return false;
			}
			list[index] = value;
			return true;
		}

		public static T SafeGetValue<T>(this IList<T> list, int index, T defValue = default(T))
		{
			if (list == null || index >= list.Count)
			{
				return defValue;
			}
			return list[index];
		}

		public static T GetRnd<T>(this IList<T> list, System.Random random)
		{
			int count = list.Count;
			if (count < 1)
			{
				return default;
			}
			return list[random.Next(0, count)];
		}

		public static bool ContainsByUint(this uint[] list, uint value)
		{
			if (WrappersManagerImpl.IsPatched(2375))
			{
				return WrappersManagerImpl.GetPatch(2375).__Gen_Wrap_245(list, value);
			}
			for (int i = 0; i < list.Length; i++)
			{
				if (list[i] == value)
				{
					return true;
				}
			}
			return false;
		}
	}
}
