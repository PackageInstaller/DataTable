namespace Exceptionless.Models.Data
{
	public class Method : IData
	{
		private static readonly ISet<string> _exclusions = new HashSet<string>(StringComparer.InvariantCultureIgnoreCase) { "ILOffset", "NativeOffset" };

		public bool IsSignatureTarget { get; set; }

		public string DeclaringNamespace { get; set; }

		public string DeclaringType { get; set; }

		public string Name { get; set; }

		public int ModuleId { get; set; }

		public DataDictionary Data { get; set; }

		public GenericArguments GenericArguments { get; set; }

		public ParameterCollection Parameters { get; set; }

		public Method()
		{
			Data = new DataDictionary();
			GenericArguments = new GenericArguments();
			Parameters = new ParameterCollection();
		}

		protected bool Equals(Method other)
		{
			if (IsSignatureTarget == other.IsSignatureTarget && string.Equals(DeclaringNamespace, other.DeclaringNamespace) && string.Equals(DeclaringType, other.DeclaringType) && string.Equals(Name, other.Name) && object.Equals(Data, other.Data) && GenericArguments.CollectionEquals(other.GenericArguments))
			{
				return Parameters.CollectionEquals(other.Parameters);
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
			return Equals((Method)obj);
		}

		public override int GetHashCode()
		{
			return (((((((((((IsSignatureTarget.GetHashCode() * 397) ^ ((DeclaringNamespace != null) ? DeclaringNamespace.GetHashCode() : 0)) * 397) ^ ((DeclaringType != null) ? DeclaringType.GetHashCode() : 0)) * 397) ^ ((Name != null) ? Name.GetHashCode() : 0)) * 397) ^ ((Data != null) ? Data.GetCollectionHashCode(_exclusions) : 0)) * 397) ^ ((GenericArguments != null) ? GenericArguments.GetCollectionHashCode() : 0)) * 397) ^ ((Parameters != null) ? Parameters.GetCollectionHashCode() : 0);
		}
	}
}
