namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public struct FootstepLayerQueryResult
{
	public uint footstepIndex;

	public uint grassIndex;

	public static FootstepLayerQueryResult Default => new FootstepLayerQueryResult
	{
		footstepIndex = 0u,
		grassIndex = 0u
	};
}
