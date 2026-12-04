using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public interface IPerceptionListener
{
	void InitAIPerceptionListener(World world, Entity entity, PerceptionSourceType sourceType);

	void RemoveAIPerceptionListener(World world, Entity entity);

	void ResetAIPerceptionInfoContainer(World world, Entity entity);
}
