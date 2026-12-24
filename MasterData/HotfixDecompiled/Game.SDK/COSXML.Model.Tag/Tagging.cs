namespace COSXML.Model.Tag
{
	[XmlRoot("Tagging")]
	public sealed class Tagging
	{
		public sealed class TagSet
		{
			[XmlElement("Tag")]
			public List<Tag> tags;

			public TagSet()
			{
				tags = new List<Tag>();
			}
		}

		public sealed class Tag
		{
			[XmlElement("Key")]
			public string key;

			[XmlElement("Value")]
			public string value;

			public Tag()
			{
			}

			public Tag(string key, string value)
			{
				this.key = key;
				this.value = value;
			}
		}

		[XmlElement("TagSet")]
		public TagSet tagSet;

		public Tagging()
		{
			tagSet = new TagSet();
		}

		public void AddTag(string key, string value)
		{
			tagSet.tags.Add(new Tag(key, value));
		}
	}
}
