namespace Exceptionless.Models.Data
{
	public class Parameter : IData
	{
		public string Name { get; set; }

		public string Type { get; set; }

		public string TypeNamespace { get; set; }

		public DataDictionary Data { get; set; }

		public GenericArguments GenericArguments { get; set; }

		public Parameter()
		{
			Data = new DataDictionary();
			GenericArguments = new GenericArguments();
		}

		protected bool Equals(Parameter other)
		{
			if (string.Equals(Name, other.Name) && string.Equals(Type, other.Type) && string.Equals(TypeNamespace, other.TypeNamespace) && object.Equals(Data, other.Data))
			{
				return GenericArguments.CollectionEquals(other.GenericArguments);
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (this == obj)
			{
				return true;
			}
			if (obj.GetType() != GetType())
			{
				return false;
			}
			return Equals((Parameter)obj);
		}

		public override int GetHashCode()
		{
			return (((((((((Name != null) ? Name.GetHashCode() : 0) * 397) ^ ((Type != null) ? Type.GetHashCode() : 0)) * 397) ^ ((TypeNamespace != null) ? TypeNamespace.GetHashCode() : 0)) * 397) ^ ((Data != null) ? Data.GetCollectionHashCode() : 0)) * 397) ^ ((GenericArguments != null) ? GenericArguments.GetCollectionHashCode() : 0);
		}
	}
}
