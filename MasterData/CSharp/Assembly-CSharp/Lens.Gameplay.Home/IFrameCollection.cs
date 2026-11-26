namespace Lens.Gameplay.Home;

public interface IFrameCollection<T> where T : IFrameUpdate
{
	int Count { get; }

	void Clear();

	void UpdateByFrame(int frameIndex);

	void SetItemsPerFrame(int count);

	string GetCollectionInfo();
}
