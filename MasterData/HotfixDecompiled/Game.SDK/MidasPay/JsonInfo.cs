namespace MidasPay
{
	public class JsonInfo
	{
		private static Dictionary<Type, LinkedList<FieldInfo>> jsonFields = new Dictionary<Type, LinkedList<FieldInfo>>();

		private static Dictionary<Type, ConstructorInfo> constructors = new Dictionary<Type, ConstructorInfo>();

		public static LinkedList<FieldInfo> GetInfo(object target)
		{
			Type type = target.GetType();
			if (!typeof(JsonSerializable).IsAssignableFrom(type))
			{
				return new LinkedList<FieldInfo>();
			}
			if (jsonFields.ContainsKey(type))
			{
				return jsonFields[type];
			}
			LinkedList<FieldInfo> linkedList = new LinkedList<FieldInfo>();
			FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public);
			foreach (FieldInfo fieldInfo in fields)
			{
				if (fieldInfo.IsPublic)
				{
					object[] customAttributes = fieldInfo.GetCustomAttributes(typeof(JsonProp), inherit: true);
					if (customAttributes != null && customAttributes.Length >= 1)
					{
						linkedList.AddLast(new LinkedListNode<FieldInfo>(fieldInfo));
					}
				}
			}
			jsonFields[type] = linkedList;
			return linkedList;
		}

		public static object InstantiateType(Type type, object value)
		{
			if (!typeof(JsonSerializable).IsAssignableFrom(type))
			{
				return null;
			}
			if (constructors.ContainsKey(type))
			{
				return constructors[type].Invoke(new object[1] { value });
			}
			ConstructorInfo constructor = type.GetConstructor(new Type[1] { typeof(object) });
			if (constructor == null)
			{
				return null;
			}
			constructors[type] = constructor;
			return constructor.Invoke(new object[1] { value });
		}
	}
}
