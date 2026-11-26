namespace Lens.Gameplay.UI;

public interface ITaskHudModule
{
	CellTaskItem GetSelectedTaskItem();

	void RefreshTaskSize();

	void RefreshTaskCutKey();

	void CheckLayoutSize();

	void OnTaskItemAnimationFinished();
}
