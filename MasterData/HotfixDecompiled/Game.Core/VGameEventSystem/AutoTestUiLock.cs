namespace VGameEventSystem
{
	public static class AutoTestUiLock
	{
		public static bool Enabled;

		private static bool s_locked;

		public static bool IsLocked
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(65))
				{
					return WrappersManagerImpl.GetPatch(65).__Gen_Wrap_32();
				}
				if (Enabled)
				{
					return s_locked;
				}
				return false;
			}
		}

		public static void Set(bool locked)
		{
			if (WrappersManagerImpl.IsPatched(66))
			{
				WrappersManagerImpl.GetPatch(66).__Gen_Wrap_35(locked);
			}
			else
			{
				s_locked = locked;
			}
		}

		public static void Reset()
		{
			if (WrappersManagerImpl.IsPatched(67))
			{
				WrappersManagerImpl.GetPatch(67).__Gen_Wrap_28();
			}
			else
			{
				s_locked = false;
			}
		}
	}
}
