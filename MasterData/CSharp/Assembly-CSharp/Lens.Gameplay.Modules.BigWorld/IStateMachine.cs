using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public interface IStateMachine : IClass
{
	object Owner { get; set; }

	void Init(object owner);

	void AddState(IState state);

	void ChangeState<T>(IStateArgs args) where T : IState;

	void Update();
}
