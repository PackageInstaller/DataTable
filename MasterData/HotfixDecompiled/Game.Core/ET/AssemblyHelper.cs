namespace ET
{
	public static class AssemblyHelper
	{
		public static Dictionary<string, Type> GetAssemblyTypes(params Assembly[] args)
		{
			if (WrappersManagerImpl.IsPatched(391))
			{
				return WrappersManagerImpl.GetPatch(391).__Gen_Wrap_147(args);
			}
			Dictionary<string, Type> dictionary = new Dictionary<string, Type>();
			if (args == null)
			{
				return dictionary;
			}
			foreach (Assembly assembly in args)
			{
				if (!(assembly == null))
				{
					Type[] types = assembly.GetTypes();
					foreach (Type type in types)
					{
						dictionary[type.FullName] = type;
					}
				}
			}
			return dictionary;
		}
	}
}
