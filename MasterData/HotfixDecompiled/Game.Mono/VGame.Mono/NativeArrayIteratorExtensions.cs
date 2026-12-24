namespace VGame.Mono
{
	public static class NativeArrayIteratorExtensions
	{
		public static NativeArrayIterator<T> Begin<T>(this NativeArray<T> array) where T : struct
		{
			return new NativeArrayIterator<T>
			{
				Array = array
			};
		}

		public static NativeArrayIterator<T> End<T>(this NativeArray<T> array) where T : struct
		{
			return new NativeArrayIterator<T>
			{
				Array = array,
				Index = array.Length
			};
		}

		public static NativeArrayIterator<T> IteratorAt<T>(this NativeArray<T> array, int index) where T : struct
		{
			return new NativeArrayIterator<T>
			{
				Array = array,
				Index = index
			};
		}

		public static T GetCurrent<T>(this NativeArrayIterator<T> it) where T : struct
		{
			return it.Array[it.Index];
		}

		public static void SetCurrent<T>(this NativeArrayIterator<T> it, T val) where T : struct
		{
			it.Array[it.Index] = val;
		}

		public static NativeArrayIterator<T> GetNext<T>(this NativeArrayIterator<T> it) where T : struct
		{
			it.Index += 1;
			return it;
		}

		public static NativeArrayIterator<T> GetPrev<T>(this NativeArrayIterator<T> it) where T : struct
		{
			it.Index -= ExprUtility.Xor((-2097817526), (-2097817525));
			return it;
		}

		public unsafe static bool IsEqual<T>(this NativeArrayIterator<T> it, NativeArrayIterator<T> other) where T : struct
		{
			if (it.Array.GetUnsafeReadOnlyPtr() == other.Array.GetUnsafeReadOnlyPtr())
			{
				return it.Index == other.Index;
			}
			return (byte)(0) != 0;
		}

		public unsafe static bool NotEqual<T>(this NativeArrayIterator<T> it, NativeArrayIterator<T> other) where T : struct
		{
			if (it.Array.GetUnsafeReadOnlyPtr() == other.Array.GetUnsafeReadOnlyPtr())
			{
				return ((it.Index == other.Index) ? 1 : 0) == 0;
			}
			return (byte)(1) != 0;
		}

		public static NativeArrayIterator<T> GetAdvanced<T>(this NativeArrayIterator<T> it, int distance) where T : struct
		{
			return new NativeArrayIterator<T>
			{
				Array = it.Array,
				Index = it.Index + distance
			};
		}

		public static int Distance<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last) where T : struct
		{
			return last.Index - first.Index;
		}

		public static bool AllOf<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, Func<T, bool> pred) where T : struct
		{
			while (first.NotEqual(last))
			{
				if (!pred(first.GetCurrent()))
				{
					return (byte)(0) != 0;
				}
				first = first.GetNext();
			}
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public static bool AnyOf<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, Func<T, bool> pred) where T : struct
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

		public static bool Contains<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, T pred) where T : struct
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

		public static bool NoneOf<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, Func<T, bool> pred) where T : struct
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

		public static void ForEach<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, Action<T> callback) where T : struct
		{
			while (first.NotEqual(last))
			{
				callback(first.GetCurrent());
				first = first.GetNext();
			}
		}

		public static NativeArrayIterator<T> Find<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, T val, Func<T, T, bool> pred) where T : struct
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

		public static NativeArrayIterator<T> FindIf<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, Func<T, bool> pred) where T : struct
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

		public static NativeArrayIterator<T> FindIfNot<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, Func<T, bool> pred) where T : struct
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

		public static NativeArrayIterator<T> FindEnd<T>(this NativeArrayIterator<T> first1, NativeArrayIterator<T> last1, NativeArrayIterator<T> first2, NativeArrayIterator<T> last2, Func<T, T, bool> pred) where T : struct
		{
			if (first2.IsEqual(last2))
			{
				return last1;
			}
			NativeArrayIterator<T> result = last1;
			while (first1.NotEqual(last1))
			{
				NativeArrayIterator<T> it = first1;
				NativeArrayIterator<T> it2 = first2;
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

		public static NativeArrayIterator<T> FindFirstOf<T>(this NativeArrayIterator<T> first1, NativeArrayIterator<T> last1, NativeArrayIterator<T> first2, NativeArrayIterator<T> last2, Func<T, T, bool> pred) where T : struct
		{
			while (first1.NotEqual(last1))
			{
				NativeArrayIterator<T> it = first2;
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

		public static NativeArrayIterator<T> AdjacentFind<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, Func<T, T, bool> pred) where T : struct
		{
			if (first.NotEqual(last))
			{
				NativeArrayIterator<T> it = first;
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

		public static int Count<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, T val, Func<T, T, bool> pred) where T : struct
		{
			int num = 0;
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

		public static int CountIf<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, Func<T, bool> pred) where T : struct
		{
			int num = ExprUtility.Multiply((-1691519837), (0));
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

		public static void Mismatch<T>(this NativeArrayIterator<T> first1, NativeArrayIterator<T> last1, NativeArrayIterator<T> first2, Func<T, T, bool> pred, out NativeArrayIterator<T> mismatch1, out NativeArrayIterator<T> mismatch2) where T : struct
		{
			while (first1.NotEqual(last1) && pred(first1.GetCurrent(), first2.GetCurrent()))
			{
				first1 = first1.GetNext();
				first2 = first2.GetNext();
			}
			mismatch1 = first1;
			mismatch2 = first2;
		}

		public static bool Equal<T>(this NativeArrayIterator<T> first1, NativeArrayIterator<T> last1, NativeArrayIterator<T> first2, Func<T, T, bool> pred) where T : struct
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

		public static bool IsPermutation<T>(this NativeArrayIterator<T> first1, NativeArrayIterator<T> last1, NativeArrayIterator<T> first2, Func<T, T, bool> pred) where T : struct
		{
			first1.Mismatch(last1, first2, pred, out first1, out first2);
			if (first1.IsEqual(last1))
			{
				return (byte)(1) != 0;
			}
			NativeArrayIterator<T> it = first2;
			it = it.GetAdvanced(first1.Distance(last1));
			NativeArrayIterator<T> nativeArrayIterator = first1;
			while (nativeArrayIterator.NotEqual(last1))
			{
				if (first1.Find(nativeArrayIterator, nativeArrayIterator.GetCurrent(), pred).IsEqual(nativeArrayIterator))
				{
					int num = first2.Count(it, nativeArrayIterator.GetCurrent(), pred);
					if (num == 0 || nativeArrayIterator.Count(last1, nativeArrayIterator.GetCurrent(), pred) != num)
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				}
				nativeArrayIterator = nativeArrayIterator.GetNext();
			}
			return (byte)(1) != 0;
		}

		public static NativeArrayIterator<T> Search<T>(this NativeArrayIterator<T> first1, NativeArrayIterator<T> last1, NativeArrayIterator<T> first2, NativeArrayIterator<T> last2, Func<T, T, bool> pred) where T : struct
		{
			if (first2.IsEqual(last2))
			{
				return first1;
			}
			while (first1.NotEqual(last1))
			{
				NativeArrayIterator<T> it = first1;
				NativeArrayIterator<T> it2 = first2;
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

		public static NativeArrayIterator<T> SearchN<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, int count, T val, Func<T, T, bool> pred) where T : struct
		{
			NativeArrayIterator<T> advanced = first.GetAdvanced(first.Distance(last) - count);
			while (first.NotEqual(advanced))
			{
				NativeArrayIterator<T> it = first;
				int num = 0;
				while (pred(val, it.GetCurrent()))
				{
					it = it.GetNext();
					if ((num = ExprUtility.Add((num), (ExprUtility.Xor((-2097817526), (-2097817525))))) == count)
					{
						return first;
					}
				}
				first = first.GetNext();
			}
			return last;
		}

		public static NativeArrayIterator<T> Copy<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, NativeArrayIterator<T> result) where T : struct
		{
			while (first.NotEqual(last))
			{
				result.SetCurrent(first.GetCurrent());
				result = result.GetNext();
				first = first.GetNext();
			}
			return result;
		}

		public static NativeArrayIterator<T> CopyN<T>(this NativeArrayIterator<T> first, int n, NativeArrayIterator<T> result) where T : struct
		{
			while (n > ExprUtility.Multiply((-1691519837), (0)))
			{
				result.SetCurrent(first.GetCurrent());
				result = result.GetNext();
				first = first.GetNext();
				n = ExprUtility.Subtract((n), (1));
			}
			return result;
		}

		public static NativeArrayIterator<T> CopyIf<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, NativeArrayIterator<T> result, Func<T, bool> pred) where T : struct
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

		public static NativeArrayIterator<T> CopyBackward<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, NativeArrayIterator<T> result) where T : struct
		{
			while (last.NotEqual(first))
			{
				result = result.GetPrev();
				last = last.GetPrev();
				result.SetCurrent(last.GetCurrent());
			}
			return result;
		}

		public static NativeArrayIterator<T> SwapRanges<T>(this NativeArrayIterator<T> first1, NativeArrayIterator<T> last1, NativeArrayIterator<T> first2) where T : struct
		{
			while (first1.NotEqual(last1))
			{
				first1.Swap(first2);
				first1 = first1.GetNext();
				first2 = first2.GetNext();
			}
			return first2;
		}

		public static void Swap<T>(this NativeArrayIterator<T> a, NativeArrayIterator<T> b) where T : struct
		{
			T current = a.GetCurrent();
			a.SetCurrent(b.GetCurrent());
			b.SetCurrent(current);
		}

		public static NativeArrayIterator<T> Transform<T>(this NativeArrayIterator<T> first1, NativeArrayIterator<T> last1, NativeArrayIterator<T> result, Func<T, T> op) where T : struct
		{
			while (first1.NotEqual(last1))
			{
				result.SetCurrent(op(first1.GetCurrent()));
				result = result.GetNext();
				first1 = first1.GetNext();
			}
			return result;
		}

		public static NativeArrayIterator<T> Transform<T>(this NativeArrayIterator<T> first1, NativeArrayIterator<T> last1, NativeArrayIterator<T> first2, NativeArrayIterator<T> result, Func<T, T, T> binaryOp) where T : struct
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

		public static void ReplaceIf<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, Func<T, bool> pred, T newValue) where T : struct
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

		public static NativeArrayIterator<T> ReplaceCopyIf<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, NativeArrayIterator<T> result, Func<T, bool> pred, T newValue) where T : struct
		{
			while (first.NotEqual(last))
			{
				result.SetCurrent(pred(first.GetCurrent()) ? newValue : first.GetCurrent());
				first = first.GetNext();
				result = result.GetNext();
			}
			return result;
		}

		public static NativeArrayIterator<T> Unique<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, Func<T, T, bool> pred) where T : struct
		{
			if (first.IsEqual(last))
			{
				return last;
			}
			NativeArrayIterator<T> it = first;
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

		public static NativeArrayIterator<T> UniqueCopy<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, NativeArrayIterator<T> result, Func<T, T, bool> pred) where T : struct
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

		public static void Reverse<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last) where T : struct
		{
			while (first.NotEqual(last) && first.NotEqual(last = last.GetPrev()))
			{
				first.Swap(last);
				first = first.GetNext();
			}
		}

		public static NativeArrayIterator<T> ReverseCopy<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, NativeArrayIterator<T> result) where T : struct
		{
			while (first.NotEqual(last))
			{
				last = last.GetPrev();
				result.SetCurrent(last.GetCurrent());
				result = result.GetNext();
			}
			return result;
		}

		public static void Rotate<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> middle, NativeArrayIterator<T> last) where T : struct
		{
			NativeArrayIterator<T> nativeArrayIterator = middle;
			while (first.NotEqual(last))
			{
				first.Swap(nativeArrayIterator);
				first = first.GetNext();
				nativeArrayIterator = nativeArrayIterator.GetNext();
				if (nativeArrayIterator.IsEqual(last))
				{
					nativeArrayIterator = middle;
				}
				else if (first.IsEqual(middle))
				{
					middle = nativeArrayIterator;
				}
			}
		}

		public static NativeArrayIterator<T> RotateCopy<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> middle, NativeArrayIterator<T> last, NativeArrayIterator<T> result) where T : struct
		{
			result = middle.Copy(last, result);
			return first.Copy(middle, result);
		}

		public static void RandomShuffle<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, Func<int, int> gen) where T : struct
		{
			for (int num = first.Distance(last) - ExprUtility.Xor((-2097817526), (-2097817525)); num > 0; num -= ExprUtility.Xor((-2097817526), (-2097817525)))
			{
				first.GetAdvanced(num).Swap(first.GetAdvanced(gen(ExprUtility.Add((num), (1)))));
			}
		}

		public static bool IsPartitioned<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, Func<T, bool> pred) where T : struct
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

		public static NativeArrayIterator<T> Partition<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, Func<T, bool> pred) where T : struct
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

		public static void PartitionCopy<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, NativeArrayIterator<T> resultTrue, NativeArrayIterator<T> resultFalse, Func<T, bool> pred, out NativeArrayIterator<T> outResultTrue, out NativeArrayIterator<T> outResultFalse) where T : struct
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

		public static NativeArrayIterator<T> PartitionPoint<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, Func<T, bool> pred) where T : struct
		{
			int num = first.Distance(last);
			while (num > 0)
			{
				NativeArrayIterator<T> it = first;
				int num2 = ExprUtility.Divide((num), (2));
				it.GetAdvanced(num2);
				if (pred(it.GetCurrent()))
				{
					first = it.GetNext();
					num = ExprUtility.Subtract((num), (ExprUtility.Add((num2), (1))));
				}
				else
				{
					num = num2;
				}
			}
			return first;
		}

		public static void Sort<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, Func<T, T, bool> comp) where T : struct
		{
			if (first.IsEqual(last))
			{
				return;
			}
			NativeArrayIterator<T> nativeArrayIterator = first;
			NativeArrayIterator<T> next = first.GetNext();
			while (next.NotEqual(last))
			{
				if (comp(next.GetCurrent(), first.GetCurrent()))
				{
					nativeArrayIterator = nativeArrayIterator.GetNext();
					nativeArrayIterator.Swap(next);
				}
				next = next.GetNext();
			}
			first.Swap(nativeArrayIterator);
			first.Sort(nativeArrayIterator, comp);
			nativeArrayIterator.GetNext().Sort(last, comp);
		}

		public static void StableSort<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, Func<T, T, bool> comp) where T : struct
		{
			NativeArray<T> array = first.Array;
			for (int i = first.Index + (1); i < last.Index; i += ExprUtility.Xor((-2097817526), (-2097817525)))
			{
				T val = array[i];
				int num = first.Index;
				int num2 = i - ExprUtility.Xor((-2097817526), (-2097817525));
				while (num <= num2)
				{
					int num3 = (num + num2) / 2;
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

		public static void PartialSort<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> middle, NativeArrayIterator<T> last, Func<T, T, bool> comp) where T : struct
		{
			first.Sort(last, comp);
		}

		public static bool IsSorted<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, Func<T, T, bool> comp) where T : struct
		{
			if (first.IsEqual(last))
			{
				return (byte)(1) != 0;
			}
			NativeArrayIterator<T> it = first;
			while ((it = it.GetNext()).NotEqual(last))
			{
				if (comp(it.GetCurrent(), first.GetCurrent()))
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				first = first.GetNext();
			}
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public static NativeArrayIterator<T> IsSortedUntil<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, Func<T, T, bool> comp) where T : struct
		{
			if (first.IsEqual(last))
			{
				return first;
			}
			NativeArrayIterator<T> nativeArrayIterator = first;
			while ((nativeArrayIterator = nativeArrayIterator.GetNext()).NotEqual(last))
			{
				if (comp(nativeArrayIterator.GetCurrent(), first.GetCurrent()))
				{
					return nativeArrayIterator;
				}
				first = first.GetNext();
			}
			return last;
		}

		public static void NthElement<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> nth, NativeArrayIterator<T> last, Func<T, T, bool> comp) where T : struct
		{
			first.Sort(last, comp);
		}

		public static NativeArrayIterator<T> LowerBound<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, T val, Func<T, T, bool> comp) where T : struct
		{
			int num = first.Distance(last);
			while (num > ExprUtility.Multiply((-1691519837), (0)))
			{
				NativeArrayIterator<T> it = first;
				int num2 = ExprUtility.Divide((num), (2));
				it = it.GetAdvanced(num2);
				if (comp(it.GetCurrent(), val))
				{
					it = it.GetNext();
					first = it;
					num -= ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				}
				else
				{
					num = num2;
				}
			}
			return first;
		}

		public static NativeArrayIterator<T> UpperBound<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, T val, Func<T, T, bool> comp) where T : struct
		{
			int num = first.Distance(last);
			while (num > 0)
			{
				NativeArrayIterator<T> it = first;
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

		public static void EqualRange<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, T val, Func<T, T, bool> comp, out NativeArrayIterator<T> lower, out NativeArrayIterator<T> upper) where T : struct
		{
			lower = first.LowerBound(last, val, comp);
			upper = lower.UpperBound(last, val, comp);
		}

		public static bool BinarySearch<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, T val, Func<T, T, bool> comp) where T : struct
		{
			first = first.LowerBound(last, val, comp);
			if (first.NotEqual(last))
			{
				return (comp(val, first.GetCurrent()) ? 1 : 0) == 0;
			}
			return (byte)(0) != 0;
		}

		public static NativeArrayIterator<T> Merge<T>(this NativeArrayIterator<T> first1, NativeArrayIterator<T> last1, NativeArrayIterator<T> first2, NativeArrayIterator<T> last2, NativeArrayIterator<T> result, Func<T, T, bool> comp) where T : struct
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

		public static void InplaceMerge<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> middle, NativeArrayIterator<T> last, Func<T, T, bool> comp) where T : struct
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
			NativeArrayIterator<T> nativeArrayIterator;
			NativeArrayIterator<T> nativeArrayIterator2;
			if (middle.Index - first.Index > last.Index - middle.Index)
			{
				nativeArrayIterator = first.GetAdvanced(first.Distance(middle) / 2);
				nativeArrayIterator2 = middle.LowerBound(last, nativeArrayIterator.GetCurrent(), comp);
			}
			else
			{
				nativeArrayIterator2 = middle.GetAdvanced(ExprUtility.Divide((middle.Distance(last)), (2)));
				nativeArrayIterator = first.UpperBound(middle, nativeArrayIterator2.GetCurrent(), comp);
			}
			nativeArrayIterator.Rotate(middle, nativeArrayIterator2);
			middle = nativeArrayIterator.GetAdvanced(middle.Distance(nativeArrayIterator2));
			first.InplaceMerge(nativeArrayIterator, middle, comp);
			middle.InplaceMerge(nativeArrayIterator2, last, comp);
		}

		public static bool Includes<T>(this NativeArrayIterator<T> first1, NativeArrayIterator<T> last1, NativeArrayIterator<T> first2, NativeArrayIterator<T> last2, Func<T, T, bool> comp) where T : struct
		{
			while (first2.NotEqual(last2))
			{
				if (first1.IsEqual(last1) || comp(first2.GetCurrent(), first1.GetCurrent()))
				{
					return (byte)(0) != 0;
				}
				if (!comp(first1.GetCurrent(), first2.GetCurrent()))
				{
					first2 = first2.GetNext();
				}
				first1 = first1.GetNext();
			}
			return (byte)(1) != 0;
		}

		public static NativeArrayIterator<T> SetUnion<T>(this NativeArrayIterator<T> first1, NativeArrayIterator<T> last1, NativeArrayIterator<T> first2, NativeArrayIterator<T> last2, NativeArrayIterator<T> result, Func<T, T, bool> comp) where T : struct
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

		public static NativeArrayIterator<T> SetIntersection<T>(this NativeArrayIterator<T> first1, NativeArrayIterator<T> last1, NativeArrayIterator<T> first2, NativeArrayIterator<T> last2, NativeArrayIterator<T> result, Func<T, T, bool> comp) where T : struct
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

		public static NativeArrayIterator<T> SetDifference<T>(this NativeArrayIterator<T> first1, NativeArrayIterator<T> last1, NativeArrayIterator<T> first2, NativeArrayIterator<T> last2, NativeArrayIterator<T> result, Func<T, T, bool> comp) where T : struct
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

		public static NativeArrayIterator<T> SetSymmetricDifference<T>(this NativeArrayIterator<T> first1, NativeArrayIterator<T> last1, NativeArrayIterator<T> first2, NativeArrayIterator<T> last2, NativeArrayIterator<T> result, Func<T, T, bool> comp) where T : struct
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

		public static void PushHeap<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, Func<T, T, bool> comp) where T : struct
		{
			if (first.Distance(last) >= 2)
			{
				last = last.GetPrev();
				T current = last.GetCurrent();
				NativeArrayIterator<T> advanced = first.GetAdvanced(ExprUtility.Divide((ExprUtility.Subtract((first.Distance(last)), (1))), (2)));
				while (first.Distance(last) > 0 && comp(advanced.GetCurrent(), current))
				{
					last.SetCurrent(advanced.GetCurrent());
					last = advanced;
					advanced = first.GetAdvanced(ExprUtility.Divide((first.Distance(last) - ExprUtility.Xor((-2097817526), (-2097817525))), (2)));
				}
				last.SetCurrent(current);
			}
		}

		public static void PopHeap<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, Func<T, T, bool> comp) where T : struct
		{
			if (first.Distance(last) >= 2)
			{
				last = last.GetPrev();
				first.Swap(last);
				first.Array.AdjustHeap(first.Index, first.Index, last.Index, comp);
			}
		}

		public static void MakeHeap<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, Func<T, T, bool> comp) where T : struct
		{
			int num = first.Distance(last);
			if (num >= 2)
			{
				int num2 = ExprUtility.Subtract((num), (2)) / 2;
				int num3;
				do
				{
					first.Array.AdjustHeap(first.Index, first.Index + num2, last.Index, comp);
					num3 = num2;
					num2 = num3 - (1);
				}
				while (num3 != 0);
			}
		}

		public static void SortHeap<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, Func<T, T, bool> comp) where T : struct
		{
			while (first.Distance(last) > (1))
			{
				last = last.GetPrev();
				first.Swap(last);
				first.Array.AdjustHeap(first.Index, first.Index, last.Index, comp);
			}
		}

		public static NativeArrayIterator<T> MinElement<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, Func<T, T, bool> comp) where T : struct
		{
			if (first.IsEqual(last))
			{
				return last;
			}
			NativeArrayIterator<T> nativeArrayIterator = first;
			while ((first = first.GetNext()).NotEqual(last))
			{
				if (comp(first.GetCurrent(), nativeArrayIterator.GetCurrent()))
				{
					nativeArrayIterator = first;
				}
			}
			return nativeArrayIterator;
		}

		public static NativeArrayIterator<T> MaxElement<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, Func<T, T, bool> comp) where T : struct
		{
			if (first.IsEqual(last))
			{
				return last;
			}
			NativeArrayIterator<T> nativeArrayIterator = first;
			while ((first = first.GetNext()).NotEqual(last))
			{
				if (comp(nativeArrayIterator.GetCurrent(), first.GetCurrent()))
				{
					nativeArrayIterator = first;
				}
			}
			return nativeArrayIterator;
		}

		public static void MinMaxElement<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, Func<T, T, bool> comp, out NativeArrayIterator<T> min, out NativeArrayIterator<T> max) where T : struct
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

		public static bool LexicographicalCompare<T>(this NativeArrayIterator<T> first1, NativeArrayIterator<T> last1, NativeArrayIterator<T> first2, NativeArrayIterator<T> last2, Func<T, T, bool> comp) where T : struct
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

		public static bool NextPermutation<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, Func<T, T, bool> comp) where T : struct
		{
			NativeArrayIterator<T> it = last;
			if (first.IsEqual(last) || first.IsEqual(it = it.GetPrev()))
			{
				return (byte)(0) != 0;
			}
			do
			{
				NativeArrayIterator<T> nativeArrayIterator = it;
				if (comp((it = it.GetPrev()).GetCurrent(), nativeArrayIterator.GetCurrent()))
				{
					NativeArrayIterator<T> nativeArrayIterator2 = last;
					while (!comp(it.GetCurrent(), (nativeArrayIterator2 = nativeArrayIterator2.GetPrev()).GetCurrent()))
					{
					}
					it.Swap(nativeArrayIterator2);
					nativeArrayIterator.Reverse(last);
					return (byte)(1) != 0;
				}
			}
			while (!it.IsEqual(first));
			first.Reverse(last);
			return (byte)(0) != 0;
		}

		public static bool PrevPermutation<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, Func<T, T, bool> comp) where T : struct
		{
			NativeArrayIterator<T> it = last;
			if (first.IsEqual(last) || first.IsEqual(it = it.GetPrev()))
			{
				return (byte)(0) != 0;
			}
			do
			{
				NativeArrayIterator<T> nativeArrayIterator = it;
				if (comp(nativeArrayIterator.GetCurrent(), (it = it.GetPrev()).GetCurrent()))
				{
					NativeArrayIterator<T> nativeArrayIterator2 = last;
					while (!comp((nativeArrayIterator2 = nativeArrayIterator2.GetPrev()).GetCurrent(), it.GetCurrent()))
					{
					}
					it.Swap(nativeArrayIterator2);
					nativeArrayIterator.Reverse(last);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
			while (!it.IsEqual(first));
			first.Reverse(last);
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		private static void AdjustHeap<T>(this NativeArray<T> array, int first, int position, int last, Func<T, T, bool> comp) where T : struct
		{
			T val = array[position];
			int num = last - first;
			int num2 = position - first;
			int num3;
			for (num3 = ExprUtility.Multiply((2), (num2)) + 2; num3 < num; num3 *= 2)
			{
				if (comp(array[first + num3], array[ExprUtility.Add((first), (num3 - ExprUtility.Xor((-2097817526), (-2097817525))))]))
				{
					num3 = ExprUtility.Subtract((num3), (1));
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
			int num6 = (num2 - (1)) / 2;
			int num7 = position - first;
			while (num2 != num7 && comp(array[first + num6], val))
			{
				array[ExprUtility.Add((first), (num2))] = array[first + num6];
				num2 = num6;
				num6 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525)))) / 2;
			}
			array[first + num2] = val;
		}

		public static bool IsHeap<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, Func<T, T, bool> comp) where T : struct
		{
			return first.IsHeapUntil(last, comp).IsEqual(last);
		}

		public static NativeArrayIterator<T> IsHeapUntil<T>(this NativeArrayIterator<T> first, NativeArrayIterator<T> last, Func<T, T, bool> comp) where T : struct
		{
			int num = first.Distance(last);
			int num2 = ExprUtility.Multiply((-1691519837), (0));
			int num3 = 1;
			NativeArrayIterator<T> it = first;
			while (num3 < num)
			{
				NativeArrayIterator<T> advanced = first.GetAdvanced(num3);
				if (comp(it.GetCurrent(), advanced.GetCurrent()))
				{
					return advanced;
				}
				num3 += ExprUtility.Xor((-2097817526), (-2097817525));
				advanced = advanced.GetNext();
				if (num3 == num)
				{
					return last;
				}
				if (comp(it.GetCurrent(), advanced.GetCurrent()))
				{
					return advanced;
				}
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				it = it.GetNext();
				num3 = ExprUtility.Add((2 * num2), (1));
			}
			return last;
		}
	}
}
