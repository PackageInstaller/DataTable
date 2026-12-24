namespace ZLogger
{
	public static class ZLoggerExlessExtensions
	{
		[IDTag(0)]
		public static ILoggingBuilder AddZLoggerExceptionless(this ILoggingBuilder builder)
		{
			if (WrappersManagerImpl.IsPatched(0))
			{
				return WrappersManagerImpl.GetPatch(0).__Gen_Wrap_1(builder);
			}
			builder.AddConfiguration();
			builder.Services.TryAddEnumerable(ServiceDescriptor.Singleton<ILoggerProvider, ZLoggerExceptionlessLoggerProvider>((IServiceProvider x) => new ZLoggerExceptionlessLoggerProvider(x.GetService<IOptions<ZLoggerOptions>>())));
			LoggerProviderOptions.RegisterProviderOptions<ZLoggerOptions, ZLoggerExceptionlessLoggerProvider>(builder.Services);
			return builder;
		}

		[IDTag(1)]
		public static ILoggingBuilder AddZLoggerExceptionless(this ILoggingBuilder builder, Action<ZLoggerOptions> configure)
		{
			if (WrappersManagerImpl.IsPatched(4))
			{
				return WrappersManagerImpl.GetPatch(4).__Gen_Wrap_2(builder, configure);
			}
			if (configure == null)
			{
				throw new System.ArgumentNullException("configure");
			}
			builder.AddZLoggerExceptionless();
			builder.Services.Configure(configure);
			return builder;
		}
	}
}
