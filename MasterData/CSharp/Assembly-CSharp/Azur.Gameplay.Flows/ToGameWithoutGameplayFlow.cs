using AzurEngine.Streaming.BRG;
using AzurEngine.Streaming.BRG.FillAll;
using Cysharp.Threading.Tasks;

namespace Azur.Gameplay.Flows;

public class ToGameWithoutGameplayFlow : BaseFlow
{
	protected override async UniTask OnStart()
	{
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnComplete()
	{
		Singleton<BrgManager>.Get().SetHysteresisEnable(enable: false);
	}
}
