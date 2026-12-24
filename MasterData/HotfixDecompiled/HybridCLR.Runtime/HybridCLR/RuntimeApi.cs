namespace HybridCLR
{
	[Preserve]
	public static class RuntimeApi
	{
		[MethodImpl((MethodImplOptions)4096)]
		public static extern LoadImageErrorCode LoadMetadataForAOTAssembly(byte[] dllBytes, HomologousImageMode mode);

		[MethodImpl((MethodImplOptions)4096)]
		public static extern bool PreJitMethod(MethodInfo method);

		[MethodImpl((MethodImplOptions)4096)]
		public static extern bool PreJitClass(Type type);

		public static int GetInterpreterThreadObjectStackSize()
		{
			return GetRuntimeOption(RuntimeOptionId.InterpreterThreadObjectStackSize);
		}

		public static void SetInterpreterThreadObjectStackSize(int size)
		{
			SetRuntimeOption(RuntimeOptionId.InterpreterThreadObjectStackSize, size);
		}

		public static int GetInterpreterThreadFrameStackSize()
		{
			return GetRuntimeOption(RuntimeOptionId.InterpreterThreadFrameStackSize);
		}

		public static void SetInterpreterThreadFrameStackSize(int size)
		{
			SetRuntimeOption(RuntimeOptionId.InterpreterThreadFrameStackSize, size);
		}

		public static bool IsTransformOptimizationEnabled()
		{
			return GetRuntimeOption(RuntimeOptionId.TransformOptimization) != 0;
		}

		public static void EnableTransformOptimization(bool enable)
		{
			SetRuntimeOption(RuntimeOptionId.TransformOptimization, enable ? 1 : 0);
		}

		[MethodImpl((MethodImplOptions)4096)]
		public static extern void SetRuntimeOption(RuntimeOptionId optionId, int value);

		[MethodImpl((MethodImplOptions)4096)]
		public static extern int GetRuntimeOption(RuntimeOptionId optionId);

		public static bool IsFullGenericSharingEnabled()
		{
			return true;
		}

		[MethodImpl((MethodImplOptions)4096)]
		private static extern void HotfixAssembly(Assembly targetAssembly, byte[] hotfixAssemblyBytes, int[] hotfixMethodTokens);

		public static void HotfixAssembly(string assemblyName, byte[] assemblyBytes, List<HotfixType> types)
		{
			Assembly assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly a) => a.GetName().Name == assemblyName);
			if (assembly == null)
			{
				throw new Exception("HotfixAssembly not found! assembly:" + assemblyName);
			}
			SortedSet<int> sortedSet = new SortedSet<int>();
			foreach (HotfixType type2 in types)
			{
				Type type = assembly.GetType(type2.name);
				if (type == null)
				{
					throw new Exception("HotfixClass not found! HotfixAssembly assembly:" + assemblyName + " class:" + type2.name);
				}
				ConstructorInfo[] array = null;
				(ConstructorInfo, string)[] array2 = null;
				(MethodInfo, string)[] array3 = null;
				(MethodInfo, string)[] array4 = null;
				foreach (HotfixMethod method in type2.methods)
				{
					if (!string.IsNullOrEmpty(method.name))
					{
						if (!string.IsNullOrEmpty(method.signature))
						{
							throw new Exception("can't set both name and signature of HotfixMethod. assembly:" + assemblyName + " class:" + type2.name + " method name:" + method.name + " signature:" + method.signature);
						}
						if (method.name == ".ctor")
						{
							bool flag = false;
							array = array ?? type.GetConstructors();
							ConstructorInfo[] array5 = array;
							foreach (ConstructorInfo constructorInfo in array5)
							{
								flag = true;
								sortedSet.Add(constructorInfo.MetadataToken);
							}
							if (!flag)
							{
								throw new Exception("HotfixMethod not found! assembly:" + assemblyName + " class:" + type2.name + " method:" + method.name);
							}
							continue;
						}
						if (method.name == ".cctor")
						{
							if (type.TypeInitializer == null)
							{
								throw new Exception("HotfixMethod not found! assembly:" + assemblyName + " class:" + type2.name + " method:" + method.name);
							}
							sortedSet.Add(type.TypeInitializer.MetadataToken);
							continue;
						}
						bool flag2 = false;
						array3 = array3 ?? (from m in type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
							select (m: m, Name: m.Name)).ToArray();
						(MethodInfo, string)[] array6 = array3;
						for (int num = 0; num < array6.Length; num++)
						{
							(MethodInfo, string) tuple = array6[num];
							if (tuple.Item2 == method.name)
							{
								flag2 = true;
								sortedSet.Add(tuple.Item1.MetadataToken);
							}
						}
						if (!flag2)
						{
							throw new Exception("HotfixMethod not found! assembly:" + assemblyName + " class:" + type2.name + " method:" + method.name);
						}
						continue;
					}
					if (!string.IsNullOrEmpty(method.signature))
					{
						bool flag3 = false;
						array2 = array2 ?? (from c in type.GetConstructors()
							select (c: c, c.ToString())).ToArray();
						(ConstructorInfo, string)[] array7 = array2;
						for (int num = 0; num < array7.Length; num++)
						{
							(ConstructorInfo, string) tuple2 = array7[num];
							if (tuple2.Item2 == method.signature)
							{
								flag3 = true;
								sortedSet.Add(tuple2.Item1.MetadataToken);
							}
						}
						array4 = array4 ?? (from m in type.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
							select (m: m, m.ToString())).ToArray();
						(MethodInfo, string)[] array6 = array4;
						for (int num = 0; num < array6.Length; num++)
						{
							(MethodInfo, string) tuple3 = array6[num];
							if (tuple3.Item2 == method.signature)
							{
								flag3 = true;
								sortedSet.Add(tuple3.Item1.MetadataToken);
							}
						}
						if (!flag3)
						{
							throw new Exception("HotfixMethod not found! assembly:" + assemblyName + " class:" + type2.name + " method:" + method.signature);
						}
						continue;
					}
					throw new Exception("HotfixMethod name and signature can't be both empty! assembly:" + assemblyName + " class:" + type2.name);
				}
			}
			UnityEngine.Debug.Log("HotfixAssembly assembly:" + assemblyName + " methodTokens:" + string.Join(", ", sortedSet));
			HotfixAssembly(assembly, assemblyBytes, sortedSet.ToArray());
		}

		public static void HotfixAssemblies(HotfixManifest hotfixManifest)
		{
			foreach (HotfixAssembly assembly in hotfixManifest.assemblies)
			{
				HotfixAssembly(assembly.name, assembly.assemblyBytes, assembly.types);
			}
		}

		[MethodImpl((MethodImplOptions)4096)]
		public static extern LoadImageErrorCode LoadOriginalDifferentialHybridAssembly(string assName);

		public static LoadImageErrorCode LoadDifferentialHybridAssemblyWithDHAO(byte[] currentDllBytes, byte[] dllSymbolBytes, byte[] dhaoBytes)
		{
			return LoadDifferentialHybridAssemblyWithDHAOImpl(currentDllBytes, dllSymbolBytes, dhaoBytes);
		}

		[MethodImpl((MethodImplOptions)4096)]
		private static extern LoadImageErrorCode LoadDifferentialHybridAssemblyWithDHAOImpl(byte[] dllBytes, byte[] dllSymbolBytes, byte[] dhaoBytes);

		public static LoadImageErrorCode LoadDifferentialHybridAssemblyWithMetaVersion(byte[] currentDllBytes, byte[] currentDllSymbolBytes, byte[] originalMetaVersionFileBytes, byte[] currentMetaVersionFileBytes)
		{
			return LoadDifferentialHybridAssemblyWithMetaVersionImpl(currentDllBytes, currentDllSymbolBytes, originalMetaVersionFileBytes, currentMetaVersionFileBytes);
		}

		[MethodImpl((MethodImplOptions)4096)]
		private static extern LoadImageErrorCode LoadDifferentialHybridAssemblyWithMetaVersionImpl(byte[] currentDllBytes, byte[] currentDllSymbolBytes, byte[] originalMetaVersionFileBytes, byte[] currentMetaVersionFileBytes);
	}
}
