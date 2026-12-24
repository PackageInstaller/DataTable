namespace COSXML.Utils
{
	public static class EnumUtils
	{
		public static string GetValue(Enum value)
		{
			string text = value.ToString();
			object[] customAttributes = value.GetType().GetField(text).GetCustomAttributes(typeof(CosValueAttribute), inherit: false);
			if (customAttributes == null || customAttributes.Length == 0)
			{
				return text;
			}
			return ((CosValueAttribute)customAttributes[0]).Value;
		}
	}
}
