namespace System.Net.Configuration
{
	[DefaultMember("Item")]
	[ConfigurationCollection(typeof(BypassElement))]
	public sealed class BypassElementCollection : ConfigurationElementCollection
	{
		public BypassElementCollection()
		{
			ThrowStub.ThrowNotSupportedException();
		}
	}
}
