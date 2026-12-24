namespace ShaderVariantCollector
{
	public struct SArray<T1> : ISTuple
	{
		private T1 m_Item1;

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

		int ISTuple.Size => 1;

		public SArray(T1 item1)
		{
			m_Item1 = item1;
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
			sb.Append(")");
			return sb.ToString();
		}
	}
}
