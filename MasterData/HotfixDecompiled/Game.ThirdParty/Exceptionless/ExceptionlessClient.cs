namespace Exceptionless
{
	public class ExceptionlessClient : IDisposable
	{
		private readonly Timer _updateSettingsTimer;

		private readonly Lazy<IExceptionlessLog> _log;

		private readonly Lazy<IEventQueue> _queue;

		private readonly Lazy<ISubmissionClient> _submissionClient;

		private readonly Lazy<ILastReferenceIdManager> _lastReferenceIdManager;

		private bool _isUpdatingSettings;

		private static readonly Lazy<ExceptionlessClient> _defaultClient = new Lazy<ExceptionlessClient>(() => new ExceptionlessClient());

		public ExceptionlessConfiguration Configuration { get; private set; }

		public static ExceptionlessClient Default => _defaultClient.Value;

		public event EventHandler<EventSubmittingEventArgs> SubmittingEvent;

		public event EventHandler<EventSubmittedEventArgs> SubmittedEvent;

		public ExceptionlessClient()
			: this(new ExceptionlessConfiguration(DependencyResolver.CreateDefault()))
		{
		}

		public ExceptionlessClient(string apiKey)
			: this(new ExceptionlessConfiguration(DependencyResolver.CreateDefault()))
		{
			Configuration.ApiKey = apiKey;
		}

		public ExceptionlessClient(Action<ExceptionlessConfiguration> configure)
			: this(new ExceptionlessConfiguration(DependencyResolver.CreateDefault()))
		{
			configure?.Invoke(Configuration);
		}

		public ExceptionlessClient(ExceptionlessConfiguration configuration)
		{
			if (configuration == null)
			{
				throw new ArgumentNullException("configuration");
			}
			Configuration = configuration;
			Configuration.Changed += OnConfigurationChanged;
			Configuration.Resolver.Register(typeof(ExceptionlessConfiguration), () => Configuration);
			_log = new Lazy<IExceptionlessLog>(() => Configuration.Resolver.GetLog());
			_queue = new Lazy<IEventQueue>(() =>
			{
				Configuration.LockConfig();
				IEventQueue eventQueue = Configuration.Resolver.GetEventQueue();
				eventQueue.EventsPosted += OnQueueEventsPosted;
				return eventQueue;
			});
			_submissionClient = new Lazy<ISubmissionClient>(() => Configuration.Resolver.GetSubmissionClient());
			_lastReferenceIdManager = new Lazy<ILastReferenceIdManager>(() => Configuration.Resolver.GetLastReferenceIdManager());
			_updateSettingsTimer = new Timer(OnUpdateSettingsAsync, null, GetInitialSettingsDelay(), Configuration.UpdateSettingsWhenIdleInterval ?? TimeSpan.FromMilliseconds(-1.0));
		}

		private TimeSpan GetInitialSettingsDelay()
		{
			if (!Configuration.UpdateSettingsWhenIdleInterval.HasValue || !(Configuration.UpdateSettingsWhenIdleInterval > TimeSpan.Zero))
			{
				return TimeSpan.FromMilliseconds(-1.0);
			}
			return TimeSpan.FromSeconds(5.0);
		}

		private void OnQueueEventsPosted(object sender, EventsPostedEventArgs args)
		{
			TimeSpan timeSpan = Configuration.UpdateSettingsWhenIdleInterval ?? TimeSpan.FromMilliseconds(-1.0);
			_updateSettingsTimer.Change(timeSpan, timeSpan);
		}

		private void OnConfigurationChanged(object sender, EventArgs e)
		{
			TimeSpan timeSpan = Configuration.UpdateSettingsWhenIdleInterval ?? TimeSpan.FromMilliseconds(-1.0);
			_updateSettingsTimer.Change((!_queue.IsValueCreated) ? GetInitialSettingsDelay() : timeSpan, timeSpan);
		}

		private async void OnUpdateSettingsAsync(object state)
		{
			if (_isUpdatingSettings || !Configuration.IsValid)
			{
				return;
			}
			_isUpdatingSettings = true;
			try
			{
				await SettingsManager.UpdateSettingsAsync(Configuration).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex)
			{
				_log.Value.FormattedError(typeof(ExceptionlessClient), ex, "An error occurred updating settings: {0}.", ex.Message);
			}
			finally
			{
				_isUpdatingSettings = false;
			}
		}

		public async Task<bool> UpdateUserEmailAndDescriptionAsync(string referenceId, string email, string description)
		{
			if (string.IsNullOrEmpty(referenceId))
			{
				throw new ArgumentNullException("referenceId");
			}
			if (string.IsNullOrEmpty(email) && string.IsNullOrEmpty(description))
			{
				return true;
			}
			if (!Configuration.Enabled)
			{
				_log.Value.Info(typeof(ExceptionlessClient), "Configuration is disabled. The event will not be updated with the user email and description.");
				return false;
			}
			if (!Configuration.IsValid)
			{
				_log.Value.FormattedInfo(typeof(ExceptionlessClient), "Configuration is invalid: {0}. The event will not be updated with the user email and description.", string.Join(", ", Configuration.Validate().Messages));
				return false;
			}
			if (!Configuration.IsLocked)
			{
				Configuration.LockConfig();
				if (!Configuration.IsValid)
				{
					_log.Value.FormattedError(typeof(ExceptionlessClient), "Disabling client due to invalid configuration: {0}", string.Join(", ", Configuration.Validate().Messages));
					return false;
				}
			}
			try
			{
				SubmissionResponse submissionResponse = await _submissionClient.Value.PostUserDescriptionAsync(referenceId, new UserDescription(email, description), Configuration, Configuration.Resolver.GetJsonSerializer());
				if (!submissionResponse.Success)
				{
					_log.Value.FormattedError(typeof(ExceptionlessClient), submissionResponse.Exception, "Failed to submit user email and description for event '{0}': {1} {2}", referenceId, submissionResponse.StatusCode, submissionResponse.Message);
				}
				return submissionResponse.Success;
			}
			catch (Exception exception)
			{
				_log.Value.FormattedError(typeof(ExceptionlessClient), exception, "An error occurred while updating the user email and description for event: {0}.", referenceId);
				return false;
			}
		}

		public Task ProcessQueueAsync()
		{
			if (!Configuration.Enabled)
			{
				_log.Value.Info(typeof(ExceptionlessClient), "Configuration is disabled. The queue will not be processed.");
				return Task.FromResult(0);
			}
			if (!Configuration.IsValid)
			{
				_log.Value.FormattedInfo(typeof(ExceptionlessClient), "Configuration is invalid: {0}. The queue will not be processed.", string.Join(", ", Configuration.Validate().Messages));
				return Task.FromResult(0);
			}
			if (!Configuration.IsLocked)
			{
				Configuration.LockConfig();
				if (!Configuration.IsValid)
				{
					_log.Value.FormattedError(typeof(ExceptionlessClient), "Disabling client due to invalid configuration: {0}", string.Join(", ", Configuration.Validate().Messages));
					return Task.FromResult(0);
				}
			}
			return _queue.Value.ProcessAsync();
		}

		public void SubmitEvent(Event ev, ContextData pluginContextData = null)
		{
			if (ev == null)
			{
				throw new ArgumentNullException("ev");
			}
			if (!Configuration.Enabled)
			{
				_log.Value.Info(typeof(ExceptionlessClient), "Configuration is disabled. The event will not be submitted.");
				return;
			}
			if (!Configuration.IsValid)
			{
				_log.Value.FormattedInfo(typeof(ExceptionlessClient), "Configuration is invalid: {0}. The event will not be submitted.", string.Join(", ", Configuration.Validate().Messages));
				return;
			}
			if (!Configuration.IsLocked)
			{
				Configuration.LockConfig();
				if (!Configuration.IsValid)
				{
					_log.Value.FormattedError(typeof(ExceptionlessClient), "Disabling client due to invalid configuration: {0}", string.Join(", ", Configuration.Validate().Messages));
					return;
				}
			}
			EventPluginContext eventPluginContext = new EventPluginContext(this, ev, pluginContextData);
			EventPluginManager.Run(eventPluginContext);
			if (eventPluginContext.Cancel)
			{
				_log.Value.FormattedInfo(typeof(ExceptionlessClient), "Event submission cancelled by event pipeline: refid={0} type={1} message={2}", ev.ReferenceId, ev.Type, ev.Message);
				return;
			}
			if (string.IsNullOrEmpty(ev.Type))
			{
				ev.Type = "log";
			}
			if (ev.Date == DateTimeOffset.MinValue)
			{
				ev.Date = DateTimeOffset.Now;
			}
			if (!OnSubmittingEvent(ev, pluginContextData))
			{
				_log.Value.FormattedInfo(typeof(ExceptionlessClient), "Event submission cancelled by event handler: refid={0} type={1} message={2}", ev.ReferenceId, ev.Type, ev.Message);
				return;
			}
			_log.Value.FormattedTrace(typeof(ExceptionlessClient), "Submitting event: type={0}{1}", ev.Type, (!string.IsNullOrEmpty(ev.ReferenceId)) ? (" refid=" + ev.ReferenceId) : string.Empty);
			_queue.Value.Enqueue(ev);
			if (!string.IsNullOrEmpty(ev.ReferenceId))
			{
				_log.Value.FormattedTrace(typeof(ExceptionlessClient), "Setting last reference id: {0}", ev.ReferenceId);
				_lastReferenceIdManager.Value.SetLast(ev.ReferenceId);
			}
			OnSubmittedEvent(new EventSubmittedEventArgs(this, ev, pluginContextData));
		}

		public EventBuilder CreateEvent(ContextData pluginContextData = null)
		{
			return new EventBuilder(new Event
			{
				Date = DateTimeOffset.Now
			}, this, pluginContextData);
		}

		public string GetLastReferenceId()
		{
			return _lastReferenceIdManager.Value.GetLast();
		}

		protected internal bool OnSubmittingEvent(Event ev, ContextData pluginContextData)
		{
			EventSubmittingEventArgs e = new EventSubmittingEventArgs(this, ev, pluginContextData);
			OnSubmittingEvent(e);
			return !e.Cancel;
		}

		protected internal void OnSubmittingEvent(EventSubmittingEventArgs e)
		{
			if (SubmittingEvent == null)
			{
				return;
			}
			Delegate[] invocationList = SubmittingEvent.GetInvocationList();
			foreach (Delegate obj in invocationList)
			{
				try
				{
					obj.DynamicInvoke(this, e);
					if (e.Cancel)
					{
						break;
					}
				}
				catch (Exception ex)
				{
					_log.Value.FormattedError(typeof(ExceptionlessClient), ex, "Error while invoking SubmittingEvent handler: {0}", ex.Message);
				}
			}
		}

		protected internal void OnSubmittedEvent(EventSubmittedEventArgs e)
		{
			if (SubmittedEvent == null)
			{
				return;
			}
			Delegate[] invocationList = SubmittedEvent.GetInvocationList();
			foreach (Delegate obj in invocationList)
			{
				try
				{
					obj.DynamicInvoke(this, e);
				}
				catch (Exception ex)
				{
					_log.Value.FormattedError(typeof(ExceptionlessClient), ex, "Error while invoking SubmittedEvent handler: {0}", ex.Message);
				}
			}
		}

		void IDisposable.Dispose()
		{
			Configuration.Changed -= OnConfigurationChanged;
			if (_queue.IsValueCreated)
			{
				_queue.Value.EventsPosted -= OnQueueEventsPosted;
			}
			_updateSettingsTimer.Dispose();
			Configuration.Resolver.Dispose();
		}
	}
}
