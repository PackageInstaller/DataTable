namespace COSXML.Model.Tag
{
	[XmlRoot]
	public sealed class AccessControlPolicy
	{
		public sealed class Owner
		{
			[XmlElement("ID")]
			public string id;

			[XmlElement("DisplayName")]
			public string displayName;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{Owner:\n");
				stringBuilder.Append("Id:").Append(id).Append("\n");
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		public sealed class AccessControlList
		{
			[XmlElement("Grant")]
			public List<Grant> grants;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{AccessControlList:\n");
				if (grants != null)
				{
					foreach (Grant grant in grants)
					{
						if (grant != null)
						{
							stringBuilder.Append(grant.GetInfo()).Append("\n");
						}
					}
				}
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		public sealed class Grant
		{
			[XmlElement("Grantee")]
			public Grantee grantee;

			[XmlElement("Permission")]
			public string permission;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{Grant:\n");
				if (grantee != null)
				{
					stringBuilder.Append(grantee.GetInfo()).Append("\n");
				}
				stringBuilder.Append("Permission:").Append(permission).Append("\n");
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		public sealed class Grantee
		{
			[XmlElement("ID")]
			public string id;

			[XmlElement("URI")]
			public string uri;

			[XmlElement("DisplayName")]
			public string displayName;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{Grantee:\n");
				if (uri != null)
				{
					stringBuilder.Append("URI:").Append(uri).Append("\n");
				}
				if (id != null)
				{
					stringBuilder.Append("Id:").Append(id).Append("\n");
				}
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		[XmlElement("Owner")]
		public Owner owner;

		[XmlElement("AccessControlList")]
		public AccessControlList accessControlList;

		public string GetInfo()
		{
			StringBuilder stringBuilder = new StringBuilder("{AccessControlPolicy:\n");
			if (owner != null)
			{
				stringBuilder.Append(owner.GetInfo()).Append("\n");
			}
			if (accessControlList != null)
			{
				stringBuilder.Append(accessControlList.GetInfo()).Append("\n");
			}
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
