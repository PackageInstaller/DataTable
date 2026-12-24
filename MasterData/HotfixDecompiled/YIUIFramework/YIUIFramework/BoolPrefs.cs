namespace YIUIFramework
{
	public struct BoolPrefs
	{
		private Prefs<int> m_value;

		public bool Value
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2491))
				{
					return WrappersManagerImpl.GetPatch(2491).__Gen_Wrap_484(ref this);
				}
				return m_value.Value == 1;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2492))
				{
					WrappersManagerImpl.GetPatch(2492).__Gen_Wrap_485(ref this, value);
				}
				else
				{
					m_value.Value = (value ? 1 : 0);
				}
			}
		}

		public BoolPrefs(string key, IGroupKey groupKey = null, bool defValue = false)
		{
			m_value = new Prefs<int>(key, groupKey, defValue ? 1 : 0, IntAccessor.Inst);
		}

		public void Delete()
		{
			if (WrappersManagerImpl.IsPatched(2493))
			{
				WrappersManagerImpl.GetPatch(2493).__Gen_Wrap_486(ref this);
			}
			else
			{
				m_value.Delete();
			}
		}

		public static implicit operator bool(BoolPrefs value)
		{
			if (WrappersManagerImpl.IsPatched(2494))
			{
				return WrappersManagerImpl.GetPatch(2494).__Gen_Wrap_487(value);
			}
			return value.Value;
		}
	}
}
