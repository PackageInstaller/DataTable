namespace VGame.Mono
{
	public static class ListIteratorExtensions
	{
		public static ListIterator<T> Begin<T>(this IList<T> list)
		{
			return new ListIterator<T>
			{
				List = list
			};
		}

		public static ListIterator<T> End<T>(this IList<T> list)
		{
			return new ListIterator<T>
			{
				List = list,
				Index = list.Count
			};
		}

		public static ListIterator<T> IteratorAt<T>(this IList<T> list, int index)
		{
			return new ListIterator<T>
			{
				List = list,
				Index = index
			};
		}

		public static T GetCurrent<T>(this ListIterator<T> it)
		{
			return it.List[it.Index];
		}

		public static void SetCurrent<T>(this ListIterator<T> it, T val)
		{
			it.List[it.Index] = val;
		}

		public static ListIterator<T> GetNext<T>(this ListIterator<T> it)
		{
			it.Index += 1;
			return it;
		}

		public static ListIterator<T> GetPrev<T>(this ListIterator<T> it)
		{
			it.Index -= ExprUtility.Xor((-2097817526), (-2097817525));
			return it;
		}

		public static bool IsEqual<T>(this ListIterator<T> it, ListIterator<T> other)
		{
			if (it.List == other.List)
			{
				return it.Index == other.Index;
			}
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public static bool NotEqual<T>(this ListIterator<T> it, ListIterator<T> other)
		{
			if (it.List == other.List)
			{
				return ((it.Index == other.Index) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
			}
			return (byte)(1) != 0;
		}

		public static ListIterator<T> GetAdvanced<T>(this ListIterator<T> it, int distance)
		{
			return new ListIterator<T>
			{
				List = it.List,
				Index = it.Index + distance
			};
		}

		public static int Distance<T>(this ListIterator<T> first, ListIterator<T> last)
		{
			return last.Index - first.Index;
		}

		public static bool AllOf<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, bool> pred)
		{
			while (first.NotEqual(last))
			{
				if (!pred(first.GetCurrent()))
				{
					return (byte)(0) != 0;
				}
				first = first.GetNext();
			}
			return (byte)(1) != 0;
		}

		public static bool AnyOf<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, bool> pred)
		{
			while (first.NotEqual(last))
			{
				if (pred(first.GetCurrent()))
				{
					return (byte)(1) != 0;
				}
				first = first.GetNext();
			}
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public static bool Contains<T>(this ListIterator<T> first, ListIterator<T> last, T pred)
		{
			while (first.NotEqual(last))
			{
				if (pred.Equals(first.GetCurrent()))
				{
					return (byte)(1) != 0;
				}
				first = first.GetNext();
			}
			return (byte)(0) != 0;
		}

		public static bool NoneOf<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, bool> pred)
		{
			while (first.NotEqual(last))
			{
				if (pred(first.GetCurrent()))
				{
					return (byte)(0) != 0;
				}
				first = first.GetNext();
			}
			return (byte)(1) != 0;
		}

		public static void ForEach<T>(this ListIterator<T> first, ListIterator<T> last, Action<T> callback)
		{
			while (first.NotEqual(last))
			{
				callback(first.GetCurrent());
				first = first.GetNext();
			}
		}

		public static ListIterator<T> Find<T>(this ListIterator<T> first, ListIterator<T> last, T val, Func<T, T, bool> pred)
		{
			while (first.NotEqual(last))
			{
				if (pred(first.GetCurrent(), val))
				{
					return first;
				}
				first = first.GetNext();
			}
			return last;
		}

		public static ListIterator<T> FindIf<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, bool> pred)
		{
			while (first.NotEqual(last))
			{
				if (pred(first.GetCurrent()))
				{
					return first;
				}
				first = first.GetNext();
			}
			return last;
		}

		public static ListIterator<T> FindIfNot<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, bool> pred)
		{
			while (first.NotEqual(last))
			{
				if (!pred(first.GetCurrent()))
				{
					return first;
				}
				first = first.GetNext();
			}
			return last;
		}

		public static ListIterator<T> FindEnd<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2, ListIterator<T> last2, Func<T, T, bool> pred)
		{
			if (first2.IsEqual(last2))
			{
				return last1;
			}
			ListIterator<T> result = last1;
			while (first1.NotEqual(last1))
			{
				ListIterator<T> it = first1;
				ListIterator<T> it2 = first2;
				while (pred(it.GetCurrent(), it2.GetCurrent()))
				{
					it = it.GetNext();
					it2 = it2.GetNext();
					if (it2.IsEqual(last2))
					{
						result = first1;
						break;
					}
					if (it.IsEqual(last1))
					{
						return result;
					}
				}
				first1 = first1.GetNext();
			}
			return result;
		}

		public static ListIterator<T> FindFirstOf<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2, ListIterator<T> last2, Func<T, T, bool> pred)
		{
			while (first1.NotEqual(last1))
			{
				ListIterator<T> it = first2;
				while (it.NotEqual(last2))
				{
					if (pred(it.GetCurrent(), first1.GetCurrent()))
					{
						return first1;
					}
					it = it.GetNext();
				}
				first1 = first1.GetNext();
			}
			return last1;
		}

		public static ListIterator<T> AdjacentFind<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> pred)
		{
			if (first.NotEqual(last))
			{
				ListIterator<T> it = first;
				it = it.GetNext();
				while (it.NotEqual(last))
				{
					if (pred(first.GetCurrent(), it.GetCurrent()))
					{
						return first;
					}
					first = first.GetNext();
					it = it.GetNext();
				}
			}
			return last;
		}

		public static int Count<T>(this ListIterator<T> first, ListIterator<T> last, T val, Func<T, T, bool> pred)
		{
			int num = ExprUtility.Multiply((-1691519837), (0));
			while (first.NotEqual(last))
			{
				if (pred(first.GetCurrent(), val))
				{
					num += 1;
				}
				first = first.GetNext();
			}
			return num;
		}

		public static int CountIf<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, bool> pred)
		{
			int num = 0;
			while (first.NotEqual(last))
			{
				if (pred(first.GetCurrent()))
				{
					num += 1;
				}
				first = first.GetNext();
			}
			return num;
		}

		public static void Mismatch<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2, Func<T, T, bool> pred, out ListIterator<T> mismatch1, out ListIterator<T> mismatch2)
		{
			while (first1.NotEqual(last1) && pred(first1.GetCurrent(), first2.GetCurrent()))
			{
				first1 = first1.GetNext();
				first2 = first2.GetNext();
			}
			mismatch1 = first1;
			mismatch2 = first2;
		}

		public static bool Equal<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2, Func<T, T, bool> pred)
		{
			while (first1.NotEqual(last1))
			{
				if (!pred(first1.GetCurrent(), first2.GetCurrent()))
				{
					return (byte)(0) != 0;
				}
				first1 = first1.GetNext();
				first2 = first2.GetNext();
			}
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public static bool IsPermutation<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2, Func<T, T, bool> pred)
		{
			first1.Mismatch(last1, first2, pred, out first1, out first2);
			if (first1.IsEqual(last1))
			{
				return (byte)(1) != 0;
			}
			ListIterator<T> it = first2;
			it = it.GetAdvanced(first1.Distance(last1));
			ListIterator<T> listIterator = first1;
			while (listIterator.NotEqual(last1))
			{
				if (first1.Find(listIterator, listIterator.GetCurrent(), pred).IsEqual(listIterator))
				{
					int num = first2.Count(it, listIterator.GetCurrent(), pred);
					if (num == 0 || listIterator.Count(last1, listIterator.GetCurrent(), pred) != num)
					{
						return (byte)(0) != 0;
					}
				}
				listIterator = listIterator.GetNext();
			}
			return (byte)(1) != 0;
		}

		public static ListIterator<T> Search<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2, ListIterator<T> last2, Func<T, T, bool> pred)
		{
			if (first2.IsEqual(last2))
			{
				return first1;
			}
			while (first1.NotEqual(last1))
			{
				ListIterator<T> it = first1;
				ListIterator<T> it2 = first2;
				while (pred(it.GetCurrent(), it2.GetCurrent()))
				{
					it = it.GetNext();
					it2 = it2.GetNext();
					if (it2.IsEqual(last2))
					{
						return first1;
					}
					if (it.IsEqual(last1))
					{
						return last1;
					}
				}
				first1 = first1.GetNext();
			}
			return last1;
		}

		public static ListIterator<T> SearchN<T>(this ListIterator<T> first, ListIterator<T> last, int count, T val, Func<T, T, bool> pred)
		{
			ListIterator<T> advanced = first.GetAdvanced(first.Distance(last) - count);
			while (first.NotEqual(advanced))
			{
				ListIterator<T> it = first;
				int num = 0;
				while (pred(val, it.GetCurrent()))
				{
					it = it.GetNext();
					if ((num = ExprUtility.Add((num), (1))) == count)
					{
						return first;
					}
				}
				first = first.GetNext();
			}
			return last;
		}

		public static ListIterator<T> Copy<T>(this ListIterator<T> first, ListIterator<T> last, ListIterator<T> result)
		{
			while (first.NotEqual(last))
			{
				result.SetCurrent(first.GetCurrent());
				result = result.GetNext();
				first = first.GetNext();
			}
			return result;
		}

		public static ListIterator<T> CopyN<T>(this ListIterator<T> first, int n, ListIterator<T> result)
		{
			while (n > 0)
			{
				result.SetCurrent(first.GetCurrent());
				result = result.GetNext();
				first = first.GetNext();
				n -= ExprUtility.Xor((-2097817526), (-2097817525));
			}
			return result;
		}

		public static ListIterator<T> CopyIf<T>(this ListIterator<T> first, ListIterator<T> last, ListIterator<T> result, Func<T, bool> pred)
		{
			while (first.NotEqual(last))
			{
				if (pred(first.GetCurrent()))
				{
					result.SetCurrent(first.GetCurrent());
					result = result.GetNext();
				}
				first = first.GetNext();
			}
			return result;
		}

		public static ListIterator<T> CopyBackward<T>(this ListIterator<T> first, ListIterator<T> last, ListIterator<T> result)
		{
			while (last.NotEqual(first))
			{
				result = result.GetPrev();
				last = last.GetPrev();
				result.SetCurrent(last.GetCurrent());
			}
			return result;
		}

		public static ListIterator<T> SwapRanges<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2)
		{
			while (first1.NotEqual(last1))
			{
				first1.Swap(first2);
				first1 = first1.GetNext();
				first2 = first2.GetNext();
			}
			return first2;
		}

		public static void Swap<T>(this ListIterator<T> a, ListIterator<T> b)
		{
			T current = a.GetCurrent();
			a.SetCurrent(b.GetCurrent());
			b.SetCurrent(current);
		}

		public static ListIterator<T> Transform<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> result, Func<T, T> op)
		{
			while (first1.NotEqual(last1))
			{
				result.SetCurrent(op(first1.GetCurrent()));
				result = result.GetNext();
				first1 = first1.GetNext();
			}
			return result;
		}

		public static ListIterator<T> Transform<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2, ListIterator<T> result, Func<T, T, T> binaryOp)
		{
			while (first1.NotEqual(last1))
			{
				result.SetCurrent(binaryOp(first1.GetCurrent(), first2.GetCurrent()));
				first2 = first2.GetNext();
				result = result.GetNext();
				first1 = first1.GetNext();
			}
			return result;
		}

		public static void ReplaceIf<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, bool> pred, T newValue)
		{
			while (first.NotEqual(last))
			{
				if (pred(first.GetCurrent()))
				{
					first.SetCurrent(newValue);
				}
				first = first.GetNext();
			}
		}

		public static ListIterator<T> ReplaceCopyIf<T>(this ListIterator<T> first, ListIterator<T> last, ListIterator<T> result, Func<T, bool> pred, T newValue)
		{
			while (first.NotEqual(last))
			{
				result.SetCurrent(pred(first.GetCurrent()) ? newValue : first.GetCurrent());
				first = first.GetNext();
				result = result.GetNext();
			}
			return result;
		}

		public static ListIterator<T> Unique<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> pred)
		{
			if (first.IsEqual(last))
			{
				return last;
			}
			ListIterator<T> it = first;
			while ((first = first.GetNext()).NotEqual(last))
			{
				if (!pred(it.GetCurrent(), first.GetCurrent()))
				{
					it = it.GetNext();
					it.SetCurrent(first.GetCurrent());
				}
			}
			return it.GetNext();
		}

		public static ListIterator<T> UniqueCopy<T>(this ListIterator<T> first, ListIterator<T> last, ListIterator<T> result, Func<T, T, bool> pred)
		{
			if (first.IsEqual(last))
			{
				return last;
			}
			result.SetCurrent(first.GetCurrent());
			while ((first = first.GetNext()).NotEqual(last))
			{
				T current = first.GetCurrent();
				if (!pred(result.GetCurrent(), current))
				{
					result = result.GetNext();
					result.SetCurrent(current);
				}
			}
			result = result.GetNext();
			return result;
		}

		public static void Reverse<T>(this ListIterator<T> first, ListIterator<T> last)
		{
			while (first.NotEqual(last) && first.NotEqual(last = last.GetPrev()))
			{
				first.Swap(last);
				first = first.GetNext();
			}
		}

		public static ListIterator<T> ReverseCopy<T>(this ListIterator<T> first, ListIterator<T> last, ListIterator<T> result)
		{
			while (first.NotEqual(last))
			{
				last = last.GetPrev();
				result.SetCurrent(last.GetCurrent());
				result = result.GetNext();
			}
			return result;
		}

		public static void Rotate<T>(this ListIterator<T> first, ListIterator<T> middle, ListIterator<T> last)
		{
			ListIterator<T> listIterator = middle;
			while (first.NotEqual(last))
			{
				first.Swap(listIterator);
				first = first.GetNext();
				listIterator = listIterator.GetNext();
				if (listIterator.IsEqual(last))
				{
					listIterator = middle;
				}
				else if (first.IsEqual(middle))
				{
					middle = listIterator;
				}
			}
		}

		public static ListIterator<T> RotateCopy<T>(this ListIterator<T> first, ListIterator<T> middle, ListIterator<T> last, ListIterator<T> result)
		{
			result = middle.Copy(last, result);
			return first.Copy(middle, result);
		}

		public static void RandomShuffle<T>(this ListIterator<T> first, ListIterator<T> last, Func<int, int> gen)
		{
			for (int num = first.Distance(last) - (1); num > 0; num -= 1)
			{
				first.GetAdvanced(num).Swap(first.GetAdvanced(gen(ExprUtility.Add((num), (1)))));
			}
		}

		public static bool IsPartitioned<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, bool> pred)
		{
			while (first.NotEqual(last) && pred(first.GetCurrent()))
			{
				first = first.GetNext();
			}
			while (first.NotEqual(last))
			{
				if (pred(first.GetCurrent()))
				{
					return (byte)(0) != 0;
				}
				first = first.GetNext();
			}
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public static ListIterator<T> Partition<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, bool> pred)
		{
			while (first.NotEqual(last))
			{
				while (pred(first.GetCurrent()))
				{
					first = first.GetNext();
					if (first.IsEqual(last))
					{
						return first;
					}
				}
				do
				{
					last = last.GetPrev();
					if (first.IsEqual(last))
					{
						return first;
					}
				}
				while (!pred(last.GetCurrent()));
				first.Swap(last);
				first = first.GetNext();
			}
			return first;
		}

		public static void PartitionCopy<T>(this ListIterator<T> first, ListIterator<T> last, ListIterator<T> resultTrue, ListIterator<T> resultFalse, Func<T, bool> pred, out ListIterator<T> outResultTrue, out ListIterator<T> outResultFalse)
		{
			while (first.NotEqual(last))
			{
				if (pred(first.GetCurrent()))
				{
					resultTrue.SetCurrent(first.GetCurrent());
					resultTrue = resultTrue.GetNext();
				}
				else
				{
					resultFalse.SetCurrent(first.GetCurrent());
					resultFalse = resultFalse.GetNext();
				}
				first = first.GetNext();
			}
			outResultTrue = resultTrue;
			outResultFalse = resultFalse;
		}

		public static ListIterator<T> PartitionPoint<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, bool> pred)
		{
			int num = first.Distance(last);
			while (num > 0)
			{
				ListIterator<T> it = first;
				int num2 = num / 2;
				it.GetAdvanced(num2);
				if (pred(it.GetCurrent()))
				{
					first = it.GetNext();
					num = ExprUtility.Subtract((num), (num2 + ExprUtility.Xor((-2097817526), (-2097817525))));
				}
				else
				{
					num = num2;
				}
			}
			return first;
		}

		public static void Sort<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp)
		{
			if (first.IsEqual(last))
			{
				return;
			}
			ListIterator<T> listIterator = first;
			ListIterator<T> next = first.GetNext();
			while (next.NotEqual(last))
			{
				if (comp(next.GetCurrent(), first.GetCurrent()))
				{
					listIterator = listIterator.GetNext();
					listIterator.Swap(next);
				}
				next = next.GetNext();
			}
			first.Swap(listIterator);
			first.Sort(listIterator, comp);
			listIterator.GetNext().Sort(last, comp);
		}

		public static void StableSort<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp)
		{
			IList<T> list = first.List;
			for (int num = first.Index + ExprUtility.Xor((-2097817526), (-2097817525)); num < last.Index; num = ExprUtility.Add((num), (1)))
			{
				T val = list[num];
				int num2 = first.Index;
				int num3 = num - (1);
				while (num2 <= num3)
				{
					int num4 = (num2 + num3) / 2;
					if (comp(val, list[num4]))
					{
						num3 = num4 - (1);
					}
					else
					{
						num2 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
					}
				}
				for (int num5 = ExprUtility.Subtract((num), (1)); num5 >= num2; num5 -= 1)
				{
					list[num5 + (1)] = list[num5];
				}
				list[num2] = val;
			}
		}

		public static void PartialSort<T>(this ListIterator<T> first, ListIterator<T> middle, ListIterator<T> last, Func<T, T, bool> comp)
		{
			first.Sort(last, comp);
		}

		public static bool IsSorted<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp)
		{
			if (first.IsEqual(last))
			{
				return (byte)(1) != 0;
			}
			ListIterator<T> it = first;
			while ((it = it.GetNext()).NotEqual(last))
			{
				if (comp(it.GetCurrent(), first.GetCurrent()))
				{
					return (byte)(0) != 0;
				}
				first = first.GetNext();
			}
			return (byte)(1) != 0;
		}

		public static ListIterator<T> IsSortedUntil<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp)
		{
			if (first.IsEqual(last))
			{
				return first;
			}
			ListIterator<T> listIterator = first;
			while ((listIterator = listIterator.GetNext()).NotEqual(last))
			{
				if (comp(listIterator.GetCurrent(), first.GetCurrent()))
				{
					return listIterator;
				}
				first = first.GetNext();
			}
			return last;
		}

		public static void NthElement<T>(this ListIterator<T> first, ListIterator<T> nth, ListIterator<T> last, Func<T, T, bool> comp)
		{
			first.Sort(last, comp);
		}

		public static ListIterator<T> LowerBound<T>(this ListIterator<T> first, ListIterator<T> last, T val, Func<T, T, bool> comp)
		{
			int num = first.Distance(last);
			while (num > 0)
			{
				ListIterator<T> it = first;
				int num2 = num / 2;
				it = it.GetAdvanced(num2);
				if (comp(it.GetCurrent(), val))
				{
					it = it.GetNext();
					first = it;
					num = ExprUtility.Subtract((num), (num2 + ExprUtility.Xor((-2097817526), (-2097817525))));
				}
				else
				{
					num = num2;
				}
			}
			return first;
		}

		public static ListIterator<T> UpperBound<T>(this ListIterator<T> first, ListIterator<T> last, T val, Func<T, T, bool> comp)
		{
			int num = first.Distance(last);
			while (num > 0)
			{
				ListIterator<T> it = first;
				int num2 = num / 2;
				it = it.GetAdvanced(num2);
				if (!comp(val, it.GetCurrent()))
				{
					it = it.GetNext();
					first = it;
					num -= num2 + (1);
				}
				else
				{
					num = num2;
				}
			}
			return first;
		}

		public static void EqualRange<T>(this ListIterator<T> first, ListIterator<T> last, T val, Func<T, T, bool> comp, out ListIterator<T> lower, out ListIterator<T> upper)
		{
			lower = first.LowerBound(last, val, comp);
			upper = lower.UpperBound(last, val, comp);
		}

		public static bool BinarySearch<T>(this ListIterator<T> first, ListIterator<T> last, T val, Func<T, T, bool> comp)
		{
			first = first.LowerBound(last, val, comp);
			if (first.NotEqual(last))
			{
				return (comp(val, first.GetCurrent()) ? 1 : 0) == 0;
			}
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public static ListIterator<T> Merge<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2, ListIterator<T> last2, ListIterator<T> result, Func<T, T, bool> comp)
		{
			while (true)
			{
				if (first1.IsEqual(last1))
				{
					return first2.Copy(last2, result);
				}
				if (first2.IsEqual(last2))
				{
					break;
				}
				if (comp(first2.GetCurrent(), first1.GetCurrent()))
				{
					result.SetCurrent(first2.GetCurrent());
					first2 = first2.GetNext();
				}
				else
				{
					result.SetCurrent(first1.GetCurrent());
					first1 = first1.GetNext();
				}
				result = result.GetNext();
			}
			return first1.Copy(last1, result);
		}

		public static void InplaceMerge<T>(this ListIterator<T> first, ListIterator<T> middle, ListIterator<T> last, Func<T, T, bool> comp)
		{
			if (first.Index >= middle.Index || middle.Index >= last.Index)
			{
				return;
			}
			if (last.Index - first.Index == 2)
			{
				if (comp(middle.GetCurrent(), first.GetCurrent()))
				{
					first.Swap(middle);
				}
				return;
			}
			ListIterator<T> listIterator;
			ListIterator<T> listIterator2;
			if (middle.Index - first.Index > ExprUtility.Subtract((last.Index), (middle.Index)))
			{
				listIterator = first.GetAdvanced(first.Distance(middle) / 2);
				listIterator2 = middle.LowerBound(last, listIterator.GetCurrent(), comp);
			}
			else
			{
				listIterator2 = middle.GetAdvanced(middle.Distance(last) / 2);
				listIterator = first.UpperBound(middle, listIterator2.GetCurrent(), comp);
			}
			listIterator.Rotate(middle, listIterator2);
			middle = listIterator.GetAdvanced(middle.Distance(listIterator2));
			first.InplaceMerge(listIterator, middle, comp);
			middle.InplaceMerge(listIterator2, last, comp);
		}

		public static bool Includes<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2, ListIterator<T> last2, Func<T, T, bool> comp)
		{
			while (first2.NotEqual(last2))
			{
				if (first1.IsEqual(last1) || comp(first2.GetCurrent(), first1.GetCurrent()))
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				if (!comp(first1.GetCurrent(), first2.GetCurrent()))
				{
					first2 = first2.GetNext();
				}
				first1 = first1.GetNext();
			}
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public static ListIterator<T> SetUnion<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2, ListIterator<T> last2, ListIterator<T> result, Func<T, T, bool> comp)
		{
			while (true)
			{
				if (first1.IsEqual(last1))
				{
					return first2.Copy(last2, result);
				}
				if (first2.IsEqual(last2))
				{
					break;
				}
				if (comp(first1.GetCurrent(), first2.GetCurrent()))
				{
					result.SetCurrent(first1.GetCurrent());
					first1 = first1.GetNext();
				}
				else if (comp(first2.GetCurrent(), first1.GetCurrent()))
				{
					result.SetCurrent(first2.GetCurrent());
					first2 = first2.GetNext();
				}
				else
				{
					result.SetCurrent(first1.GetCurrent());
					first1 = first1.GetNext();
					first2 = first2.GetNext();
				}
				result = result.GetNext();
			}
			return first1.Copy(last1, result);
		}

		public static ListIterator<T> SetIntersection<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2, ListIterator<T> last2, ListIterator<T> result, Func<T, T, bool> comp)
		{
			while (first1.NotEqual(last1) && first2.NotEqual(last2))
			{
				if (comp(first1.GetCurrent(), first2.GetCurrent()))
				{
					first1 = first1.GetNext();
					continue;
				}
				if (comp(first2.GetCurrent(), first1.GetCurrent()))
				{
					first2 = first2.GetNext();
					continue;
				}
				result.SetCurrent(first1.GetCurrent());
				result = result.GetNext();
				first1 = first1.GetNext();
				first2 = first2.GetNext();
			}
			return result;
		}

		public static ListIterator<T> SetDifference<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2, ListIterator<T> last2, ListIterator<T> result, Func<T, T, bool> comp)
		{
			while (first1.NotEqual(last1) && first2.NotEqual(last2))
			{
				if (comp(first1.GetCurrent(), first2.GetCurrent()))
				{
					result.SetCurrent(first1.GetCurrent());
					result = result.GetNext();
					first1 = first1.GetNext();
				}
				else if (comp(first2.GetCurrent(), first1.GetCurrent()))
				{
					first2 = first2.GetNext();
				}
				else
				{
					first1 = first1.GetNext();
					first2 = first2.GetNext();
				}
			}
			return first1.Copy(last1, result);
		}

		public static ListIterator<T> SetSymmetricDifference<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2, ListIterator<T> last2, ListIterator<T> result, Func<T, T, bool> comp)
		{
			while (true)
			{
				if (first1.IsEqual(last1))
				{
					return first2.Copy(last2, result);
				}
				if (first2.IsEqual(last2))
				{
					break;
				}
				if (comp(first1.GetCurrent(), first2.GetCurrent()))
				{
					result.SetCurrent(first1.GetCurrent());
					result = result.GetNext();
					first1 = first1.GetNext();
				}
				else if (comp(first2.GetCurrent(), first1.GetCurrent()))
				{
					result.SetCurrent(first2.GetCurrent());
					result = result.GetNext();
					first2 = first2.GetNext();
				}
				else
				{
					first1 = first1.GetNext();
					first2 = first2.GetNext();
				}
			}
			return first1.Copy(last1, result);
		}

		public static void PushHeap<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp)
		{
			if (first.Distance(last) >= 2)
			{
				last = last.GetPrev();
				T current = last.GetCurrent();
				ListIterator<T> advanced = first.GetAdvanced(ExprUtility.Subtract((first.Distance(last)), (1)) / 2);
				while (first.Distance(last) > ExprUtility.Multiply((-1691519837), (0)) && comp(advanced.GetCurrent(), current))
				{
					last.SetCurrent(advanced.GetCurrent());
					last = advanced;
					advanced = first.GetAdvanced((first.Distance(last) - (1)) / 2);
				}
				last.SetCurrent(current);
			}
		}

		public static void PopHeap<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp)
		{
			if (first.Distance(last) >= 2)
			{
				last = last.GetPrev();
				first.Swap(last);
				first.List.AdjustHeap(first.Index, first.Index, last.Index, comp);
			}
		}

		public static void MakeHeap<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp)
		{
			int num = first.Distance(last);
			if (num >= 2)
			{
				int num2 = (num - 2) / 2;
				int num3;
				do
				{
					first.List.AdjustHeap(first.Index, ExprUtility.Add((first.Index), (num2)), last.Index, comp);
					num3 = num2;
					num2 = num3 - (1);
				}
				while (num3 != 0);
			}
		}

		public static void SortHeap<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp)
		{
			while (first.Distance(last) > (1))
			{
				last = last.GetPrev();
				first.Swap(last);
				first.List.AdjustHeap(first.Index, first.Index, last.Index, comp);
			}
		}

		private static void AdjustHeap<T>(this IList<T> list, int first, int position, int last, Func<T, T, bool> comp)
		{
			T val = list[position];
			int num = last - first;
			int num2 = position - first;
			int num3;
			for (num3 = 2 * num2 + 2; num3 < num; num3 = ExprUtility.Multiply((num3), (2)))
			{
				if (comp(list[first + num3], list[ExprUtility.Add((first), (ExprUtility.Subtract((num3), (ExprUtility.Xor((-2097817526), (-2097817525))))))]))
				{
					num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
				}
				list[first + num2] = list[ExprUtility.Add((first), (num3))];
				int num4 = num3;
				num3 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
				num2 = num4;
			}
			int num5 = num3;
			num3 = ExprUtility.Subtract((num5), (1));
			if (num5 == num)
			{
				list[ExprUtility.Add((first), (num2))] = list[first + num3];
				num2 = num3;
			}
			int num6 = ExprUtility.Divide((ExprUtility.Subtract((num2), (1))), (2));
			int num7 = position - first;
			while (num2 != num7 && comp(list[ExprUtility.Add((first), (num6))], val))
			{
				list[first + num2] = list[ExprUtility.Add((first), (num6))];
				num2 = num6;
				num6 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525)))) / 2;
			}
			list[first + num2] = val;
		}

		public static bool IsHeap<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp)
		{
			return first.IsHeapUntil(last, comp).IsEqual(last);
		}

		public static ListIterator<T> IsHeapUntil<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp)
		{
			int num = first.Distance(last);
			int num2 = 0;
			int num3 = ExprUtility.Xor((-2097817526), (-2097817525));
			ListIterator<T> it = first;
			while (num3 < num)
			{
				ListIterator<T> advanced = first.GetAdvanced(num3);
				if (comp(it.GetCurrent(), advanced.GetCurrent()))
				{
					return advanced;
				}
				num3 += 1;
				advanced = advanced.GetNext();
				if (num3 == num)
				{
					return last;
				}
				if (comp(it.GetCurrent(), advanced.GetCurrent()))
				{
					return advanced;
				}
				num2 = ExprUtility.Add((num2), (1));
				it = it.GetNext();
				num3 = 2 * num2 + ExprUtility.Xor((-2097817526), (-2097817525));
			}
			return last;
		}

		public static ListIterator<T> MinElement<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp)
		{
			if (first.IsEqual(last))
			{
				return last;
			}
			ListIterator<T> listIterator = first;
			while ((first = first.GetNext()).NotEqual(last))
			{
				if (comp(first.GetCurrent(), listIterator.GetCurrent()))
				{
					listIterator = first;
				}
			}
			return listIterator;
		}

		public static ListIterator<T> MaxElement<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp)
		{
			if (first.IsEqual(last))
			{
				return last;
			}
			ListIterator<T> listIterator = first;
			while ((first = first.GetNext()).NotEqual(last))
			{
				if (comp(listIterator.GetCurrent(), first.GetCurrent()))
				{
					listIterator = first;
				}
			}
			return listIterator;
		}

		public static void MinMaxElement<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp, out ListIterator<T> min, out ListIterator<T> max)
		{
			if (first.IsEqual(last))
			{
				min = last;
				max = last;
			}
			min = first;
			max = first;
			while ((first = first.GetNext()).NotEqual(last))
			{
				if (comp(first.GetCurrent(), min.GetCurrent()))
				{
					min = first;
				}
				if (comp(max.GetCurrent(), first.GetCurrent()))
				{
					max = first;
				}
			}
		}

		public static bool LexicographicalCompare<T>(this ListIterator<T> first1, ListIterator<T> last1, ListIterator<T> first2, ListIterator<T> last2, Func<T, T, bool> comp)
		{
			while (first1.NotEqual(last1))
			{
				if (first2.IsEqual(last2) || comp(first2.GetCurrent(), first1.GetCurrent()))
				{
					return (byte)(0) != 0;
				}
				if (comp(first1.GetCurrent(), first2.GetCurrent()))
				{
					return (byte)(1) != 0;
				}
				first1 = first1.GetNext();
				first2 = first2.GetNext();
			}
			return first2.NotEqual(last2);
		}

		public static bool NextPermutation<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp)
		{
			ListIterator<T> it = last;
			if (first.IsEqual(last) || first.IsEqual(it = it.GetPrev()))
			{
				return (byte)(0) != 0;
			}
			do
			{
				ListIterator<T> listIterator = it;
				if (comp((it = it.GetPrev()).GetCurrent(), listIterator.GetCurrent()))
				{
					ListIterator<T> listIterator2 = last;
					while (!comp(it.GetCurrent(), (listIterator2 = listIterator2.GetPrev()).GetCurrent()))
					{
					}
					it.Swap(listIterator2);
					listIterator.Reverse(last);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
			while (!it.IsEqual(first));
			first.Reverse(last);
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public static bool PrevPermutation<T>(this ListIterator<T> first, ListIterator<T> last, Func<T, T, bool> comp)
		{
			ListIterator<T> it = last;
			if (first.IsEqual(last) || first.IsEqual(it = it.GetPrev()))
			{
				return (byte)(0) != 0;
			}
			do
			{
				ListIterator<T> listIterator = it;
				if (comp(listIterator.GetCurrent(), (it = it.GetPrev()).GetCurrent()))
				{
					ListIterator<T> listIterator2 = last;
					while (!comp((listIterator2 = listIterator2.GetPrev()).GetCurrent(), it.GetCurrent()))
					{
					}
					it.Swap(listIterator2);
					listIterator.Reverse(last);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
			while (!it.IsEqual(first));
			first.Reverse(last);
			return (byte)(0) != 0;
		}
	}
}
