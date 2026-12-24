namespace Exceptionless.Models.Data
{
	public class UserInfo : IData
	{
		public string Identity { get; set; }

		public string Name { get; set; }

		public DataDictionary Data { get; set; }

		public UserInfo()
		{
			Data = new DataDictionary();
		}

		public UserInfo(string identity)
			: this()
		{
			if (!string.IsNullOrWhiteSpace(identity))
			{
				Identity = identity.Trim();
			}
		}

		public UserInfo(string identity, string name)
			: this(identity)
		{
			if (!string.IsNullOrWhiteSpace(name))
			{
				Name = name.Trim();
			}
		}

		protected bool Equals(UserInfo other)
		{
			if (string.Equals(Identity, other.Identity) && string.Equals(Name, other.Name))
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
			return Equals((UserInfo)obj);
		}

		public override int GetHashCode()
		{
			return (((((Identity != null) ? Identity.GetHashCode() : 0) * 397) ^ ((Name != null) ? Name.GetHashCode() : 0)) * 397) ^ ((Data != null) ? Data.GetCollectionHashCode() : 0);
		}
	}
}
