namespace YIUIFramework
{
	public struct ArrPrefs<T>(string key, IGroupKey groupKey = null) where T : IComparable
	{
		private Prefs<string> m_value = new Prefs<string>(key, groupKey, "", StrAccessor.Inst);

		public T[] Get()
		{
			string value = m_value.Value;
			if (string.IsNullOrEmpty(value))
			{
				return Array.Empty<T>();
			}
			return StrConv.ToArr<T>(value);
		}

		public void Set(T[] value)
		{
			if (value == null || value.Length < 1)
			{
				m_value.Delete();
				return;
			}
			StringBuilder stringBuilder = SbPool.Get();
			stringBuilder.Append(value[0].ToString());
			for (int i = 1; i < value.Length; i++)
			{
				stringBuilder.Append('|').Append(value[i].ToString());
			}
			m_value.Value = SbPool.PutAndToStr(stringBuilder);
		}

		public void Delete()
		{
			m_value.Delete();
		}
	}
}
