namespace behaviac;

public class ValueConverter<T>
{
	public static bool Convert(string valueStr, out T result)
	{
		result = (T)StringUtils.FromString(typeof(T), valueStr, bStrIsArrayType: false);
		return true;
	}
}
