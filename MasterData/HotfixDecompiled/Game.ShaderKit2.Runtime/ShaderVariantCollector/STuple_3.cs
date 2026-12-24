namespace ShaderVariantCollector
{
	public struct STuple<T1, T2> : ISTuple
	{
		private readonly T1 m_Item1;

		private readonly T2 m_Item2;

		public T1 Item1 => m_Item1;

		public T2 Item2 => m_Item2;

		int ISTuple.Size => 2;

		public STuple(T1 item1, T2 item2)
		{
			m_Item1 = item1;
			m_Item2 = item2;
		}

		public static implicit operator STuple<T1, T2>(KeyValuePair<T1, T2> v)
		{
			return new STuple<T1, T2>(v.Key, v.Value);
		}

		public static implicit operator KeyValuePair<T1, T2>(STuple<T1, T2> v)
		{
			return new KeyValuePair<T1, T2>(v.Item1, v.Item2);
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("(");
			return ((ISTuple)this).ToString(stringBuilder);
		}

		string ISTuple.ToString(StringBuilder sb)
		{
			sb.Append(m_Item1);
			sb.Append(", ");
			sb.Append(m_Item2);
			sb.Append(")");
			return sb.ToString();
		}
	}
}
