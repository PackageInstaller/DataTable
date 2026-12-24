namespace VGame.Mono
{
	public static class ArrayIteratorExtensions
	{
		public static ArrayIterator<T> Begin<T>(this T[] array)
		{
			return new ArrayIterator<T>
			{
				Array = array
			};
		}

		public static ArrayIterator<T> End<T>(this T[] array)
		{
			return new ArrayIterator<T>
			{
				Array = array,
				Index = array.Length
			};
		}

		public static ArrayIterator<T> IteratorAt<T>(this T[] array, int index)
		{
			return new ArrayIterator<T>
			{
				Array = array,
				Index = index
			};
		}

		public static T GetCurrent<T>(this ArrayIterator<T> it)
		{
			return it.Array[it.Index];
		}

		public static void SetCurrent<T>(this ArrayIterator<T> it, T val)
		{
			it.Array[it.Index] = val;
		}

		public static ArrayIterator<T> GetNext<T>(this ArrayIterator<T> it)
		{
			it.Index += 1;
			return it;
		}

		public static ArrayIterator<T> GetPrev<T>(this ArrayIterator<T> it)
		{
			it.Index -= ExprUtility.Xor((-2097817526), (-2097817525));
			return it;
		}

		public static bool IsEqual<T>(this ArrayIterator<T> it, ArrayIterator<T> other)
		{
			if (it.Array == other.Array)
			{
				return it.Index == other.Index;
			}
			return (byte)(0) != 0;
		}

		public static bool NotEqual<T>(this ArrayIterator<T> it, ArrayIterator<T> other)
		{
			if (it.Array == other.Array)
			{
				return ((it.Index == other.Index) ? 1 : 0) == 0;
			}
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public static ArrayIterator<T> GetAdvanced<T>(this ArrayIterator<T> it, int distance)
		{
			return new ArrayIterator<T>
			{
				Array = it.Array,
				Index = ExprUtility.Add((it.Index), (distance))
			};
		}

		public static int Distance<T>(this ArrayIterator<T> first, ArrayIterator<T> last)
		{
			return ExprUtility.Subtract((last.Index), (first.Index));
		}

		public static bool AllOf<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, bool> pred)
		{
			while (first.NotEqual(last))
			{
				if (!pred(first.GetCurrent()))
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				first = first.GetNext();
			}
			return (byte)(1) != 0;
		}

		public static bool AnyOf<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, bool> pred)
		{
			while (first.NotEqual(last))
			{
				if (pred(first.GetCurrent()))
				{
					return (byte)(1) != 0;
				}
				first = first.GetNext();
			}
			return (byte)(0) != 0;
		}

		public static bool Contains<T>(this ArrayIterator<T> first, ArrayIterator<T> last, T pred)
		{
			while (first.NotEqual(last))
			{
				if (pred.Equals(first.GetCurrent()))
				{
					return (byte)(1) != 0;
				}
				first = first.GetNext();
			}
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public static bool NoneOf<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, bool> pred)
		{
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

		public static void ForEach<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Action<T> callback)
		{
			while (first.NotEqual(last))
			{
				callback(first.GetCurrent());
				first = first.GetNext();
			}
		}

		public static ArrayIterator<T> Find<T>(this ArrayIterator<T> first, ArrayIterator<T> last, T val, Func<T, T, bool> pred)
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

		public static ArrayIterator<T> FindIf<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, bool> pred)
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

		public static ArrayIterator<T> FindIfNot<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, bool> pred)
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

		public static ArrayIterator<T> FindEnd<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2, ArrayIterator<T> last2, Func<T, T, bool> pred)
		{
			if (first2.IsEqual(last2))
			{
				return last1;
			}
			ArrayIterator<T> result = last1;
			while (first1.NotEqual(last1))
			{
				ArrayIterator<T> it = first1;
				ArrayIterator<T> it2 = first2;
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

		public static ArrayIterator<T> FindFirstOf<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2, ArrayIterator<T> last2, Func<T, T, bool> pred)
		{
			while (first1.NotEqual(last1))
			{
				ArrayIterator<T> it = first2;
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

		public static ArrayIterator<T> AdjacentFind<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> pred)
		{
			if (first.NotEqual(last))
			{
				ArrayIterator<T> it = first;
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

		public static int Count<T>(this ArrayIterator<T> first, ArrayIterator<T> last, T val, Func<T, T, bool> pred)
		{
			int num = 0;
			while (first.NotEqual(last))
			{
				if (pred(first.GetCurrent(), val))
				{
					num = ExprUtility.Add((num), (1));
				}
				first = first.GetNext();
			}
			return num;
		}

		public static int CountIf<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, bool> pred)
		{
			int num = 0;
			while (first.NotEqual(last))
			{
				if (pred(first.GetCurrent()))
				{
					num = ExprUtility.Add((num), (1));
				}
				first = first.GetNext();
			}
			return num;
		}

		public static void Mismatch<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2, Func<T, T, bool> pred, out ArrayIterator<T> mismatch1, out ArrayIterator<T> mismatch2)
		{
			while (first1.NotEqual(last1) && pred(first1.GetCurrent(), first2.GetCurrent()))
			{
				first1 = first1.GetNext();
				first2 = first2.GetNext();
			}
			mismatch1 = first1;
			mismatch2 = first2;
		}

		public static bool Equal<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2, Func<T, T, bool> pred)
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

		public static bool IsPermutation<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2, Func<T, T, bool> pred)
		{
			first1.Mismatch(last1, first2, pred, out first1, out first2);
			if (first1.IsEqual(last1))
			{
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			}
			ArrayIterator<T> it = first2;
			it = it.GetAdvanced(first1.Distance(last1));
			ArrayIterator<T> arrayIterator = first1;
			while (arrayIterator.NotEqual(last1))
			{
				if (first1.Find(arrayIterator, arrayIterator.GetCurrent(), pred).IsEqual(arrayIterator))
				{
					int num = first2.Count(it, arrayIterator.GetCurrent(), pred);
					if (num == 0 || arrayIterator.Count(last1, arrayIterator.GetCurrent(), pred) != num)
					{
						return (byte)(0) != 0;
					}
				}
				arrayIterator = arrayIterator.GetNext();
			}
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public static ArrayIterator<T> Search<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2, ArrayIterator<T> last2, Func<T, T, bool> pred)
		{
			if (first2.IsEqual(last2))
			{
				return first1;
			}
			while (first1.NotEqual(last1))
			{
				ArrayIterator<T> it = first1;
				ArrayIterator<T> it2 = first2;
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

		public static ArrayIterator<T> SearchN<T>(this ArrayIterator<T> first, ArrayIterator<T> last, int count, T val, Func<T, T, bool> pred)
		{
			ArrayIterator<T> advanced = first.GetAdvanced(ExprUtility.Subtract((first.Distance(last)), (count)));
			while (first.NotEqual(advanced))
			{
				ArrayIterator<T> it = first;
				int num = 0;
				while (pred(val, it.GetCurrent()))
				{
					it = it.GetNext();
					if ((num += 1) == count)
					{
						return first;
					}
				}
				first = first.GetNext();
			}
			return last;
		}

		public static ArrayIterator<T> Copy<T>(this ArrayIterator<T> first, ArrayIterator<T> last, ArrayIterator<T> result)
		{
			while (first.NotEqual(last))
			{
				result.SetCurrent(first.GetCurrent());
				result = result.GetNext();
				first = first.GetNext();
			}
			return result;
		}

		public static ArrayIterator<T> CopyN<T>(this ArrayIterator<T> first, int n, ArrayIterator<T> result)
		{
			while (n > ExprUtility.Multiply((-1691519837), (0)))
			{
				result.SetCurrent(first.GetCurrent());
				result = result.GetNext();
				first = first.GetNext();
				n -= 1;
			}
			return result;
		}

		public static ArrayIterator<T> CopyIf<T>(this ArrayIterator<T> first, ArrayIterator<T> last, ArrayIterator<T> result, Func<T, bool> pred)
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

		public static ArrayIterator<T> CopyBackward<T>(this ArrayIterator<T> first, ArrayIterator<T> last, ArrayIterator<T> result)
		{
			while (last.NotEqual(first))
			{
				result = result.GetPrev();
				last = last.GetPrev();
				result.SetCurrent(last.GetCurrent());
			}
			return result;
		}

		public static ArrayIterator<T> SwapRanges<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2)
		{
			while (first1.NotEqual(last1))
			{
				first1.Swap(first2);
				first1 = first1.GetNext();
				first2 = first2.GetNext();
			}
			return first2;
		}

		public static void Swap<T>(this ArrayIterator<T> a, ArrayIterator<T> b)
		{
			T current = a.GetCurrent();
			a.SetCurrent(b.GetCurrent());
			b.SetCurrent(current);
		}

		public static ArrayIterator<T> Transform<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> result, Func<T, T> op)
		{
			while (first1.NotEqual(last1))
			{
				result.SetCurrent(op(first1.GetCurrent()));
				result = result.GetNext();
				first1 = first1.GetNext();
			}
			return result;
		}

		public static ArrayIterator<T> Transform<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2, ArrayIterator<T> result, Func<T, T, T> binaryOp)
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

		public static void ReplaceIf<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, bool> pred, T newValue)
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

		public static ArrayIterator<T> ReplaceCopyIf<T>(this ArrayIterator<T> first, ArrayIterator<T> last, ArrayIterator<T> result, Func<T, bool> pred, T newValue)
		{
			while (first.NotEqual(last))
			{
				result.SetCurrent(pred(first.GetCurrent()) ? newValue : first.GetCurrent());
				first = first.GetNext();
				result = result.GetNext();
			}
			return result;
		}

		public static ArrayIterator<T> Unique<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> pred)
		{
			if (first.IsEqual(last))
			{
				return last;
			}
			ArrayIterator<T> it = first;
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

		public static ArrayIterator<T> UniqueCopy<T>(this ArrayIterator<T> first, ArrayIterator<T> last, ArrayIterator<T> result, Func<T, T, bool> pred)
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

		public static void Reverse<T>(this ArrayIterator<T> first, ArrayIterator<T> last)
		{
			while (first.NotEqual(last) && first.NotEqual(last = last.GetPrev()))
			{
				first.Swap(last);
				first = first.GetNext();
			}
		}

		public static ArrayIterator<T> ReverseCopy<T>(this ArrayIterator<T> first, ArrayIterator<T> last, ArrayIterator<T> result)
		{
			while (first.NotEqual(last))
			{
				last = last.GetPrev();
				result.SetCurrent(last.GetCurrent());
				result = result.GetNext();
			}
			return result;
		}

		public static void Rotate<T>(this ArrayIterator<T> first, ArrayIterator<T> middle, ArrayIterator<T> last)
		{
			ArrayIterator<T> arrayIterator = middle;
			while (first.NotEqual(last))
			{
				first.Swap(arrayIterator);
				first = first.GetNext();
				arrayIterator = arrayIterator.GetNext();
				if (arrayIterator.IsEqual(last))
				{
					arrayIterator = middle;
				}
				else if (first.IsEqual(middle))
				{
					middle = arrayIterator;
				}
			}
		}

		public static ArrayIterator<T> RotateCopy<T>(this ArrayIterator<T> first, ArrayIterator<T> middle, ArrayIterator<T> last, ArrayIterator<T> result)
		{
			result = middle.Copy(last, result);
			return first.Copy(middle, result);
		}

		public static void RandomShuffle<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<int, int> gen)
		{
			for (int num = ExprUtility.Subtract((first.Distance(last)), (1)); num > 0; num = ExprUtility.Subtract((num), (1)))
			{
				first.GetAdvanced(num).Swap(first.GetAdvanced(gen(num + (1))));
			}
		}

		public static bool IsPartitioned<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, bool> pred)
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
			return (byte)(1) != 0;
		}

		public static ArrayIterator<T> Partition<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, bool> pred)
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

		public static void PartitionCopy<T>(this ArrayIterator<T> first, ArrayIterator<T> last, ArrayIterator<T> resultTrue, ArrayIterator<T> resultFalse, Func<T, bool> pred, out ArrayIterator<T> outResultTrue, out ArrayIterator<T> outResultFalse)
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

		public static ArrayIterator<T> PartitionPoint<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, bool> pred)
		{
			int num = first.Distance(last);
			while (num > 0)
			{
				ArrayIterator<T> it = first;
				int num2 = ExprUtility.Divide((num), (2));
				it.GetAdvanced(num2);
				if (pred(it.GetCurrent()))
				{
					first = it.GetNext();
					num -= num2 + (1);
				}
				else
				{
					num = num2;
				}
			}
			return first;
		}

		public static void Sort<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			if (first.IsEqual(last))
			{
				return;
			}
			ArrayIterator<T> arrayIterator = first;
			ArrayIterator<T> next = first.GetNext();
			while (next.NotEqual(last))
			{
				if (comp(next.GetCurrent(), first.GetCurrent()))
				{
					arrayIterator = arrayIterator.GetNext();
					arrayIterator.Swap(next);
				}
				next = next.GetNext();
			}
			first.Swap(arrayIterator);
			first.Sort(arrayIterator, comp);
			arrayIterator.GetNext().Sort(last, comp);
		}

		public static void StableSort<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			T[] array = first.Array;
			for (int i = first.Index + (1); i < last.Index; i += 1)
			{
				T val = array[i];
				int num = first.Index;
				int num2 = i - (1);
				while (num <= num2)
				{
					int num3 = ExprUtility.Divide((ExprUtility.Add((num), (num2))), (2));
					if (comp(val, array[num3]))
					{
						num2 = num3 - ExprUtility.Xor((-2097817526), (-2097817525));
					}
					else
					{
						num = num3 + (1);
					}
				}
				for (int num4 = i - (1); num4 >= num; num4 -= 1)
				{
					array[num4 + (1)] = array[num4];
				}
				array[num] = val;
			}
		}

		public static void PartialSort<T>(this ArrayIterator<T> first, ArrayIterator<T> middle, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			first.Sort(last, comp);
		}

		public static bool IsSorted<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			if (first.IsEqual(last))
			{
				return (byte)(1) != 0;
			}
			ArrayIterator<T> it = first;
			while ((it = it.GetNext()).NotEqual(last))
			{
				if (comp(it.GetCurrent(), first.GetCurrent()))
				{
					return (byte)(0) != 0;
				}
				first = first.GetNext();
			}
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public static ArrayIterator<T> IsSortedUntil<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			if (first.IsEqual(last))
			{
				return first;
			}
			ArrayIterator<T> arrayIterator = first;
			while ((arrayIterator = arrayIterator.GetNext()).NotEqual(last))
			{
				if (comp(arrayIterator.GetCurrent(), first.GetCurrent()))
				{
					return arrayIterator;
				}
				first = first.GetNext();
			}
			return last;
		}

		public static void NthElement<T>(this ArrayIterator<T> first, ArrayIterator<T> nth, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			first.Sort(last, comp);
		}

		public static ArrayIterator<T> LowerBound<T>(this ArrayIterator<T> first, ArrayIterator<T> last, T val, Func<T, T, bool> comp)
		{
			int num = first.Distance(last);
			while (num > ExprUtility.Multiply((-1691519837), (0)))
			{
				ArrayIterator<T> it = first;
				int num2 = num / 2;
				it = it.GetAdvanced(num2);
				if (comp(it.GetCurrent(), val))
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

		public static ArrayIterator<T> UpperBound<T>(this ArrayIterator<T> first, ArrayIterator<T> last, T val, Func<T, T, bool> comp)
		{
			int num = first.Distance(last);
			while (num > 0)
			{
				ArrayIterator<T> it = first;
				int num2 = ExprUtility.Divide((num), (2));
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

		public static void EqualRange<T>(this ArrayIterator<T> first, ArrayIterator<T> last, T val, Func<T, T, bool> comp, out ArrayIterator<T> lower, out ArrayIterator<T> upper)
		{
			lower = first.LowerBound(last, val, comp);
			upper = lower.UpperBound(last, val, comp);
		}

		public static bool BinarySearch<T>(this ArrayIterator<T> first, ArrayIterator<T> last, T val, Func<T, T, bool> comp)
		{
			first = first.LowerBound(last, val, comp);
			if (first.NotEqual(last))
			{
				return (comp(val, first.GetCurrent()) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
			}
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public static ArrayIterator<T> Merge<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2, ArrayIterator<T> last2, ArrayIterator<T> result, Func<T, T, bool> comp)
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

		public static void InplaceMerge<T>(this ArrayIterator<T> first, ArrayIterator<T> middle, ArrayIterator<T> last, Func<T, T, bool> comp)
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
			ArrayIterator<T> arrayIterator;
			ArrayIterator<T> arrayIterator2;
			if (middle.Index - first.Index > last.Index - middle.Index)
			{
				arrayIterator = first.GetAdvanced(first.Distance(middle) / 2);
				arrayIterator2 = middle.LowerBound(last, arrayIterator.GetCurrent(), comp);
			}
			else
			{
				arrayIterator2 = middle.GetAdvanced(middle.Distance(last) / 2);
				arrayIterator = first.UpperBound(middle, arrayIterator2.GetCurrent(), comp);
			}
			arrayIterator.Rotate(middle, arrayIterator2);
			middle = arrayIterator.GetAdvanced(middle.Distance(arrayIterator2));
			first.InplaceMerge(arrayIterator, middle, comp);
			middle.InplaceMerge(arrayIterator2, last, comp);
		}

		public static bool Includes<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2, ArrayIterator<T> last2, Func<T, T, bool> comp)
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

		public static ArrayIterator<T> SetUnion<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2, ArrayIterator<T> last2, ArrayIterator<T> result, Func<T, T, bool> comp)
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

		public static ArrayIterator<T> SetIntersection<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2, ArrayIterator<T> last2, ArrayIterator<T> result, Func<T, T, bool> comp)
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

		public static ArrayIterator<T> SetDifference<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2, ArrayIterator<T> last2, ArrayIterator<T> result, Func<T, T, bool> comp)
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

		public static ArrayIterator<T> SetSymmetricDifference<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2, ArrayIterator<T> last2, ArrayIterator<T> result, Func<T, T, bool> comp)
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

		public static void PushHeap<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			if (first.Distance(last) >= 2)
			{
				last = last.GetPrev();
				T current = last.GetCurrent();
				ArrayIterator<T> advanced = first.GetAdvanced(ExprUtility.Divide((ExprUtility.Subtract((first.Distance(last)), (1))), (2)));
				while (first.Distance(last) > 0 && comp(advanced.GetCurrent(), current))
				{
					last.SetCurrent(advanced.GetCurrent());
					last = advanced;
					advanced = first.GetAdvanced((first.Distance(last) - ExprUtility.Xor((-2097817526), (-2097817525))) / 2);
				}
				last.SetCurrent(current);
			}
		}

		public static void PopHeap<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			if (first.Distance(last) >= 2)
			{
				last = last.GetPrev();
				first.Swap(last);
				first.Array.AdjustHeap(first.Index, first.Index, last.Index, comp);
			}
		}

		public static void MakeHeap<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			int num = first.Distance(last);
			if (num >= 2)
			{
				int num2 = ExprUtility.Divide((num - 2), (2));
				int num3;
				do
				{
					first.Array.AdjustHeap(first.Index, first.Index + num2, last.Index, comp);
					num3 = num2;
					num2 = num3 - ExprUtility.Xor((-2097817526), (-2097817525));
				}
				while (num3 != 0);
			}
		}

		public static void SortHeap<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			while (first.Distance(last) > (1))
			{
				last = last.GetPrev();
				first.Swap(last);
				first.Array.AdjustHeap(first.Index, first.Index, last.Index, comp);
			}
		}

		public static ArrayIterator<T> MinElement<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			if (first.IsEqual(last))
			{
				return last;
			}
			ArrayIterator<T> arrayIterator = first;
			while ((first = first.GetNext()).NotEqual(last))
			{
				if (comp(first.GetCurrent(), arrayIterator.GetCurrent()))
				{
					arrayIterator = first;
				}
			}
			return arrayIterator;
		}

		public static ArrayIterator<T> MaxElement<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			if (first.IsEqual(last))
			{
				return last;
			}
			ArrayIterator<T> arrayIterator = first;
			while ((first = first.GetNext()).NotEqual(last))
			{
				if (comp(arrayIterator.GetCurrent(), first.GetCurrent()))
				{
					arrayIterator = first;
				}
			}
			return arrayIterator;
		}

		public static void MinMaxElement<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp, out ArrayIterator<T> min, out ArrayIterator<T> max)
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

		public static bool LexicographicalCompare<T>(this ArrayIterator<T> first1, ArrayIterator<T> last1, ArrayIterator<T> first2, ArrayIterator<T> last2, Func<T, T, bool> comp)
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

		public static bool NextPermutation<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			ArrayIterator<T> it = last;
			if (first.IsEqual(last) || first.IsEqual(it = it.GetPrev()))
			{
				return (byte)(0) != 0;
			}
			do
			{
				ArrayIterator<T> arrayIterator = it;
				if (comp((it = it.GetPrev()).GetCurrent(), arrayIterator.GetCurrent()))
				{
					ArrayIterator<T> arrayIterator2 = last;
					while (!comp(it.GetCurrent(), (arrayIterator2 = arrayIterator2.GetPrev()).GetCurrent()))
					{
					}
					it.Swap(arrayIterator2);
					arrayIterator.Reverse(last);
					return (byte)(1) != 0;
				}
			}
			while (!it.IsEqual(first));
			first.Reverse(last);
			return (byte)(0) != 0;
		}

		public static bool PrevPermutation<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			ArrayIterator<T> it = last;
			if (first.IsEqual(last) || first.IsEqual(it = it.GetPrev()))
			{
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
			do
			{
				ArrayIterator<T> arrayIterator = it;
				if (comp(arrayIterator.GetCurrent(), (it = it.GetPrev()).GetCurrent()))
				{
					ArrayIterator<T> arrayIterator2 = last;
					while (!comp((arrayIterator2 = arrayIterator2.GetPrev()).GetCurrent(), it.GetCurrent()))
					{
					}
					it.Swap(arrayIterator2);
					arrayIterator.Reverse(last);
					return (byte)(1) != 0;
				}
			}
			while (!it.IsEqual(first));
			first.Reverse(last);
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		private static void AdjustHeap<T>(this T[] array, int first, int position, int last, Func<T, T, bool> comp)
		{
			T val = array[position];
			int num = last - first;
			int num2 = ExprUtility.Subtract((position), (first));
			int num3;
			for (num3 = ExprUtility.Multiply((2), (num2)) + 2; num3 < num; num3 = ExprUtility.Multiply((num3), (2)))
			{
				if (comp(array[first + num3], array[first + (num3 - (1))]))
				{
					num3 = ExprUtility.Subtract((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
				}
				array[first + num2] = array[first + num3];
				int num4 = num3;
				num3 = num4 + (1);
				num2 = num4;
			}
			int num5 = num3;
			num3 = num5 - (1);
			if (num5 == num)
			{
				array[first + num2] = array[ExprUtility.Add((first), (num3))];
				num2 = num3;
			}
			int num6 = ExprUtility.Subtract((num2), (1)) / 2;
			int num7 = position - first;
			while (num2 != num7 && comp(array[first + num6], val))
			{
				array[first + num2] = array[first + num6];
				num2 = num6;
				num6 = ExprUtility.Subtract((num2), (1)) / 2;
			}
			array[first + num2] = val;
		}

		public static bool IsHeap<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			return first.IsHeapUntil(last, comp).IsEqual(last);
		}

		public static ArrayIterator<T> IsHeapUntil<T>(this ArrayIterator<T> first, ArrayIterator<T> last, Func<T, T, bool> comp)
		{
			int num = first.Distance(last);
			int num2 = 0;
			int num3 = ExprUtility.Xor((-2097817526), (-2097817525));
			ArrayIterator<T> it = first;
			while (num3 < num)
			{
				ArrayIterator<T> advanced = first.GetAdvanced(num3);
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
				num2 += 1;
				it = it.GetNext();
				num3 = ExprUtility.Add((2 * num2), (1));
			}
			return last;
		}
	}
}
