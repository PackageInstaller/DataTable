using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldPlayable.PushBox;

public interface IPushBoxController
{
	PlayableUnit playableUnit { get; }

	EPbState CurState { get; }

	void ArriveDestination();

	void OnSuccess();
}
