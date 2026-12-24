namespace Sirenix.Serialization
{
	public static class FormatterLocator
	{
		private struct FormatterInfo
		{
			public Type FormatterType;

			public Type TargetType;

			public Type WeakFallbackType;

			public bool AskIfCanFormatTypes;

			public int Priority;
		}

		private struct FormatterLocatorInfo
		{
			public IFormatterLocator LocatorInstance;

			public int Priority;
		}

		private static readonly object StrongFormatters_LOCK;

		private static readonly object WeakFormatters_LOCK;

		private static readonly Dictionary<Type, IFormatter> FormatterInstances;

		private static readonly Sirenix.Serialization.Utilities.DoubleLookupDictionary<Type, ISerializationPolicy, IFormatter> StrongTypeFormatterMap;

		private static readonly Sirenix.Serialization.Utilities.DoubleLookupDictionary<Type, ISerializationPolicy, IFormatter> WeakTypeFormatterMap;

		private static readonly List<FormatterLocatorInfo> FormatterLocators;

		private static readonly List<FormatterInfo> FormatterInfos;

		[Obsolete("Use the new IFormatterLocator interface instead, and register your custom locator with the RegisterFormatterLocator assembly attribute.", true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static event Func<Type, IFormatter> FormatterResolve
		{
			add
			{
				throw new NotSupportedException();
			}
			remove
			{
				throw new NotSupportedException();
			}
		}

		static FormatterLocator()
		{
			StrongFormatters_LOCK = new object();
			WeakFormatters_LOCK = new object();
			FormatterInstances = new Dictionary<Type, IFormatter>(FastTypeComparer.Instance);
			StrongTypeFormatterMap = new Sirenix.Serialization.Utilities.DoubleLookupDictionary<Type, ISerializationPolicy, IFormatter>(FastTypeComparer.Instance, Sirenix.Serialization.Utilities.ReferenceEqualityComparer<ISerializationPolicy>.Default);
			WeakTypeFormatterMap = new Sirenix.Serialization.Utilities.DoubleLookupDictionary<Type, ISerializationPolicy, IFormatter>(FastTypeComparer.Instance, Sirenix.Serialization.Utilities.ReferenceEqualityComparer<ISerializationPolicy>.Default);
			FormatterLocators = new List<FormatterLocatorInfo>();
			FormatterInfos = new List<FormatterInfo>();
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				try
				{
					string name = assembly.GetName().Name;
					if (name.StartsWith("System.") || name.StartsWith("UnityEngine") || name.StartsWith("UnityEditor") || name == "mscorlib" || ((assembly.GetName().Name == "Sirenix.Serialization.AOTGenerated" || Sirenix.Serialization.Utilities.TypeExtensions.SafeIsDefined(assembly, typeof(EmittedAssemblyAttribute), inherit: true)) && Sirenix.Serialization.Utilities.EmitUtilities.CanEmit))
					{
						continue;
					}
					object[] array = Sirenix.Serialization.Utilities.TypeExtensions.SafeGetCustomAttributes(assembly, typeof(RegisterFormatterAttribute), inherit: true);
					foreach (object obj in array)
					{
						RegisterFormatterAttribute registerFormatterAttribute = (RegisterFormatterAttribute)obj;
						if (registerFormatterAttribute.FormatterType.IsClass && !registerFormatterAttribute.FormatterType.IsAbstract && !(registerFormatterAttribute.FormatterType.GetConstructor(Type.EmptyTypes) == null) && Sirenix.Serialization.Utilities.TypeExtensions.ImplementsOpenGenericInterface(registerFormatterAttribute.FormatterType, typeof(IFormatter<>)))
						{
							FormatterInfos.Add(new FormatterInfo
							{
								FormatterType = registerFormatterAttribute.FormatterType,
								WeakFallbackType = registerFormatterAttribute.WeakFallback,
								TargetType = Sirenix.Serialization.Utilities.TypeExtensions.GetArgumentsOfInheritedOpenGenericInterface(registerFormatterAttribute.FormatterType, typeof(IFormatter<>))[0],
								AskIfCanFormatTypes = typeof(IAskIfCanFormatTypes).IsAssignableFrom(registerFormatterAttribute.FormatterType),
								Priority = registerFormatterAttribute.Priority
							});
						}
					}
					object[] array2 = Sirenix.Serialization.Utilities.TypeExtensions.SafeGetCustomAttributes(assembly, typeof(RegisterFormatterLocatorAttribute), inherit: true);
					foreach (object obj2 in array2)
					{
						RegisterFormatterLocatorAttribute registerFormatterLocatorAttribute = (RegisterFormatterLocatorAttribute)obj2;
						if (registerFormatterLocatorAttribute.FormatterLocatorType.IsClass && !registerFormatterLocatorAttribute.FormatterLocatorType.IsAbstract && !(registerFormatterLocatorAttribute.FormatterLocatorType.GetConstructor(Type.EmptyTypes) == null) && typeof(IFormatterLocator).IsAssignableFrom(registerFormatterLocatorAttribute.FormatterLocatorType))
						{
							try
							{
								FormatterLocators.Add(new FormatterLocatorInfo
								{
									LocatorInstance = (IFormatterLocator)Activator.CreateInstance(registerFormatterLocatorAttribute.FormatterLocatorType),
									Priority = registerFormatterLocatorAttribute.Priority
								});
							}
							catch (Exception innerException)
							{
								UnityEngine.Debug.LogException(new Exception("Exception was thrown while instantiating FormatterLocator of type " + registerFormatterLocatorAttribute.FormatterLocatorType.FullName + ".", innerException));
							}
						}
					}
				}
				catch (TypeLoadException)
				{
					if (assembly.GetName().Name == "OdinSerializer")
					{
						UnityEngine.Debug.LogError("A TypeLoadException occurred when FormatterLocator tried to load types from assembly '" + assembly.FullName + "'. No serialization formatters in this assembly will be found. Serialization will be utterly broken.");
					}
				}
				catch (ReflectionTypeLoadException)
				{
					if (assembly.GetName().Name == "OdinSerializer")
					{
						UnityEngine.Debug.LogError("A ReflectionTypeLoadException occurred when FormatterLocator tried to load types from assembly '" + assembly.FullName + "'. No serialization formatters in this assembly will be found. Serialization will be utterly broken.");
					}
				}
				catch (MissingMemberException)
				{
					if (assembly.GetName().Name == "OdinSerializer")
					{
						UnityEngine.Debug.LogError("A ReflectionTypeLoadException occurred when FormatterLocator tried to load types from assembly '" + assembly.FullName + "'. No serialization formatters in this assembly will be found. Serialization will be utterly broken.");
					}
				}
			}
			FormatterInfos.Sort((FormatterInfo a, FormatterInfo b) =>
			{
				int num = -a.Priority.CompareTo(b.Priority);
				if (num == 0)
				{
					num = a.FormatterType.Name.CompareTo(b.FormatterType.Name);
				}
				return num;
			});
			FormatterLocators.Sort((FormatterLocatorInfo a, FormatterLocatorInfo b) =>
			{
				int num = -a.Priority.CompareTo(b.Priority);
				if (num == 0)
				{
					num = a.LocatorInstance.GetType().Name.CompareTo(b.LocatorInstance.GetType().Name);
				}
				return num;
			});
		}

		public static IFormatter<T> GetFormatter<T>(ISerializationPolicy policy)
		{
			return (IFormatter<T>)GetFormatter(typeof(T), policy, allowWeakFallbackFormatters: false);
		}

		public static IFormatter GetFormatter(Type type, ISerializationPolicy policy)
		{
			return GetFormatter(type, policy, allowWeakFallbackFormatters: true);
		}

		public static IFormatter GetFormatter(Type type, ISerializationPolicy policy, bool allowWeakFallbackFormatters)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (policy == null)
			{
				policy = SerializationPolicies.Strict;
			}
			object obj = (allowWeakFallbackFormatters ? WeakFormatters_LOCK : StrongFormatters_LOCK);
			Sirenix.Serialization.Utilities.DoubleLookupDictionary<Type, ISerializationPolicy, IFormatter> doubleLookupDictionary = (allowWeakFallbackFormatters ? WeakTypeFormatterMap : StrongTypeFormatterMap);
			IFormatter value;
			lock (obj)
			{
				if (!doubleLookupDictionary.TryGetInnerValue(type, policy, out value))
				{
					try
					{
						value = CreateFormatter(type, policy, allowWeakFallbackFormatters);
					}
					catch (TargetInvocationException ex)
					{
						if (!(ex.GetBaseException() is ExecutionEngineException))
						{
							throw ex;
						}
						LogAOTError(type, ex.GetBaseException() as ExecutionEngineException);
					}
					catch (TypeInitializationException ex2)
					{
						if (!(ex2.GetBaseException() is ExecutionEngineException))
						{
							throw ex2;
						}
						LogAOTError(type, ex2.GetBaseException() as ExecutionEngineException);
					}
					catch (ExecutionEngineException ex3)
					{
						LogAOTError(type, ex3);
					}
					doubleLookupDictionary.AddInner(type, policy, value);
				}
			}
			return value;
		}

		private static void LogAOTError(Type type, Exception ex)
		{
			string[] value = new List<string>(GetAllPossibleMissingAOTTypes(type)).ToArray();
			UnityEngine.Debug.LogError("Creating a serialization formatter for the type '" + Sirenix.Serialization.Utilities.TypeExtensions.GetNiceFullName(type) + "' failed due to missing AOT support. \n\n Please use Odin's AOT generation feature to generate an AOT dll before building, and MAKE SURE that all of the following types were automatically added to the supported types list after a scan (if they were not, please REPORT AN ISSUE with the details of which exact types the scan is missing and ADD THEM MANUALLY): \n\n" + string.Join("\n", value) + "\n\nIF ALL THE TYPES ARE IN THE SUPPORT LIST AND YOU STILL GET THIS ERROR, PLEASE REPORT AN ISSUE.The exception contained the following message: \n" + ex.Message);
			throw new SerializationAbortException("AOT formatter support was missing for type '" + Sirenix.Serialization.Utilities.TypeExtensions.GetNiceFullName(type) + "'.", ex);
		}

		private static IEnumerable<string> GetAllPossibleMissingAOTTypes(Type type)
		{
			yield return Sirenix.Serialization.Utilities.TypeExtensions.GetNiceFullName(type) + " (name string: '" + TwoWaySerializationBinder.Default.BindToName(type) + "')";
			if (!type.IsGenericType)
			{
				yield break;
			}
			Type[] genericArguments = type.GetGenericArguments();
			foreach (Type arg in genericArguments)
			{
				yield return Sirenix.Serialization.Utilities.TypeExtensions.GetNiceFullName(arg) + " (name string: '" + TwoWaySerializationBinder.Default.BindToName(arg) + "')";
				if (!arg.IsGenericType)
				{
					continue;
				}
				foreach (string allPossibleMissingAOTType in GetAllPossibleMissingAOTTypes(arg))
				{
					yield return allPossibleMissingAOTType;
				}
			}
		}

		internal static List<IFormatter> GetAllCompatiblePredefinedFormatters(Type type, ISerializationPolicy policy)
		{
			if (FormatterUtilities.IsPrimitiveType(type))
			{
				throw new ArgumentException("Cannot create formatters for a primitive type like " + type.Name);
			}
			List<IFormatter> list = new List<IFormatter>();
			for (int i = 0; i < FormatterLocators.Count; i++)
			{
				try
				{
					if (FormatterLocators[i].LocatorInstance.TryGetFormatter(type, FormatterLocationStep.BeforeRegisteredFormatters, policy, allowWeakFallbackFormatters: true, out var formatter))
					{
						list.Add(formatter);
					}
				}
				catch (TargetInvocationException ex)
				{
					throw ex;
				}
				catch (TypeInitializationException ex2)
				{
					throw ex2;
				}
				catch (ExecutionEngineException ex3)
				{
					throw ex3;
				}
				catch (Exception innerException)
				{
					UnityEngine.Debug.LogException(new Exception("Exception was thrown while calling FormatterLocator " + FormatterLocators[i].GetType().FullName + ".", innerException));
				}
			}
			for (int j = 0; j < FormatterInfos.Count; j++)
			{
				FormatterInfo formatterInfo = FormatterInfos[j];
				Type type2 = null;
				if (type == formatterInfo.TargetType)
				{
					type2 = formatterInfo.FormatterType;
				}
				else if (formatterInfo.FormatterType.IsGenericType && formatterInfo.TargetType.IsGenericParameter)
				{
					if (Sirenix.Serialization.Utilities.TypeExtensions.TryInferGenericParameters(formatterInfo.FormatterType, out var inferredParams, type))
					{
						type2 = formatterInfo.FormatterType.GetGenericTypeDefinition().MakeGenericType(inferredParams);
					}
				}
				else if (type.IsGenericType && formatterInfo.FormatterType.IsGenericType && formatterInfo.TargetType.IsGenericType && type.GetGenericTypeDefinition() == formatterInfo.TargetType.GetGenericTypeDefinition())
				{
					Type[] genericArguments = type.GetGenericArguments();
					if (Sirenix.Serialization.Utilities.TypeExtensions.AreGenericConstraintsSatisfiedBy(formatterInfo.FormatterType, genericArguments))
					{
						type2 = formatterInfo.FormatterType.GetGenericTypeDefinition().MakeGenericType(genericArguments);
					}
				}
				if (type2 != null)
				{
					IFormatter formatterInstance = GetFormatterInstance(type2);
					if (formatterInstance != null && (!formatterInfo.AskIfCanFormatTypes || ((IAskIfCanFormatTypes)formatterInstance).CanFormatType(type)))
					{
						list.Add(formatterInstance);
					}
				}
			}
			for (int k = 0; k < FormatterLocators.Count; k++)
			{
				try
				{
					if (FormatterLocators[k].LocatorInstance.TryGetFormatter(type, FormatterLocationStep.AfterRegisteredFormatters, policy, allowWeakFallbackFormatters: true, out var formatter2))
					{
						list.Add(formatter2);
					}
				}
				catch (TargetInvocationException ex4)
				{
					throw ex4;
				}
				catch (TypeInitializationException ex5)
				{
					throw ex5;
				}
				catch (ExecutionEngineException ex6)
				{
					throw ex6;
				}
				catch (Exception innerException2)
				{
					UnityEngine.Debug.LogException(new Exception("Exception was thrown while calling FormatterLocator " + FormatterLocators[k].GetType().FullName + ".", innerException2));
				}
			}
			list.Add((IFormatter)Activator.CreateInstance(typeof(ReflectionFormatter<>).MakeGenericType(type)));
			return list;
		}

		private static IFormatter CreateFormatter(Type type, ISerializationPolicy policy, bool allowWeakFormatters)
		{
			if (FormatterUtilities.IsPrimitiveType(type))
			{
				throw new ArgumentException("Cannot create formatters for a primitive type like " + type.Name);
			}
			for (int i = 0; i < FormatterLocators.Count; i++)
			{
				try
				{
					if (FormatterLocators[i].LocatorInstance.TryGetFormatter(type, FormatterLocationStep.BeforeRegisteredFormatters, policy, allowWeakFormatters, out var formatter))
					{
						return formatter;
					}
				}
				catch (TargetInvocationException ex)
				{
					throw ex;
				}
				catch (TypeInitializationException ex2)
				{
					throw ex2;
				}
				catch (ExecutionEngineException ex3)
				{
					throw ex3;
				}
				catch (Exception innerException)
				{
					UnityEngine.Debug.LogException(new Exception("Exception was thrown while calling FormatterLocator " + FormatterLocators[i].GetType().FullName + ".", innerException));
				}
			}
			for (int j = 0; j < FormatterInfos.Count; j++)
			{
				FormatterInfo formatterInfo = FormatterInfos[j];
				Type type2 = null;
				Type type3 = null;
				Type[] array = null;
				if (type == formatterInfo.TargetType)
				{
					type2 = formatterInfo.FormatterType;
				}
				else if (formatterInfo.FormatterType.IsGenericType && formatterInfo.TargetType.IsGenericParameter)
				{
					if (Sirenix.Serialization.Utilities.TypeExtensions.TryInferGenericParameters(formatterInfo.FormatterType, out var inferredParams, type))
					{
						array = inferredParams;
					}
				}
				else if (type.IsGenericType && formatterInfo.FormatterType.IsGenericType && formatterInfo.TargetType.IsGenericType && type.GetGenericTypeDefinition() == formatterInfo.TargetType.GetGenericTypeDefinition())
				{
					Type[] genericArguments = type.GetGenericArguments();
					if (Sirenix.Serialization.Utilities.TypeExtensions.AreGenericConstraintsSatisfiedBy(formatterInfo.FormatterType, genericArguments))
					{
						array = genericArguments;
					}
				}
				if (type2 == null && array != null)
				{
					type2 = formatterInfo.FormatterType.GetGenericTypeDefinition().MakeGenericType(array);
					type3 = formatterInfo.WeakFallbackType;
				}
				if (!(type2 != null))
				{
					continue;
				}
				IFormatter formatter2 = null;
				bool flag = false;
				Exception ex4 = null;
				try
				{
					formatter2 = GetFormatterInstance(type2);
				}
				catch (TargetInvocationException ex5)
				{
					flag = true;
					ex4 = ex5;
				}
				catch (TypeInitializationException ex6)
				{
					flag = true;
					ex4 = ex6;
				}
				catch (ExecutionEngineException ex7)
				{
					flag = true;
					ex4 = ex7;
				}
				if ((flag && !Sirenix.Serialization.Utilities.EmitUtilities.CanEmit) & allowWeakFormatters)
				{
					if (type3 != null)
					{
						formatter2 = (IFormatter)Activator.CreateInstance(type3, type);
					}
					if (formatter2 == null)
					{
						string text = "";
						for (int k = 0; k < array.Length; k++)
						{
							if (k > 0)
							{
								text += ", ";
							}
							text += Sirenix.Serialization.Utilities.TypeExtensions.GetNiceFullName(array[k]);
						}
						UnityEngine.Debug.LogError("No AOT support was generated for serialization formatter type '" + Sirenix.Serialization.Utilities.TypeExtensions.GetNiceFullName(formatterInfo.FormatterType) + "' for the generic arguments <" + text + ">, and no weak fallback formatter was specified.");
						throw ex4;
					}
				}
				if (formatter2 != null && (!formatterInfo.AskIfCanFormatTypes || ((IAskIfCanFormatTypes)formatter2).CanFormatType(type)))
				{
					return formatter2;
				}
			}
			for (int l = 0; l < FormatterLocators.Count; l++)
			{
				try
				{
					if (FormatterLocators[l].LocatorInstance.TryGetFormatter(type, FormatterLocationStep.AfterRegisteredFormatters, policy, allowWeakFormatters, out var formatter3))
					{
						return formatter3;
					}
				}
				catch (TargetInvocationException ex8)
				{
					throw ex8;
				}
				catch (TypeInitializationException ex9)
				{
					throw ex9;
				}
				catch (ExecutionEngineException ex10)
				{
					throw ex10;
				}
				catch (Exception innerException2)
				{
					UnityEngine.Debug.LogException(new Exception("Exception was thrown while calling FormatterLocator " + FormatterLocators[l].GetType().FullName + ".", innerException2));
				}
			}
			if (Sirenix.Serialization.Utilities.EmitUtilities.CanEmit)
			{
				IFormatter emittedFormatter = FormatterEmitter.GetEmittedFormatter(type, policy);
				if (emittedFormatter != null)
				{
					return emittedFormatter;
				}
			}
			if (Sirenix.Serialization.Utilities.EmitUtilities.CanEmit)
			{
				UnityEngine.Debug.LogWarning("Fallback to reflection for type " + type.Name + " when emit is possible on this platform.");
			}
			try
			{
				return (IFormatter)Activator.CreateInstance(typeof(ReflectionFormatter<>).MakeGenericType(type));
			}
			catch (TargetInvocationException ex11)
			{
				if (allowWeakFormatters)
				{
					return new WeakReflectionFormatter(type);
				}
				throw ex11;
			}
			catch (TypeInitializationException ex12)
			{
				if (allowWeakFormatters)
				{
					return new WeakReflectionFormatter(type);
				}
				throw ex12;
			}
			catch (ExecutionEngineException ex13)
			{
				if (allowWeakFormatters)
				{
					return new WeakReflectionFormatter(type);
				}
				throw ex13;
			}
		}

		private static IFormatter GetFormatterInstance(Type type)
		{
			if (!FormatterInstances.TryGetValue(type, out var value))
			{
				try
				{
					value = (IFormatter)Activator.CreateInstance(type);
					FormatterInstances.Add(type, value);
				}
				catch (TargetInvocationException ex)
				{
					throw ex;
				}
				catch (TypeInitializationException ex2)
				{
					throw ex2;
				}
				catch (ExecutionEngineException ex3)
				{
					throw ex3;
				}
				catch (Exception innerException)
				{
					UnityEngine.Debug.LogException(new Exception("Exception was thrown while instantiating formatter '" + Sirenix.Serialization.Utilities.TypeExtensions.GetNiceFullName(type) + "'.", innerException));
				}
			}
			return value;
		}
	}
}
