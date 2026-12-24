namespace YIUIFramework
{
	public static class AppDomainExt
	{
		public static Type[] GetTypesByAssemblyName(this AppDomain owner, params string[] names)
		{
			if (WrappersManagerImpl.IsPatched(2426))
			{
				return WrappersManagerImpl.GetPatch(2426).__Gen_Wrap_452(owner, names);
			}
			if (names.Length < 1)
			{
				return Array.Empty<Type>();
			}
			Dictionary<string, bool> dictionary = new Dictionary<string, bool>(names.Length);
			foreach (string key in names)
			{
				dictionary[key] = true;
			}
			List<Type> list = new List<Type>();
			Assembly[] assemblies = owner.GetAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				if (dictionary.ContainsKey(assembly.GetName().Name))
				{
					list.AddRange(assembly.GetTypes());
				}
			}
			return list.ToArray();
		}

		public static Type[] GetTypesByInterface(this AppDomain owner, Type interfaceType)
		{
			if (WrappersManagerImpl.IsPatched(2427))
			{
				return WrappersManagerImpl.GetPatch(2427).__Gen_Wrap_452(owner, interfaceType);
			}
			Type interfaceType2 = interfaceType;
			return AppDomain.CurrentDomain.GetAssemblies().SelectMany((Assembly a) => from t in a.GetTypes()
				where t.GetInterfaces().Contains(interfaceType2)
				select t).ToArray();
		}
	}
}
