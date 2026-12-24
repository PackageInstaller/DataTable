namespace YIUIFramework
{
	public class IntAccessor : Prefs<int>.IPrefsAccessor
	{
		public static readonly IntAccessor Inst = new IntAccessor();

		public bool HasKey(string key)
		{
			if (WrappersManagerImpl.IsPatched(2495))
			{
				return WrappersManagerImpl.GetPatch(2495).__Gen_Wrap_226(this, key);
			}
			return PlayerPrefs.HasKey(key);
		}

		public int Get(string key)
		{
			if (WrappersManagerImpl.IsPatched(2496))
			{
				return WrappersManagerImpl.GetPatch(2496).__Gen_Wrap_53(this, key);
			}
			return PlayerPrefs.GetInt(key);
		}

		public void Set(string key, int value)
		{
			if (WrappersManagerImpl.IsPatched(2497))
			{
				WrappersManagerImpl.GetPatch(2497).__Gen_Wrap_184(this, key, value);
			}
			else
			{
				PlayerPrefs.SetInt(key, value);
			}
		}
	}
}
