namespace System.Net.Configuration
{
	[DefaultMember("Item")]
	[ConfigurationCollection(typeof(WebRequestModuleElement))]
	public sealed class WebRequestModuleElementCollection : ConfigurationElementCollection
	{
		public WebRequestModuleElementCollection()
		{
			ThrowStub.ThrowNotSupportedException();
		}
	}
}
