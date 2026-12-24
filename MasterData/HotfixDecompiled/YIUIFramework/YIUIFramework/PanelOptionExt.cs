namespace YIUIFramework
{
	public static class PanelOptionExt
	{
		public static void Set(this ref EPanelOption owner, EPanelOption option)
		{
			if (WrappersManagerImpl.IsPatched(2077))
			{
				WrappersManagerImpl.GetPatch(2077).__Gen_Wrap_366(ref owner, option);
			}
			else
			{
				owner |= option;
			}
		}

		public static void Unset(this ref EPanelOption owner, EPanelOption option)
		{
			if (WrappersManagerImpl.IsPatched(2078))
			{
				WrappersManagerImpl.GetPatch(2078).__Gen_Wrap_366(ref owner, option);
			}
			else
			{
				owner &= ~option;
			}
		}
	}
}
