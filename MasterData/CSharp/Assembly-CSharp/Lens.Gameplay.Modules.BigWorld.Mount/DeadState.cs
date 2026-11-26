using Azur.Gameplay.Log;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class DeadState : MountState
{
	private float delayEffTime;

	private bool delayEffPlayed_1;

	private bool delayEffPlayed_2;

	private float DELAY_TIME_1 = 0.2f;

	private float DELAY_TIME_2 = 0.15f;

	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
	}

	public override void OnFixedUpdate()
	{
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity != null)
		{
			entity.state.lockState = false;
		}
		base.Leave(toStateId);
		m_data.controlProperty.SetCanUseGravity(canUseGravity: true);
		m_data.characterControlProperty.EnableGravity(enable: true);
	}

	protected override void EnterDefaultPose()
	{
		m_data.controlProperty.SetCanUseGravity(canUseGravity: false);
		m_data.characterControlProperty.EnableGravity(enable: false);
		float num = 1f;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		entity.data.SetCorpseTime(num);
		entity.state.SetBool(entity.state.globalData.isDead, v: false);
		entity.state.lockState = true;
		entity.data.animator.lockState = true;
		MountEntity entity2 = p_MountEntity.GetEntity<MountEntity>();
		entity2?.PlaySolveEffectEx(num, 0f, show: false);
		HeroEntity heroEntity = entity2?.data.rider?.GetEntity<HeroEntity>();
		heroEntity?.data.SetCorpseTime(num);
		heroEntity?.PlaySolveEffectEx(num, 0f, show: false);
	}
}
