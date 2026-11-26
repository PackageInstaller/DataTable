namespace Lens.Gameplay.Modules.Azur;

public interface IAOIItemRangeCallbacks
{
	void OnItemGoInRange(IAOIItem item);

	void OnItemGoOutOfRange(IAOIItem item);
}
