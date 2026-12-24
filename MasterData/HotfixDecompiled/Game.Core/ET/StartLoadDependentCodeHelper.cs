namespace ET
{
	public class StartLoadDependentCodeHelper
	{
		private static int uniqueCode;

		public static int GetCode()
		{
			if (WrappersManagerImpl.IsPatched(362))
			{
				return WrappersManagerImpl.GetPatch(362).__Gen_Wrap_143();
			}
			return uniqueCode++;
		}
	}
}
