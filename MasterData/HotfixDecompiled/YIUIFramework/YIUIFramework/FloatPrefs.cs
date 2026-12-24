namespace YIUIFramework
{
	public struct FloatPrefs
	{
		private Prefs<float> m_value;

		public float Value
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2483))
				{
					return WrappersManagerImpl.GetPatch(2483).__Gen_Wrap_476(ref this);
				}
				return m_value.Value;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2484))
				{
					WrappersManagerImpl.GetPatch(2484).__Gen_Wrap_477(ref this, value);
				}
				else
				{
					m_value.Value = value;
				}
			}
		}

		public FloatPrefs(string key, IGroupKey groupKey = null, float defValue = 0f)
		{
			m_value = new Prefs<float>(key, groupKey, defValue, FloatAccessor.Inst);
		}

		public void Delete()
		{
			if (WrappersManagerImpl.IsPatched(2485))
			{
				WrappersManagerImpl.GetPatch(2485).__Gen_Wrap_478(ref this);
			}
			else
			{
				m_value.Delete();
			}
		}

		public static implicit operator float(FloatPrefs value)
		{
			if (WrappersManagerImpl.IsPatched(2486))
			{
				return WrappersManagerImpl.GetPatch(2486).__Gen_Wrap_479(value);
			}
			return value.Value;
		}
	}
}
