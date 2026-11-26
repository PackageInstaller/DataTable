namespace Lens.Gameplay.UI;

public interface IShortcutKeyView
{
	void Refresh(SingleShortcutParams param, bool isPlay);

	void SetHoldDuration(float duration);

	void OnPlayAnimation(bool isPress);
}
