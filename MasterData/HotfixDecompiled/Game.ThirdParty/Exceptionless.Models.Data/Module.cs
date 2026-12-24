namespace Exceptionless.Models.Data
{
	public class Module : IData
	{
		public int ModuleId { get; set; }

		public string Name { get; set; }

		public string Version { get; set; }

		public bool IsEntry { get; set; }

		public DateTime CreatedDate { get; set; }

		public DateTime ModifiedDate { get; set; }

		public DataDictionary Data { get; set; }

		public Module()
		{
			Data = new DataDictionary();
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(Name);
			stringBuilder.Append(", Version=");
			stringBuilder.Append(Version);
			if (Data.ContainsKey("PublicKeyToken"))
			{
				stringBuilder.Append(", PublicKeyToken=").Append(Data["PublicKeyToken"]);
			}
			return stringBuilder.ToString();
		}

		protected bool Equals(Module other)
		{
			if (ModuleId == other.ModuleId && string.Equals(Name, other.Name) && string.Equals(Version, other.Version) && IsEntry == other.IsEntry && CreatedDate.Equals(other.CreatedDate) && ModifiedDate.Equals(other.ModifiedDate))
			{
				return object.Equals(Data, other.Data);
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
			return Equals((Module)obj);
		}

		public override int GetHashCode()
		{
			return (((((((((((ModuleId * 397) ^ ((Name != null) ? Name.GetHashCode() : 0)) * 397) ^ ((Version != null) ? Version.GetHashCode() : 0)) * 397) ^ IsEntry.GetHashCode()) * 397) ^ CreatedDate.GetHashCode()) * 397) ^ ModifiedDate.GetHashCode()) * 397) ^ ((Data != null) ? Data.GetCollectionHashCode() : 0);
		}
	}
}
