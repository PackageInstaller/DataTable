using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ExchangePositionProcessClip : ActionProcessClip
{
	public bool isHandledBefore;

	public override void OnRelease()
	{
		base.OnRelease();
		isHandledBefore = false;
	}

	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessExchangePosition actionProcessExchangePosition) || isHandledBefore)
		{
			End();
			return;
		}
		Grid2D location = actionProcessExchangePosition.Location;
		Grid2D targetActorLocation = actionProcessExchangePosition.TargetActorLocation;
		bool canInteraction = actionProcessExchangePosition.CanInteraction1;
		BattleActorInfo actorWithRawLocation = BattleActorInfoManager.Instance.GetActorWithRawLocation(location, canInteraction);
		BattleActorInfo actorWithRawLocation2 = BattleActorInfoManager.Instance.GetActorWithRawLocation(targetActorLocation, p2: true);
		if (actorWithRawLocation != null)
		{
			BattleHelper._0024nvb(actorWithRawLocation.ActorId, targetActorLocation, !isInstant);
		}
		if (actorWithRawLocation2 != null)
		{
			BattleHelper._0024nvb(actorWithRawLocation2.ActorId, location, !isInstant);
		}
		End();
	}
}
