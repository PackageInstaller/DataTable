namespace Exceptionless
{
	internal static class ToErrorModelExtensions
	{
		private static readonly ConcurrentDictionary<string, Exceptionless.Models.Data.Module> _moduleCache = new ConcurrentDictionary<string, Exceptionless.Models.Data.Module>();

		private static readonly string[] _exceptionExclusions = new string[17]
		{
			"@exceptionless", "Data", "HelpLink", "ExceptionContext", "InnerExceptions", "InnerException", "Errors", "Types", "Message", "Source",
			"StackTrace", "TargetSite", "HResult", "Entries", "StateEntries", "PersistedState", "Results"
		};

		private static readonly List<string> _msPublicKeyTokens = new List<string> { "b77a5c561934e089", "b03f5f7f11d50a3a", "31bf3856ad364e35" };

		public static Error ToErrorModel(this Exception exception, ExceptionlessClient client = null)
		{
			if (client == null)
			{
				client = ExceptionlessClient.Default;
			}
			return ToErrorModelInternal(exception, client);
		}

		private static Error ToErrorModelInternal(Exception exception, ExceptionlessClient client, bool isInner = false)
		{
			IExceptionlessLog log = client.Configuration.Resolver.GetLog();
			Type type = exception.GetType();
			string typeDisplayName = type.GetTypeDisplayName();
			Error error = new Error
			{
				Message = exception.GetMessage(typeDisplayName),
				Type = typeDisplayName
			};
			if (!isInner)
			{
				error.Modules = GetLoadedModules(log);
			}
			error.PopulateStackTrace(error, exception, log);
			try
			{
				PropertyInfo property = type.GetProperty("HResult", BindingFlags.Instance | BindingFlags.Public);
				if (property != null)
				{
					error.Code = property.GetValue(exception, null).ToString();
				}
			}
			catch (Exception)
			{
			}
			List<string> exclusions = _exceptionExclusions.Union(client.Configuration.DataExclusions).ToList();
			try
			{
				if (exception.Data != null)
				{
					foreach (object key in exception.Data.Keys)
					{
						string text = key?.ToString();
						if (!string.IsNullOrEmpty(text) && !text.AnyWildcardMatches(exclusions))
						{
							object obj = exception.Data[key];
							if (obj != null)
							{
								error.Data[text] = obj;
							}
						}
					}
				}
			}
			catch (Exception ex2)
			{
				log.Error(typeof(ExceptionlessClient), ex2, "Error populating Data: " + ex2.Message);
			}
			try
			{
				Dictionary<string, object> source = (from p in type.GetPublicProperties()
					where !p.Name.AnyWildcardMatches(exclusions)
					select p).ToDictionary((PropertyInfo p) => p.Name, (PropertyInfo p) =>
				{
					try
					{
						return p.GetValue(exception, null);
					}
					catch
					{
					}
					return (object)null;
				});
				source = source.Where((KeyValuePair<string, object> kvp) => !ValueIsEmpty(kvp.Value)).ToDictionary((KeyValuePair<string, object> kvp) => kvp.Key, (KeyValuePair<string, object> kvp) => kvp.Value);
				if (source.Count > 0 && !error.Data.ContainsKey("@ext"))
				{
					error.AddObject(new ExtendedDataInfo
					{
						Data = source,
						Name = "@ext",
						IgnoreSerializationErrors = true,
						MaxDepthToSerialize = 5
					}, client);
				}
			}
			catch
			{
			}
			if (exception.InnerException != null)
			{
				error.Inner = ToErrorModelInternal(exception.InnerException, client, isInner: true);
			}
			return error;
		}

		private static bool ValueIsEmpty(object value)
		{
			if (value == null)
			{
				return true;
			}
			if (value is IEnumerable && !(value as IEnumerable).Cast<object>().Any())
			{
				return true;
			}
			return false;
		}

		private static string GetMessage(this Exception exception, string typeName)
		{
			string result = $"Exception of type '{typeName}' was thrown.";
			string text = ((!string.IsNullOrEmpty(exception.Message)) ? exception.Message.Trim() : null);
			if (string.IsNullOrEmpty(text))
			{
				return result;
			}
			return text;
		}

		internal static ModuleCollection GetLoadedModules(IExceptionlessLog log, bool includeSystem = false, bool includeDynamic = false)
		{
			ModuleCollection moduleCollection = new ModuleCollection();
			try
			{
				int num = 1;
				Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
				foreach (Assembly assembly in assemblies)
				{
					if (!includeDynamic && assembly.IsDynamic)
					{
						continue;
					}
					try
					{
						if (!includeDynamic && string.IsNullOrEmpty(assembly.Location))
						{
							continue;
						}
					}
					catch (SecurityException exception)
					{
						log.Error(typeof(ExceptionlessClient), exception, "An error occurred while getting the Assembly.Location value. This error will occur when when you are not running under full trust.");
					}
					if (!includeSystem)
					{
						try
						{
							string item = assembly.GetAssemblyName().GetPublicKeyToken().ToHex();
							if (_msPublicKeyTokens.Contains(item) || assembly.GetCustomAttributes(typeof(GeneratedCodeAttribute)).ToList().Count > 0)
							{
								continue;
							}
							goto IL_00ad;
						}
						catch
						{
							goto IL_00ad;
						}
					}
					goto IL_00ad;
					IL_00ad:
					Exceptionless.Models.Data.Module module = assembly.ToModuleInfo();
					module.ModuleId = num;
					moduleCollection.Add(module);
					num++;
				}
			}
			catch (Exception ex)
			{
				log.Error(typeof(ExceptionlessClient), ex, "Error loading modules: " + ex.Message);
			}
			return moduleCollection;
		}

		private static void PopulateStackTrace(this Error error, Error root, Exception exception, IExceptionlessLog log)
		{
			System.Diagnostics.StackFrame[] array = null;
			try
			{
				array = new EnhancedStackTrace(exception).GetFrames();
			}
			catch
			{
			}
			if (array == null)
			{
				return;
			}
			System.Diagnostics.StackFrame[] array2 = array;
			foreach (System.Diagnostics.StackFrame stackFrame in array2)
			{
				Exceptionless.Models.Data.StackFrame stackFrame2 = new Exceptionless.Models.Data.StackFrame
				{
					LineNumber = stackFrame.GetFileLineNumber(),
					Column = stackFrame.GetFileColumnNumber(),
					FileName = stackFrame.GetFileName()
				};
				try
				{
					stackFrame2.Data["ILOffset"] = stackFrame.GetILOffset();
				}
				catch (Exception ex)
				{
					log.Error(typeof(ExceptionlessClient), ex, "Error populating StackFrame offset info: " + ex.Message);
				}
				try
				{
					stackFrame2.PopulateMethod(root, stackFrame.GetMethod());
				}
				catch (Exception ex2)
				{
					log.Error(typeof(ExceptionlessClient), ex2, "Error populating StackFrame method info: " + ex2.Message);
				}
				error.StackTrace.Add(stackFrame2);
			}
		}

		private static void PopulateMethod(this Method method, Error root, MethodBase methodBase)
		{
			if (methodBase == null)
			{
				return;
			}
			method.Name = methodBase.Name;
			if (methodBase.DeclaringType != null)
			{
				method.DeclaringNamespace = methodBase.DeclaringType.Namespace;
				if (methodBase.DeclaringType.GetTypeInfo().MemberType == MemberTypes.NestedType && methodBase.DeclaringType.DeclaringType != null)
				{
					method.DeclaringType = methodBase.DeclaringType.DeclaringType.Name + "+" + methodBase.DeclaringType.Name;
				}
				else
				{
					method.DeclaringType = methodBase.DeclaringType.Name;
				}
			}
			if (methodBase.IsGenericMethod)
			{
				Type[] genericArguments = methodBase.GetGenericArguments();
				foreach (Type type in genericArguments)
				{
					method.GenericArguments.Add(type.Name);
				}
			}
			ParameterInfo[] parameters = methodBase.GetParameters();
			foreach (ParameterInfo parameterInfo in parameters)
			{
				Parameter parameter = new Parameter
				{
					Name = parameterInfo.Name,
					Type = parameterInfo.ParameterType.Name,
					TypeNamespace = parameterInfo.ParameterType.Namespace
				};
				parameter.Data["IsIn"] = parameterInfo.IsIn;
				parameter.Data["IsOut"] = parameterInfo.IsOut;
				parameter.Data["IsOptional"] = parameterInfo.IsOptional;
				if (parameterInfo.ParameterType.IsGenericParameter)
				{
					Type[] genericArguments = parameterInfo.ParameterType.GetGenericArguments();
					foreach (Type type2 in genericArguments)
					{
						parameter.GenericArguments.Add(type2.Name);
					}
				}
				method.Parameters.Add(parameter);
			}
			method.ModuleId = GetModuleId(root, methodBase.Module);
		}

		private static int GetModuleId(Error root, System.Reflection.Module module)
		{
			foreach (Exceptionless.Models.Data.Module module2 in root.Modules)
			{
				if (module.Assembly.FullName.StartsWith(module2.Name, StringComparison.OrdinalIgnoreCase))
				{
					return module2.ModuleId;
				}
			}
			return -1;
		}

		public static Exceptionless.Models.Data.Module ToModuleInfo(this System.Reflection.Module module)
		{
			return module.Assembly.ToModuleInfo();
		}

		public static Exceptionless.Models.Data.Module ToModuleInfo(this Assembly assembly)
		{
			if (assembly == null)
			{
				return null;
			}
			return _moduleCache.GetOrAdd(assembly.FullName, (string k) =>
			{
				Exceptionless.Models.Data.Module module = new Exceptionless.Models.Data.Module();
				AssemblyName assemblyName = assembly.GetAssemblyName();
				string informationalVersion = assembly.GetInformationalVersion();
				string fileVersion = assembly.GetFileVersion();
				if (assemblyName != null)
				{
					module.Name = assemblyName.Name;
					module.Version = informationalVersion ?? fileVersion ?? assemblyName.Version.ToString();
					byte[] publicKeyToken = assemblyName.GetPublicKeyToken();
					if (publicKeyToken.Length != 0)
					{
						module.Data["PublicKeyToken"] = publicKeyToken.ToHex();
					}
					string text = assemblyName.Version.ToString();
					if (!string.IsNullOrEmpty(text) && text != module.Version)
					{
						module.Data["Version"] = assemblyName.Version.ToString();
					}
				}
				if (!string.IsNullOrEmpty(informationalVersion) && informationalVersion != module.Version)
				{
					module.Data["ProductVersion"] = informationalVersion;
				}
				if (!string.IsNullOrEmpty(fileVersion) && fileVersion != module.Version)
				{
					module.Data["FileVersion"] = fileVersion;
				}
				DateTime? creationTime = assembly.GetCreationTime();
				if (creationTime.HasValue)
				{
					module.CreatedDate = creationTime.Value;
				}
				DateTime? lastWriteTime = assembly.GetLastWriteTime();
				if (lastWriteTime.HasValue)
				{
					module.ModifiedDate = lastWriteTime.Value;
				}
				if (assembly == Assembly.GetEntryAssembly())
				{
					module.IsEntry = true;
				}
				return module;
			});
		}
	}
}
