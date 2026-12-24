namespace System
{
	[Serializable]
	public class Tuple<T1, T2, T3, T4, T5, T6, T7> : IStructuralEquatable, IStructuralComparable, IComparable, ITupleInternal, ITuple
	{
		private readonly T1 m_Item1;

		private readonly T2 m_Item2;

		private readonly T3 m_Item3;

		private readonly T4 m_Item4;

		private readonly T5 m_Item5;

		private readonly T6 m_Item6;

		private readonly T7 m_Item7;

		public T1 Item1 => m_Item1;

		public T2 Item2 => m_Item2;

		public T3 Item3 => m_Item3;

		public T4 Item4 => m_Item4;

		public T5 Item5 => m_Item5;

		public T6 Item6 => m_Item6;

		public T7 Item7 => m_Item7;

		int ITuple.Length => 7;

		object ITuple.this[int index] => index switch
		{
			0 => (object)Item1, 
			1 => Item2, 
			2 => Item3, 
			3 => Item4, 
			4 => Item5, 
			5 => Item6, 
			6 => Item7, 
			_ => throw new IndexOutOfRangeException(), 
		};

		public Tuple(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6, T7 item7)
		{
			m_Item1 = item1;
			m_Item2 = item2;
			m_Item3 = item3;
			m_Item4 = item4;
			m_Item5 = item5;
			m_Item6 = item6;
			m_Item7 = item7;
		}

		public override bool Equals(object obj)
		{
			return ((IStructuralEquatable)this).Equals(obj, (IEqualityComparer)EqualityComparer<object>.Default);
		}

		bool IStructuralEquatable.Equals(object other, IEqualityComparer comparer)
		{
			if (other == null)
			{
				return false;
			}
			if (!(other is Tuple<T1, T2, T3, T4, T5, T6, T7> tuple))
			{
				return false;
			}
			if (comparer.Equals(m_Item1, tuple.m_Item1) && comparer.Equals(m_Item2, tuple.m_Item2) && comparer.Equals(m_Item3, tuple.m_Item3) && comparer.Equals(m_Item4, tuple.m_Item4) && comparer.Equals(m_Item5, tuple.m_Item5) && comparer.Equals(m_Item6, tuple.m_Item6))
			{
				return comparer.Equals(m_Item7, tuple.m_Item7);
			}
			return false;
		}

		int IComparable.CompareTo(object obj)
		{
			return ((IStructuralComparable)this).CompareTo(obj, (IComparer)Comparer<object>.Default);
		}

		int IStructuralComparable.CompareTo(object other, IComparer comparer)
		{
			if (other == null)
			{
				return 1;
			}
			if (!(other is Tuple<T1, T2, T3, T4, T5, T6, T7> tuple))
			{
				throw new ArgumentException(SR.Format("Argument must be of type {0}.", GetType().ToString()), "other");
			}
			int num = 0;
			num = comparer.Compare(m_Item1, tuple.m_Item1);
			if (num != 0)
			{
				return num;
			}
			num = comparer.Compare(m_Item2, tuple.m_Item2);
			if (num != 0)
			{
				return num;
			}
			num = comparer.Compare(m_Item3, tuple.m_Item3);
			if (num != 0)
			{
				return num;
			}
			num = comparer.Compare(m_Item4, tuple.m_Item4);
			if (num != 0)
			{
				return num;
			}
			num = comparer.Compare(m_Item5, tuple.m_Item5);
			if (num != 0)
			{
				return num;
			}
			num = comparer.Compare(m_Item6, tuple.m_Item6);
			if (num != 0)
			{
				return num;
			}
			return comparer.Compare(m_Item7, tuple.m_Item7);
		}

		public override int GetHashCode()
		{
			return ((IStructuralEquatable)this).GetHashCode((IEqualityComparer)EqualityComparer<object>.Default);
		}

		int IStructuralEquatable.GetHashCode(IEqualityComparer comparer)
		{
			return Tuple.CombineHashCodes(comparer.GetHashCode(m_Item1), comparer.GetHashCode(m_Item2), comparer.GetHashCode(m_Item3), comparer.GetHashCode(m_Item4), comparer.GetHashCode(m_Item5), comparer.GetHashCode(m_Item6), comparer.GetHashCode(m_Item7));
		}

		int ITupleInternal.GetHashCode(IEqualityComparer comparer)
		{
			return ((IStructuralEquatable)this).GetHashCode(comparer);
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append('(');
			return ((ITupleInternal)this).ToString(stringBuilder);
		}

		string ITupleInternal.ToString(StringBuilder sb)
		{
			sb.Append(m_Item1);
			sb.Append(", ");
			sb.Append(m_Item2);
			sb.Append(", ");
			sb.Append(m_Item3);
			sb.Append(", ");
			sb.Append(m_Item4);
			sb.Append(", ");
			sb.Append(m_Item5);
			sb.Append(", ");
			sb.Append(m_Item6);
			sb.Append(", ");
			sb.Append(m_Item7);
			sb.Append(')');
			return sb.ToString();
		}
	}
}
