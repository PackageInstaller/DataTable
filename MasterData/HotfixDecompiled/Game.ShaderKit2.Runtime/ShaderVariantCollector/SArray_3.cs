namespace ShaderVariantCollector
{
	public struct SArray<T1, T2> : ISTuple
	{
		private T1 m_Item1;

		private T2 m_Item2;

		public T1 Item1
		{
			get
			{
				return m_Item1;
			}
			set
			{
				m_Item1 = value;
			}
		}

		public T2 Item2
		{
			get
			{
				return m_Item2;
			}
			set
			{
				m_Item2 = value;
			}
		}

		int ISTuple.Size => 2;

		public SArray(T1 item1, T2 item2)
		{
			m_Item1 = item1;
			m_Item2 = item2;
		}

		public static implicit operator SArray<T1, T2>(KeyValuePair<T1, T2> v)
		{
			return new SArray<T1, T2>(v.Key, v.Value);
		}

		public static implicit operator KeyValuePair<T1, T2>(SArray<T1, T2> v)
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
