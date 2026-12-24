namespace GCloud.MSDK
{
	public class JsonInfo
	{
		private static readonly Dictionary<Type, LinkedList<PropertyInfo>> JsonFields = new Dictionary<Type, LinkedList<PropertyInfo>>();

		private static readonly Dictionary<Type, ConstructorInfo> Constructors = new Dictionary<Type, ConstructorInfo>();

		public static LinkedList<PropertyInfo> GetInfo(object target)
		{
			Type type = target.GetType();
			if (!typeof(JsonSerializable).IsAssignableFrom(type))
			{
				return new LinkedList<PropertyInfo>();
			}
			if (JsonFields.ContainsKey(type))
			{
				return JsonFields[type];
			}
			LinkedList<PropertyInfo> linkedList = new LinkedList<PropertyInfo>();
			PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
			foreach (PropertyInfo propertyInfo in properties)
			{
				if (propertyInfo.CanRead && propertyInfo.CanWrite)
				{
					object[] customAttributes = propertyInfo.GetCustomAttributes(typeof(JsonProp), inherit: true);
					if (customAttributes != null && customAttributes.Length >= 1)
					{
						linkedList.AddLast(new LinkedListNode<PropertyInfo>(propertyInfo));
					}
				}
			}
			JsonFields[type] = linkedList;
			return linkedList;
		}

		public static object InstantiateType(Type type, object value)
		{
			if (!typeof(JsonSerializable).IsAssignableFrom(type))
			{
				return null;
			}
			if (Constructors.ContainsKey(type))
			{
				return Constructors[type].Invoke(new object[1] { value });
			}
			ConstructorInfo constructor = type.GetConstructor(new Type[1] { typeof(object) });
			if (constructor == null)
			{
				return null;
			}
			Constructors[type] = constructor;
			return constructor.Invoke(new object[1] { value });
		}
	}
}
