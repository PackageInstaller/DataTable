namespace Index
{
	internal static class HotUpdateModuleBootstrap
	{
		private static bool _registered;

		public static void Register(IEnumerable<Assembly> assemblies)
		{
			if (WrappersManagerImpl.IsPatched(45))
			{
				WrappersManagerImpl.GetPatch(45).__Gen_Wrap_0(assemblies);
			}
			else
			{
				if (_registered)
				{
					return;
				}
				_registered = true;
				HashSet<Type> hashSet = new HashSet<Type>();
				foreach (Assembly item in (assemblies ?? Array.Empty<Assembly>()).Concat(AppDomain.CurrentDomain.GetAssemblies()).Distinct())
				{
					if (item == null)
					{
						continue;
					}
					foreach (Type loadableType in GetLoadableTypes(item))
					{
						if (!(loadableType == null) && !loadableType.IsAbstract && !loadableType.IsInterface && typeof(IHotUpdateModuleRegistration).IsAssignableFrom(loadableType) && hashSet.Add(loadableType))
						{
							try
							{
								(Activator.CreateInstance(loadableType) as IHotUpdateModuleRegistration)?.Register();
							}
							catch (Exception arg)
							{
								UnityEngine.Debug.LogError($"HotUpdate 模块注册失败：{loadableType.FullName}\n{arg}");
							}
						}
					}
				}
			}
		}

		private static IEnumerable<Type> GetLoadableTypes(Assembly assembly)
		{
			if (WrappersManagerImpl.IsPatched(46))
			{
				return WrappersManagerImpl.GetPatch(46).__Gen_Wrap_14(assembly);
			}
			if (assembly == null)
			{
				return Array.Empty<Type>();
			}
			try
			{
				return assembly.GetTypes();
			}
			catch (ReflectionTypeLoadException ex)
			{
				return ex.Types.Where((Type type) => type != null);
			}
			catch (Exception arg)
			{
				UnityEngine.Debug.LogError($"读取程序集类型失败：{assembly.FullName}\n{arg}");
				return Array.Empty<Type>();
			}
		}
	}
}
