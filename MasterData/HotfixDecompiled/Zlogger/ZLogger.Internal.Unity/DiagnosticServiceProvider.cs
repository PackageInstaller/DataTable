namespace ZLogger.Internal.Unity
{
	internal class DiagnosticServiceProvider : IServiceProvider, IDisposable
	{
		private class ServiceItem
		{
			public readonly ServiceDescriptor descriptor;

			public object Item;

			public Dictionary<Type, object> ItemPerGenerics;

			private bool isGenericType;

			public ServiceItem(ServiceDescriptor descriptor)
			{
				this.descriptor = descriptor;
				isGenericType = descriptor.ServiceType.IsGenericType && !descriptor.ServiceType.IsConstructedGenericType;
				if (isGenericType)
				{
					ItemPerGenerics = new Dictionary<Type, object>();
				}
			}

			public object Instantiate(DiagnosticServiceProvider provider, Type genericsElementType)
			{
				if (descriptor.Lifetime == ServiceLifetime.Singleton)
				{
					if (isGenericType && genericsElementType != null)
					{
						if (ItemPerGenerics.TryGetValue(genericsElementType, out var value))
						{
							return value;
						}
					}
					else if (Item != null)
					{
						return Item;
					}
				}
				lock (this)
				{
					object obj;
					if (descriptor.ImplementationFactory != null)
					{
						obj = descriptor.ImplementationFactory(provider);
					}
					else
					{
						Type type = descriptor.ImplementationType;
						if (isGenericType && genericsElementType != null)
						{
							type = type.MakeGenericType(genericsElementType);
						}
						var (constructorInfo, parameters) = SelectConstructor(type, genericsElementType, provider);
						if (constructorInfo == null)
						{
							throw new InvalidOperationException("IL2CPP issue, ctor is null. Type:" + type);
						}
						obj = constructorInfo.Invoke(parameters);
					}
					if (descriptor.Lifetime == ServiceLifetime.Singleton)
					{
						if (isGenericType && genericsElementType != null)
						{
							ItemPerGenerics[genericsElementType] = obj;
						}
						else
						{
							Item = obj;
						}
						return obj;
					}
					return obj;
				}
			}

			private (ConstructorInfo, object[]) SelectConstructor(Type implType, Type genericsElementType, DiagnosticServiceProvider provider)
			{
				IOrderedEnumerable<ConstructorInfo> orderedEnumerable = from x in implType.GetConstructors()
					orderby x.GetParameters().Length descending
					select x;
				ConstructorInfo constructorInfo = null;
				object[] array = null;
				foreach (ConstructorInfo item in orderedEnumerable)
				{
					constructorInfo = item;
					array = (from x in constructorInfo.GetParameters()
						select provider.GetServiceCore1(x.ParameterType, genericsElementType)).ToArray();
					if (!array.Any((object x) => x == null))
					{
						break;
					}
				}
				return (constructorInfo, array);
			}
		}

		private readonly Dictionary<Type, List<ServiceItem>> items;

		public DiagnosticServiceProvider(IServiceCollection services)
		{
			items = new Dictionary<Type, List<ServiceItem>>();
			foreach (ServiceDescriptor service in services)
			{
				if (!items.TryGetValue(service.ServiceType, out var value))
				{
					value = new List<ServiceItem>();
					items.Add(service.ServiceType, value);
				}
				ServiceItem item = new ServiceItem(service)
				{
					Item = service.ImplementationInstance
				};
				value.Add(item);
			}
		}

		public void Dispose()
		{
			foreach (KeyValuePair<Type, List<ServiceItem>> item in items)
			{
				foreach (ServiceItem item2 in item.Value)
				{
					_ = item2;
					if (items is IDisposable disposable)
					{
						disposable.Dispose();
					}
				}
			}
		}

		private static bool IsEnumerable(Type type)
		{
			if (type.IsGenericType)
			{
				type = type.GetGenericTypeDefinition();
				if (type == typeof(IEnumerable<>))
				{
					return true;
				}
			}
			return false;
		}

		public object GetService(Type serviceType)
		{
			return GetServiceCore1(serviceType, null);
		}

		public object GetServiceCore1(Type serviceType, Type genericsType)
		{
			UnityEngine.Debug.Log("GetService:" + serviceType?.ToString() + ", genericsType?" + genericsType);
			List<ServiceItem> value = null;
			if ((!(genericsType != null) || !serviceType.IsGenericTypeDefinition || !items.TryGetValue(serviceType.MakeGenericType(genericsType), out value)) && !items.TryGetValue(serviceType, out value))
			{
				if (IsEnumerable(serviceType))
				{
					Type serviceType2 = serviceType.GetGenericArguments()[0];
					return GetServiceCore2(serviceType2, genericsType);
				}
				Type genericsType2 = genericsType;
				if (serviceType.IsConstructedGenericType)
				{
					Type type = serviceType.GetGenericArguments()[0];
					if (type.IsGenericParameter && type.IsConstructedGenericType)
					{
						genericsType2 = type;
					}
					else if (!type.IsGenericType && !type.IsGenericParameter)
					{
						genericsType2 = type;
					}
				}
				if (serviceType.IsGenericType)
				{
					Type genericTypeDefinition = serviceType.GetGenericTypeDefinition();
					if (serviceType == genericTypeDefinition)
					{
						LogNullReturn(serviceType);
						return null;
					}
					return GetServiceCore1(serviceType.GetGenericTypeDefinition(), genericsType2);
				}
				LogNullReturn(serviceType);
				return null;
			}
			return value.Last().Instantiate(this, genericsType);
		}

		public object GetServiceCore2(Type serviceType, Type genericsType)
		{
			UnityEngine.Debug.Log("GetService2:" + serviceType?.ToString() + ", genericsType?" + genericsType);
			List<ServiceItem> value = null;
			if (genericsType != null && serviceType.IsGenericTypeDefinition)
			{
				Type type = serviceType.MakeGenericType(genericsType);
				if (type == null)
				{
					throw new InvalidOperationException("Can't create type by MakeGenericType:" + serviceType?.ToString() + " <" + genericsType?.ToString() + ">");
				}
				if (items.TryGetValue(type, out value))
				{
					goto IL_0248;
				}
			}
			if (!items.TryGetValue(serviceType, out value))
			{
				if (IsEnumerable(serviceType))
				{
					Type serviceType2 = serviceType.GetGenericArguments()[0];
					return GetServiceCore2(serviceType2, genericsType);
				}
				Type genericsType2 = genericsType;
				if (serviceType.IsConstructedGenericType)
				{
					Type type2 = serviceType.GetGenericArguments()[0];
					if (type2.IsGenericParameter && type2.IsConstructedGenericType)
					{
						genericsType2 = type2;
					}
					else if (!type2.IsGenericType && !type2.IsGenericParameter)
					{
						genericsType2 = type2;
					}
				}
				if (serviceType.IsGenericType && serviceType == serviceType.GetGenericTypeDefinition())
				{
					throw new InvalidOperationException("Can not get service from: " + serviceType);
				}
				if (serviceType.IsGenericType)
				{
					Type genericTypeDefinition = serviceType.GetGenericTypeDefinition();
					if (serviceType == genericTypeDefinition)
					{
						throw new InvalidOperationException("Can not get service from: " + serviceType);
					}
					object serviceCore = GetServiceCore1(serviceType.GetGenericTypeDefinition(), genericsType2);
					if (serviceCore == null)
					{
						Type type3;
						if (genericsType != null && serviceType.IsGenericTypeDefinition)
						{
							type3 = serviceType.MakeGenericType(genericsType);
							if (type3 == null)
							{
								throw new InvalidOperationException("Can't create type by MakeGenericType:" + serviceType?.ToString() + " <" + genericsType?.ToString() + ">");
							}
						}
						else
						{
							type3 = serviceType;
						}
						return Array.CreateInstance(type3, 0);
					}
					Array array = Array.CreateInstance(serviceCore.GetType(), 1);
					array.SetValue(serviceCore, 0);
					return array;
				}
				return Array.CreateInstance(serviceType, 0);
			}
			goto IL_0248;
			IL_0248:
			Type type4;
			if (genericsType != null && serviceType.IsGenericTypeDefinition)
			{
				type4 = serviceType.MakeGenericType(genericsType);
				if (type4 == null)
				{
					throw new InvalidOperationException("Can't create type by MakeGenericType:" + serviceType?.ToString() + " <" + genericsType?.ToString() + ">");
				}
			}
			else
			{
				type4 = serviceType;
			}
			Array array2 = Array.CreateInstance(type4, value.Count);
			if (array2 == null)
			{
				throw new InvalidOperationException("Can't create array: " + type4?.ToString() + "[]");
			}
			for (int i = 0; i < value.Count; i++)
			{
				array2.SetValue(value[i].Instantiate(this, genericsType), i);
			}
			return array2;
		}

		private static void LogNullReturn(Type serviceType)
		{
			UnityEngine.Debug.Log("DI can't find type:" + serviceType);
		}
	}
}
