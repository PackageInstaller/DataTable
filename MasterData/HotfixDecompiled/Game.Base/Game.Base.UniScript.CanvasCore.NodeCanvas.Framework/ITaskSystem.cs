namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	public interface ITaskSystem
	{
		IUniAgent agent { get; }

		IBlackboard blackboard { get; }

		FP elapsedTime { get; }

		FP deltaTime { get; }

		EngineRuntime engine { get; }

		void UpdateTasksOwner();

		void SendEvent(string name, object value, object sender);

		void SendEvent<T>(string name, T value, object sender);
	}
}
