namespace Exceptionless
{
	public class ExceptionlessConfiguration
	{
		public class ValidationResult
		{
			public bool IsValid => Messages.Count == 0;

			public ICollection<string> Messages { get; private set; }

			public ValidationResult()
			{
				Messages = new List<string>();
			}
		}

		[DebuggerDisplay("Key: {Key}, Priority: {Priority}")]
		public class PluginRegistration : IDisposable
		{
			private readonly Lazy<IEventPlugin> _plugin;

			public int Priority { get; private set; }

			public string Key { get; private set; }

			public IEventPlugin Plugin => _plugin.Value;

			public PluginRegistration(string key, int priority, Lazy<IEventPlugin> plugin)
			{
				Key = key;
				Priority = priority;
				_plugin = plugin;
			}

			public override string ToString()
			{
				return $"Key: {Key}, Priority: {Priority}";
			}

			public void Dispose()
			{
				if (_plugin.IsValueCreated && _plugin.Value is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}

		private const string DEFAULT_SERVER_URL = "https://collector.exceptionless.io";

		private const string DEFAULT_CONFIG_SERVER_URL = "https://config.exceptionless.io";

		private const string DEFAULT_HEARTBEAT_SERVER_URL = "https://heartbeat.exceptionless.io";

		private const string DEFAULT_USER_AGENT = "exceptionless/";

		private static readonly Lazy<string> _version = new Lazy<string>(() => Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyFileVersionAttribute>()?.Version ?? "0.0.1");

		private const int DEFAULT_SUBMISSION_BATCH_SIZE = 50;

		private readonly IDependencyResolver _resolver;

		private bool _configLocked;

		private string _apiKey;

		private string _configServerUrl;

		private string _heartbeatServerUrl;

		private string _serverUrl;

		private bool _includePrivateInformation;

		private int _submissionBatchSize;

		private ValidationResult _validationResult;

		private TimeSpan? _updateSettingsWhenIdleInterval;

		private readonly List<string> _exclusions = new List<string>();

		private readonly List<string> _userAgentBotPatterns = new List<string>();

		private readonly List<Func<Event, bool>> _eventExclusions = new List<Func<Event, bool>>();

		private readonly ConcurrentDictionary<string, PluginRegistration> _plugins = new ConcurrentDictionary<string, PluginRegistration>();

		internal bool IsLocked => _configLocked;

		public string ServerUrl
		{
			get
			{
				return _serverUrl;
			}
			set
			{
				if (!(_serverUrl == value))
				{
					if (_configLocked)
					{
						throw new ArgumentException("ServerUrl can't be changed after the client has been initialized.");
					}
					_validationResult = null;
					_serverUrl = value;
					_configServerUrl = value;
					_heartbeatServerUrl = value;
					OnChanged();
				}
			}
		}

		public string ConfigServerUrl
		{
			get
			{
				return _configServerUrl;
			}
			set
			{
				if (!(_configServerUrl == value))
				{
					if (_configLocked)
					{
						throw new ArgumentException("ConfigServerUrl can't be changed after the client has been initialized.");
					}
					_validationResult = null;
					_configServerUrl = value;
					OnChanged();
				}
			}
		}

		public string HeartbeatServerUrl
		{
			get
			{
				return _heartbeatServerUrl;
			}
			set
			{
				if (!(_heartbeatServerUrl == value))
				{
					if (_configLocked)
					{
						throw new ArgumentException("HeartbeatServerUrl can't be changed after the client has been initialized.");
					}
					_validationResult = null;
					_heartbeatServerUrl = value;
					OnChanged();
				}
			}
		}

		public string ApiKey
		{
			get
			{
				return _apiKey;
			}
			set
			{
				if (!(_apiKey == value))
				{
					if (_configLocked)
					{
						throw new ArgumentException("ApiKey can't be changed after the client has been initialized.");
					}
					_validationResult = null;
					_apiKey = value;
					OnChanged();
				}
			}
		}

		public string UserAgent { get; set; }

		public IWebProxy Proxy { get; set; }

		public bool Enabled { get; set; }

		public TimeSpan QueueMaxAge { get; set; }

		public int QueueMaxAttempts { get; set; }

		public TagSet DefaultTags { get; private set; }

		public DataDictionary DefaultData { get; private set; }

		public SettingsDictionary Settings { get; private set; }

		public TimeSpan? UpdateSettingsWhenIdleInterval
		{
			get
			{
				return _updateSettingsWhenIdleInterval;
			}
			set
			{
				if (_updateSettingsWhenIdleInterval == value)
				{
					return;
				}
				if (value.HasValue)
				{
					TimeSpan? timeSpan = value;
					TimeSpan zero = TimeSpan.Zero;
					if (timeSpan.HasValue && timeSpan.GetValueOrDefault() > zero && value < TimeSpan.FromMinutes(2.0))
					{
						_updateSettingsWhenIdleInterval = TimeSpan.FromMinutes(2.0);
						goto IL_00ff;
					}
				}
				if (value.HasValue && value <= TimeSpan.Zero)
				{
					_updateSettingsWhenIdleInterval = TimeSpan.FromMilliseconds(-1.0);
				}
				else
				{
					_updateSettingsWhenIdleInterval = value;
				}
				goto IL_00ff;
				IL_00ff:
				OnChanged();
			}
		}

		public bool IncludePrivateInformation
		{
			get
			{
				return _includePrivateInformation;
			}
			set
			{
				_includePrivateInformation = value;
				IncludeUserName = value;
				IncludeMachineName = value;
				IncludeIpAddress = value;
				IncludeCookies = value;
				IncludePostData = value;
				IncludeQueryString = value;
			}
		}

		public bool IncludeUserName { get; set; }

		public bool IncludeMachineName { get; set; }

		public bool IncludeIpAddress { get; set; }

		public bool IncludeCookies { get; set; }

		public bool IncludePostData { get; set; }

		public bool IncludeQueryString { get; set; }

		public bool SessionsEnabled { get; set; }

		public bool ProcessQueueOnCompletedRequest { get; set; }

		internal string CurrentSessionIdentifier { get; set; }

		public int SubmissionBatchSize
		{
			get
			{
				return _submissionBatchSize;
			}
			set
			{
				if (value > 0)
				{
					_submissionBatchSize = value;
				}
			}
		}

		public Func<CertificateData, bool> ServerCertificateValidationCallback { get; set; }

		public IEnumerable<string> DataExclusions => _exclusions.Union(Settings.GetStringCollection("@@DataExclusions"));

		public IEnumerable<string> UserAgentBotPatterns => _userAgentBotPatterns.Union(Settings.GetStringCollection("@@UserAgentBotPatterns"));

		public IEnumerable<Func<Event, bool>> EventExclusions => _eventExclusions;

		public IDependencyResolver Resolver => _resolver;

		public IEnumerable<PluginRegistration> Plugins => from e in _plugins.Values.ToList()
			orderby e.Priority
			select e;

		public bool IsValid
		{
			get
			{
				if (_validationResult == null)
				{
					_validationResult = Validate();
				}
				return _validationResult.IsValid;
			}
		}

		public event EventHandler Changed;

		public ExceptionlessConfiguration(IDependencyResolver resolver)
		{
			if (resolver == null)
			{
				throw new ArgumentNullException("resolver");
			}
			ServerUrl = "https://collector.exceptionless.io";
			ConfigServerUrl = "https://config.exceptionless.io";
			HeartbeatServerUrl = "https://heartbeat.exceptionless.io";
			UserAgent = "exceptionless/" + _version.Value;
			SubmissionBatchSize = 50;
			Enabled = true;
			QueueMaxAge = TimeSpan.FromDays(7.0);
			QueueMaxAttempts = 3;
			DefaultTags = new TagSet();
			DefaultData = new DataDictionary();
			Settings = new SettingsDictionary();
			IncludePrivateInformation = true;
			_resolver = resolver;
			EventPluginManager.AddDefaultPlugins(this);
		}

		internal void LockConfig()
		{
			if (!_configLocked)
			{
				_configLocked = true;
				Enabled = Enabled && IsValid;
			}
		}

		public void SetDefaultMinLogLevel(Exceptionless.Logging.LogLevel minLogLevel)
		{
			if (!Settings.ContainsKey("@@log:*"))
			{
				Settings.Add("@@log:*", minLogLevel.ToString());
			}
		}

		public void AddDataExclusions(params string[] exclusions)
		{
			_exclusions.AddRange(exclusions);
		}

		public void AddDataExclusions(IEnumerable<string> exclusions)
		{
			_exclusions.AddRange(exclusions);
		}

		public void AddUserAgentBotPatterns(params string[] userAgentBotPatterns)
		{
			_userAgentBotPatterns.AddRange(userAgentBotPatterns);
		}

		public void AddUserAgentBotPatterns(IEnumerable<string> userAgentBotPatterns)
		{
			_userAgentBotPatterns.AddRange(userAgentBotPatterns);
		}

		public void AddEventExclusion(Func<Event, bool> eventExclusionCallback)
		{
			if (eventExclusionCallback != null)
			{
				_eventExclusions.Add(eventExclusionCallback);
			}
		}

		public void AddPlugin<T>(T plugin) where T : IEventPlugin
		{
			string fullName = typeof(T).FullName;
			RemovePlugin(fullName);
			if (!_plugins.TryAdd(fullName, new PluginRegistration(fullName, GetPriority(typeof(T)), new Lazy<IEventPlugin>(() => plugin))))
			{
				Resolver.GetLog().Error($"Unable to add plugin: {fullName}");
			}
		}

		public void AddPlugin<T>() where T : IEventPlugin
		{
			AddPlugin(typeof(T).FullName, typeof(T));
		}

		public void AddPlugin(string key, Type pluginType)
		{
			RemovePlugin(key);
			PluginRegistration value = new PluginRegistration(key, GetPriority(pluginType), new Lazy<IEventPlugin>(() => Resolver.Resolve(pluginType) as IEventPlugin));
			if (!_plugins.TryAdd(key, value))
			{
				Resolver.GetLog().Error($"Unable to add plugin: {key}");
			}
		}

		public void AddPlugin(string key, Func<ExceptionlessConfiguration, IEventPlugin> factory)
		{
			AddPlugin(key, 0, factory);
		}

		public void AddPlugin(string key, int priority, Func<ExceptionlessConfiguration, IEventPlugin> factory)
		{
			RemovePlugin(key);
			PluginRegistration value = new PluginRegistration(key, priority, new Lazy<IEventPlugin>(() => factory(this)));
			if (!_plugins.TryAdd(key, value))
			{
				Resolver.GetLog().Error($"Unable to add plugin: {key}");
			}
		}

		public void RemovePlugin<T>() where T : IEventPlugin
		{
			RemovePlugin(typeof(T).FullName);
		}

		public void RemovePlugin(string key)
		{
			if (_plugins.TryRemove(key, out var value))
			{
				value.Dispose();
			}
		}

		private int GetPriority(Type type)
		{
			if (type == null)
			{
				return 0;
			}
			try
			{
				return (type.GetTypeInfo().GetCustomAttributes(typeof(PriorityAttribute), inherit: true).FirstOrDefault() is PriorityAttribute priorityAttribute) ? priorityAttribute.Priority : 0;
			}
			catch (Exception exception)
			{
				Resolver.GetLog().Error(typeof(ExceptionlessConfiguration), exception, "An error occurred while getting the priority for type: " + type.FullName);
			}
			return 0;
		}

		public ValidationResult Validate()
		{
			if (_validationResult != null)
			{
				return _validationResult;
			}
			ValidationResult validationResult = new ValidationResult();
			string text = ((ApiKey != null) ? ApiKey.Trim() : null);
			if (string.IsNullOrEmpty(text) || string.Equals(text, "API_KEY_HERE", StringComparison.OrdinalIgnoreCase))
			{
				validationResult.Messages.Add("ApiKey is not set.");
			}
			if (text != null && (text.Length < 10 || text.Contains(" ")))
			{
				validationResult.Messages.Add($"ApiKey \"{text}\" is not valid.");
			}
			if (string.IsNullOrEmpty(ServerUrl))
			{
				validationResult.Messages.Add("ServerUrl is not set.");
			}
			if (string.IsNullOrEmpty(ConfigServerUrl))
			{
				validationResult.Messages.Add("ConfigServerUrl is not set.");
			}
			if (string.IsNullOrEmpty(HeartbeatServerUrl))
			{
				validationResult.Messages.Add("HeartbeatServerUrl is not set.");
			}
			return validationResult;
		}

		protected virtual void OnChanged()
		{
			try
			{
				if (Changed != null)
				{
					Changed(this, EventArgs.Empty);
				}
			}
			catch (Exception exception)
			{
				Resolver.GetLog().Error(typeof(ExceptionlessConfiguration), exception, "Error while calling OnChanged event handlers.");
			}
		}
	}
}
