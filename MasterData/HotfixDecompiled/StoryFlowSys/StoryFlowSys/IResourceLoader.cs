namespace StoryFlowSys
{
	public abstract class IResourceLoader
	{
		public abstract T LoadSync<T>(string path) where T : class;

		public abstract Task<T> LoadAsync<T>(string path) where T : class;
	}
}
