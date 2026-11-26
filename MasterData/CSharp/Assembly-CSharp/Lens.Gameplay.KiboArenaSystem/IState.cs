using System;
using Azur.Gameplay.Core;

namespace Lens.Gameplay.KiboArenaSystem;

public interface IState<TState> where TState : Enum
{
	TState StateType { get; }

	bool CanEnter(TState fromState, VarList args);

	bool CanExit(TState toState, VarList args);

	void OnEnter(VarList args);

	void OnExit(VarList args);

	void OnUpdate();

	void OnDispose();
}
