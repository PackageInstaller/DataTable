namespace GameDevWare.Dynamic.Expressions.Binding
{
	internal struct TypeTuple2 : IEquatable<TypeTuple2>
	{
		private readonly int hashCode;

		public readonly Type Type1;

		public readonly Type Type2;

		public TypeTuple2(Type type1, Type type2)
		{
			if (type1 == null)
			{
				throw new ArgumentNullException("type1");
			}
			if (type2 == null)
			{
				throw new ArgumentNullException("type2");
			}
			Type1 = type1;
			Type2 = type2;
			hashCode = 17;
			hashCode = hashCode * 23 + Type1.GetHashCode();
			hashCode = hashCode * 23 + Type2.GetHashCode();
		}

		public bool Equals(TypeTuple2 other)
		{
			if (Type1 == other.Type1)
			{
				return Type2 == other.Type2;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return hashCode;
		}

		public override bool Equals(object obj)
		{
			if (obj is TypeTuple2)
			{
				return Equals((TypeTuple2)obj);
			}
			return false;
		}

		public override string ToString()
		{
			if (Type1 != null && Type2 != null)
			{
				return Type1.Name + "/" + Type2.Name;
			}
			return "empty";
		}
	}
}
