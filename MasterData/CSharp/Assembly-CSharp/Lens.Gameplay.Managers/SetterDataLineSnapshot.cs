namespace Lens.Gameplay.Managers;

public readonly struct SetterDataLineSnapshot(string valueText, string layerText, string priorityText, string statusText, object layer)
{
	public readonly string valueText = valueText;

	public readonly string layerText = layerText;

	public readonly string priorityText = priorityText;

	public readonly string statusText = statusText;

	public readonly object layer = layer;
}
