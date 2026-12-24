namespace YIUIFramework
{
	public class FloatAccessor : Prefs<float>.IPrefsAccessor
	{
		public static readonly FloatAccessor Inst = new FloatAccessor();

		public bool HasKey(string key)
		{
			if (WrappersManagerImpl.IsPatched(2498))
			{
				return WrappersManagerImpl.GetPatch(2498).__Gen_Wrap_226(this, key);
			}
			return PlayerPrefs.HasKey(key);
		}

		public float Get(string key)
		{
			if (WrappersManagerImpl.IsPatched(2499))
			{
				return WrappersManagerImpl.GetPatch(2499).__Gen_Wrap_115(this, key);
			}
			return PlayerPrefs.GetFloat(key);
		}

		public void Set(string key, float value)
		{
			if (WrappersManagerImpl.IsPatched(2500))
			{
				WrappersManagerImpl.GetPatch(2500).__Gen_Wrap_3(this, key, value);
			}
			else
			{
				PlayerPrefs.SetFloat(key, value);
			}
		}
	}
}
