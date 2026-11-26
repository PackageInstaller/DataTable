namespace Azur.Gameplay.WorldPlayable;

public interface ISelfInitFromParam
{
	bool isInitialized { get; }

	void InitializeFromParam();
}
