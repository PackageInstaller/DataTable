namespace Animancer
{
	public static class StringReferenceExtensions
	{
		public static bool IsNullOrEmpty(this StringReference reference)
		{
			if (reference != null)
			{
				return reference.String.Length == 0;
			}
			return true;
		}

		public static bool EqualsWhereEmptyIsNull(this StringReference reference, StringReference other)
		{
			if (reference == other)
			{
				return true;
			}
			if (reference == null)
			{
				return other.String.Length == 0;
			}
			if (reference.String.Length == 0)
			{
				return other == null;
			}
			return false;
		}

		public static string[] ToStrings(this StringReference[] references)
		{
			if (references == null)
			{
				return null;
			}
			if (references.Length == 0)
			{
				return Array.Empty<string>();
			}
			string[] array = new string[references.Length];
			for (int i = 0; i < references.Length; i++)
			{
				array[i] = references[i];
			}
			return array;
		}
	}
}
