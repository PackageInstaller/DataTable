namespace Bright.Common
{
	public static class StringUtil
	{
		public static string ToStr(object o)
		{
			return ToStr(o, new StringBuilder());
		}

		public static string ToStr(object o, StringBuilder sb)
		{
			FieldInfo[] fields = o.GetType().GetFields();
			foreach (FieldInfo fieldInfo in fields)
			{
				sb.Append($"{fieldInfo.Name} = {fieldInfo.GetValue(o)},");
			}
			PropertyInfo[] properties = o.GetType().GetProperties();
			foreach (PropertyInfo propertyInfo in properties)
			{
				sb.Append($"{propertyInfo.Name} = {propertyInfo.GetValue(o)},");
			}
			return sb.ToString();
		}

		public static string ArrayToString<T>(T[] arr)
		{
			return "[" + string.Join(",", arr) + "]";
		}

		public static string CollectionToString<T>(IEnumerable<T> arr)
		{
			return "[" + ((arr == null) ? "" : string.Join(",", arr)) + "]";
		}

		public static string CollectionToString<TK, TV>(IDictionary<TK, TV> dic)
		{
			StringBuilder stringBuilder = new StringBuilder(123);
			foreach (KeyValuePair<TK, TV> item in dic)
			{
				stringBuilder.Append(item.Key).Append(':');
				stringBuilder.Append(item.Value).Append(',');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}
	}
}
