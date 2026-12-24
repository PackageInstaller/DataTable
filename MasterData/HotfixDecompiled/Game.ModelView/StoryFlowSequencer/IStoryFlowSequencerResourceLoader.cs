namespace StoryFlowSequencer
{
	public interface IStoryFlowSequencerResourceLoader
	{
		T LoadSync<T>(string path) where T : class;

		Task<T> LoadAsync<T>(string path) where T : class;

		void UnloadAsset(UnityEngine.Object asset);
	}
}
