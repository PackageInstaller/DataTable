namespace COSXML.Model.Tag
{
	[XmlRoot("ListAllMyBucketsResult")]
	public sealed class ListAllMyBuckets
	{
		public sealed class Owner
		{
			[XmlElement("ID")]
			public string id;

			[XmlElement("DisplayName")]
			public string disPlayName;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{Owner:\n");
				stringBuilder.Append("ID:").Append(id).Append("\n");
				stringBuilder.Append("DisPlayName:").Append(disPlayName).Append("\n");
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		public sealed class Bucket
		{
			[XmlElement("Name")]
			public string name;

			[XmlElement("Location")]
			public string location;

			[XmlElement("CreationDate")]
			public string createDate;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{Bucket:\n");
				stringBuilder.Append("Name:").Append(name).Append("\n");
				stringBuilder.Append("Location:").Append(location).Append("\n");
				stringBuilder.Append("CreateDate:").Append(createDate).Append("\n");
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		[XmlElement("Owner")]
		public Owner owner;

		[XmlArray("Buckets")]
		public List<Bucket> buckets;

		public string GetInfo()
		{
			StringBuilder stringBuilder = new StringBuilder("{ListAllMyBuckets:\n");
			if (owner != null)
			{
				stringBuilder.Append(owner.GetInfo()).Append("\n");
			}
			stringBuilder.Append("Buckets:\n");
			if (buckets != null)
			{
				foreach (Bucket bucket in buckets)
				{
					if (bucket != null)
					{
						stringBuilder.Append(bucket.GetInfo()).Append("\n");
					}
				}
			}
			stringBuilder.Append("}").Append("\n");
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
