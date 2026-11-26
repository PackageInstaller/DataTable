using Azur.Core.MMap;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class JumpBehavior : SkillBehaviorBase
{
	private EntityHandle m_entity;

	private ConfigJumpBehaviorData m_data;

	private MyFloat initVelocity;

	private MyFloat overrideGravity;

	private MyFloat coefficient;

	private int m_entityId;

	private bool canMove;

	private bool canRotate;

	private bool t;

	public override string behaviorName { get; set; } = "JumpBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_entity = entity;
		m_data = data.ReadAs<ConfigJumpBehaviorData>();
	}

	public override void Start()
	{
		base.Start();
		using JumpTransmitArgs jumpTransmitArgs = ClassManager.Get<JumpTransmitArgs>();
		jumpTransmitArgs.initialVelocity = initVelocity;
		jumpTransmitArgs.overrideVelocity = overrideGravity;
		jumpTransmitArgs.coefficient = coefficient;
		jumpTransmitArgs.canMove = canMove;
		jumpTransmitArgs.canRotate = canRotate;
		m_entity.entity.Transmit(ETransmitType.Jump, jumpTransmitArgs);
	}

	public override void Update(int frame)
	{
		base.Update(frame);
	}

	public void UpdateTime(float deltaTime)
	{
	}

	public override void LateUpdate(int frame)
	{
		base.LateUpdate(frame);
	}

	public override void End()
	{
		base.End();
	}

	public override void OnReset()
	{
		base.OnReset();
		m_entity = null;
		m_data = default;
	}
}
