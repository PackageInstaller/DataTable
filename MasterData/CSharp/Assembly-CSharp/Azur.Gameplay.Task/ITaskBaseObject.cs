using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Task;

public interface ITaskBaseObject
{
	long GetUniqueKey();

	void CreateObject();

	void UpdateObject();

	void RefreshObject();

	bool DestroyObject(bool forceDelete = false);

	void SetVisableObject(bool isShow = false, EEntityHideSource source = EEntityHideSource.TaskCreateNpc);

	bool TryDeleteEntity();

	void InitTaskObjectInfor(TaskBaseOverrideData data, int taskId, TaskCore taskCore = null);
}
