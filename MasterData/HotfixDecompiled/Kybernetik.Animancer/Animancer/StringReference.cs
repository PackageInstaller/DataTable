namespace Animancer
{
	public class StringReference : IComparable<StringReference>, IConvertable<string>
	{
		public readonly string String;

		private static readonly Dictionary<string, StringReference> StringToReference = new Dictionary<string, StringReference>(256);

		public static StringReference Get(string value)
		{
			if (value == null)
			{
				return null;
			}
			if (!StringToReference.TryGetValue(value, out var value2))
			{
				StringToReference.Add(value, value2 = new StringReference(value));
			}
			return value2;
		}

		public static StringReference[] Get(params string[] strings)
		{
			if (strings == null)
			{
				return null;
			}
			if (strings.Length == 0)
			{
				return Array.Empty<StringReference>();
			}
			StringReference[] array = new StringReference[strings.Length];
			for (int i = 0; i < strings.Length; i++)
			{
				array[i] = strings[i];
			}
			return array;
		}

		public static bool TryGet(string value, out StringReference reference)
		{
			if (value != null && StringToReference.TryGetValue(value, out reference))
			{
				return true;
			}
			reference = null;
			return false;
		}

		[MethodImpl((MethodImplOptions)256)]
		private StringReference(string value)
		{
			String = value;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static implicit operator StringReference(string value)
		{
			return Get(value);
		}

		internal static StringReference Unique(string value)
		{
			return new StringReference(value);
		}

		[MethodImpl((MethodImplOptions)256)]
		public override string ToString()
		{
			return String;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static implicit operator string(StringReference value)
		{
			return value?.String;
		}

		string IConvertable<string>.Convert()
		{
			return String;
		}

		[MethodImpl((MethodImplOptions)256)]
		public int CompareTo(StringReference other)
		{
			return String.CompareTo(other?.String);
		}
	}
}
