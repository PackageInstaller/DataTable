using Lens.Framework;

namespace Azur.Gameplay.Task;

public interface ITaskCommonControl : IClass
{
	int TaskId { get; }

	void CreateObject(TaskBaseCommonController controller, TaskCore taskCore, int taskId);

	void UpdateObject();

	void RefreshObject();

	void ResetObject();

	bool IsStopObject();

	bool IsCanDelete();
}
