namespace COSXML.Model.Tag
{
	public sealed class DomainList
	{
		[XmlElement("Domain")]
		public List<string> domains;

		public DomainList()
		{
			domains = new List<string>();
		}

		public void AddDomain(string domain)
		{
			domains.Add(domain);
		}

		public string GetInfo()
		{
			StringBuilder stringBuilder = new StringBuilder("{DomainList:\n");
			foreach (string domain in domains)
			{
				stringBuilder.Append("Domain:").Append(domain).Append("\n");
			}
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
