using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public interface IState : IClass
{
	object Owner { get; set; }

	void Enter(IStateArgs args);

	void Update();

	void Exit();
}
