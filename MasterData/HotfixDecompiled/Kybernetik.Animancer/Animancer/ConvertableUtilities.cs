namespace Animancer
{
	public static class ConvertableUtilities
	{
		public static readonly Dictionary<Type, Func<object, Type, object>> CustomConverters;

		public static T ConvertOrThrow<T>(object original)
		{
			if (TryConvert<T>(original, out var converted))
			{
				return converted;
			}
			throw new ArgumentException("Unable to convert '" + AnimancerUtilities.ToStringOrNull(original) + "' to '" + typeof(T).GetNameCS() + "'.");
		}

		public static T ConvertOrDefault<T>(object original)
		{
			TryConvert<T>(original, out var converted);
			return converted;
		}

		public static bool TryConvert<T>(object original, out T converted)
		{
			if (original == null)
			{
				converted = default;
				return converted == null;
			}
			if (original is T val)
			{
				converted = val;
				return true;
			}
			if (original is IConvertable<T> convertable)
			{
				converted = convertable.Convert();
				return true;
			}
			if (CustomConverters.TryGetValue(original.GetType(), out var value))
			{
				converted = (T)value(original, typeof(T));
				return converted != null;
			}
			converted = default;
			return false;
		}

		static ConvertableUtilities()
		{
			CustomConverters = new Dictionary<Type, Func<object, Type, object>>();
			CustomConverters.Add(typeof(GameObject), TryGetComponent);
		}

		private static object TryGetComponent(object original, Type type)
		{
			if (original is GameObject gameObject && gameObject.TryGetComponent(type, out var component))
			{
				return component;
			}
			return null;
		}
	}
}
