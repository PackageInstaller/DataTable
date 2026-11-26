namespace Lens.Gameplay.Modules.Azur.Playable;

public class EntityStateComponent : BaseObjectComponent
{
	private EPlayableObjectDefaultState m_EntityState;

	protected override void OnCreate()
	{
		base.OnCreate();
		m_EntityState = BelongObject.Cfg.defaultState;
	}

	protected override void OnDispose()
	{
		base.OnDispose();
	}

	protected override void OnEntityCreated(PlayableObject playableObject)
	{
		base.OnEntityCreated(playableObject);
		SetState(m_EntityState);
	}

	public void SetState(EPlayableObjectDefaultState state)
	{
		m_EntityState = state;
		if (BelongObject.entity != null && BelongObject.entity.state != null && state == EPlayableObjectDefaultState.CloseGravity)
		{
			BelongObject.entity.data.characterControlProperty.applyGravity = false;
		}
	}
}
