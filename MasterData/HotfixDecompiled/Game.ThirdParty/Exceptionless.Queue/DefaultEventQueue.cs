namespace Exceptionless.Queue
{
	public class DefaultEventQueue : IEventQueue, IDisposable
	{
		private readonly IExceptionlessLog _log;

		private readonly ExceptionlessConfiguration _config;

		private readonly ISubmissionClient _client;

		private readonly IObjectStorage _storage;

		private readonly IJsonSerializer _serializer;

		private Timer _queueTimer;

		private readonly TimeSpan _processQueueInterval = TimeSpan.FromSeconds(10.0);

		private DateTime? _suspendProcessingUntil;

		private DateTime? _discardQueuedItemsUntil;

		internal bool IsQueueProcessingSuspended
		{
			get
			{
				if (_suspendProcessingUntil.HasValue)
				{
					return _suspendProcessingUntil.Value > DateTime.Now;
				}
				return false;
			}
		}

		internal bool AreQueuedItemsDiscarded
		{
			get
			{
				if (_discardQueuedItemsUntil.HasValue)
				{
					return _discardQueuedItemsUntil.Value > DateTime.Now;
				}
				return false;
			}
		}

		public event EventHandler<EventsPostedEventArgs> EventsPosted;

		public DefaultEventQueue(ExceptionlessConfiguration config, IExceptionlessLog log, ISubmissionClient client, IObjectStorage objectStorage, IJsonSerializer serializer)
			: this(config, log, client, objectStorage, serializer, null, null)
		{
		}

		public DefaultEventQueue(ExceptionlessConfiguration config, IExceptionlessLog log, ISubmissionClient client, IObjectStorage objectStorage, IJsonSerializer serializer, TimeSpan? processQueueInterval, TimeSpan? queueStartDelay)
		{
			_log = log;
			_config = config;
			_client = client;
			_storage = objectStorage;
			_serializer = serializer;
			if (processQueueInterval.HasValue)
			{
				_processQueueInterval = processQueueInterval.Value;
			}
			_queueTimer = new Timer(OnProcessQueueAsync, null, queueStartDelay ?? TimeSpan.FromSeconds(2.0), _processQueueInterval);
		}

		public void Enqueue(Event ev)
		{
			if (AreQueuedItemsDiscarded)
			{
				_log.Info(typeof(ExceptionlessClient), "Queue items are currently being discarded. The event will not be queued.");
			}
			else
			{
				_storage.Enqueue(_config.GetQueueName(), ev);
			}
		}

		public async Task ProcessAsync()
		{
			if (!_config.Enabled)
			{
				_log.Info(typeof(DefaultEventQueue), "Configuration is disabled. The queue will not be processed.");
				return;
			}
			try
			{
				_log.Trace(typeof(DefaultEventQueue), "Processing queue...");
				string queueName = _config.GetQueueName();
				_storage.CleanupQueueFiles(queueName, _config.QueueMaxAge, _config.QueueMaxAttempts);
				_storage.ReleaseStaleLocks(queueName);
				DateTime maxCreatedDate = DateTime.Now;
				int batchSize = _config.SubmissionBatchSize;
				IList<Tuple<ObjectInfo, Event>> batch = _storage.GetEventBatch(queueName, _serializer, batchSize, maxCreatedDate);
				while (batch.Any())
				{
					bool deleteBatch = true;
					try
					{
						List<Event> events = batch.Select((Tuple<ObjectInfo, Event> b) => b.Item2).ToList();
						SubmissionResponse submissionResponse = await _client.PostEventsAsync(events, _config, _serializer).ConfigureAwait(continueOnCapturedContext: false);
						if (submissionResponse.Success)
						{
							_log.FormattedInfo(typeof(DefaultEventQueue), "Sent {0} events to \"{1}\".", batch.Count, _config.ServerUrl);
						}
						else if (submissionResponse.ServiceUnavailable)
						{
							_log.Error(typeof(DefaultEventQueue), "Server returned service unavailable.");
							SuspendProcessing();
							deleteBatch = false;
						}
						else if (submissionResponse.PaymentRequired)
						{
							_log.Warn(typeof(DefaultEventQueue), "Too many events have been submitted, please upgrade your plan.");
							SuspendProcessing(null, discardFutureQueuedItems: true, clearQueue: true);
						}
						else if (submissionResponse.UnableToAuthenticate)
						{
							_log.Error(typeof(DefaultEventQueue), "Unable to authenticate, please check your configuration. The event will not be submitted.");
							SuspendProcessing(TimeSpan.FromMinutes(15.0));
						}
						else if (submissionResponse.NotFound || submissionResponse.BadRequest)
						{
							_log.FormattedError(typeof(DefaultEventQueue), "Error while trying to submit data: {0}", submissionResponse.Message);
							SuspendProcessing(TimeSpan.FromHours(4.0));
						}
						else if (submissionResponse.RequestEntityTooLarge)
						{
							if (batchSize > 1)
							{
								_log.Error(typeof(DefaultEventQueue), "Event submission discarded for being too large. The event will be retried with a smaller batch size.");
								batchSize = Math.Max(1, (int)Math.Round((double)batchSize / 1.5, 0));
								deleteBatch = false;
							}
							else
							{
								_log.Error(typeof(DefaultEventQueue), "Event submission discarded for being too large. The event will not be submitted.");
							}
						}
						else if (!submissionResponse.Success)
						{
							_log.Error(typeof(DefaultEventQueue), submissionResponse.Exception, string.IsNullOrEmpty(submissionResponse.Message) ? "An error occurred while submitting events." : ("An error occurred while submitting events: " + submissionResponse.Message));
							SuspendProcessing();
							deleteBatch = false;
						}
						OnEventsPosted(new EventsPostedEventArgs
						{
							Events = events,
							Response = submissionResponse
						});
					}
					catch (AggregateException ex)
					{
						_log.Error(typeof(DefaultEventQueue), ex, "An error occurred while submitting events: " + ex.Flatten().Message);
						SuspendProcessing();
						deleteBatch = false;
					}
					catch (Exception ex2)
					{
						_log.Error(typeof(DefaultEventQueue), ex2, "An error occurred while submitting events: " + ex2.Message);
						SuspendProcessing();
						deleteBatch = false;
					}
					if (deleteBatch)
					{
						_storage.DeleteBatch(batch);
					}
					else
					{
						_storage.ReleaseBatch(batch);
					}
					if (deleteBatch && !IsQueueProcessingSuspended)
					{
						batch = _storage.GetEventBatch(queueName, _serializer, batchSize, maxCreatedDate);
						continue;
					}
					break;
				}
			}
			catch (Exception ex3)
			{
				_log.Error(typeof(DefaultEventQueue), ex3, "An error occurred processing the queue: " + ex3.Message);
				SuspendProcessing();
			}
		}

		private async void OnProcessQueueAsync(object state)
		{
			if (IsQueueProcessingSuspended)
			{
				return;
			}
			try
			{
				await ProcessAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex)
			{
				_log.Error(typeof(DefaultEventQueue), ex, "An error occurred processing the queue: " + ex.Message);
			}
		}

		public void SuspendProcessing(TimeSpan? duration = null, bool discardFutureQueuedItems = false, bool clearQueue = false)
		{
			if (!duration.HasValue)
			{
				duration = TimeSpan.FromMinutes(5.0);
			}
			_log.Info(typeof(DefaultEventQueue), $"Suspending processing for: {duration.Value}.");
			_suspendProcessingUntil = DateTime.Now.Add(duration.Value);
			_queueTimer.Change(duration.Value, _processQueueInterval);
			if (discardFutureQueuedItems)
			{
				_discardQueuedItemsUntil = DateTime.Now.Add(duration.Value);
			}
			if (!clearQueue)
			{
				return;
			}
			try
			{
				_storage.CleanupQueueFiles(_config.GetQueueName(), TimeSpan.Zero);
			}
			catch (Exception)
			{
			}
		}

		protected virtual void OnEventsPosted(EventsPostedEventArgs e)
		{
			try
			{
				if (EventsPosted != null)
				{
					EventsPosted(this, e);
				}
			}
			catch (Exception exception)
			{
				_log.Error(typeof(DefaultEventQueue), exception, "Error while calling OnEventsPosted event handlers.");
			}
		}

		public void Dispose()
		{
			if (_queueTimer != null)
			{
				_queueTimer.Dispose();
				_queueTimer = null;
			}
		}
	}
}
