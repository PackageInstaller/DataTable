using Azur.Gameplay.CommonSettle;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldPlayable;

public sealed class PlayableSettlePageComponent : PlayableUnitComponent
{
	protected override void OnCreate()
	{
	}

	public void ShowSuccessSettle(PlayableSuccessSettlePageOptions options)
	{
		((IPlayableSuccessSettlePageHandler)AzurWorld.PlayableUnitMgr).ShowSuccessSettlePage(playableUnit.id, options);
	}

	public void ShowFailSettle(PlayableFailSettlePageOptions options)
	{
		((IPlayableFailSettlePageHandler)AzurWorld.PlayableUnitMgr).ShowFailSettlePage(playableUnit.id, options);
	}

	public void CloseSettle()
	{
		((IPlayableSettlePageHandler)AzurWorld.PlayableUnitMgr).CloseSettlePage(playableUnit.id);
	}

	public override void OnPlayableStopped()
	{
		CloseSettle();
	}

	protected override void OnDispose()
	{
		CloseSettle();
	}
}
