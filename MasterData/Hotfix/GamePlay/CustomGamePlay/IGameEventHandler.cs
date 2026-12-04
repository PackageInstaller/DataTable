using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public interface IGameEventHandler : IResetable
{
	void Initialize();

	void ProcessEvent(World world, GameStaticsDetailComponent gameStaticsDetailComp);
}
