namespace Exceptionless.Dependency
{
	public class DependencyResolver
	{
		private static readonly Lazy<IDependencyResolver> _defaultResolver = new Lazy<IDependencyResolver>(CreateDefault);

		private static IDependencyResolver _resolver;

		public static IDependencyResolver Default
		{
			get
			{
				return _resolver ?? _defaultResolver.Value;
			}
			set
			{
				_resolver = value;
			}
		}

		public static IDependencyResolver CreateDefault()
		{
			DefaultDependencyResolver defaultDependencyResolver = new DefaultDependencyResolver();
			RegisterDefaultServices(defaultDependencyResolver);
			return defaultDependencyResolver;
		}

		public static void RegisterDefaultServices(IDependencyResolver resolver)
		{
			resolver.Register(resolver);
			Lazy<IObjectStorage> fileStorage = new Lazy<IObjectStorage>(() => resolver.Resolve<InMemoryObjectStorage>());
			resolver.Register(typeof(IObjectStorage), () => fileStorage.Value);
			Lazy<IExceptionlessLog> exceptionlessLog = new Lazy<IExceptionlessLog>(() => resolver.Resolve<NullExceptionlessLog>());
			resolver.Register(typeof(IExceptionlessLog), () => exceptionlessLog.Value);
			Lazy<IJsonSerializer> jsonSerializer = new Lazy<IJsonSerializer>(() => resolver.Resolve<DefaultJsonSerializer>());
			resolver.Register(typeof(IJsonSerializer), () => jsonSerializer.Value);
			Lazy<IStorageSerializer> storageSerializer = new Lazy<IStorageSerializer>(() => resolver.Resolve<DefaultJsonSerializer>());
			resolver.Register(typeof(IStorageSerializer), () => storageSerializer.Value);
			Lazy<IEventQueue> eventQueue = new Lazy<IEventQueue>(() => resolver.Resolve<DefaultEventQueue>());
			resolver.Register(typeof(IEventQueue), () => eventQueue.Value);
			Lazy<ISubmissionClient> submissionClient = new Lazy<ISubmissionClient>(() => resolver.Resolve<DefaultSubmissionClient>());
			resolver.Register(typeof(ISubmissionClient), () => submissionClient.Value);
			Lazy<IEnvironmentInfoCollector> environmentInfoCollector = new Lazy<IEnvironmentInfoCollector>(() => resolver.Resolve<DefaultEnvironmentInfoCollector>());
			resolver.Register(typeof(IEnvironmentInfoCollector), () => environmentInfoCollector.Value);
			Lazy<ILastReferenceIdManager> lastClientIdManager = new Lazy<ILastReferenceIdManager>(() => resolver.Resolve<DefaultLastReferenceIdManager>());
			resolver.Register(typeof(ILastReferenceIdManager), () => lastClientIdManager.Value);
			Lazy<PersistedDictionary> persistedClientData = new Lazy<PersistedDictionary>(() => new PersistedDictionary("client-data.json", resolver.Resolve<IObjectStorage>(), resolver.Resolve<IJsonSerializer>()));
			resolver.Register(typeof(PersistedDictionary), () => persistedClientData.Value);
		}
	}
}
