namespace YIUIFramework
{
	public struct StringPrefs
	{
		private Prefs<string> m_value;

		public string Value
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2487))
				{
					return WrappersManagerImpl.GetPatch(2487).__Gen_Wrap_480(ref this);
				}
				return m_value.Value;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2488))
				{
					WrappersManagerImpl.GetPatch(2488).__Gen_Wrap_481(ref this, value);
				}
				else
				{
					m_value.Value = value;
				}
			}
		}

		public StringPrefs(string key, IGroupKey groupKey = null, string defValue = null)
		{
			m_value = new Prefs<string>(key, groupKey, defValue, StrAccessor.Inst);
		}

		public void Delete()
		{
			if (WrappersManagerImpl.IsPatched(2489))
			{
				WrappersManagerImpl.GetPatch(2489).__Gen_Wrap_482(ref this);
			}
			else
			{
				m_value.Delete();
			}
		}

		public static implicit operator string(StringPrefs value)
		{
			if (WrappersManagerImpl.IsPatched(2490))
			{
				return WrappersManagerImpl.GetPatch(2490).__Gen_Wrap_483(value);
			}
			return value.Value;
		}
	}
}
