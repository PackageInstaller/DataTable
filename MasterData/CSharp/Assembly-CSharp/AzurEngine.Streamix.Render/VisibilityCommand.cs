namespace AzurEngine.Streamix.Render;

public readonly struct VisibilityCommand(int instanceIndex, VisCommandType type, EShaderPassType passType, int lodLevel)
{
	public readonly int InstanceIndex = instanceIndex;

	public readonly VisCommandType Type = type;

	public readonly EShaderPassType PassType = passType;

	public readonly int LodLevel = lodLevel;
}
