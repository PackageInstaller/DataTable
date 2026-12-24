namespace YIUIFramework
{
	public struct Prefs<T>
	{
		public interface IPrefsAccessor
		{
			bool HasKey(string key);

			T Get(string key);

			void Set(string key, T value);
		}

		private T m_value;

		private string m_key;

		private string m_valueKey;

		private RwFlag m_rwFlag;

		private int m_groupKeyVer;

		private IGroupKey m_groupKey;

		private IPrefsAccessor m_accessor;

		private T m_defValue;

		public T Value
		{
			get
			{
				UpdateKey();
				if (!m_rwFlag.Overlaps(RwFlag.Full))
				{
					if (m_accessor.HasKey(m_key))
					{
						m_value = m_accessor.Get(m_key);
					}
					else if (m_groupKey != null && m_accessor.HasKey(m_valueKey))
					{
						m_value = m_accessor.Get(m_valueKey);
					}
					else
					{
						m_value = m_defValue;
					}
					m_rwFlag.MarkSelf(RwFlag.Read);
				}
				return m_value;
			}
			set
			{
				UpdateKey();
				if (!m_rwFlag.Overlaps(RwFlag.Full) || !value.Equals(m_value))
				{
					m_value = value;
					m_rwFlag |= RwFlag.Write;
					m_accessor.Set(m_key, value);
				}
			}
		}

		public Prefs(string key, IGroupKey groupKey, T defValue, IPrefsAccessor accessor)
		{
			m_defValue = defValue;
			m_value = defValue;
			m_groupKey = groupKey;
			m_accessor = accessor;
			m_groupKeyVer = int.MinValue;
			m_rwFlag = RwFlag.None;
			m_valueKey = key;
			m_key = key;
			UpdateKey();
		}

		private void UpdateKey(bool notWrite = false)
		{
			if (m_groupKey == null)
			{
				return;
			}
			int version = m_groupKey.Version;
			if (version == m_groupKeyVer)
			{
				return;
			}
			m_groupKeyVer = version;
			string key = m_key;
			m_key = StrUtil.Concat(m_groupKey.Key, "|", m_valueKey);
			if (m_rwFlag.Has(RwFlag.Write) && key != m_key)
			{
				PlayerPrefs.DeleteKey(key);
				if (!notWrite)
				{
					m_accessor.Set(m_key, m_value);
				}
			}
			m_rwFlag.UnmarkSelf(RwFlag.Read);
		}

		public void Delete()
		{
			UpdateKey(notWrite: true);
			m_groupKeyVer = int.MinValue;
			m_value = default;
			m_rwFlag.MarkSelf(RwFlag.Write);
			PlayerPrefs.DeleteKey(m_key);
		}
	}
}
