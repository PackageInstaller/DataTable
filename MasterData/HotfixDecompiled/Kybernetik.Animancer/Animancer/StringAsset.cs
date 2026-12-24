namespace Animancer
{
	[CreateAssetMenu(menuName = "Animancer/String Asset", order = 412)]
	public class StringAsset : ScriptableObject, IComparable<StringAsset>, IConvertable<StringReference>, IConvertable<string>, IEquatable<StringAsset>, IEquatable<StringReference>, IEquatable<string>, IHasKey
	{
		private StringReference _Name;

		public StringReference Name
		{
			get
			{
				return _Name ?? (_Name = name);
			}
			set
			{
				string text = (name = value);
				_Name = text;
			}
		}

		public object Key => Name;

		[MethodImpl((MethodImplOptions)256)]
		public static int Compare(StringAsset a, StringAsset b)
		{
			if (!(a == b))
			{
				if (!a)
				{
					return -1;
				}
				return a.CompareTo(b);
			}
			return 0;
		}

		[MethodImpl((MethodImplOptions)256)]
		public int CompareTo(StringAsset other)
		{
			if (!other)
			{
				return 1;
			}
			return Name.String.CompareTo(other.Name.String);
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Equals(StringAsset other)
		{
			if ((object)other != null)
			{
				return Name == other.Name;
			}
			return false;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Equals(StringReference other)
		{
			return Name == other;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Equals(string value)
		{
			return Name.String == value;
		}

		[MethodImpl((MethodImplOptions)256)]
		public override bool Equals(object other)
		{
			if (other is StringAsset other2)
			{
				return Equals(other2);
			}
			if (other is StringReference other3)
			{
				return Equals(other3);
			}
			if (other is string value)
			{
				return Equals(value);
			}
			return false;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool operator ==(StringAsset a, StringAsset b)
		{
			return a?.Equals(b) ?? ((object)b == null);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool operator !=(StringAsset a, StringAsset b)
		{
			if ((object)a != null)
			{
				return !a.Equals(b);
			}
			return (object)b != null;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool operator ==(StringAsset a, StringReference b)
		{
			return a?.Name == b;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool operator !=(StringAsset a, StringReference b)
		{
			return a?.Name != b;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool operator ==(StringReference a, StringAsset b)
		{
			return a == b?.Name;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool operator !=(StringReference a, StringAsset b)
		{
			return a != b?.Name;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool operator ==(StringAsset a, string b)
		{
			return a?.Name.String == b;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool operator !=(StringAsset a, string b)
		{
			return a?.Name.String != b;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool operator ==(string a, StringAsset b)
		{
			return b?.Name.String == a;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool operator !=(string a, StringAsset b)
		{
			return b?.Name.String != a;
		}

		[MethodImpl((MethodImplOptions)256)]
		public override int GetHashCode()
		{
			return Name.GetHashCode();
		}

		public override string ToString()
		{
			return Name;
		}

		StringReference IConvertable<StringReference>.Convert()
		{
			return Name;
		}

		string IConvertable<string>.Convert()
		{
			return Name;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static implicit operator string(StringAsset key)
		{
			return key?.Name;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static implicit operator StringReference(StringAsset key)
		{
			return key?.Name;
		}

		public static StringReference[] ToStringReferences(params StringAsset[] keys)
		{
			if (keys == null)
			{
				return null;
			}
			if (keys.Length == 0)
			{
				return Array.Empty<StringReference>();
			}
			StringReference[] array = new StringReference[keys.Length];
			for (int i = 0; i < keys.Length; i++)
			{
				array[i] = keys[i];
			}
			return array;
		}

		public static string[] ToStrings(params StringAsset[] keys)
		{
			if (keys == null)
			{
				return null;
			}
			if (keys.Length == 0)
			{
				return Array.Empty<string>();
			}
			string[] array = new string[keys.Length];
			for (int i = 0; i < keys.Length; i++)
			{
				array[i] = keys[i];
			}
			return array;
		}
	}
}
