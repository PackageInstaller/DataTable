namespace YIUIFramework
{
	public struct IntPrefs
	{
		private Prefs<int> m_value;

		public int Value
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2479))
				{
					return WrappersManagerImpl.GetPatch(2479).__Gen_Wrap_472(ref this);
				}
				return m_value.Value;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2480))
				{
					WrappersManagerImpl.GetPatch(2480).__Gen_Wrap_473(ref this, value);
				}
				else
				{
					m_value.Value = value;
				}
			}
		}

		public IntPrefs(string key, IGroupKey groupKey = null, int defValue = 0)
		{
			m_value = new Prefs<int>(key, groupKey, defValue, IntAccessor.Inst);
		}

		public void Delete()
		{
			if (WrappersManagerImpl.IsPatched(2481))
			{
				WrappersManagerImpl.GetPatch(2481).__Gen_Wrap_474(ref this);
			}
			else
			{
				m_value.Delete();
			}
		}

		public static implicit operator int(IntPrefs value)
		{
			if (WrappersManagerImpl.IsPatched(2482))
			{
				return WrappersManagerImpl.GetPatch(2482).__Gen_Wrap_475(value);
			}
			return value.Value;
		}
	}
}
