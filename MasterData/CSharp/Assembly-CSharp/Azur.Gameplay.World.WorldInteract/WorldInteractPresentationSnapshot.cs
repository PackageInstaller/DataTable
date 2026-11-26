namespace Azur.Gameplay.World.WorldInteract;

internal readonly struct WorldInteractPresentationSnapshot(string overrideParam, int interactSid, int interactConfigId, ulong worldUnitId, bool isVisible, bool isAvailable)
{
	public readonly string OverrideParam = overrideParam;

	public readonly int InteractSid = interactSid;

	public readonly int InteractConfigId = interactConfigId;

	public readonly ulong WorldUnitId = worldUnitId;

	public readonly bool IsVisible = isVisible;

	public readonly bool IsAvailable = isAvailable;
}
