namespace ShaderVariantCollector
{
	public static class STuple
	{
		public static KeyValuePair<K, V> Pair<K, V>(K key, V value)
		{
			return new KeyValuePair<K, V>(key, value);
		}

		public static STuple<T1> Create<T1>(T1 item1)
		{
			return new STuple<T1>(item1);
		}

		public static STuple<T1, T2> Create<T1, T2>(T1 item1, T2 item2)
		{
			return new STuple<T1, T2>(item1, item2);
		}

		public static STuple<T1, T2, T3> Create<T1, T2, T3>(T1 item1, T2 item2, T3 item3)
		{
			return new STuple<T1, T2, T3>(item1, item2, item3);
		}

		public static STuple<T1, T2, T3, T4> Create<T1, T2, T3, T4>(T1 item1, T2 item2, T3 item3, T4 item4)
		{
			return new STuple<T1, T2, T3, T4>(item1, item2, item3, item4);
		}

		public static STuple<T1, T2, T3, T4, T5> Create<T1, T2, T3, T4, T5>(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5)
		{
			return new STuple<T1, T2, T3, T4, T5>(item1, item2, item3, item4, item5);
		}

		public static STuple<T1, T2, T3, T4, T5, T6> Create<T1, T2, T3, T4, T5, T6>(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6)
		{
			return new STuple<T1, T2, T3, T4, T5, T6>(item1, item2, item3, item4, item5, item6);
		}

		public static STuple<T1, T2, T3, T4, T5, T6, T7> Create<T1, T2, T3, T4, T5, T6, T7>(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6, T7 item7)
		{
			return new STuple<T1, T2, T3, T4, T5, T6, T7>(item1, item2, item3, item4, item5, item6, item7);
		}

		public static STuple<T1, T2, T3, T4, T5, T6, T7, STuple<T8>> Create<T1, T2, T3, T4, T5, T6, T7, T8>(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6, T7 item7, T8 item8)
		{
			return new STuple<T1, T2, T3, T4, T5, T6, T7, STuple<T8>>(item1, item2, item3, item4, item5, item6, item7, new STuple<T8>(item8));
		}
	}
}
