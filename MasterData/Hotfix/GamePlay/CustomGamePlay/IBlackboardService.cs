using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public interface IBlackboardService : IService
{
	void InitializeBlackboard(World world, Entity localPawn);

	void ReInitializeBlackboard(World world, Entity localPawn);

	void SetVariableValue<T>(string key, T value);

	T GetVariableValue<T>(string key);
}
