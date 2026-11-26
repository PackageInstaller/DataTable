namespace Azur.Gameplay.Units.World;

public interface IUpdateBucket
{
	int bucketId { get; }

	float frequencyFactor { get; }

	bool ShouldCheckDirty { get; }

	void Init(int capacity = 128);

	void Dispose();

	void Tick(float deltaTime);

	void SetFrequencyFactor(float frequencyFactor);

	void ClearFrequencyFactor();

	bool Deregister(in UpdateHandle handle);
}
public interface IUpdateBucket<TUpdate> : IUpdateBucket where TUpdate : class, IUnitBaseUpdate<TUpdate>
{
	UpdateHandle Register(TUpdate updateTarget);
}
