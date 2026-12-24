namespace GCloud
{
	public class BasicClassTypeUtil
	{
		public static object CreateObject<T>()
		{
			return CreateObject(typeof(T));
		}

		public static object CreateObject(Type type)
		{
			try
			{
				if (type.ToString() == "System.String")
				{
					return "";
				}
				return Activator.CreateInstance(type);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public static object CreateListItem(Type typeList)
		{
			Type[] genericArguments = typeList.GetGenericArguments();
			if (genericArguments == null || genericArguments.Length == 0)
			{
				return null;
			}
			return CreateObject(genericArguments[0]);
		}
	}
}
