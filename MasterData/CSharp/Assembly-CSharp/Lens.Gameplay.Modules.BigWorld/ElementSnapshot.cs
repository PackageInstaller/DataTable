namespace Lens.Gameplay.Modules.BigWorld;

public readonly struct ElementSnapshot(int id, BaseElement element)
{
	public readonly ulong uniqueId = element.uniqueId;

	public readonly int entityId = id;

	public readonly int elementId = element.elementConfigId;

	public readonly int layers = element.numberLayers;

	public readonly float startTime = element.beginLocalTime;

	public readonly float endTime = element.endTime;

	public readonly EElementType type = element.elementType;
}
