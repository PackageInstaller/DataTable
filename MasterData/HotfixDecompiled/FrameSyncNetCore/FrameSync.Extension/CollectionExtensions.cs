namespace FrameSync.Extension
{
	public static class CollectionExtensions
	{
		private static Random m_Random = new Random();

		public static IEnumerable<TFilter> FilterByType<T, TFilter>(this IEnumerable<T> source) where T : class where TFilter : class, T
		{
			return source.Where((T item) => item as TFilter != null).Cast<TFilter>();
		}

		public static void RemoveAllBut<T>(this List<T> source, Predicate<T> match)
		{
			Predicate<T> match2 = (T item) => !match(item);
			source.RemoveAll(match2);
		}

		public static bool IsEmpty<T>(this ICollection<T> collection)
		{
			return collection.Count == 0;
		}

		public static void AddRange<T>(this ICollection<T> collection, IEnumerable<T> other)
		{
			if (other == null)
			{
				return;
			}
			foreach (T item in other)
			{
				collection.Add(item);
			}
		}

		public static string ToListString<T>(this IEnumerable<T> source)
		{
			if (source == null)
			{
				return "null";
			}
			if (source.Count() == 0)
			{
				return "[]";
			}
			if (source.Count() == 1)
			{
				return "[" + source.First()?.ToString() + "]";
			}
			string text = "";
			text += source.ButFirst().Aggregate(text, (string res, T x) => res + ", " + x.ToListString());
			return "[" + source.First().ToListString() + text + "]";
		}

		private static string ToListString(this object obj)
		{
			if (obj == null)
			{
				return "";
			}
			if (obj is string)
			{
				return obj.ToString();
			}
			return (!(obj is IEnumerable source)) ? obj.ToString() : source.Cast<object>().ToListString();
		}

		public static IEnumerable<T> ButFirst<T>(this IEnumerable<T> source)
		{
			return source.Skip(1);
		}

		public static IEnumerable<T> ButLast<T>(this IEnumerable<T> source)
		{
			T lastX = default;
			bool first = true;
			foreach (T x in source)
			{
				if (first)
				{
					first = false;
				}
				else
				{
					yield return lastX;
				}
				lastX = x;
			}
		}

		public static T MaxBy<T>(this IEnumerable<T> source, Func<T, IComparable> score)
		{
			return source.Aggregate((T x, T y) => (score(x).CompareTo(score(y)) > 0) ? x : y);
		}

		public static TSource MinBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> selector)
		{
			return source.MinBy(selector, Comparer<TKey>.Default);
		}

		public static TSource MinBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> selector, IComparer<TKey> comparer)
		{
			source.ThrowIfNull("source");
			selector.ThrowIfNull("selector");
			comparer.ThrowIfNull("comparer");
			using IEnumerator<TSource> enumerator = source.GetEnumerator();
			if (!enumerator.MoveNext())
			{
				throw new InvalidOperationException("Sequence was empty");
			}
			TSource val = enumerator.Current;
			TKey y = selector(val);
			while (enumerator.MoveNext())
			{
				TSource current = enumerator.Current;
				TKey val2 = selector(current);
				if (comparer.Compare(val2, y) < 0)
				{
					val = current;
					y = val2;
				}
			}
			return val;
		}

		public static TSource MaxBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> selector)
		{
			return source.MaxBy(selector, Comparer<TKey>.Default);
		}

		public static TSource MaxBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> selector, IComparer<TKey> comparer)
		{
			source.ThrowIfNull("source");
			selector.ThrowIfNull("selector");
			comparer.ThrowIfNull("comparer");
			using IEnumerator<TSource> enumerator = source.GetEnumerator();
			if (!enumerator.MoveNext())
			{
				throw new InvalidOperationException("Sequence was empty");
			}
			TSource val = enumerator.Current;
			TKey y = selector(val);
			while (enumerator.MoveNext())
			{
				TSource current = enumerator.Current;
				TKey val2 = selector(current);
				if (comparer.Compare(val2, y) > 0)
				{
					val = current;
					y = val2;
				}
			}
			return val;
		}

		public static IEnumerable<T> RotateLeft<T>(this IEnumerable<T> source)
		{
			IList<T> source2 = (source as IList<T>) ?? source.ToList();
			return source2.ButFirst().Concat(source2.Take(1));
		}

		public static IEnumerable<T> RotateRight<T>(this IEnumerable<T> source)
		{
			IList<T> enumeratedList = (source as IList<T>) ?? source.ToList();
			yield return enumeratedList.Last();
			foreach (T item in enumeratedList.ButLast())
			{
				yield return item;
			}
		}

		public static T RandomItem<T>(this IEnumerable<T> source)
		{
			return source.SampleRandom(1).First();
		}

		public static IEnumerable<T> SampleRandom<T>(this IEnumerable<T> source, int sampleCount)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (sampleCount < 0)
			{
				throw new ArgumentOutOfRangeException("sampleCount");
			}
			List<T> list = new List<T>();
			int num = 1;
			foreach (T item in source)
			{
				if (num <= sampleCount)
				{
					list.Add(item);
				}
				else
				{
					int num2 = m_Random.Next(0, num);
					if (num2 < sampleCount)
					{
						list[num2] = item;
					}
				}
				num++;
			}
			return list;
		}

		public static void Shuffle<T>(this IList<T> source)
		{
			int num = source.Count;
			while (num > 1)
			{
				num--;
				int index = m_Random.Next(0, num + 1);
				T value = source[index];
				source[index] = source[num];
				source[num] = value;
			}
		}

		public static IEnumerable<T> TakeHalf<T>(this IEnumerable<T> source)
		{
			int num = source.Count();
			return source.Take(num / 2);
		}

		public static int BinarySearch<TCollection, TElement>(this ICollection<TCollection> source, TElement value, Func<TCollection, TElement> getSubElement)
		{
			return source.BinarySearch(value, getSubElement, 0, source.Count, null);
		}

		public static int BinarySearch<TCollection, TElement>(this ICollection<TCollection> source, TElement value, Func<TCollection, TElement> getSubElement, IComparer<TElement> comparer)
		{
			return source.BinarySearch(value, getSubElement, 0, source.Count, comparer);
		}

		public static int BinarySearch<TCollection, TElement>(this ICollection<TCollection> source, TElement value, Func<TCollection, TElement> getSubElement, int index, int length)
		{
			return source.BinarySearch(value, getSubElement, index, length, null);
		}

		public static int BinarySearch<TCollection, TElement>(this ICollection<TCollection> source, TElement value, Func<TCollection, TElement> getSubElement, int index, int length, IComparer<TElement> comparer)
		{
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index", "index is less than the lower bound of array.");
			}
			if (length < 0)
			{
				throw new ArgumentOutOfRangeException("length", "Value has to be >= 0.");
			}
			if (index > source.Count - length)
			{
				throw new ArgumentException("index and length do not specify a valid range in array.");
			}
			if (comparer == null)
			{
				comparer = Comparer<TElement>.Default;
			}
			int num = index;
			int num2 = index + length - 1;
			while (num <= num2)
			{
				int num3 = num + (num2 - num >> 1);
				int num4 = comparer.Compare(getSubElement(source.ElementAt(num3)), value);
				if (num4 == 0)
				{
					return num3;
				}
				if (num4 > 0)
				{
					num2 = num3 - 1;
				}
				else
				{
					num = num3 + 1;
				}
			}
			return ~num;
		}

		public static bool AreSequencesEqual<T>(IEnumerable<T> s1, IEnumerable<T> s2) where T : IComparable
		{
			s1.ThrowIfNull("s1");
			s2.ThrowIfNull("s2");
			List<T> list = s1.ToList();
			List<T> list2 = s2.ToList();
			if (list.Count != list2.Count)
			{
				return false;
			}
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].CompareTo(list2[i]) != 0)
				{
					return false;
				}
			}
			return true;
		}

		public static string SequenceToString(this IEnumerable<string> sequence)
		{
			if (sequence == null)
			{
				return "null";
			}
			if (!sequence.Any())
			{
				return "";
			}
			return sequence.Aggregate((string x, string y) => x + y);
		}
	}
}
