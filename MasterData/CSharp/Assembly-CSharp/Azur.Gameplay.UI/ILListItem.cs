namespace Azur.Gameplay.UI;

public interface ILListItem<TOptions>
{
	void OnAddToLList(TOptions options);

	void OnRemoveFromLList();
}
