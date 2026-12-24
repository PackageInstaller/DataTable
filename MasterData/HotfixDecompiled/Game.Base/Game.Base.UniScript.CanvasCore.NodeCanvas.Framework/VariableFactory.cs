namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	public static class VariableFactory
	{
		private static readonly Dictionary<Type, Func<Variable>> _genericCache = new Dictionary<Type, Func<Variable>>(32);

		private static readonly Dictionary<Type, ConstructorInfo> _ctorCache = new Dictionary<Type, ConstructorInfo>(32);

		public static Variable Create<T>()
		{
			if (typeof(T).IsDefined(typeof(MemoryPackableAttribute), (byte)ExprUtility.Multiply((-1691519837), (0)) != 0) || MemoryPackFormatterProvider.IsRegistered<T>())
			{
				return new MemoryPackableVariable<T>();
			}
			return new NonMemoryPackableVariable<T>();
		}

		public static Variable Create(Type type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0161;
			IL_0161:
			num = 2;
			goto IL_000b;
			IL_000b:
			Func<Variable> value2 = default;
			ConstructorInfo value = default;
			Dictionary<Type, ConstructorInfo> dictionary2 = default;
			Type type3 = default;
			ConstructorInfo constructorInfo2 = default;
			while (true)
			{
				Dictionary<Type, ConstructorInfo> dictionary;
				Type type2;
				ConstructorInfo constructorInfo;
				switch (num)
				{
				case 2:
					num = (_genericCache.TryGetValue(type, out value2) ? 6 : 5);
					continue;
				case 0:
				{
					Type typeFromHandle = typeof(Variable<>);
					Type[] array = new Type[1];
					array[0] = type;
					value = typeFromHandle.MakeGenericType(array).GetConstructor(Type.EmptyTypes);
					num = ((value == null) ? 4 : 9);
					continue;
				}
				case 7:
					dictionary2[type3] = constructorInfo2;
					goto IL_00cc;
				case 5:
					if (!_ctorCache.TryGetValue(type, out value))
					{
						num = 0;
						continue;
					}
					goto IL_00cc;
				case 8:
					dictionary = dictionary2;
					type2 = type3;
					constructorInfo = constructorInfo2;
					TraceRt.WS((350979065));
					goto IL_0185;
				case 6:
					return value2();
				case 9:
					dictionary = _ctorCache;
					type2 = type;
					constructorInfo = value;
					if (TraceRt.On)
					{
						constructorInfo2 = constructorInfo;
						type3 = type2;
						dictionary2 = dictionary;
						num = 8;
						continue;
					}
					goto IL_0185;
				case 4:
					throw new Exception($"Variable<{type}> 缺少无参构造");
				case 3:
					{
						return (Variable)value.Invoke(null);
					}
					IL_0185:
					constructorInfo2 = constructorInfo;
					type3 = type2;
					dictionary2 = dictionary;
					num = 7;
					continue;
					IL_00cc:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((485573131));
			goto IL_0161;
		}

		public static void Register<T>()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((113398603));
			}
			Type typeFromHandle = typeof(T);
			if (_genericCache.ContainsKey(typeFromHandle))
			{
				return;
			}
			if (typeof(T).IsDefined(typeof(MemoryPackableAttribute), (byte)ExprUtility.Multiply((-1691519837), (0)) != 0) || MemoryPackFormatterProvider.IsRegistered<T>())
			{
				Dictionary<Type, Func<Variable>> genericCache = _genericCache;
				Func<Variable> value = () => new MemoryPackableVariable<T>();
				if (TraceRt.On)
				{
					TraceRt.WS((346080764));
				}
				genericCache[typeFromHandle] = value;
			}
			else
			{
				Dictionary<Type, Func<Variable>> genericCache2 = _genericCache;
				Func<Variable> value2 = () => new NonMemoryPackableVariable<T>();
				if (TraceRt.On)
				{
					TraceRt.WS((161069192));
				}
				genericCache2[typeFromHandle] = value2;
			}
		}

		public static void Register(Type type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0056;
			IL_0056:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!_genericCache.ContainsKey(type))
					{
						goto IL_0045;
					}
					return;
				case 1:
				{
					MethodInfo method = typeof(VariableFactory).GetMethod("RegisterGeneric", (BindingFlags)56);
					Type[] array = new Type[1];
					array[ExprUtility.Multiply((-1691519837), (0))] = type;
					method.MakeGenericMethod(array).Invoke(null, null);
					return;
				}
				}
				break;
				IL_0045:
				num = 1;
			}
			TraceRt.E0((401416372));
			goto IL_0056;
		}

		private static void RegisterGeneric<T>()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((291439258));
			}
			Register<T>();
		}
	}
}
