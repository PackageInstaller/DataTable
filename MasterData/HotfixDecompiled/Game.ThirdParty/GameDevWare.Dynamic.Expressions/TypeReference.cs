namespace GameDevWare.Dynamic.Expressions
{
	public sealed class TypeReference : IEquatable<TypeReference>
	{
		public static readonly TypeReference Empty = new TypeReference();

		public static readonly IList<TypeReference> EmptyTypeArguments = Empty.TypeArguments;

		private string fullName;

		private readonly int hashCode;

		private readonly ReadOnlyCollection<string> typeName;

		private readonly ReadOnlyCollection<TypeReference> typeArguments;

		public string FullName => fullName ?? (fullName = CombineParts(typeName.Count));

		public string Name => typeName[typeName.Count - 1];

		public string Namespace => CombineParts(typeName.Count - 1);

		public ReadOnlyCollection<TypeReference> TypeArguments => typeArguments;

		private TypeReference()
		{
			typeName = new ReadOnlyCollection<string>(new string[1] { string.Empty });
			typeArguments = new ReadOnlyCollection<TypeReference>(new TypeReference[0]);
			fullName = string.Empty;
		}

		public TypeReference(IList<string> typeName, IList<TypeReference> typeArguments)
		{
			if (typeName == null)
			{
				throw new ArgumentNullException("typeName");
			}
			if (typeName.Count == 0)
			{
				throw new ArgumentOutOfRangeException("typeName");
			}
			if (typeArguments == null)
			{
				throw new ArgumentNullException("typeArguments");
			}
			for (int i = 0; i < typeName.Count; i++)
			{
				if (string.IsNullOrEmpty(typeName[i]))
				{
					throw new ArgumentException("Type's name contains empty parts.", "typeName");
				}
			}
			for (int j = 0; j < typeArguments.Count; j++)
			{
				if (typeArguments[j] == null)
				{
					throw new ArgumentException("Type's generic arguments contains null values.", "typeArguments");
				}
			}
			this.typeName = (typeName as ReadOnlyCollection<string>) ?? new ReadOnlyCollection<string>(typeName);
			this.typeArguments = (typeArguments as ReadOnlyCollection<TypeReference>) ?? new ReadOnlyCollection<TypeReference>(typeArguments);
			hashCode = ComputeHashCode(this);
			if (typeName.Count == 1)
			{
				fullName = typeName[0];
			}
		}

		private string CombineParts(int count, StringBuilder builder = null)
		{
			if (count > typeName.Count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (count == 0)
			{
				return string.Empty;
			}
			int num = 0;
			for (int i = 0; i < count; i++)
			{
				num += typeName[i].Length;
				if (i != 0)
				{
					num++;
				}
			}
			builder = builder ?? new StringBuilder(num);
			if (builder.Capacity - builder.Length < num)
			{
				builder.Capacity += num;
			}
			for (int j = 0; j < count; j++)
			{
				if (j != 0)
				{
					builder.Append('.');
				}
				builder.Append(typeName[j]);
			}
			return builder.ToString();
		}

		private void Format(StringBuilder builder)
		{
			CombineParts(typeName.Count, builder);
			if (typeArguments.Count <= 0)
			{
				return;
			}
			builder.Append('<');
			for (int i = 0; i < typeArguments.Count; i++)
			{
				if (i != 0)
				{
					builder.Append(", ");
				}
				typeArguments[i].Format(builder);
			}
			builder.Append('>');
		}

		public override bool Equals(object obj)
		{
			return Equals(obj as TypeReference);
		}

		public bool Equals(TypeReference other)
		{
			if (other == null)
			{
				return false;
			}
			if ((object)this == other)
			{
				return true;
			}
			if (typeName.Count == other.typeName.Count && typeName.SequenceEqual(other.typeName) && typeArguments.Count == other.typeArguments.Count)
			{
				return typeArguments.SequenceEqual(other.typeArguments);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return hashCode;
		}

		public static bool operator ==(TypeReference x, TypeReference y)
		{
			if ((object)x != y)
			{
				return object.Equals(x, y);
			}
			return true;
		}

		public static bool operator !=(TypeReference x, TypeReference y)
		{
			return !object.Equals(x, y);
		}

		private static int ComputeHashCode(TypeReference typeReference)
		{
			if (typeReference == null)
			{
				throw new ArgumentNullException("typeReference");
			}
			int num = 0;
			for (int i = 0; i < typeReference.typeName.Count; i++)
			{
				num += typeReference.typeName[i].GetHashCode();
			}
			for (int j = 0; j < typeReference.typeArguments.Count; j++)
			{
				num += typeReference.typeArguments[j].GetHashCode();
			}
			return num;
		}

		public override string ToString()
		{
			if ((object)this == Empty)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder(1000);
			Format(stringBuilder);
			return stringBuilder.ToString();
		}
	}
}
