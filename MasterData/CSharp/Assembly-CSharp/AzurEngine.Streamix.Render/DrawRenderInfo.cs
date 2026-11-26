namespace AzurEngine.Streamix.Render;

public readonly struct DrawRenderInfo(int drawGroupId, int slotInGroup, int rendererIndex, EShaderPassType passType)
{
	public readonly int DrawGroupId = drawGroupId;

	public readonly int SlotInGroup = slotInGroup;

	public readonly int RendererIndex = rendererIndex;

	public readonly EShaderPassType PassType = passType;
}
