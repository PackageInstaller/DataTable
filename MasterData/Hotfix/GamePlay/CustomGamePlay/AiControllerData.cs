using Entitas;

namespace CustomGamePlay;

public sealed class AiControllerData : IResetable
{
	public uint EntityId;

	public IBrain AiBrain;

	public EAiControllerType ControllerType;

	public EAiLodLevel AiLodLevel;

	public uint LastTickFrame;

	public bool Alive;

	public bool Running;

	public void Reset()
	{
		EntityId = 0u;
		AiBrain = null;
		LastTickFrame = 0u;
		Alive = false;
		Running = false;
	}
}
