namespace GameDevWare.Dynamic.Expressions.Binding
{
	internal struct TypeTuple : IEquatable<TypeTuple>
	{
		private readonly int hashCode;

		public readonly Type[] Types;

		public TypeTuple(params Type[] types)
		{
			if (types == null)
			{
				throw new ArgumentNullException("types");
			}
			Types = types;
			hashCode = 17;
			foreach (Type type in types)
			{
				if (type == null)
				{
					throw new ArgumentException("One of array's element is null.", "types");
				}
				hashCode = hashCode * 23 + type.GetHashCode();
			}
		}

		public bool Equals(TypeTuple other)
		{
			if (Types == other.Types)
			{
				return true;
			}
			if (Types == null || other.Types == null)
			{
				return false;
			}
			if (Types.Length != other.Types.Length)
			{
				return false;
			}
			for (int i = 0; i < Types.Length; i++)
			{
				if (Types[i] != other.Types[i])
				{
					return false;
				}
			}
			return true;
		}

		public override int GetHashCode()
		{
			return hashCode;
		}

		public override bool Equals(object obj)
		{
			if (obj is TypeTuple)
			{
				return Equals((TypeTuple)obj);
			}
			return false;
		}

		public override string ToString()
		{
			if (Types != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				Type[] types = Types;
				foreach (Type type in types)
				{
					stringBuilder.Append(type.Name).Append(", ");
				}
				if (stringBuilder.Length > 2)
				{
					stringBuilder.Length -= 2;
				}
				return stringBuilder.ToString();
			}
			return "empty";
		}
	}
}
