namespace Game.Base.Serialize
{
	public class MemoryPackInitializer
	{
		public static void RegisterInitialFormatters()
		{
			MemoryPackInitializer.EnsureFpFormatterRegistered();
			MemoryPackInitializer.RegisterCollectionFormatters<FP>();
			MemoryPackInitializer.Register<TSVector2>();
			MemoryPackInitializer.Register<TSVector>();
			MemoryPackInitializer.Register<TSVector4>();
			MemoryPackInitializer.Register<TSQuaternion>();
		}

		public static void EnsureFpFormatterRegistered()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<FP>())
					{
						break;
					}
					return;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<FP>)(new UnmanagedFormatter<FP>()));
					return;
				}
				num = 1;
			}
		}

		private static void Register<T>() where T : unmanaged
		{
			MemoryPackFormatterProvider.Register(new UnmanagedFormatter<T>());
			RegisterCollectionFormatters<T>();
		}

		private static void RegisterCollectionFormatters<T>() where T : unmanaged
		{
			MemoryPackFormatterProvider.Register(new UnmanagedArrayFormatter<T>());
			MemoryPackFormatterProvider.Register(new ListFormatter<T>());
			MemoryPackFormatterProvider.Register(new NullableFormatter<T>());
		}
	}
}
