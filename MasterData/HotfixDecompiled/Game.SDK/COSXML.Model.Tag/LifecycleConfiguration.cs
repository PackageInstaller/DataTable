namespace COSXML.Model.Tag
{
	[XmlRoot("LifecycleConfiguration")]
	public sealed class LifecycleConfiguration
	{
		public sealed class Rule
		{
			[XmlElement("ID")]
			public string id;

			[XmlElement("Filter")]
			public Filter filter;

			[XmlElement("Status")]
			public string status;

			[XmlElement("Transition")]
			public Transition transition;

			[XmlElement("Expiration")]
			public Expiration expiration;

			[XmlElement("NoncurrentVersionExpiration")]
			public NoncurrentVersionExpiration noncurrentVersionExpiration;

			[XmlElement("NoncurrentVersionTransition")]
			public NoncurrentVersionTransition noncurrentVersionTransition;

			[XmlElement("AbortIncompleteMultipartUpload")]
			public AbortIncompleteMultiUpload abortIncompleteMultiUpload;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{Rule:\n");
				stringBuilder.Append("Id:").Append(id).Append("\n");
				if (filter != null)
				{
					stringBuilder.Append(filter.GetInfo()).Append("\n");
				}
				stringBuilder.Append("Status:").Append(status).Append("\n");
				if (transition != null)
				{
					stringBuilder.Append(transition.GetInfo()).Append("\n");
				}
				if (expiration != null)
				{
					stringBuilder.Append(expiration.GetInfo()).Append("\n");
				}
				if (noncurrentVersionExpiration != null)
				{
					stringBuilder.Append(noncurrentVersionExpiration.GetInfo()).Append("\n");
				}
				if (noncurrentVersionTransition != null)
				{
					stringBuilder.Append(noncurrentVersionTransition.GetInfo()).Append("\n");
				}
				if (abortIncompleteMultiUpload != null)
				{
					stringBuilder.Append(abortIncompleteMultiUpload.GetInfo()).Append("\n");
				}
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		public sealed class Filter
		{
			[XmlElement("Prefix")]
			public string prefix;

			[XmlElement("And")]
			public FilterAnd filterAnd;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{Filter:\n");
				stringBuilder.Append("Prefix:").Append(prefix).Append("\n");
				if (filterAnd != null)
				{
					stringBuilder.Append(filterAnd.GetInfo()).Append("\n");
				}
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		public sealed class FilterAnd
		{
			[XmlElement("Prefix")]
			public string prefix;

			[XmlElement("Tag")]
			public List<Tagging.Tag> tags;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{And:\n");
				stringBuilder.Append("Prefix:").Append(prefix).Append("\n");
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		public sealed class Transition
		{
			[XmlElement("Days")]
			public int days;

			[XmlElement("Date")]
			public string date;

			[XmlElement("StorageClass")]
			public string storageClass;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{Transition:\n");
				stringBuilder.Append("Days:").Append(days).Append("\n");
				stringBuilder.Append("Date:").Append(date).Append("\n");
				stringBuilder.Append("StorageClass:").Append(storageClass).Append("\n");
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}

			public bool ShouldSerializedays()
			{
				return days > 0;
			}
		}

		public sealed class Expiration
		{
			[XmlElement("Date")]
			public string date;

			[XmlElement("Days")]
			public int days;

			[XmlElement("ExpiredObjectDeleteMarker")]
			public bool expiredObjectDeleteMarker;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{Expiration:\n");
				stringBuilder.Append("Days:").Append(days).Append("\n");
				stringBuilder.Append("Date:").Append(date).Append("\n");
				stringBuilder.Append("ExpiredObjectDeleteMarker:").Append(expiredObjectDeleteMarker).Append("\n");
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}

			public bool ShouldSerializedays()
			{
				return days > 0;
			}

			public bool ShouldSerializeexpiredObjectDeleteMarker()
			{
				return expiredObjectDeleteMarker;
			}
		}

		public sealed class NoncurrentVersionExpiration
		{
			[XmlElement("NoncurrentDays")]
			public int noncurrentDays;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{NoncurrentVersionExpiration:\n");
				stringBuilder.Append("NoncurrentDays:").Append(noncurrentDays).Append("\n");
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		public sealed class NoncurrentVersionTransition
		{
			[XmlElement("NoncurrentDays")]
			public int noncurrentDays;

			[XmlElement("StorageClass")]
			public string storageClass;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{NoncurrentVersionTransition:\n");
				stringBuilder.Append("NoncurrentDays:").Append(noncurrentDays).Append("\n");
				stringBuilder.Append("StorageClass:").Append(storageClass).Append("\n");
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		public sealed class AbortIncompleteMultiUpload
		{
			[XmlElement("DaysAfterInitiation")]
			public int daysAfterInitiation;

			public string GetInfo()
			{
				StringBuilder stringBuilder = new StringBuilder("{AbortIncompleteMultiUpload:\n");
				stringBuilder.Append("DaysAfterInitiation:").Append(daysAfterInitiation).Append("\n");
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		[XmlElement("Rule")]
		public List<Rule> rules;

		public string GetInfo()
		{
			StringBuilder stringBuilder = new StringBuilder("{LifecycleConfiguration:\n");
			if (rules != null)
			{
				foreach (Rule rule in rules)
				{
					if (rule != null)
					{
						stringBuilder.Append(rule.GetInfo()).Append("\n");
					}
				}
			}
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
