using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(30)]
public class DodgeBehavior : SkillBehaviorBase
{
	private MyFloat m_dodgeHitRecoverTime = 0;

	private EntityHandle m_entity;

	public override string behaviorName { get; set; } = "DodgeBehavior";

	public override void End()
	{
		base.End();
	}

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_entity = entity;
		m_dodgeHitRecoverTime = (float)data.ReadAs<ConfigDodgeBehaviorData>().dodgeHitRecoverTime / 1000f;
	}

	public void UpdateTime(float deltaTime)
	{
	}

	public override void LateUpdate(int frame)
	{
		base.LateUpdate(frame);
	}

	public override void OnReset()
	{
		base.OnReset();
	}

	public override void Start()
	{
		base.Start();
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetDodgeRecoverTime(m_dodgeHitRecoverTime);
		m_entity.GetEntity<AliveEntity>().state?.globalData.SetEvadeRelatedSkillIndex(subSkillPlayer.skillVerifyInfo.battleIndex);
	}

	public override void Update(int frame)
	{
		base.Update(frame);
	}
}
