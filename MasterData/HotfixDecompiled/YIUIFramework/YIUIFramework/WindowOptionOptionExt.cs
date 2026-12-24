namespace YIUIFramework
{
	public static class WindowOptionOptionExt
	{
		public static void Set(this ref EWindowOption owner, EWindowOption option)
		{
			if (WrappersManagerImpl.IsPatched(2079))
			{
				WrappersManagerImpl.GetPatch(2079).__Gen_Wrap_367(ref owner, option);
			}
			else
			{
				owner |= option;
			}
		}

		public static void Unset(this ref EWindowOption owner, EWindowOption option)
		{
			if (WrappersManagerImpl.IsPatched(2080))
			{
				WrappersManagerImpl.GetPatch(2080).__Gen_Wrap_367(ref owner, option);
			}
			else
			{
				owner &= ~option;
			}
		}
	}
}
