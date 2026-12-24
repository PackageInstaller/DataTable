namespace YIUIFramework
{
	public static class IDHelper
	{
		public static int GetGuid()
		{
			if (WrappersManagerImpl.IsPatched(1309))
			{
				return WrappersManagerImpl.GetPatch(1309).__Gen_Wrap_104();
			}
			return Guid.NewGuid().GetHashCode();
		}
	}
}
