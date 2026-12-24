namespace Exceptionless.Models.Data
{
	public class UserDescription : IData
	{
		public string EmailAddress { get; set; }

		public string Description { get; set; }

		public DataDictionary Data { get; set; }

		public UserDescription()
		{
			Data = new DataDictionary();
		}

		public UserDescription(string emailAddress, string description)
			: this()
		{
			if (!string.IsNullOrWhiteSpace(emailAddress))
			{
				EmailAddress = emailAddress.Trim();
			}
			if (!string.IsNullOrWhiteSpace(description))
			{
				Description = description.Trim();
			}
		}

		protected bool Equals(UserDescription other)
		{
			if (string.Equals(EmailAddress, other.EmailAddress) && string.Equals(Description, other.Description))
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
			return Equals((UserDescription)obj);
		}

		public override int GetHashCode()
		{
			return (((((EmailAddress != null) ? EmailAddress.GetHashCode() : 0) * 397) ^ ((Description != null) ? Description.GetHashCode() : 0)) * 397) ^ ((Data != null) ? Data.GetCollectionHashCode() : 0);
		}
	}
}
