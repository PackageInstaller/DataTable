namespace COSXML.Model.Tag
{
	[XmlRoot("RestoreRequest")]
	public sealed class RestoreConfigureNoDays
	{
		[XmlElement("CASJobParameters")]
		public RestoreConfigure.CASJobParameters casJobParameters;
	}
}
