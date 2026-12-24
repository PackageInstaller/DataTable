namespace Exceptionless
{
	public static class ExceptionlessLoggerExtensions
	{
		public static Exceptionless.Logging.LogLevel ToLogLevel(this Microsoft.Extensions.Logging.LogLevel level)
		{
			switch (level)
			{
			case Microsoft.Extensions.Logging.LogLevel.Trace:
				return Exceptionless.Logging.LogLevel.Trace;
			case Microsoft.Extensions.Logging.LogLevel.Debug:
				return Exceptionless.Logging.LogLevel.Debug;
			case Microsoft.Extensions.Logging.LogLevel.Information:
				return Exceptionless.Logging.LogLevel.Info;
			case Microsoft.Extensions.Logging.LogLevel.Warning:
				return Exceptionless.Logging.LogLevel.Warn;
			case Microsoft.Extensions.Logging.LogLevel.Error:
				return Exceptionless.Logging.LogLevel.Error;
			case Microsoft.Extensions.Logging.LogLevel.Critical:
				return Exceptionless.Logging.LogLevel.Fatal;
			default:
				_ = 6;
				return Exceptionless.Logging.LogLevel.Off;
			}
		}

		public static ILoggingBuilder AddExceptionless(this ILoggingBuilder builder, ExceptionlessClient client)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			builder.AddProvider(new ExceptionlessLoggerProvider(client));
			return builder;
		}

		public static ILoggingBuilder AddExceptionless(this ILoggingBuilder builder)
		{
			builder.Services.AddSingleton((Func<IServiceProvider, ILoggerProvider>)((IServiceProvider sp) => new ExceptionlessLoggerProvider(sp.GetService<ExceptionlessClient>() ?? ExceptionlessClient.Default)));
			return builder;
		}

		public static ILoggingBuilder AddExceptionless(this ILoggingBuilder builder, string apiKey, string serverUrl = null)
		{
			if (string.IsNullOrEmpty(apiKey) && string.IsNullOrEmpty(serverUrl))
			{
				return builder.AddExceptionless();
			}
			builder.AddProvider(new ExceptionlessLoggerProvider((ExceptionlessConfiguration config) =>
			{
				if (!string.IsNullOrEmpty(apiKey) && apiKey != "API_KEY_HERE")
				{
					config.ApiKey = apiKey;
				}
				if (!string.IsNullOrEmpty(serverUrl))
				{
					config.ServerUrl = serverUrl;
				}
				config.UseInMemoryStorage();
			}));
			return builder;
		}

		public static ILoggingBuilder AddExceptionless(this ILoggingBuilder builder, Action<ExceptionlessConfiguration> configure)
		{
			builder.AddProvider(new ExceptionlessLoggerProvider(configure));
			return builder;
		}

		[Obsolete("Use ExceptionlessLoggerExtensions.AddExceptionless(ILoggingBuilder,ExceptionlessClient) instead.")]
		public static ILoggerFactory AddExceptionless(this ILoggerFactory factory, ExceptionlessClient client = null)
		{
			factory.AddProvider(new ExceptionlessLoggerProvider(client ?? ExceptionlessClient.Default));
			return factory;
		}

		[Obsolete("Use ExceptionlessLoggerExtensions.AddExceptionless(ILoggingBuilder,string,string) instead.")]
		public static ILoggerFactory AddExceptionless(this ILoggerFactory factory, string apiKey, string serverUrl = null)
		{
			if (string.IsNullOrEmpty(apiKey) && string.IsNullOrEmpty(serverUrl))
			{
				return factory.AddExceptionless();
			}
			factory.AddProvider(new ExceptionlessLoggerProvider((ExceptionlessConfiguration config) =>
			{
				if (!string.IsNullOrEmpty(apiKey) && apiKey != "API_KEY_HERE")
				{
					config.ApiKey = apiKey;
				}
				if (!string.IsNullOrEmpty(serverUrl))
				{
					config.ServerUrl = serverUrl;
				}
				config.UseInMemoryStorage();
			}));
			return factory;
		}

		[Obsolete("Use ExceptionlessLoggerExtensions.AddExceptionless(ILoggingBuilder,Action<ExceptionlessConfiguration>) instead.")]
		public static ILoggerFactory AddExceptionless(this ILoggerFactory factory, Action<ExceptionlessConfiguration> configure)
		{
			factory.AddProvider(new ExceptionlessLoggerProvider(configure));
			return factory;
		}
	}
}
