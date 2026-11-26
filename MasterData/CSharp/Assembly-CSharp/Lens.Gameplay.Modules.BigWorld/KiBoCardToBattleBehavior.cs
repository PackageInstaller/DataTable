using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoCardToBattleBehavior : FluentBehavior
{
	private new AliveEntity m_entity;

	public override void Initialize(EntityHandle aliveEntity)
	{
		base.Initialize(aliveEntity);
		m_entity = aliveEntity.GetEntity<AliveEntity>();
		PlayDissolveAction playDissolveAction = ClassManager.Get<PlayDissolveAction>();
		playDissolveAction.isShow = true;
		playDissolveAction.dissolveTime = 0f;
		m_actions.Enqueue((EntityAction)playDissolveAction);
		SetEntityDisplayAction setEntityDisplayAction = ClassManager.Get<SetEntityDisplayAction>();
		setEntityDisplayAction.isShow = true;
		setEntityDisplayAction.isSvrSync = false;
		m_actions.Enqueue((EntityAction)setEntityDisplayAction);
	}

	public override void OnReset()
	{
		base.OnReset();
	}
}
