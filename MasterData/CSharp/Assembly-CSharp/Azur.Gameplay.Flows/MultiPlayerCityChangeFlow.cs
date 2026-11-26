using Cysharp.Threading.Tasks;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Flows;

public class MultiPlayerCityChangeFlow : BaseFlow
{
	protected override async UniTask OnStart()
	{
		BattleManager.ForceOutBattle();
	}

	protected override void OnComplete()
	{
	}

	protected override void OnEnd()
	{
		GameFlow.flowEvent.Dispatch(EGameFlowEvent.MultiPlayerCityChangeFlowEnd);
	}
}
