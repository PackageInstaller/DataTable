using System;

namespace Azur.Gameplay.Task;

public interface ITaskEntityBase
{
	void Creat();

	void Init(int taskId, int nodeId, TaskContentBaseData contentData, Action<bool> callBack);

	void Update();

	void Execute();

	void StepOver(bool isOver);

	void Complate();

	void Delete();

	bool IsComplate();

	bool IsStepOver();
}
