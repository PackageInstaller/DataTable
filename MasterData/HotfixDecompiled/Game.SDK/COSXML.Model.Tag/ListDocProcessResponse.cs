namespace COSXML.Model.Tag
{
	[XmlRoot("Response")]
	public sealed class ListDocProcessResponse
	{
		[XmlElement("JobsDetail")]
		public List<DocProcessResponse.Detail> JobsDetail;

		[XmlElement]
		public string NextToken;
	}
}
