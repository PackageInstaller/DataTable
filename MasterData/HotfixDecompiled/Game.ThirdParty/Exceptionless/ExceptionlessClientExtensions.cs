namespace Exceptionless
{
	public static class ExceptionlessClientExtensions
	{
		public static void Startup(this ExceptionlessClient client, string apiKey = null)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			if (!string.IsNullOrEmpty(apiKey))
			{
				client.Configuration.ApiKey = apiKey;
			}
			client.Configuration.ReadAllConfig();
			client.Configuration.UseTraceLogEntriesPlugin();
			if (!client.Configuration.UpdateSettingsWhenIdleInterval.HasValue)
			{
				client.Configuration.UpdateSettingsWhenIdleInterval = TimeSpan.FromMinutes(2.0);
			}
			client.RegisterAppDomainUnhandledExceptionHandler();
			client.RegisterOnProcessExitHandler();
			client.RegisterTaskSchedulerUnobservedTaskExceptionHandler();
			if (client.Configuration.SessionsEnabled)
			{
				client.SubmitSessionStart();
			}
		}

		public static async Task ShutdownAsync(this ExceptionlessClient client)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			client.UnregisterAppDomainUnhandledExceptionHandler();
			client.UnregisterOnProcessExitHandler();
			client.UnregisterTaskSchedulerUnobservedTaskExceptionHandler();
			await client.ProcessQueueAsync().ConfigureAwait(continueOnCapturedContext: false);
			if (client.Configuration.SessionsEnabled)
			{
				await client.SubmitSessionEndAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
		}

		public static void SubmitUnhandledException(this ExceptionlessClient client, Exception exception)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			EventBuilder eventBuilder = exception.ToExceptionless(client);
			eventBuilder.PluginContextData.MarkAsUnhandledError();
			eventBuilder.Submit();
		}

		public static void SubmitException(this ExceptionlessClient client, Exception exception)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			client.CreateException(exception).Submit();
		}

		public static EventBuilder CreateException(this ExceptionlessClient client, Exception exception)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return exception.ToExceptionless(client);
		}

		public static void SubmitLog(this ExceptionlessClient client, string message)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			client.CreateLog(message).Submit();
		}

		public static void SubmitLog(this ExceptionlessClient client, string source, string message)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			client.CreateLog(source, message).Submit();
		}

		public static void SubmitLog(this ExceptionlessClient client, string source, string message, string level)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			client.CreateLog(source, message, level).Submit();
		}

		public static void SubmitLog(this ExceptionlessClient client, string source, string message, Exceptionless.Logging.LogLevel level)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			client.CreateLog(source, message, level.ToString()).Submit();
		}

		public static void SubmitLog(this ExceptionlessClient client, string message, Exceptionless.Logging.LogLevel level)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			client.CreateLog(null, message, level.ToString()).Submit();
		}

		public static EventBuilder CreateLog(this ExceptionlessClient client, string message)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return client.CreateEvent().SetType("log").SetMessage(message);
		}

		public static EventBuilder CreateLog(this ExceptionlessClient client, string source, string message)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return client.CreateLog(message).SetSource(source);
		}

		public static EventBuilder CreateLog(this ExceptionlessClient client, string source, string message, string level)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			EventBuilder eventBuilder = client.CreateLog(source, message);
			if (!string.IsNullOrWhiteSpace(level))
			{
				eventBuilder.SetProperty("@level", level.Trim());
			}
			return eventBuilder;
		}

		public static EventBuilder CreateLog(this ExceptionlessClient client, string source, string message, Exceptionless.Logging.LogLevel level)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return client.CreateLog(source, message, level.ToString());
		}

		public static EventBuilder CreateLog(this ExceptionlessClient client, string message, Exceptionless.Logging.LogLevel level)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return client.CreateLog(null, message, level.ToString());
		}

		public static EventBuilder CreateFeatureUsage(this ExceptionlessClient client, string feature)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return client.CreateEvent().SetType("usage").SetSource(feature);
		}

		public static void SubmitFeatureUsage(this ExceptionlessClient client, string feature)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			client.CreateFeatureUsage(feature).Submit();
		}

		public static EventBuilder CreateNotFound(this ExceptionlessClient client, string resource)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return client.CreateEvent().SetType("404").SetSource(resource);
		}

		public static void SubmitNotFound(this ExceptionlessClient client, string resource)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			client.CreateNotFound(resource).Submit();
		}

		public static EventBuilder CreateSessionStart(this ExceptionlessClient client)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return client.CreateEvent().SetType("session");
		}

		public static void SubmitSessionStart(this ExceptionlessClient client)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			client.CreateSessionStart().Submit();
		}

		public static Task SubmitSessionEndAsync(this ExceptionlessClient client, string sessionIdOrUserId = null)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			sessionIdOrUserId = sessionIdOrUserId ?? client.Configuration.CurrentSessionIdentifier;
			if (string.IsNullOrWhiteSpace(sessionIdOrUserId))
			{
				return Task.CompletedTask;
			}
			return client.Configuration.Resolver.GetSubmissionClient().SendHeartbeatAsync(sessionIdOrUserId, closeSession: true, client.Configuration);
		}

		public static Task SubmitSessionHeartbeatAsync(this ExceptionlessClient client, string sessionIdOrUserId = null)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			sessionIdOrUserId = sessionIdOrUserId ?? client.Configuration.CurrentSessionIdentifier;
			if (string.IsNullOrWhiteSpace(sessionIdOrUserId))
			{
				return Task.CompletedTask;
			}
			return client.Configuration.Resolver.GetSubmissionClient().SendHeartbeatAsync(sessionIdOrUserId, closeSession: false, client.Configuration);
		}
	}
}
