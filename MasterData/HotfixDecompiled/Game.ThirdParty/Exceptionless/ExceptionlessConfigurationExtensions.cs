namespace Exceptionless
{
	public static class ExceptionlessConfigurationExtensions
	{
		private const string INSTALL_ID_KEY = "ExceptionlessInstallId";

		private static Dictionary<string, string> _environmentVariables;

		public static void SetVersion(this ExceptionlessConfiguration config, string version)
		{
			if (!string.IsNullOrEmpty(version))
			{
				config.DefaultData["@version"] = version;
			}
		}

		public static void SetVersion(this ExceptionlessConfiguration config, Version version)
		{
			if (!(version == null))
			{
				config.DefaultData["@version"] = version.ToString();
			}
		}

		public static void SetUserIdentity(this ExceptionlessConfiguration config, string identity)
		{
			config.SetUserIdentity(identity, null);
		}

		public static void SetUserIdentity(this ExceptionlessConfiguration config, string identity, string name)
		{
			if (!string.IsNullOrWhiteSpace(identity) || !string.IsNullOrWhiteSpace(name))
			{
				config.DefaultData["@user"] = new UserInfo(identity, name);
			}
		}

		public static void SetUserIdentity(this ExceptionlessConfiguration config, UserInfo userInfo)
		{
			if (userInfo != null)
			{
				config.DefaultData["@user"] = userInfo;
			}
		}

		public static string GetQueueName(this ExceptionlessConfiguration config)
		{
			if (string.IsNullOrEmpty(config.ApiKey) || config.ApiKey.Length <= 7)
			{
				return null;
			}
			return config.ApiKey.Substring(0, 8);
		}

		public static string GetInstallId(this ExceptionlessConfiguration config)
		{
			if (config == null)
			{
				return null;
			}
			PersistedDictionary persistedDictionary = config.Resolver.Resolve<PersistedDictionary>();
			if (persistedDictionary == null)
			{
				return null;
			}
			if (!persistedDictionary.ContainsKey("ExceptionlessInstallId"))
			{
				persistedDictionary["ExceptionlessInstallId"] = Guid.NewGuid().ToString("N");
			}
			return persistedDictionary["ExceptionlessInstallId"];
		}

		public static void ApplySavedServerSettings(this ExceptionlessConfiguration config)
		{
			SettingsManager.ApplySavedServerSettings(config);
		}

		public static void ReadFromAttributes(this ExceptionlessConfiguration config, params Assembly[] assemblies)
		{
			if (config == null)
			{
				throw new ArgumentNullException("config");
			}
			config.ReadFromAttributes(assemblies.ToList());
		}

		public static void ReadFromAttributes(this ExceptionlessConfiguration config, ICollection<Assembly> assemblies = null)
		{
			if (config == null)
			{
				throw new ArgumentNullException("config");
			}
			if (assemblies == null)
			{
				Assembly item = null;
				try
				{
					item = Assembly.GetCallingAssembly();
				}
				catch (PlatformNotSupportedException)
				{
				}
				assemblies = new List<Assembly> { item };
			}
			assemblies = assemblies.Where((Assembly a) => a != null).Distinct().ToList();
			try
			{
				foreach (Assembly assembly in assemblies)
				{
					if (assembly.GetCustomAttributes(typeof(ExceptionlessAttribute)).FirstOrDefault() is ExceptionlessAttribute exceptionlessAttribute)
					{
						if (!exceptionlessAttribute.Enabled)
						{
							config.Enabled = false;
						}
						if (!string.IsNullOrEmpty(exceptionlessAttribute.ApiKey) && exceptionlessAttribute.ApiKey != "API_KEY_HERE")
						{
							config.ApiKey = exceptionlessAttribute.ApiKey;
						}
						if (!string.IsNullOrEmpty(exceptionlessAttribute.ServerUrl))
						{
							config.ServerUrl = exceptionlessAttribute.ServerUrl;
						}
						break;
					}
				}
				foreach (Assembly assembly2 in assemblies)
				{
					foreach (ExceptionlessSettingAttribute item2 in assembly2.GetCustomAttributes(typeof(ExceptionlessSettingAttribute)).OfType<ExceptionlessSettingAttribute>())
					{
						if (!string.IsNullOrEmpty(item2.Name))
						{
							config.Settings[item2.Name] = item2.Value;
						}
					}
				}
			}
			catch (Exception exception)
			{
				config.Resolver.GetLog().Error(exception, "Error while reading attribute configuration. Please contact support for more information.");
			}
		}

		public static void UseLogger(this ExceptionlessConfiguration config, IExceptionlessLog logger)
		{
			config.Resolver.Register((IExceptionlessLog)new SafeExceptionlessLog(logger));
		}

		public static InMemoryExceptionlessLog UseInMemoryLogger(this ExceptionlessConfiguration config, Exceptionless.Logging.LogLevel minLogLevel = null)
		{
			if (minLogLevel == null)
			{
				minLogLevel = Exceptionless.Logging.LogLevel.Info;
			}
			InMemoryExceptionlessLog inMemoryExceptionlessLog = new InMemoryExceptionlessLog
			{
				MinimumLogLevel = minLogLevel
			};
			config.Resolver.Register((IExceptionlessLog)inMemoryExceptionlessLog);
			return inMemoryExceptionlessLog;
		}

		public static void UseInMemoryStorage(this ExceptionlessConfiguration config)
		{
			config.Resolver.Register<IObjectStorage, InMemoryObjectStorage>();
		}

		public static void UseTraceLogger(this ExceptionlessConfiguration config, Exceptionless.Logging.LogLevel minLogLevel = null)
		{
			config.Resolver.Register((IExceptionlessLog)new TraceExceptionlessLog
			{
				MinimumLogLevel = (minLogLevel ?? Exceptionless.Logging.LogLevel.Info)
			});
		}

		public static void UseFileLogger(this ExceptionlessConfiguration config, string logPath, Exceptionless.Logging.LogLevel minLogLevel = null)
		{
			SafeExceptionlessLog implementation = new SafeExceptionlessLog(new FileExceptionlessLog(logPath))
			{
				MinimumLogLevel = (minLogLevel ?? Exceptionless.Logging.LogLevel.Info)
			};
			config.Resolver.Register((IExceptionlessLog)implementation);
		}

		public static void UseFolderStorage(this ExceptionlessConfiguration config, string folder)
		{
			config.Resolver.Register((IObjectStorage)new FolderObjectStorage(config.Resolver, folder));
		}

		public static void UseTraceLogEntriesPlugin(this ExceptionlessConfiguration config, int? defaultMaxEntriesToInclude = null)
		{
		}

		public static void ReadAllConfig(this ExceptionlessConfiguration config, params Assembly[] configAttributesAssemblies)
		{
			if (configAttributesAssemblies == null || configAttributesAssemblies.Length == 0)
			{
				Assembly assembly = null;
				try
				{
					assembly = Assembly.GetCallingAssembly();
				}
				catch (PlatformNotSupportedException)
				{
				}
				config.ReadFromAttributes(Assembly.GetEntryAssembly(), assembly);
			}
			else
			{
				config.ReadFromAttributes(configAttributesAssemblies);
			}
			config.ReadFromEnvironmentalVariables();
			config.ApplySavedServerSettings();
		}

		public static void ReadFromEnvironmentalVariables(this ExceptionlessConfiguration config)
		{
			string apiKey = GetEnvironmentalVariable("Exceptionless:ApiKey") ?? GetEnvironmentalVariable("Exceptionless__ApiKey");
			if (IsValidApiKey(apiKey))
			{
				config.ApiKey = apiKey;
			}
			if (bool.TryParse(GetEnvironmentalVariable("Exceptionless:Enabled") ?? GetEnvironmentalVariable("Exceptionless__Enabled"), out var result) && !result)
			{
				config.Enabled = false;
			}
			string value = GetEnvironmentalVariable("Exceptionless:ProcessQueueOnCompletedRequest") ?? GetEnvironmentalVariable("Exceptionless__ProcessQueueOnCompletedRequest");
			if (string.IsNullOrEmpty(value))
			{
				if (!string.IsNullOrEmpty(GetEnvironmentalVariable("AWS_LAMBDA_FUNCTION_NAME ")))
				{
					value = bool.TrueString;
				}
				if (!string.IsNullOrEmpty(GetEnvironmentalVariable("FUNCTIONS_WORKER_RUNTIME")))
				{
					value = bool.TrueString;
				}
			}
			if (bool.TryParse(value, out var result2) & result2)
			{
				config.ProcessQueueOnCompletedRequest = true;
			}
			string text = GetEnvironmentalVariable("Exceptionless:ServerUrl") ?? GetEnvironmentalVariable("Exceptionless__ServerUrl");
			if (!string.IsNullOrEmpty(text))
			{
				config.ServerUrl = text;
			}
		}

		private static string GetEnvironmentalVariable(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return null;
			}
			if (_environmentVariables == null)
			{
				try
				{
					_environmentVariables = Environment.GetEnvironmentVariables().Cast<DictionaryEntry>().ToDictionary((DictionaryEntry e) => e.Key.ToString(), (DictionaryEntry e) => e.Value.ToString());
				}
				catch (Exception)
				{
					_environmentVariables = new Dictionary<string, string>();
					return null;
				}
			}
			if (!_environmentVariables.ContainsKey(name))
			{
				return null;
			}
			return _environmentVariables[name];
		}

		public static void TrustCertificateThumbprint(this ExceptionlessConfiguration config, string thumbprint)
		{
			config.ServerCertificateValidationCallback = (CertificateData x) =>
			{
				if (x.SslPolicyErrors == SslPolicyErrors.None)
				{
					return true;
				}
				return x.Certificate != null && thumbprint != null && thumbprint.Equals(x.Certificate.Thumbprint, StringComparison.OrdinalIgnoreCase);
			};
		}

		public static void TrustCAThumbprint(this ExceptionlessConfiguration config, string thumbprint)
		{
			config.ServerCertificateValidationCallback = (CertificateData x) =>
			{
				if (x.SslPolicyErrors == SslPolicyErrors.None)
				{
					return true;
				}
				if (x.Chain == null || thumbprint == null)
				{
					return false;
				}
				foreach (X509ChainElement chainElement in x.Chain.ChainElements)
				{
					if (thumbprint.Equals(chainElement.Certificate.Thumbprint, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
				return false;
			};
		}

		[Obsolete("This will open the client to Man-in-Middle attacks. It should never be used in production.")]
		public static void SkipCertificateValidation(this ExceptionlessConfiguration config)
		{
			config.ServerCertificateValidationCallback = (CertificateData x) => true;
		}

		private static bool IsValidApiKey(string apiKey)
		{
			if (!string.IsNullOrEmpty(apiKey))
			{
				return apiKey != "API_KEY_HERE";
			}
			return false;
		}
	}
}
