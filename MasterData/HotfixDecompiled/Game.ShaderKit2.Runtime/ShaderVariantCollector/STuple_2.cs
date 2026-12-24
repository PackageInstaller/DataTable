namespace ShaderVariantCollector
{
	public struct STuple<T1> : ISTuple
	{
		private readonly T1 m_Item1;

		public T1 Item1 => m_Item1;

		int ISTuple.Size => 1;

		public STuple(T1 item1)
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
