using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public interface IBrain : IResetable
{
	bool IsActiveAndEnable { get; }

	EBrainState State { get; }

	event BrainEvent OnEventReceived;

	void Restart();

	void StartAction();

	void Pause();

	void Resume();

	void Stop();

	void ResetBrain();

	void Tick(float _dt);

	void SendEvent(string name);

	void SendEvent<T>(string name, T value, object sender);

	void SetBlackboardVariableAsTargeID(string name, uint entityId, bool recursiveParent = false);

	void SetBlackboardVariableAsFloat3(string name, float3 value, bool recursiveParent = false);

	void SetBlackboardVariableValue(string name, object value, bool recursiveParent = false);

	void AddBlackboardVariable(string name, object value);

	W GetVariable<W>(string name) where W : class;
}
