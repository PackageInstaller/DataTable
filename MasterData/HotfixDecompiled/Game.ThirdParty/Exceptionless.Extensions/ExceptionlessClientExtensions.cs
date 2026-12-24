namespace Exceptionless.Extensions
{
	public static class ExceptionlessClientExtensions
	{
		private static UnhandledExceptionEventHandler _onAppDomainUnhandledException;

		private static EventHandler _onProcessExit;

		private static EventHandler<UnobservedTaskExceptionEventArgs> _onTaskSchedulerOnUnobservedTaskException;

		public static void RegisterAppDomainUnhandledExceptionHandler(this ExceptionlessClient client)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			if (_onAppDomainUnhandledException == null)
			{
				_onAppDomainUnhandledException = async (object sender, UnhandledExceptionEventArgs args) =>
				{
					if (!(args.ExceptionObject is Exception exception2))
					{
						return;
					}
					try
					{
						ContextData contextData = new ContextData();
						contextData.MarkAsUnhandledError();
						contextData.SetSubmissionMethod("AppDomainUnhandledException");
						exception2.ToExceptionless(contextData, client).Submit();
						await client.ProcessQueueAsync().ConfigureAwait(continueOnCapturedContext: false);
						if (client.Configuration.SessionsEnabled)
						{
							await client.SubmitSessionEndAsync().ConfigureAwait(continueOnCapturedContext: false);
						}
					}
					catch (Exception ex)
					{
						client.Configuration.Resolver.GetLog().Error(typeof(ExceptionlessClientExtensions), ex, "An error occurred while processing AppDomain unhandled exception: " + ex.Message);
					}
				};
			}
			try
			{
				AppDomain.CurrentDomain.UnhandledException -= _onAppDomainUnhandledException;
				AppDomain.CurrentDomain.UnhandledException += _onAppDomainUnhandledException;
			}
			catch (Exception exception)
			{
				client.Configuration.Resolver.GetLog().Error(typeof(ExceptionlessClientExtensions), exception, "An error occurred while wiring up to the unhandled exception event. This will happen when you are not running under full trust.");
			}
		}

		public static void UnregisterAppDomainUnhandledExceptionHandler(this ExceptionlessClient client)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			if (_onAppDomainUnhandledException != null)
			{
				AppDomain.CurrentDomain.UnhandledException -= _onAppDomainUnhandledException;
				_onAppDomainUnhandledException = null;
			}
		}

		public static void RegisterOnProcessExitHandler(this ExceptionlessClient client)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			if (_onProcessExit == null)
			{
				_onProcessExit = async (object sender, EventArgs args) =>
				{
					_ = 1;
					try
					{
						await client.ProcessQueueAsync().ConfigureAwait(continueOnCapturedContext: false);
						if (client.Configuration.SessionsEnabled)
						{
							await client.SubmitSessionEndAsync().ConfigureAwait(continueOnCapturedContext: false);
						}
					}
					catch (Exception ex)
					{
						client.Configuration.Resolver.GetLog().Error(typeof(ExceptionlessClientExtensions), ex, "An error occurred while processing process exit: " + ex.Message);
					}
				};
			}
			try
			{
				AppDomain.CurrentDomain.ProcessExit -= _onProcessExit;
				AppDomain.CurrentDomain.ProcessExit += _onProcessExit;
			}
			catch (Exception exception)
			{
				client.Configuration.Resolver.GetLog().Error(typeof(ExceptionlessClientExtensions), exception, "An error occurred while wiring up to the process exit event.");
			}
		}

		public static void UnregisterOnProcessExitHandler(this ExceptionlessClient client)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			if (_onProcessExit != null)
			{
				AppDomain.CurrentDomain.ProcessExit -= _onProcessExit;
				_onProcessExit = null;
			}
		}

		public static void RegisterTaskSchedulerUnobservedTaskExceptionHandler(this ExceptionlessClient client)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			if (_onTaskSchedulerOnUnobservedTaskException == null)
			{
				_onTaskSchedulerOnUnobservedTaskException = (object sender, UnobservedTaskExceptionEventArgs args) =>
				{
					ContextData contextData = new ContextData();
					contextData.MarkAsUnhandledError();
					contextData.SetSubmissionMethod("UnobservedTaskException");
					args.Exception.ToExceptionless(contextData, client).Submit();
				};
			}
			try
			{
				TaskScheduler.UnobservedTaskException -= _onTaskSchedulerOnUnobservedTaskException;
				TaskScheduler.UnobservedTaskException += _onTaskSchedulerOnUnobservedTaskException;
			}
			catch (Exception exception)
			{
				client.Configuration.Resolver.GetLog().Error(typeof(ExceptionlessClientExtensions), exception, "An error occurred while wiring up to the unobserved task exception event.");
			}
		}

		public static void UnregisterTaskSchedulerUnobservedTaskExceptionHandler(this ExceptionlessClient client)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			if (_onTaskSchedulerOnUnobservedTaskException != null)
			{
				TaskScheduler.UnobservedTaskException -= _onTaskSchedulerOnUnobservedTaskException;
				_onTaskSchedulerOnUnobservedTaskException = null;
			}
		}
	}
}
