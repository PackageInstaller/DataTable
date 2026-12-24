namespace YIUIFramework
{
	public class StrAccessor : Prefs<string>.IPrefsAccessor
	{
		public static readonly StrAccessor Inst = new StrAccessor();

		public bool HasKey(string key)
		{
			if (WrappersManagerImpl.IsPatched(2501))
			{
				return WrappersManagerImpl.GetPatch(2501).__Gen_Wrap_226(this, key);
			}
			return PlayerPrefs.HasKey(key);
		}

		public string Get(string key)
		{
			if (WrappersManagerImpl.IsPatched(2502))
			{
				return WrappersManagerImpl.GetPatch(2502).__Gen_Wrap_273(this, key);
			}
			return PlayerPrefs.GetString(key);
		}

		public void Set(string key, string value)
		{
			if (WrappersManagerImpl.IsPatched(2503))
			{
				WrappersManagerImpl.GetPatch(2503).__Gen_Wrap_0(this, key, value);
			}
			else
			{
				PlayerPrefs.SetString(key, value);
			}
		}
	}
}
