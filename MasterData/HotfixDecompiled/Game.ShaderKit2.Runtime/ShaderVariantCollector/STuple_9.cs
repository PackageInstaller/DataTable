namespace ShaderVariantCollector
{
	public struct STuple<T1, T2, T3, T4, T5, T6, T7, TRest> : ISTuple
	{
		private readonly T1 m_Item1;

		private readonly T2 m_Item2;

		private readonly T3 m_Item3;

		private readonly T4 m_Item4;

		private readonly T5 m_Item5;

		private readonly T6 m_Item6;

		private readonly T7 m_Item7;

		private readonly TRest m_Rest;

		public T1 Item1 => m_Item1;

		public T2 Item2 => m_Item2;

		public T3 Item3 => m_Item3;

		public T4 Item4 => m_Item4;

		public T5 Item5 => m_Item5;

		public T6 Item6 => m_Item6;

		public T7 Item7 => m_Item7;

		public TRest Rest => m_Rest;

		int ISTuple.Size => 7 + ((ISTuple)(object)m_Rest).Size;

		public STuple(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6, T7 item7, TRest rest)
		{
			m_Item1 = item1;
			m_Item2 = item2;
			m_Item3 = item3;
			m_Item4 = item4;
			m_Item5 = item5;
			m_Item6 = item6;
			m_Item7 = item7;
			m_Rest = rest;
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
			sb.Append(", ");
			return ((ISTuple)(object)m_Rest).ToString(sb);
		}
	}
}
