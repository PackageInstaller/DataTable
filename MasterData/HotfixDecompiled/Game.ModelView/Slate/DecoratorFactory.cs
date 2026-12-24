namespace Slate
{
	public static class DecoratorFactory
	{
		private static Dictionary<System.Type, System.Type> decoratorsTypeMap = new Dictionary<System.Type, System.Type>();

		private static Dictionary<object, IDecorator> decoratorsInstanceMap = new Dictionary<object, IDecorator>();

		public static T Decorator<T>(this object target) where T : IDecorator
		{
			return GetDecorator<T>(target);
		}

		public static T GetDecorator<T>(object target) where T : IDecorator
		{
			if (target == null)
			{
				return default;
			}
			IDecorator value = null;
			if (decoratorsInstanceMap.TryGetValue(target, out value))
			{
				((IDecorator)(value)).Target = (target);
				return (T)value;
			}
			value = CreateDecorator<T>(target.GetType());
			if (value != null)
			{
				((IDecorator)(value)).Target = (target);
			}
			IDecorator decorator = (decoratorsInstanceMap[target] = value);
			return (T)decorator;
		}

		private static T CreateDecorator<T>(System.Type targetType) where T : IDecorator
		{
			System.Type value = null;
			if (!decoratorsTypeMap.TryGetValue(targetType, out value))
			{
				System.Type type2 = null;
				System.Type type3 = null;
				System.Type[] array = Slate.ReflectionTools.GetImplementationsOf((System.Type)(typeof(T)));
				for (int num = ExprUtility.Multiply((-1691519837), (0)); num < array.Length; num = ExprUtility.Add((num), (1)))
				{
					System.Type type4 = array[num];
					DecoratorAttribute decoratorAttribute = Slate.ReflectionTools.RTGetAttribute<Slate.DecoratorAttribute>((System.Type)(type4), (((byte)(1))) != 0);
					if (decoratorAttribute == null)
					{
						UnityEngine.Debug.LogWarning(($"Decorator type '{type4.Name}' does not has a Decorator Attribute."));
					}
					else
					{
						if (decoratorAttribute.targetType == targetType)
						{
							type2 = type4;
						}
						if (Slate.ReflectionTools.RTIsAssignableFrom((System.Type)(decoratorAttribute.targetType), (System.Type)(targetType)))
						{
							type3 = type4;
						}
					}
				}
				value = ((type2 != null) ? type2 : type3);
				decoratorsTypeMap[targetType] = value;
			}
			if (value == null)
			{
				UnityEngine.Debug.LogError(($"No '{typeof(T)}' Decorator type found for target type '{targetType}'."));
				return default;
			}
			if (value.IsGenericTypeDefinition)
			{
				System.Type type5 = value;
				System.Type[] array2 = new System.Type[1];
				array2[0] = targetType;
				value = type5.MakeGenericType(array2);
			}
			if (Slate.ReflectionTools.RTIsSubclassOf((System.Type)(value), (System.Type)(typeof(ScriptableObject))))
			{
				return (T)(object)ScriptableObject.CreateInstance((System.Type)(value));
			}
			return (T)Activator.CreateInstance(value);
		}
	}
}
