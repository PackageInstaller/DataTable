namespace CustomGamePlay;

public struct AiControllerRegisterParam
{
	public uint EntityId;

	public IBrain AiBrain;

	public EAiControllerType ControllerType;

	public EAiLodLevel AiLodLevel;
}
