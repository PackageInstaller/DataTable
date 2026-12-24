namespace YIUIFramework
{
	public struct EnumPrefs<T> where T : Enum
	{
		private Prefs<int> m_value;

		public T Value
		{
			get
			{
				return (T)Enum.ToObject(typeof(T), m_value.Value);
			}
			set
			{
				m_value.Value = Convert.ToInt32(value);
			}
		}

		public EnumPrefs(string key, IGroupKey groupKey = null, T defValue = default(T))
		{
			m_value = new Prefs<int>(key, groupKey, Convert.ToInt32(defValue), IntAccessor.Inst);
		}

		public void Delete()
		{
			m_value.Delete();
		}

		public static implicit operator T(EnumPrefs<T> value)
		{
			return value.Value;
		}
	}
}
